using BLL.Models;
using BLL.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AppLayer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RestaurantController : ControllerBase
    {
        RestaurantService rs;
        public RestaurantController(RestaurantService rs)
        {
            this.rs = rs;
        }

        [HttpGet("getAll")]
        public IActionResult GetAllRestaurants()
        {
            var Restaurants = rs.GetAllRestaurants();
            return Ok(Restaurants);
        }

        [HttpGet("{id}")]
        public IActionResult GetRestaurantById(int id)
        {
            var Restaurant = rs.GetRestaurantById(id);
            if (Restaurant == null)
            {
                return NotFound();
            }
            return Ok(Restaurant);
        }

        [HttpPost("add")]
        public IActionResult AddRestaurant(RestaurantModel rt)
        {
            var result = rs.AddRestaurant(rt);
            if (result)
            {
                return Ok();
            }
            return BadRequest();
        }

        [HttpPut("Update")]
        public IActionResult Update(RestaurantModel rt)
        {
            var data = rs.update(rt);
            return Ok(data);
        }
        [HttpDelete("DeleteById/{id}")]
        public IActionResult DeleteById(int id)
        {
            rs.DeleteById(id);
            return Ok();
        }
    }
}
