using EFCoreProject.Domain.Abstract;
using EFCoreProject.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCoreProject.DataAccess
{
    public class CarRepository : ICarRepository
    {
        private readonly CarDbContext _context;

        public CarRepository(CarDbContext context)
        {
            _context = context;
        }

        public void Add(Car entity)
        {
            _context.Cars.Add(entity);
        }

        public void Delete(Car entity)
        {
            _context.Cars.Remove(entity);
        }

        public IEnumerable<Car> GetAll()
        {
            return _context.Cars;
        }

        public Car GetById(int id)
        {
            return _context.Cars.SingleOrDefault(i => i.Id == id);
        }

        public IEnumerable<Car> GetCarByFuel(string fuel)
        {
            return _context.Cars.Where(f => f.Fuel.Name.Contains(fuel));
        }

        public IEnumerable<Car> GetCarByMiles(int? min, int? max)
        {
            var query = _context.Cars.AsQueryable();

            if (min.HasValue)
            {
                query = query.Where(c => c.Mileage >= min.Value);
            }

            if (max.HasValue)
            {
                query = query.Where(c => c.Mileage <= max.Value);
            }

            return query;
        }

        public IEnumerable<Car> GetCarByPriceRange(decimal? min, decimal? max)
        {
            var query = _context.Cars.AsQueryable();

            if (min.HasValue)
            {
                query = query.Where(c => c.Price >= min.Value);
            }

            if (max.HasValue)
            {
                query = query.Where(c => c.Price <= max.Value);
            }

            return query;
        }

        public IEnumerable<Car> GetCarByYear(int? min, int? max)
        {
            var query = _context.Cars.AsQueryable();

            if(min > max)
            {
                Console.WriteLine("The maximum must be higher than the minimum.");
            }

            if (min.HasValue)
            {
                query = query.Where(c => c.Year >= min.Value);
            }

            if (max.HasValue)
            {
                query = query.Where(c => c.Year <= max.Value);
            }

            return query;
        }

        public IEnumerable<Car> GetNewCars()
        {
            return _context.Cars.Where(n => n.IsNew == true);
        }

        public bool SaveChanges()
        {
            return _context.SaveChanges() > 0;
        }

        public IEnumerable<Car> SearchByBrand(string brand)
        {
            return _context.Cars.Where(b => b.Brand.Vendor.Contains(brand));
        }

        public IEnumerable<Car> SearchByEngine(double? minEngine, double? maxEngine)
        {
            if (minEngine > maxEngine)
            {
                Console.WriteLine("The maximum must be higher than the minimum.");
            }

            var query = _context.Cars.AsQueryable();

            if (minEngine.HasValue)
            {
                query = query.Where(c => c.Engine >= minEngine.Value);
            }

            if (maxEngine.HasValue)
            {
                query = query.Where(c => c.Engine <= maxEngine.Value);
            }

            return query;
        }

        public IEnumerable<Car> SearchByModel(string model)
        {
            return _context.Cars.Where(b => b.Model.Model.Contains(model));
        }

        public void Update(Car entity)
        {
            _context.Cars.Update(entity);
        }
    }
}
