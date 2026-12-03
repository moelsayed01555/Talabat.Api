using System;
using System.Collections.Generic;
using System.Text;

namespace Talabat.Core.Entites
{
    // this basket will deal with redis db

    public class CustomerBasket
    {
    
        public string Id { get; set; }   // string because frontend will send it from grid

        public List<BasketItem> Items { get; set; }

        public string? PaymentIntentId { get; set; }

        public string? ClientSecret { get; set; }

        public int? DeliveryMethodId { get; set; }  //عشان نحسب تكلفة الشحن ضمن المبلغ. هي int? لأن العميل ممكن لسه مااختارش طريقة توصيل.

        public CustomerBasket(string id)
        {
            Id = id;
            Items = new List<BasketItem>();
        }
    }
}
