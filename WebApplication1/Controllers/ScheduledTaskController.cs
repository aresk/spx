using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using SpreeXp.API.Business.Services;
using SpreeXp.API.Data;
using SpreeXp.API.Models.Domain;
using SpreeXp.API.Models.DTO;
using SpreeXp.API.Repositories.Interfaces;
using SpreeXp.API.Utiliy;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace SpreeXp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class ScheduledTaskController : ControllerBase
    {
        private readonly TokenService _tokenService;
        private readonly IPersonRepository personRepository;
        private readonly SpreeXpDbContext dbContext;
        private readonly UserManager<IdentityUser> userManager;
        private readonly IEmailSender emailSender;


        public ScheduledTaskController(TokenService tokenService, SpreeXpDbContext dbContext, 
            IPersonRepository personRepository, UserManager<IdentityUser> userManager, IEmailSender emailSender)
        {
            this.dbContext = dbContext;
            this.personRepository = personRepository;
            _tokenService = tokenService;
            this.userManager = userManager;
            this.emailSender= emailSender;  
        }


        [HttpPost]
        public async Task<IActionResult> GetAll()
        {
            await emailSender.SendEmailAsync("areskurklu@gmail.com", "test", "test");
            return Ok();
        }

    }
}
