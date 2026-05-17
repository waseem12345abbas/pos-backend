using Microsoft.AspNetCore.Mvc;
using pos_backend.DTOs;
using pos_backend.Services;

namespace pos_backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class MedicinesController : ControllerBase
    {
        private readonly IMedicineService _service;

        public MedicinesController(IMedicineService service)
        {
            _service = service;
        }

        /// <summary>Get all medicines</summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _service.GetAll();
            return Ok(data);
        }

        /// <summary>Search medicines by name, generic name, barcode, or filter by category</summary>
        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string? searchTerm, [FromQuery] string? category)
        {
            var data = await _service.Search(searchTerm, category);
            return Ok(data);
        }

        /// <summary>Get a single medicine by ID</summary>
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var medicine = await _service.GetById(id);
            if (medicine == null) return NotFound(new { message = $"Medicine with ID {id} not found." });
            return Ok(medicine);
        }

        /// <summary>Get all available categories</summary>
        [HttpGet("categories")]
        public async Task<IActionResult> GetCategories()
        {
            var cats = await _service.GetCategories();
            return Ok(cats);
        }

        /// <summary>Get medicines with low stock</summary>
        [HttpGet("low-stock")]
        public async Task<IActionResult> GetLowStock()
        {
            var data = await _service.GetLowStock();
            return Ok(data);
        }

        /// <summary>Get medicines expiring within N days (default 30)</summary>
        [HttpGet("expiring-soon")]
        public async Task<IActionResult> GetExpiringSoon([FromQuery] int days = 30)
        {
            var data = await _service.GetExpiringSoon(days);
            return Ok(data);
        }

        /// <summary>Add a new medicine</summary>
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] MedicineDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (string.IsNullOrWhiteSpace(dto.Name))
                return BadRequest(new { message = "Medicine name is required." });

            if (dto.SellingPrice <= 0)
                return BadRequest(new { message = "Selling price must be greater than zero." });

            if (dto.PiecesPerUnit < 1)
                return BadRequest(new { message = "Pieces per unit must be at least 1." });

            var result = await _service.Add(dto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        /// <summary>Update an existing medicine</summary>
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] MedicineDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _service.Update(id, dto);
            if (result == null) return NotFound(new { message = $"Medicine with ID {id} not found." });
            return Ok(result);
        }

        /// <summary>Delete a medicine</summary>
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var exists = await _service.GetById(id);
            if (exists == null) return NotFound(new { message = $"Medicine with ID {id} not found." });

            await _service.Delete(id);
            return Ok(new { message = "Medicine deleted successfully." });
        }
    }
}
