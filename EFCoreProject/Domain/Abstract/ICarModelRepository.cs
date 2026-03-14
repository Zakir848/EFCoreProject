using EFCoreProject.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCoreProject.Domain.Abstract
{
    public interface ICarModelRepository : IRepository<CarModel>
    {
        IEnumerable<CarModel> GetCarModels(int brandId);
    }
}
