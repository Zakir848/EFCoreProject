using System.Diagnostics.CodeAnalysis;

namespace EFCoreProject.Domain.Entities
{
    public class Car : BaseEntity
    {
        public int BrandId { get; set; }
        public virtual CarBrand Brand { get; set; }

        public int? ModelId { get; set; }
        public virtual CarModel Model { get; set; }

        public int Year { get; set; }
        public double Engine { get; set; }

        public int FuelId { get; set; }
        public virtual Fuel Fuel { get; set; }

        public int BanTypeId { get; set; }
        public virtual BanType BanType { get; set; }

        public int CarColorId { get; set; }
        public virtual CarColor CarColor { get; set; }

        public int Mileage { get; set; }
        public decimal Price { get; set; }

        public bool IsNew { get; set; } = false;
    }
}
