using EFCoreProject.Domain.Abstract;
using EFCoreProject.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCoreProject.DataAccess
{
    public class CarBrandRepository : IRepository<CarBrand>, ICarBrandRepository
    {
        private readonly CarDbContext _context;

        public CarBrandRepository(CarDbContext context)
        {
            _context = context;   
        }
        public void Add(CarBrand entity)
        {
            _context.CarBrands.Add(entity);
        }

        public void Delete(CarBrand entity)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<CarBrand> GetAll()
        {
            return _context.CarBrands;
        }


        public CarBrand GetById(int id)
        {
            throw new NotImplementedException();
        }

        public bool SaveChanges()
        {
            return _context.SaveChanges() > 0;
        }

        public void Update(CarBrand entity)
        {
            throw new NotImplementedException();
        }
    }
}
