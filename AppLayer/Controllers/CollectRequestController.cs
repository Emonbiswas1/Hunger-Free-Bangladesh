using BLL.Models;
using BLL.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AppLayer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CollectRequestController : ControllerBase
    {
        CollectRequestService service;
        public CollectRequestController(CollectRequestService service)
        {
            this.service = service;
        }

        [HttpPost("CreateCollectRequest")]
        public IActionResult CreateCollectRequest(CollectRequestModel model)
        {
            return Ok(service.Create(model));

        }
        [HttpPut("Assigned")]
        public IActionResult Assigned(CollectRequestModel model)
        {
            return Ok(service.AcceptAndAssign(model));

        }

        [HttpPut("Collected")]
        public IActionResult Collected(CollectRequestModel model)
        {
            return Ok(service.Collected(model));
        }

        [HttpGet("GetAllCollectRequests")]
        public IActionResult GetAllCollectRequests()
        {
            return Ok(service.GetAll());
        }
        [HttpGet("UrgentRequests")]
        public IActionResult GetUrgentRequests([FromQuery] int minutes = 30)
        {
            var data = service.GetUrgentRequests(minutes);
            return Ok(data);
        }

        [HttpPut("Complete")]
        public IActionResult Complete(CollectRequestModel model)
        {
            return Ok(service.Complete(model.RequestId));
        }
    }
}
