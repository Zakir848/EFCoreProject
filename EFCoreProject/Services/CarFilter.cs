using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCoreProject.Services
{
    public class CarFilter
    {
        public int? BrandId { get; set; }
        public int? ModelId { get; set; }
        public int? MinYear { get; set; }
        public int? MaxYear { get; set; }
        public double? MinEngine { get; set; }
        public double? MaxEngine { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public int? CarColorId { get; set; }
        public int? FuelId { get; set; }
        public int? BanTypeId { get; set; }
    }
}
