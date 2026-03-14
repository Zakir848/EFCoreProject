using EFCoreProject.DataAccess;
using EFCoreProject.Domain.Entities;
using EFCoreProject.Services;
using Microsoft.EntityFrameworkCore;

namespace EFCoreProject
{
    public class Program
    {
        public static CarDbContext dbContext = new CarDbContext();
        public static EFUnitOfWork context = new EFUnitOfWork(dbContext);
        static void Main(string[] args)
        {
            AppServices.Start();

            //var car1 = new Car
            //{
            //    BrandId = 2,
            //    ModelId = 17,
            //    Year = 2012,
            //    Engine = 3.0,
            //    FuelId = 1,
            //    CarColorId = 3,
            //    Mileage = 150000,
            //    Price = 28500,
            //    IsNew = false,
            //    BanTypeId = 1
            //};

            //var car2 = new Car
            //{
            //    BrandId = 2,
            //    ModelId = 17,
            //    Year = 2014,
            //    Engine = 3.5,
            //    FuelId = 1,
            //    CarColorId = 4,
            //    Mileage = 118000,
            //    Price = 38000,
            //    IsNew = false,
            //    BanTypeId = 1
            //};

            //var car3 = new Car
            //{
            //    BrandId = 2,
            //    ModelId = 19,
            //    Year = 2025,
            //    Engine = 4.0,
            //    FuelId = 1,
            //    CarColorId = 4,
            //    Mileage = 0,
            //    Price = 635000,
            //    IsNew = true,
            //    BanTypeId = 2
            //};

            //var car4 = new Car
            //{
            //    BrandId = 7,
            //    ModelId = 63,
            //    Year = 2023,
            //    Engine = 2.5,
            //    FuelId = 3,
            //    CarColorId = 4,
            //    Mileage = 54000,
            //    Price = 54000,
            //    IsNew = false,
            //    BanTypeId = 1
            //};

            //var car5 = new Car
            //{
            //    BrandId = 2,
            //    ModelId = 19,
            //    Year = 2024,
            //    Engine = 4.0,
            //    FuelId = 1,
            //    CarColorId = 1,
            //    Mileage = 10000,
            //    Price = 508000,
            //    IsNew = false,
            //    BanTypeId = 3
            //};

            //// DbContext vasitəsilə əlavə et
            //dbContext.Cars.AddRange(car1, car2, car3, car4, car5);
            //dbContext.SaveChanges();

        }
    }
}
