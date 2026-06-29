using Microsoft.AspNetCore.Http;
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

        [HttpPost]
        public async Task<IActionResult> Create(CreateServiceDto createServiceDto)
        {
            await _servicesService.Create(createServiceDto.Name, createServiceDto.Price);
            return Ok();
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var service = await _servicesService.GetById(id);
            if (service is null) return NotFound();
            return Ok(service);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteById(int id)
        {
            return await _servicesService.Delete(id) ? Ok() : NotFound();
        }
    }
}
