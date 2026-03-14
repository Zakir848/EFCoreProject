using EFCoreProject.Domain.Abstract;
using EFCoreProject.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCoreProject.DataAccess
{
    public class FuelRepository : IFuelRepository
    {
        private readonly CarDbContext _context;

        public FuelRepository(CarDbContext context)
        {
            _context = context;
        }
        public void Add(Fuel entity)
        {
            throw new NotImplementedException();
        }

        public void Delete(Fuel entity)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Fuel> GetAll()
        {
            return _context.Fuels;
        }

        public Fuel GetById(int id)
        {
            throw new NotImplementedException();
        }

        public bool SaveChanges()
        {
            throw new NotImplementedException();
        }

        public void Update(Fuel entity)
        {
            throw new NotImplementedException();
        }
    }
}
