using System;
using common.Entities;

namespace Play.Trading.Service.Entities
{
    public class ProductItem : EntityBase
    {

        public string Name { get; set; }

        public string Description { get; set; }

        public decimal Price { get; set; }
    }
}