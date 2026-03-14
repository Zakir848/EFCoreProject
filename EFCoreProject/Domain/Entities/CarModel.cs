namespace EFCoreProject.Domain.Entities
{
    public class CarModel : BaseEntity
    {
        public string Model { get; set; }

        public int BrandId { get; set; }
        public virtual CarBrand Brand { get; set; }

        public virtual ICollection<Car> Cars { get; set; }
        public CarModel()
        {
            Cars = new List<Car>();
        }
    }
}
