using Lab11.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab11.Data
{
    public static class DbSeeder
    {
        public static void EnsureSeeded()
        {
            using var db = new PricesContext();
            db.Database.EnsureCreated();

            if (!db.StockPrices.Any())
            {
                var now = DateTime.UtcNow;
                var list = new List<StockPrice>
                {
                    new StockPrice { Ticker = "MSFT", Price = 340.12m, Timestamp = now.AddMinutes(-30) },
                    new StockPrice { Ticker = "MSFT", Price = 341.50m, Timestamp = now.AddMinutes(-10) },
                    new StockPrice { Ticker = "AAPL", Price = 172.33m, Timestamp = now.AddMinutes(-20) },
                    new StockPrice { Ticker = "AAPL", Price = 173.01m, Timestamp = now.AddMinutes(-5) },
                    new StockPrice { Ticker = "GOOG", Price = 2800.00m, Timestamp = now.AddMinutes(-15) }
                };

                db.StockPrices.AddRange(list);
                db.SaveChanges();
            }

            // Seed minimal northwind products DB
            var nwOptions = new DbContextOptionsBuilder<Northwind.NorthwindContext>()
                .UseSqlite("Data Source=northwind.db").Options;

            using var nwDb = new Northwind.NorthwindContext(nwOptions);
            nwDb.Database.EnsureCreated();

            if (!nwDb.Products.Any())
            {
                nwDb.Products.Add(new Northwind.Product { ProductName = "Chai", UnitPrice = 18.00m, UnitsInStock = 39 });
                nwDb.Products.Add(new Northwind.Product { ProductName = "Chang", UnitPrice = 19.00m, UnitsInStock = 17 });
                nwDb.Products.Add(new Northwind.Product { ProductName = "Aniseed Syrup", UnitPrice = 10.00m, UnitsInStock = 13 });
                nwDb.SaveChanges();
            }
        }
    }
}

