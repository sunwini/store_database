using store_database.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace store_database.Helpers
{
    internal static class DbInitializer
    {
        public static void SeedPositions(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Position>().HasData(new Position[]
            {
                new Position(){ ID = 1, NAME = "Manager"},
                new Position(){ ID = 2, NAME = "Crew member"},
                new Position(){ ID = 3, NAME = "Instructor"},  
            });
        }

        public static void SeedCountries(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Country>().HasData(new Country[]
            {
                new Country(){ ID = 1, NAME = "Ukraine" },
                new Country(){ ID = 2, NAME = "Poland" },
                new Country(){ ID = 3, NAME = "Germany" }
            });
        }

        public static void SeedCategories(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>().HasData(new Category[]
            {
                new Category(){ ID = 1, NAME = "Bakery" },
                new Category(){ ID = 2, NAME = "Fresh produce" },
                new Category(){ ID = 3, NAME = "Dairy" },
            });
        }

        public static void SeedCities(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<City>().HasData(new City[]
            {
                new City(){ ID = 1, NAME = "Ternopil", CountryID = 1 },
                new City(){ ID = 2, NAME = "Warsaw", CountryID = 2 },
                new City(){ ID = 3, NAME = "Rostock", CountryID = 3 },
            });
        }

        public static void SeedStores(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Store>().HasData(new Store[]
            {
                new Store(){ ID = 1, NAME = "Simi", ADDRESS = "L'vivs'ka 2", PARKING_AREA = 5, CityID = 1},
                new Store(){ ID = 2, NAME = "Zhabka", ADDRESS = "Komitetu Obrony Robotnikow 45", PARKING_AREA = 2, CityID = 2 },
                new Store(){ ID = 3, NAME = "LIDL", ADDRESS = "Doberaner 144", PARKING_AREA = 3, CityID = 3 },
            });
        }

        public static void SeedWorkers(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Worker>().HasData(new Worker[]
            {
                new Worker(){ ID = 1, FIRST_NAME = "Oksana", LAST_NAME = "Tkachuk", SALARY = 18000, EMAIL = "oksanatkachuk@gmail.com", PHONE_NUMBER = "+380974563212", PositionID = 2, StoreID = 1 },
                new Worker(){ ID = 2, FIRST_NAME = "Maria", LAST_NAME = "Nowak", SALARY = 20000, EMAIL = "nowakmaria@gmail.com", PHONE_NUMBER = "+48567983021", PositionID = 3, StoreID = 2 },
                new Worker(){ ID = 3, FIRST_NAME = "Leonie", LAST_NAME = "Weber", SALARY = 24000, EMAIL = "weberleo@gmail.com", PHONE_NUMBER = "+493012763492", PositionID = 1, StoreID = 3 },
            });
        }

        public static void SeedProducts(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>().HasData(new Product[]
            {
                new Product(){ ID = 1, NAME = "Banana", PRICE = 10, QUANTITY = 10, CategoryID = 2, IS_IN_STOCK = true },
                new Product(){ ID = 2, NAME = "Yoghurt", PRICE = 25, DISCOUNT = 5, QUANTITY = 30, CategoryID = 3, IS_IN_STOCK = true },
                new Product(){ ID = 3, NAME = "Bread", PRICE = 15, QUANTITY = 0, CategoryID = 1, IS_IN_STOCK = false },
            });
        }
    }
}
