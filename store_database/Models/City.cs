using System;
using System.Collections.Generic;
using System.Text;

namespace store_database.Models
{
    internal class City
    {
        public int ID { get; set; }
        public string NAME { get; set; }
        public Country Country { get; set; }
        public int CountryID { get; set; }
        public ICollection<Store> Stores { get; set; }
    }
}
