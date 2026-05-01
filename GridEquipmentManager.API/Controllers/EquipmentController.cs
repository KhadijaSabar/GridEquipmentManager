using GridEquipmentManager.API.DTOs;
using GridEquipmentManager.API.Models;
using GridEquipmentManager.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace GridEquipmentManager.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EquipmentController : ControllerBase
    {
        private readonly EquipmentService _service;
        public EquipmentController(EquipmentService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<Equipment>>> GetAllEquipments()
        {
            var result = await _service.GetAllEquipmentsAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Equipment>> GetEquipmentById(int id)
        {
            var equipment = await _service.GetEquipmentByIdAsync(id); 
            if (equipment == null) return NotFound();
            return Ok(equipment);
        }

        [HttpPost]
        public async Task<ActionResult<Equipment>> AddEquipment([FromBody]EquipmentDto equipmentDto)
        {
            var newEquipment = await _service.AddEquipmentAsync(equipmentDto);
            return CreatedAtAction(nameof(GetEquipmentById), new { id = newEquipment.Id }, newEquipment);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEquipment(int id)
        {
            var result = await _service.DeleteEquipmentAsync(id);
            if (!result) return NotFound();
            return NoContent();
        }
    }
}
