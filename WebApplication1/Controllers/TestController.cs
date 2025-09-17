
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SpreeXp.API.Data;
using SpreeXp.API.Models.Domain;
using SpreeXp.API.Repositories.Interfaces;
using SpreeXp.API.Utiliy;


namespace SpreeXp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class TestController : ControllerBase
    {
        private readonly TokenService _tokenService;
        private readonly IPersonRepository personRepository;
        private readonly SpreeXpDbContext dbContext;
        private readonly UserManager<IdentityUser> userManager;
        private readonly IEmailSender emailSender;
        private readonly CsvImporter _csvImporter;


        public TestController(TokenService tokenService, SpreeXpDbContext dbContext, 
            IPersonRepository personRepository, UserManager<IdentityUser> userManager, IEmailSender emailSender, CsvImporter _csvImporter)
        {
            this.dbContext = dbContext;
            this.personRepository = personRepository;
            _tokenService = tokenService;
            this.userManager = userManager;
            this.emailSender= emailSender;
           this. _csvImporter = _csvImporter;

        }


        [HttpPost("import-csv")]
        public async Task<IActionResult> ImportCsv(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("No file uploaded.");
            }

            var filePath = Path.Combine(Path.GetTempPath(), file.FileName);

            // Save file to a temporary location
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }
            /*
             {
              "firstname": "ergergre",
              "lastname": "string",
              "username": "zzzz",
              "password": "string",
              "email": "user@example.com",
              "personTypeId": 1
             */

            // Define the table name and column names
            var tableName = nameof(Person); // Ensure this matches your DbContext entity name
            var columnNames = new List<string>
            {
                /*"Firstname", "Lastname", "Fullname", "Password", "Username", "Email",
                "Occupation", "Title", "Address", "Country", "Phone", "IsActive", "PersonTypeId", "CreatedDate"*/
                "Firstname", "Lastname", "Password", "Username", "Email", "PersonTypeId"
            };

            try
            {
                await _csvImporter.ImportCsvAsync(filePath, tableName, columnNames);
                return Ok("CSV data imported successfully.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

    }
}
