using System;
using System.Collections.Generic;
using System.Text;

namespace store_database.Models
{
    internal class Worker
    {
        public int ID { get; set; }
        public string FIRST_NAME { get; set; }
        public string LAST_NAME { get; set; }
        public decimal SALARY { get; set; }
        public string EMAIL { get; set; }
        public string PHONE_NUMBER { get; set; }
        public Position Position { get; set; }
        public int PositionID { get; set; }
        public Store Store { get; set; }
        public int StoreID { get; set; }
    }
}
