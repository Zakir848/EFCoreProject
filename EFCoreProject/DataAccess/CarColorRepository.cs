using EFCoreProject.Domain.Abstract;
using EFCoreProject.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCoreProject.DataAccess
{
    public class CarColorRepository : ICarColorRepository
    {
        private readonly CarDbContext _context;

        public CarColorRepository(CarDbContext context)
        {
            _context = context;
        }

        public void Add(CarColor entity)
        {
            throw new NotImplementedException();
        }

        public void Delete(CarColor entity)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<CarColor> GetAll()
        {
            return _context.CarColors;
        }

        public CarColor GetById(int id)
        {
            throw new NotImplementedException();
        }

        public bool SaveChanges()
        {
            throw new NotImplementedException();
        }

        public void Update(CarColor entity)
        {
            throw new NotImplementedException();
        }
    }
}
