using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Models
{
    public class Sale
    {
        public int SaleId { get; set; }
        public DateTime SaleDate { get; set; }
        public decimal SalePrice { get; set; }
        public int ModelId { get; set; }
        public int ColorId { get; set; }
        public int TrimId { get; set; }
        public Model Model { get; set; }
        public Color Color { get; set; }
        public Trim Trim { get; set; }
    }
}
