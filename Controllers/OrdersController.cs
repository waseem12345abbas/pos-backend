using Microsoft.AspNetCore.Mvc;
using pos_backend.DTOs;
using pos_backend.Services;

namespace pos_backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _service;

        public OrdersController(IOrderService service)
        {
            _service = service;
        }

        /// <summary>Create a new order (confirm sale). Automatically deducts stock.</summary>
        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var result = await _service.CreateOrder(dto);
                return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
            }
            catch (InvalidOperationException ex)
            {
                // Stock insufficient or medicine not found
                return BadRequest(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>Get a single order by ID</summary>
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var order = await _service.GetById(id);
            if (order == null) return NotFound(new { message = $"Order {id} not found." });
            return Ok(order);
        }

        /// <summary>Get all orders</summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var orders = await _service.GetAll();
            return Ok(orders);
        }
    }

    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class ReportsController : ControllerBase
    {
        private readonly IReportService _service;

        public ReportsController(IReportService service)
        {
            _service = service;
        }


        /// <summary>Get sales report for a date range</summary>
        [HttpGet("sales")]
        public async Task<IActionResult> GetSalesReport(
            [FromQuery] DateTime? from,
            [FromQuery] DateTime? to)
        {
            var fromDate = from ?? DateTime.UtcNow.Date;
            var toDate = to ?? DateTime.UtcNow.Date.AddDays(1).AddSeconds(-1);

            if (fromDate > toDate)
                return BadRequest(new { message = "From date must be before To date." });

            var report = await _service.GetSalesReportAsync(fromDate, toDate);

            return Ok(report);
        }

        /// <summary>Today's sales report</summary>
        [HttpGet("today")]
        public async Task<IActionResult> GetTodayReport()
        {
            var from = DateTime.UtcNow.Date;
            var to = from.AddDays(1).AddSeconds(-1);
            var report = await _service.GetTodayReportAsync();
            return Ok(report);
        }

        /// <summary>This month's sales report</summary>

        [HttpGet("monthly")]
        public async Task<IActionResult> GetMonthlyReport([FromQuery] int? year, [FromQuery] int? month)
        {
            var now = DateTime.UtcNow;
            var y = year ?? now.Year;
            var m = month ?? now.Month;
            var from = new DateTime(y, m, 1);
            var to = from.AddMonths(1).AddSeconds(-1);
            var report = await _service.GetMonthlyReportAsync(year, month);
            return Ok(report);

        }
    }
}
