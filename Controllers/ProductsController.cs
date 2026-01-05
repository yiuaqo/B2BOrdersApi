using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using B2BOrdersApi.Models;
//using B2BOrdersApi.DTOs;

namespace B2BOrdersApi.Controllers
{
    [Route("api/[controller]")] // Route Explanation: Defines the base route for the controller as "api/products".
    [ApiController]
    public class ProductsController : ControllerBase
    {
        /*
            Krótkie przyponienie:
        1. Z czego składa się endpoint? Każdy endpoint w ASP.NET Core API ma:
            -Ścieżkę (route) – np. /api/products
            -Metodę HTTP – np. GET (pobierz), POST (dodaj), PUT (aktualizuj), DELETE (usuń)
            -Funkcję obsługi (handler) – kod, który wykonuje się po wywołaniu endpointu
            -(Opcjonalnie) Parametry – np. /api/products/{id}
        */

        // In-memory product list for demonstration purposes
        private static List<Product> _products = new()
        {
            new Product { Id = 1, Name = "Laptop Dell", Price = 3500.00m, Stock = 10 },
        new Product { Id = 2, Name = "Myszka bezprzewodowa", Price = 120.00m, Stock = 25 },
        new Product { Id = 3, Name = "Klawiatura mechaniczna", Price = 450.00m, Stock = 8 }
        };

        [HttpGet] // HttpGet Explanation: Indicates that this action responds to HTTP GET requests.
        public ActionResult<List<Product>> GetAll() // ActionResult<List<Product>> Explanation: Specifies that the action returns a list of Product objects.
        {
            return Ok(_products); // Ok() Explanation: Returns a 200 OK response with the list of products.
        }
        [HttpPost] // HttpPost Explanation: Indicates that this action responds to HTTP POST requests.
        public ActionResult<Product> Create(Product product) // ActionResult<Product> Explanation: Specifies that the action returns a Product object.
        {
            // API Autorization 
            if(!Request.Headers.TryGetValue("X-Api-Key", out var apiKey) || apiKey != "actual secret api key") // Explanation: Checks for a valid API key in the request headers. The request header is "X-Api-Key".
            {
                return Unauthorized();
            }
            product.Id = _products.Max(p => p.Id) + 1; // Assign a new Id
            _products.Add(product);
            return CreatedAtAction(nameof(GetAll), new { id = product.Id }, product); // CreatedAtAction() Explanation: Returns a 201 Created response with the location of the new product.
        }
    }
}
