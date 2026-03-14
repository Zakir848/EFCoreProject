using EFCoreProject.Domain.Abstract;
using EFCoreProject.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCoreProject.DataAccess
{
    public class CarModelRepository : ICarModelRepository
    {
        private readonly CarDbContext _context;

        public CarModelRepository(CarDbContext context)
        {
            _context = context;
        }
        public void Add(CarModel entity)
        {
            throw new NotImplementedException();
        }

        public void Delete(CarModel entity)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<CarModel> GetAll()
        {
            throw new NotImplementedException();
        }

        public CarModel GetById(int id)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<CarModel> GetCarModels(int brandId)
        {
            return _context.CarModels.Where(c => c.BrandId == brandId).ToList();
        }

        public bool SaveChanges()
        {
            throw new NotImplementedException();
        }

        public void Update(CarModel entity)
        {
            throw new NotImplementedException();
        }
    }
}
