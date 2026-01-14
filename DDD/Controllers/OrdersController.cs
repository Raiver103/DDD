using DDD.Domain;
using DDD.Domain.ValueObjects;
using DDD.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace DDD.Controllers
{
    public record AddressDto(string City, string Street, string Zip);
    public record CreateOrderDto(Guid CustomerId, AddressDto Address);
    public record AddItemDto(string Product, decimal Price, string Currency, int Quantity);

    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderRepository _repository;

        public OrdersController(IOrderRepository repository) => _repository = repository;
         
        [HttpGet]
        public IActionResult GetAll()
        {
            var orders = _repository.GetAll();
             
            var result = orders.Select(o => new
            {
                o.Id,
                o.Status,
                Total = o.GetTotal(),
                ItemsCount = o.Items.Count,
                o.ShippingAddress
            });

            return Ok(result);
        } 

        [HttpPost]
        public IActionResult Create([FromBody] CreateOrderDto dto)
        {
            var address = new Address(dto.Address.City, dto.Address.Street, dto.Address.Zip);
            var order = new Order(dto.CustomerId, address);

            _repository.Save(order); 
            return Ok(new { order.Id, Status = "Created" });
        }

        [HttpPost("{id}/items")]
        public IActionResult AddItem(Guid id, [FromBody] AddItemDto dto)
        {
            var order = _repository.GetById(id);
            if (order == null) return NotFound();

            try
            {
                order.AddItem(dto.Product, dto.Price, dto.Currency, dto.Quantity);
                _repository.Save(order);  
                return Ok(new { order.Id, Total = order.GetTotal() });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{id}")]
        public IActionResult Get(Guid id)
        {
            var order = _repository.GetById(id);
            if (order == null) return NotFound();

            return Ok(new
            {
                order.Id,
                order.Status,
                order.ShippingAddress,
                Items = order.Items,
                Total = order.GetTotal()
            });
        }

        [HttpPost("{id}/confirm")]
        public async Task<IActionResult> Confirm(Guid id, [FromServices] IPaymentGateway paymentGateway)
        {
            var order = _repository.GetById(id);
            if (order == null) return NotFound("Order not found");

            try
            {
                var total = order.GetTotal();

                await paymentGateway.PayAsync(total.Amount);

                order.Pay();

                _repository.Save(order);  

                return Ok(new { order.Id, Status = order.Status.ToString(), Message = "Paid successfully" });
            }
            catch (HttpRequestException)
            {
                return StatusCode(503, "Payment failed. The service is temporarily unavailable.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }

}

