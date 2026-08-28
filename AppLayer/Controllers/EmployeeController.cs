using BLL.Models;
using BLL.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AppLayer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        EmployeeService service;
        public EmployeeController(EmployeeService service)
        {
            this.service = service;
        }
        [HttpGet("GetAll")]
        public ActionResult Get()
        {
            var data = service.GetAll();
            return Ok(data);
        }

        [HttpGet("{id}")]
        public IActionResult GetEmployeeById(int id)
        {
            var employee = service.GetEmployeeById(id);
            if (employee == null)
            {
                return NotFound();
            }
            return Ok(employee);
        }
        [HttpPost("Create")]
        public ActionResult Create(EmployeeModel model)
        {
            var data = service.Create(model);
            return Ok(data);
        }

        [HttpPut("Update")]
        public IActionResult Update(BLL.Models.EmployeeModel model)
        {
            var data = service.Update(model);
            return Ok(data);
        }

        [HttpDelete("DeleteById/{id}")]
        public IActionResult DeleteById(int id)
        {
            service.DeleteById(id);
            return Ok();
        }
    }
}
