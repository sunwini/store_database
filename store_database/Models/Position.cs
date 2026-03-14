using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace store_database.Models
{
    internal class Position
    {
        public int ID { get; set; }
        public string NAME { get; set; }

        public ICollection<Worker> Workers { get; set; }
    }
}
