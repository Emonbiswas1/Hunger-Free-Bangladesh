using BLL.Models;
using BLL.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AppLayer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DistributionController : ControllerBase
    {
        DistributionService service;
        public DistributionController(DistributionService service)
        {
            this.service = service;
        }

        [HttpPost("CreateDistribution")]
        public IActionResult CreateDistribution(DistributionModel model)
        {
            return Ok(service.Create(model));
        }

        [HttpGet("GetAllDistributions")]
        public IActionResult GetAllDistributions()
        {
            return Ok(service.GetAll());
        }

        [HttpGet("{id}")]
        public IActionResult GetDistribution(int id)
        {
            var data = service.GetDistributionById(id);
            return Ok(data);
        }
    }
}
