using System;
using System.Collections.Generic;
using System.Text;

namespace store_database.Models
{
    internal class Country
    {
        public int ID { get; set; }
        public string NAME { get; set; }

        public ICollection<City> Cities { get; set; }
    }
}
