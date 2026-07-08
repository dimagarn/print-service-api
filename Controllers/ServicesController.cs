using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PrintServiceApi.DTOs;
using PrintServiceApi.Services;

namespace PrintServiceApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ServicesController : ControllerBase
    {
        private readonly IServicesService _servicesService;
        public ServicesController(IServicesService servicesService)
        {
            _servicesService = servicesService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _servicesService.GetAll());
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create(CreateServiceDto createServiceDto)
        {
            await _servicesService.Create(createServiceDto);
            return Ok();
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var service = await _servicesService.GetById(id);
            if (service is null) return NotFound();
            return Ok(service);
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteById(int id)
        {
            return await _servicesService.Delete(id) ? Ok() : NotFound();
        }

        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateServiceDto updateServiceDto)
        {
            return await _servicesService.Update(id, updateServiceDto) ? Ok() : NotFound();
        }
    }
}
