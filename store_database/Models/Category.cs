using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Text;

namespace store_database.Models
{
    internal class Category
    {
        public int ID { get; set; }
        public string NAME { get; set; }

        public ICollection<Product> Products { get; set; }
    }
}
