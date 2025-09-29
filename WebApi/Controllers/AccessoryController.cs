using Application.DTOs;
using Application.Repository.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccessoryController : ControllerBase
    {
        private readonly IAccessoryService _accessoryService;

        public AccessoryController(IAccessoryService accessoryService)
        {
            _accessoryService = accessoryService;
        }
        [HttpGet]
        [Authorize(Policy = "Admin")]
        public async Task<IActionResult> GetAll()
        {
            var accessories = await _accessoryService.GetAllAsync();
            return Ok(accessories);
        }

        [HttpGet("{id}")]
        [Authorize(Policy = "Admin")]
        public async Task<IActionResult> GetById(int id)
        {
            var accessories = await _accessoryService.GetByIdAsync(id);
            if (accessories == null) return NotFound("Accessory Not Found..");
            return Ok(accessories);

        }

        [HttpPost]
        [Authorize(Policy = "Admin")]
        public async Task<IActionResult> Create([FromBody] AccessoryDto dto)
        {
            await _accessoryService.AddAsync(dto);
            return CreatedAtAction(nameof(GetById), new { Id = dto.Id }, dto);
        }


        //Update 
        [HttpPut("{id}")]
        [Authorize(Policy = "Admin")]
        public async Task<IActionResult> Upddate(int id, [FromBody] AccessoryDto dto)
        {
            if (id != dto.Id)
                return BadRequest("Accessory Id mismatch");

            var accessory = await _accessoryService.GetByIdAsync(id);
            if (accessory == null) return NotFound("Accessory Not Found..");

            await _accessoryService.UpdateAsync(dto);

            return Ok("Accessory Updated Successfull..");

        }


        //Delete it  
        [HttpDelete]
        [Authorize(Policy = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var accessory = await _accessoryService.GetByIdAsync(id);
            if (accessory == null) return NotFound("Accessory Not Found.");

            await _accessoryService.DeleteAsync(id);
            return Ok("Accessory Delete Successfull..");
        }

    }
}
