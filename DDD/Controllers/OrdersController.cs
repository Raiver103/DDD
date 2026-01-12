using DDD.Domain;
using Microsoft.AspNetCore.Mvc;

namespace DDD.Controllers
{
    public record CreateOrderRequest(string ItemName);

    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderRepository _repository;

        // Конструктор получает репозиторий через DI
        public OrdersController(IOrderRepository repository)
        {
            _repository = repository;
        }

        [HttpPost]
        public IActionResult Create([FromBody] CreateOrderRequest request)
        {
            // 1. Создаем
            var order = new Order();

            // 2. Меняем через бизнес-методы
            order.AddItem(request.ItemName);

            // 3. Сохраняем
            _repository.Save(order);

            return Ok(new { order.Id, Message = "Заказ создан" });
        }

        [HttpPost("{id}/confirm")]
        public IActionResult Confirm(Guid id)
        {
            // 1. Грузим
            var order = _repository.GetById(id);
            if (order == null) return NotFound("Заказ не найден");

            try
            {
                // 2. Действие
                order.Confirm();

                // 3. Сохраняем изменения
                _repository.Save(order);

                return Ok(new { order.Id, order.IsConfirmed, order.Items });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message); // Например, если заказ пустой
            }
        }

        [HttpGet("{id}")]
        public IActionResult Get(Guid id)
        {
            var order = _repository.GetById(id);
            return order != null ? Ok(order) : NotFound();
        }
    }
}
