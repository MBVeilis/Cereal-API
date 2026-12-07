using Microsoft.AspNetCore.Mvc;

namespace Cereal_API.src.controllers
{
    [ApiController]
    [Route("api/cereals")]
    public class CerealController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetCereals()
        {
            try
            {
                return Ok(new { message = "Cereal API is running!" });
            }
            catch(Exception ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}
