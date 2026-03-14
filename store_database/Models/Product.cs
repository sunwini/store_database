using System;
using System.Collections.Generic;
using System.Text;

namespace store_database.Models
{
    internal class Product
    {
        public int ID { get; set; }
        public string NAME { get; set; }
        public decimal PRICE { get; set; }
        public float DISCOUNT { get; set; }
        public Category Category { get; set; }
        public int CategoryID { get; set; }
        public int QUANTITY { get; set; }
        public bool IS_IN_STOCK { get; set; }
        public ICollection<Store> Stores { get; set; }
    }
}
