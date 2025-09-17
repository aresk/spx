using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace SpreeXp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeacherController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAllTeachers()
        {

            return null;
        }
    }
}
