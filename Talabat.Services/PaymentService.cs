using Stripe;
using System;
using System.Collections.Generic;
using System.Text;
using Talabat.Core.Entites;
using Talabat.Core.Services.Contract;
using Microsoft.Extensions.Configuration;
using Talabat.Core.Repositories.Contract;
using Talabat.Core.Entites.Order_Aggregate;

namespace Talabat.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _configuration;
        private readonly IBasketRepository _basketRepository;

        public PaymentService(
            IUnitOfWork unitOfWork,
            IConfiguration configuration,
            IBasketRepository basketRepository
            )
        {
            _unitOfWork = unitOfWork;
            _configuration = configuration;
            _basketRepository = basketRepository;
        }

        /// We use ICOnfiguration to get access of appsettings.josn to get configuration

        public async Task<CustomerBasket?> CreateOrUpdatePaymentIntent(string basketId)
        {
            // 1) Set the Stripe secret key
            StripeConfiguration.ApiKey = _configuration["StripeSettings:SecretKey"];

            // I want to get amount and i have basketId so i can get basket from basket repository through basketId 
            // 2) Get the basket from Redis
            var basket = await _basketRepository.GetBasketAsync(basketId);
            if (basket is null) return null;


            // 3) Shipping cost from DB
            var shippingPrice = 0m;
            if(basket.DeliveryMethodId.HasValue)
            {
                var deliveryMethod = await _unitOfWork.Repository<DeliveryMethod>().GetAsync(basket.DeliveryMethodId.Value);
                if (deliveryMethod is null) return null;
                shippingPrice = deliveryMethod.Cost;
            }



            // we know that price in redis may be fake so i need to bring it from DB (i need repo of peoduct , inject an object from iunitofwork)
            // 4) Get actual Price from db
            if (basket?.Items.Count >0)
            {
                foreach(var item in basket.Items)
                {
                    var product = await _unitOfWork.Repository<Core.Entites.Product>().GetAsync(item.Id);
                    if (product is null) return null;

                    item.Price = product.Price;
                }
            }


            // 5) Calcukate the total amount (in cents)
            var subTotal = basket.Items.Sum(i => i.Price * i.Quantity);
            var total = (long)Math.Round(
                (subTotal + shippingPrice) * 100,
                MidpointRounding.AwayFromZero
            );

            // 6) Create or update the payment intent
            var service = new PaymentIntentService();

            if(string.IsNullOrEmpty(basket.PaymentIntentId))
            {
                // Create a new payment intent
                var createOptions = new PaymentIntentCreateOptions
                {
                    Amount = total,
                    Currency = "usd",
                    AutomaticPaymentMethods = new PaymentIntentAutomaticPaymentMethodsOptions
                    {
                        Enabled = true
                    }
                };
                var intent = await service.CreateAsync(createOptions);
                basket.PaymentIntentId = intent.Id;
                basket.ClientSecret = intent.ClientSecret;
            }
            else
            {
                // Update the existing payment intent
                var updateOptions = new PaymentIntentUpdateOptions
                {
                    Amount = total
                };
                await service.UpdateAsync(basket.PaymentIntentId, updateOptions);
            }


            // 7) Update the basket in Redis
            await _basketRepository.UpdateBasketAsync(basket);

            return basket;
        }
    }
}
