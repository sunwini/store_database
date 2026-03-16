using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using store_database.Models;
using store_database.Helpers;

namespace store_database
{
    internal class StoreDbContext : DbContext
    {
        public DbSet<Position> Positions { get; set; }
        public DbSet<Country> Countries { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<City> Cities { get; set; }
        public DbSet<Store> Stores { get; set; }
        public DbSet<Worker> Workers { get; set; }
        public DbSet<Product> Products { get; set; }

        //-----

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer(@"Data Source=SUNWI\SQLEXPRESS;Initial Catalog = StoreDB; Integrated Security=True;Connect Timeout=5;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=5");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //position
            modelBuilder.Entity<Position>().
                Property(p => p.NAME).
                IsRequired().
                HasMaxLength(100);
            modelBuilder.Entity<Position>().
                HasMany(p => p.Workers).
                WithOne(w => w.Position).
                HasForeignKey(p => p.PositionID);

            //modelBuilder.Entity<Worker>().
            //    HasOne(w => w.Position).
            //    WithMany(p => p.Workers).
            //    HasForeignKey(w => w.PositionID);

            //country
            modelBuilder.Entity<Country>().
                Property(c => c.NAME).
                IsRequired().
                HasMaxLength(100);
            modelBuilder.Entity<Country>().
                HasMany(c => c.Cities).
                WithOne(ci => ci.Country).
                HasForeignKey(c => c.CountryID);

            //category
            modelBuilder.Entity<Category>().
                Property(ca => ca.NAME).
                IsRequired().
                HasMaxLength(100);
            modelBuilder.Entity<Category>().
                HasMany(ca => ca.Products).
                WithOne(pr => pr.Category).
                HasForeignKey(ca => ca.CategoryID);

            //city
            modelBuilder.Entity<City>().
                Property(ci => ci.NAME).
                IsRequired().
                HasMaxLength(100);

            //store
            modelBuilder.Entity<Store>().
                Property(s => s.NAME).
                IsRequired().
                HasMaxLength(100);
            modelBuilder.Entity<Store>().
                Property(s => s.ADDRESS).
                IsRequired().
                HasMaxLength(100);
            modelBuilder.Entity<Store>().
                HasOne(s => s.City).
                WithMany(ci => ci.Stores).
                HasForeignKey(s => s.CityID);

            //worker
            modelBuilder.Entity<Worker>().
                Property(w => w.FIRST_NAME).
                IsRequired().
                HasMaxLength(100);
            modelBuilder.Entity<Worker>().
                Property(w => w.LAST_NAME).
                IsRequired().
                HasMaxLength(100);
            modelBuilder.Entity<Worker>().
                Property(w => w.EMAIL).
                IsRequired().
                HasMaxLength(100);
            modelBuilder.Entity<Worker>().
                Property(w => w.PHONE_NUMBER).
                IsRequired().
                HasMaxLength(100);
            modelBuilder.Entity<Worker>().
                HasOne(w => w.Position).
                WithMany(p => p.Workers).
                HasForeignKey(w => w.PositionID);
            modelBuilder.Entity<Worker>().
                HasOne(w => w.Store).
                WithMany(s => s.Workers).
                HasForeignKey(w => w.StoreID);

            //product
            modelBuilder.Entity<Product>().
                Property(pr => pr.NAME).
                IsRequired().
                HasMaxLength(100);
            modelBuilder.Entity<Product>().
                HasOne(pr => pr.Category).
                WithMany(ca => ca.Products).
                HasForeignKey(pr => pr.CategoryID);
            //product - shops -- many to many 
            modelBuilder.Entity<Product>().
                HasMany(pr => pr.Stores).
                WithMany(s => s.Products);



            modelBuilder.SeedCountries();
            modelBuilder.SeedPositions();
            modelBuilder.SeedCities();
            modelBuilder.SeedCategories();
            modelBuilder.SeedStores();
            modelBuilder.SeedProducts();
            modelBuilder.SeedWorkers();

        }

    }
}
