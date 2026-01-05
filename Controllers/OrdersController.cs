using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using B2BOrdersApi.Models;

namespace B2BOrdersApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        /*
            Krótkie przyponienie:
        1. Z czego składa się endpoint? Każdy endpoint w ASP.NET Core API ma:
            -Ścieżkę (route) – np. /api/products
            -Metodę HTTP – np. GET (pobierz), POST (dodaj), PUT (aktualizuj), DELETE (usuń)
            -Funkcję obsługi (handler) – kod, który wykonuje się po wywołaniu endpointu
            -(Opcjonalnie) Parametry – np. /api/products/{id}
        */

        // In-memory order list for demonstration purposes
        private static readonly List<Order> _orders = new();
        private static readonly List<Product> _products = new();
        // Cel: Stworzyć endpoint POST /api/orders który przyjmie zamówienie z liniami.
        public class CreateOrderRequest
        {
            public List<OrderLineRequestDto> Lines { get; set; } = new(); // Explanation: Defines a property to hold the list of order lines in the request.
        }
        public class OrderLineRequestDto
        {
            public int ProductId { get; set; }
            public int Quantity { get; set; }

        }

        [HttpGet("{id}")]
        public ActionResult<Order> GetById(int id)
        {
            var order = _orders.FirstOrDefault(o => o.Id == id);
            if(order == null) return NotFound();
            return Ok(order);
        }

        [HttpPost]
        public ActionResult<Order> CreateOrder([FromBody] CreateOrderRequest request)
        {
            if (!Request.Headers.TryGetValue("X-Api-Key", out var apiKey) || apiKey != "actual api key")
                return Unauthorized(); // Error 481 Explanation: Checks for a valid API key in the request headers.

            var order = new Order
            {
                Id = _orders.Count + 1,
                Lines = request.Lines.Select(line =>
                {
                    var product = _products.FirstOrDefault(p => p.Id == line.ProductId);
                    return new OrderLine
                    {
                        ProductId = line.ProductId,
                        ProductName = product?.Name ?? "Unknown Product",
                        Quantity = line.Quantity,
                        Price = product?.Price ?? 0m, // Default to 0 if product not found
                    };
                }).ToList(),
            };
            _orders.Add(order);
            return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
        }

        // Cel: Potwierdzić zamówienie i zarezerwować stany magazynowe (wszystko albo nic).
        [HttpPost("{id}/confirm")]
        public ActionResult Confirm(int id)
        {

            var order = _orders.FirstOrDefault(o => o.Id == id);
            if (order == null) return NotFound();
            // Sprawdź dostępność dla wszystkich linii
            foreach (var line in order.Lines)
            {
                var product = _products.FirstOrDefault(p => p.Id == line.ProductId);
                if (product == null || product.Stock < line.Quantity)
                {
                    return Conflict(); // 409 - brak towaru
                }
                else {
                    product.Stock -= line.Quantity; // Zarezerwuj stany magazynowe
                }
            }
            return Ok(new {message = "Order confirmed"});

        }

        [HttpPost("{id}/cancel")]
        public ActionResult Cancel(int id)
        {
            var order = _orders.FirstOrDefault(o => o.Id == id);
            if (order == null) return NotFound();
            foreach (var line in order.Lines)
            {
                var product = _products.FirstOrDefault(p => p.Id == line.ProductId);
                if (product != null)
                {
                    product.Stock += line.Quantity; // Przywróć stany magazynowe
                }
            }
            if (order.Status != "Confirmed") return BadRequest(new { message = "Only confirmed orders can be canceled." });
            order.Status = "Canceled"; 
            return Ok(new { messsage = "Order canceled" });
        }
    }
}
