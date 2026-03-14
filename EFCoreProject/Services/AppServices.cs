using EFCoreProject.DataAccess;
using EFCoreProject.Domain.Entities;
using Microsoft.EntityFrameworkCore.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCoreProject.Services
{
    public class AppServices
    {
        public static CarDbContext dbContext = new CarDbContext();
        public static EFUnitOfWork context = new EFUnitOfWork(dbContext);
        public static CarFilter CurrentFilter = new CarFilter();
        public static Car CurrentCar = null;
        public static int index = 0;


        public static void ShowInfo(string info)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(info);
            Console.ResetColor();
        }

        public static void ShowVendors(List<CarBrand> brands)
        {
            Console.Clear();
            for (int i = 0; i < brands.Count; i++)
            {
                if (i == index)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                }
                else
                {
                    Console.ResetColor();
                }

                Console.WriteLine($"{i + 1}. {brands[i].Vendor}");
            }
            Console.ResetColor();
        }

        public static void SearchByYear(int min, int max)
        {
            Console.Clear();
            if (min > max)
            {
                ShowInfo("Min year cannot be greater than max year");
                return;
            }

            CurrentFilter.MinYear = min;
            CurrentFilter.MaxYear = max;
        }

        public static void ShowByFuel(List<Fuel> fuels)
        {
            Console.Clear();

            for (int i = 0; i < fuels.Count; i++)
            {
                if (i == index)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                }
                else
                {
                    Console.ResetColor();
                }
                Console.WriteLine($"{i + 1}. {fuels[i].Name}");
            }
            Console.ResetColor();
        }

        public static void ShowModels(List<CarModel> model)
        {
            Console.Clear();

            for (int i = 0; i < model.Count; i++)
            {
                if (i == index)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                }
                else
                {
                    Console.ResetColor();
                }
                Console.WriteLine($"{i + 1}. {model[i].Model}");
            }
            Console.ResetColor();
        }

        private static void ShowByColor(List<CarColor> color)
        {
            Console.Clear();

            for (int i = 0; i < color.Count; i++)
            {
                if (i == index)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                }
                else
                {
                    Console.ResetColor();
                }
                Console.WriteLine($"{i + 1}. {color[i].Name}");
            }
            Console.ResetColor();
        }

        public static void SearchByEngine(double min, double max)
        {
            Console.Clear();
            var cars = context.CarRepository.SearchByEngine(min, max);

            CurrentFilter.MinEngine = min;
            CurrentFilter.MaxEngine = max;
        }

        public static void SearchByPrice(decimal min, decimal max)
        {
            var price = context.CarRepository.GetCarByPriceRange(min,max);            

            CurrentFilter.MinPrice = min;
            CurrentFilter.MaxPrice = max;
        }

        public static void ShowBanType(List<BanType> banType)
        {
            Console.Clear();

            for (int i = 0; i < banType.Count; i++)
            {
                if (i == index)
                    Console.ForegroundColor = ConsoleColor.Green;
                else
                    Console.ResetColor();

                Console.WriteLine($"{i + 1}. {banType[i].Name}");
            }
            Console.ResetColor();
        }

        public static void ShowFilterCars()
        {
            var cars = context.CarRepository.GetAll().AsQueryable();

            if (CurrentFilter.BrandId.HasValue)
                cars = cars.Where(b => b.BrandId == CurrentFilter.BrandId.Value);

            if (CurrentFilter.ModelId.HasValue)
                cars = cars.Where(m => m.ModelId == CurrentFilter.ModelId.Value);

            if (CurrentFilter.MinYear.HasValue)
                cars = cars.Where(y => y.Year >= CurrentFilter.MinYear.Value);

            if (CurrentFilter.MaxYear.HasValue)
                cars = cars.Where(y => y.Year <= CurrentFilter.MaxYear.Value);

            if (CurrentFilter.MinEngine.HasValue)
                cars = cars.Where(e => e.Engine >= CurrentFilter.MinEngine.Value);

            if (CurrentFilter.MaxEngine.HasValue)
                cars = cars.Where(e => e.Engine <= CurrentFilter.MaxEngine.Value);

            if (CurrentFilter.MinPrice.HasValue)
                cars = cars.Where(p => p.Price >= CurrentFilter.MinPrice.Value);

            if (CurrentFilter.MaxPrice.HasValue)
                cars = cars.Where(p => p.Price <= CurrentFilter.MaxPrice.Value);

            if (CurrentFilter.CarColorId.HasValue)
                cars = cars.Where(c => c.CarColorId == CurrentFilter.CarColorId.Value);

            if (CurrentFilter.FuelId.HasValue)
                cars = cars.Where(f => f.FuelId == CurrentFilter.FuelId.Value);

            if (CurrentFilter.BanTypeId.HasValue)
                cars = cars.Where(b => b.BanTypeId == CurrentFilter.BanTypeId.Value);

            var list = cars.ToList();

            if (!list.Any())
            {
                ShowInfo("No cars found for this filter.");
                Console.ReadKey();
                return;
            }

            Console.Clear();
            foreach (var car in list)
            {
                Console.WriteLine($"\t{car.Brand.Vendor} | {car.Model.Model} | {car.Year} | {car.Engine}L | {car.Fuel.Name} | {car.CarColor.Name} | {car.BanType.Name} | {car.Mileage} KM | {car.Price}$");
            }
            Console.WriteLine("\nPress any key to continue");
            Console.ReadKey();
        }

        public static void Control<T>(List<T> items, Action<List<T>> show, Action<T> onSelect)
        {
            index = 0;
            while (true)
            {
                show(items);
                Console.WriteLine("For back click ESCAPE");

                var key = Console.ReadKey().Key;
                if (key == ConsoleKey.UpArrow && index > 0)
                {
                    index--;
                }
                else if (key == ConsoleKey.DownArrow && index < items.Count - 1)
                {
                    index++;
                }
                else if (key == ConsoleKey.Enter)
                {
                    onSelect(items[index]);
                    return;
                }
                else if (key == ConsoleKey.Escape)
                {
                    return;
                }
            }
        }

        public static void VendorMenu()
        {
            var brands = context.CarBrandRepository.GetAll().ToList();
            index = 0;

            if (!brands.Any())
            {
                Console.WriteLine("Brand is Empty");
                return;
            }

            Control(
                brands,
                ShowVendors,
                v => CurrentFilter.BrandId = v.Id
            );
        }

        public static void ModelMenu(int brandId)
        {
            var models = context.CarModelRepository.GetCarModels(brandId).ToList();

            index = 0;
            Control(
                models,
                ShowModels,
                m => CurrentFilter.ModelId = m.Id
            );
        }

        public static void BanTypeMenu()
        {
            var bans = context.BanTypeRepository.GetAll().ToList();

            Control(
                bans,
                ShowBanType,
                b => CurrentFilter.BanTypeId = b.Id
            );
        }

        public static void ColorMenu()
        {
            var color = context.CarColorRepository.GetAll().ToList();

            Control(
                color,
                ShowByColor,
                c => CurrentFilter.CarColorId = c.Id
            );
        }

        public static void FuelMenu()
        {
            var fuel = context.FuelRepository.GetAll().ToList();


            if (!fuel.Any())
            {
                ShowInfo($"Fuel database is Empty");
            }

            Control(
                fuel,
                ShowByFuel,
                f => CurrentFilter.FuelId = f.Id
            );
        }

        public static void Start()
        {
            int index = 0;
            string[] menu =
            {
                "1. ShowAllCars",
                "2. Select Vendor",
                "3. Select Model",
                "4. Select Year",
                "5. Select Engine",
                "6. Select Fuel",
                "7. Select Color",
                "8. Select BanType",
                "9. Select Price",
                "10. Show Filtered Cars",
                "11. Reset Filter",
                "12. Exit",
            };

            while (true)
            {
                Console.Clear();
                for (int i = 0; i < menu.Length; i++)
                {
                    if (i == index)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                    }
                    else
                    {
                        Console.ResetColor();
                    }
                    Console.WriteLine(menu[i]);
                    Console.ResetColor();
                }

                Console.WriteLine();
                var key = Console.ReadKey().Key;

                if (key == ConsoleKey.UpArrow)
                {
                    if (index >= 1)
                    {
                        index--;
                    }
                }
                else if (key == ConsoleKey.DownArrow)
                {
                    if (index < menu.Length - 1)
                    {
                        index++;
                    }
                }
                else if (key == ConsoleKey.Enter)
                {
                    if (index == 0)
                    {
                        var allCars = context.CarRepository.GetAll().ToList();
                        foreach (var car in allCars)
                        {
                            Console.WriteLine($"{car.Brand.Vendor} | {car.Model.Model} | {car.Year} | {car.Engine}L | {car.Mileage} KM | {car.Fuel.Name} | {car.BanType.Name} | {car.CarColor.Name} | {car.Price}$");
                        }
                        Console.ReadKey();
                    }
                    else if (index == 1)
                    {
                        VendorMenu();
                    }
                    else if (index == 2)
                    {
                        if (!CurrentFilter.BrandId.HasValue)
                        {
                            ShowInfo("First select Vendor!");
                            Console.ReadKey();
                            continue;
                        }
                        ModelMenu(CurrentFilter.BrandId.Value);
                    }
                    else if (index == 3)
                    {
                        Console.Write("Min: ");
                        if (!int.TryParse(Console.ReadLine(), out int min))
                            continue;

                        Console.Write("Max: ");
                        if (!int.TryParse(Console.ReadLine(), out int max))
                            continue;

                        SearchByYear(min, max);
                    }
                    else if (index == 4)
                    {
                        Console.Write("Min: ");
                        if (!double.TryParse(Console.ReadLine(), out double min))
                            continue;

                        Console.Write("Max: ");
                        if (!double.TryParse(Console.ReadLine(), out double max))
                            continue;

                        SearchByEngine(min, max);
                    }
                    else if (index == 5)
                    {
                        FuelMenu();
                    }
                    else if (index == 6)
                    {
                        ColorMenu();
                    }
                    else if (index == 7)
                    {
                        BanTypeMenu();
                    }
                    else if (index == 8)
                    {
                        Console.Write("Min: ");
                        if (!decimal.TryParse(Console.ReadLine(), out decimal min))
                            continue;

                        Console.Write("Max: ");
                        if (!decimal.TryParse(Console.ReadLine(), out decimal max))
                            continue;

                        SearchByPrice(min, max);
                    }
                    else if (index == 9)
                    {
                        ShowFilterCars();
                    }
                    else if (index == 10)
                    {
                        CurrentFilter = new CarFilter();
                        Console.WriteLine("Filter Reseted...");
                        Thread.Sleep(200);
                    }
                    else if (index == 11)
                    {
                        return;

                    }
                }
            }
        }
    }
}
