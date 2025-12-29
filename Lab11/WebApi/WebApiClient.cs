using System.Net.Http.Json;
using Lab11.Northwind;

namespace Lab11.WebApi
{
    public static class WebApiClient
    {
        public static async Task RunDemoAsync(string baseUrl = "http://localhost:5100")
        {
            using var http = new HttpClient();
            http.BaseAddress = new Uri(baseUrl);
            Console.WriteLine($"Using Web API base URL: {baseUrl}");

            Console.WriteLine("GET /api/products");
            var products = await http.GetFromJsonAsync<Product[]>("api/products");
            Console.WriteLine($"Products count: {products?.Length}");

            Console.WriteLine("POST /api/products");
            var newProduct = new Product { ProductName = "Demo Product", UnitPrice = 4.99M, UnitsInStock = 10 };
            var postResp = await http.PostAsJsonAsync("api/products", newProduct);
            postResp.EnsureSuccessStatusCode();
            var created = await postResp.Content.ReadFromJsonAsync<Product>();
            Console.WriteLine($"Created product id: {created?.ProductId}");

            if (created != null)
            {
                Console.WriteLine("PUT /api/products/{id}");
                created.UnitPrice = 5.99M;
                var putResp = await http.PutAsJsonAsync($"api/products/{created.ProductId}", created);
                Console.WriteLine($"Update status: {putResp.StatusCode}");

                Console.WriteLine("GET single product");
                var single = await http.GetFromJsonAsync<Product>($"api/products/{created.ProductId}");
                Console.WriteLine($"Fetched: {single?.ProductName} price={single?.UnitPrice}");

                Console.WriteLine("DELETE /api/products/{id}");
                var delResp = await http.DeleteAsync($"api/products/{created.ProductId}");
                Console.WriteLine($"Delete status: {delResp.StatusCode}");
            }

            Console.WriteLine("Done Web API demo.");
        }
    }
}
