using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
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
        public async Task<IActionResult> Create(string name, decimal price)
        {
            await _servicesService.Create(name, price);
            return Ok();
        }
    }
}
