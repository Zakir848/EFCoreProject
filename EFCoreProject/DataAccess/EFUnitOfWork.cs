using EFCoreProject.Domain.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCoreProject.DataAccess
{
    public class EFUnitOfWork
    {
        private readonly CarDbContext _context;

        public EFUnitOfWork(CarDbContext context)
        {
            _context = context;
        }

        public ICarRepository CarRepository => new CarRepository(_context);
        public ICarBrandRepository CarBrandRepository => new CarBrandRepository(_context);
        public ICarModelRepository CarModelRepository => new CarModelRepository(_context);
        public IBanTypeRepository BanTypeRepository => new BanTypeRepository(_context);
        public IFuelRepository FuelRepository => new FuelRepository(_context);
        public ICarColorRepository CarColorRepository => new CarColorRepository(_context);
    }
}
