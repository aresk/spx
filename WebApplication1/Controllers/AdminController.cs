using Microsoft.AspNetCore.Authorization;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SpreeXp.API.Data;
using SpreeXp.API.Models.DTO;
using SpreeXp.API.Models.Domain;
using SpreeXp.API.Repositories;
using SpreeXp.API.CustomActionFilters;
using Microsoft.AspNetCore.Authorization;
using SpreeXp.API.Business.Interfaces;
using SpreeXp.API.Repositories.Interfaces;
using SpreeXp.API.Utiliy;


namespace SpreeXp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class AdminController : ControllerBase
    {
        private readonly IPersonRepository personRepository;
        private readonly SpreeXpDbContext dbContext;
        private readonly CsvImporter _csvImporter;


        public AdminController(SpreeXpDbContext dbContext, 
            IPersonRepository personRepository,  CsvImporter _csvImporter)
        {
            this.dbContext = dbContext;
            this.personRepository = personRepository;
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
            //tableName=tableName.ToLower();  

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
