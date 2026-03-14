namespace EFCoreProject.Domain.Entities
{
    public class CarBrand : BaseEntity
    {
        public string Vendor { get; set; }

        public virtual ICollection<CarModel> ModelCars { get; set; }
        public virtual ICollection<Car> Cars { get; set; }

        public CarBrand()
        {
            ModelCars = new List<CarModel>();
            Cars = new List<Car>();
        }
    }
}
