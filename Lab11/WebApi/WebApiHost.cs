using Lab11.Northwind;
using Lab11.Data;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;

namespace Lab11.WebApi
{
    public class WebApiHost
    {
        private readonly int _port;
        public WebApiHost(int port = 5100) => _port = port;

        public async Task RunAsync(CancellationToken cancellationToken = default)
        {
            // Ensure DBs are seeded
            DbSeeder.EnsureSeeded();

            var builder = WebApplication.CreateBuilder();

            // Use minimal API endpoints instead of controllers (avoids controller/MVC dependencies in analyzer)
            builder.Services.AddEndpointsApiExplorer();

            builder.Services.AddDbContext<NorthwindContext>(options =>
                options.UseSqlite("Data Source=northwind.db"));

            var url = $"http://localhost:{_port}";
            builder.WebHost.UseUrls(url);

            var app = builder.Build();

            // Map minimal API endpoints for Products CRUD
            app.MapGet("/api/products", (NorthwindContext db) =>
                db.Products.ToList());

            app.MapGet("/api/products/{id}", (int id, NorthwindContext db) =>
                db.Products.Find(id));

            app.MapPost("/api/products", (Product product, NorthwindContext db) =>
            {
                db.Products.Add(product);
                db.SaveChanges();
                return product;
            });

            app.MapPut("/api/products/{id}", (int id, Product product, NorthwindContext db) =>
            {
                if (id != product.ProductId) return null; // client will get 200 with null body for mismatch
                db.Entry(product).State = EntityState.Modified;
                db.SaveChanges();
                return product;
            });

            app.MapDelete("/api/products/{id}", (int id, NorthwindContext db) =>
            {
                var p = db.Products.Find(id);
                if (p == null) return null;
                db.Products.Remove(p);
                db.SaveChanges();
                return p;
            });

            Console.WriteLine($"Starting Web API at {url}");

            await app.RunAsync();
        }
    }
}
