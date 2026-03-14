using store_database.Models;

namespace store_database
{
    internal class Program
    {
        static void Main(string[] args)
        {
            StoreDbContext dbContext = new StoreDbContext();

            foreach(var store in dbContext.Stores)
            {
                Console.WriteLine($"{store.NAME} . City :: {store.CityID} . Address :: {store.ADDRESS}");
            }


        }
    }
}
