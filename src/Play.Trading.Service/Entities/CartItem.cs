using System;
using common.Entities;


namespace Play.Trading.Service.Entities
{
    public class CartItem : EntityBase
    {

        public Guid UserId { get; set; }

        public Guid CatalogItemId { get; set; }

        public int Quantity { get; set; }
    }
}