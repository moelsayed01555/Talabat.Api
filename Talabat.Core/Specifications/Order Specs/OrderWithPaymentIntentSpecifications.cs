using System;
using System.Collections.Generic;
using Talabat.Core.Entites.Order_Aggregate;
using System.Text;

namespace Talabat.Core.Specifications.Order_Specs
{
    public class OrderWithPaymentIntentSpecifications : BaseSpecifications<Order>
    {
        // This Constructor is used for get order by paymentIntentId
        public OrderWithPaymentIntentSpecifications(string paymentIntentId)
            : base(o => o.PaymentIntentId == paymentIntentId)     // Criteria --> ( o => o.PaymentIntentId == paymentIntentId )
        {
        }
    
    }
}
