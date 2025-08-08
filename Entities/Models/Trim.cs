using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Models
{
    public class Trim
    {
        public int TrimId { get; set; }
        public string TrimName { get; set; }
        public decimal BasePrice { get; set; }
        public ICollection<Sale> Sales { get; set; }
    }
}
