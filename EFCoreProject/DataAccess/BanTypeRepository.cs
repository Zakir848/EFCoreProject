using EFCoreProject.Domain.Abstract;
using EFCoreProject.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCoreProject.DataAccess
{
    public class BanTypeRepository : IBanTypeRepository
    {
        private readonly CarDbContext _context;
        public BanTypeRepository(CarDbContext context)
        {
            _context = context;
        }
        public void Add(BanType entity)
        {
            throw new NotImplementedException();
        }

        public void Delete(BanType entity)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<BanType> GetAll()
        {
            return _context.BanTypes;
        }

        public BanType GetById(int id)
        {
            throw new NotImplementedException();
        }

        public bool SaveChanges()
        {
            throw new NotImplementedException();
        }

        public void Update(BanType entity)
        {
            throw new NotImplementedException();
        }
    }
}
