using EFCoreProject.DataAccess;
using EFCoreProject.Domain.Entities;

namespace EFCoreProject.Domain.Abstract
{
    public interface ICarRepository : IRepository<Car>
    {
        IEnumerable<Car> SearchByBrand(string brand);        
        IEnumerable<Car> SearchByModel(string model);        
        IEnumerable<Car> SearchByEngine(double? minEngine, double? maxEngine);        
        IEnumerable<Car> GetCarByPriceRange(decimal? min, decimal? max);        
        IEnumerable<Car> GetCarByYear(int? min, int? max);
        IEnumerable<Car> GetCarByMiles(int? min, int? max);          
        IEnumerable<Car> GetNewCars();
        IEnumerable<Car> GetCarByFuel(string fuel);
    }
}
