using System;
using System.Collections.Generic;
using System.Security.Authentication;
using System.Text;

namespace store_database.Models
{
    internal class Store
    {
        public int ID { get; set; }
        public string NAME { get; set; }
        public string ADDRESS { get; set; }
        public int PARKING_AREA { get; set; }
        public City City { get; set; }
        public int CityID { get; set; }
        public ICollection<Product> Products { get; set; }
        public ICollection<Worker> Workers { get; set; }    
    }
}
