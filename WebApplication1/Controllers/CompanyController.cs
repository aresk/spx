using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace SpreeXp.API.Controllers
{
    // https://localhost:portnumber/api/students
    [Route("api/[controller]")]
    [ApiController]
    public class CompanyController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAllCompanies()
        {
            string[] studentNames = new string[] { "John", "Jane", "Mark", "Emily", "David" };

            return Ok(studentNames);
        }
    }
}
