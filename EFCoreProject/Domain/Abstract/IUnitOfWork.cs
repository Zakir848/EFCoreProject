using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCoreProject.Domain.Abstract
{
    public interface IUnitOfWork
    {
        ICarRepository CarRepository { get; }
        ICarBrandRepository BrandRepository { get; }
        ICarModelRepository ModelRepository { get; }
        ICarColorRepository ColorRepository { get; }
        IBanTypeRepository BanTypeRepository { get; }
        IFuelRepository FuelRepository { get; }
        
    }
}
