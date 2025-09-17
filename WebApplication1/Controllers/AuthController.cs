using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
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
    [AllowAnonymous]
    public class AuthController : ControllerBase
    {
        private readonly TokenService _tokenService;
        private readonly IPersonRepository personRepository;
        private readonly SpreeXpDbContext dbContext;
       // private readonly UserManager<IdentityUser> userManager;

        public AuthController(TokenService tokenService, SpreeXpDbContext dbContext, 
            IPersonRepository personRepository//, UserManager<IdentityUser> userManager
                      )
        {
            this.dbContext = dbContext;
            this.personRepository = personRepository;
            _tokenService = tokenService;
            //this.userManager = userManager;

        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto loginModel)
        {
            /*
            List<Person> pList = await personRepository.GetAllAsync();
            
            string pwd = "";
            foreach (var p in pList)
            {
                if(p.Username == loginModel.Username)
                {
                    pwd = p.Password;   
                   
                }
            }*/
            Person  p = await personRepository.GetByUsernameAsync(loginModel.Username);

            bool isValid = PasswordHash.ValidatePassword(loginModel.Password, p.Password);

            if (isValid)
            {

                //var token = _tokenService.GenerateJwtToken(loginModel.Username);
                //works
                //var token = _tokenService.GenToken2(loginModel.Username);
                //works*
                //var token = _tokenService.GenTokenSpecial(loginModel.Username);
                string token = String.Empty;

                if (p.Username == "ares")
                     token = _tokenService.GenerateJwtToken(loginModel.Username, new List<string> { "Admin" });
                else
                     token = _tokenService.GenerateJwtToken(loginModel.Username, new List<string> { "User" });

                return Ok(new { Token = token });
            }

            return Unauthorized();


        }


        [HttpGet("Test")]
        public IActionResult Test([FromBody] string token)
        {
           return Ok(new { user = _tokenService.GetUsernameFromToken(token) });
        }

        // POST: /api/Auth/Register
        [HttpPost]
        [Route("Register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto registerRequestDto)
        {
            /*
            var identityUser = new IdentityUser
            {
                UserName = registerRequestDto.Username,
                Email = registerRequestDto.Username
            };

            var identityResult = await userManager.CreateAsync(identityUser, registerRequestDto.Password);

            if (identityResult.Succeeded)
            {
                // Add roles to this User
                if (registerRequestDto.Roles != null && registerRequestDto.Roles.Any())
                {
                    identityResult = await userManager.AddToRolesAsync(identityUser, registerRequestDto.Roles);

                    if (identityResult.Succeeded)
                    {
                        return Ok("User was registered! Please login.");
                    }
                }
            }

            return BadRequest("Something went wrong");*/

            return null;
        }

        // POST: /api/Auth/Login
        [HttpPost]
        [Route("loginauth")]
        public async Task<IActionResult> LoginAuth([FromBody] LoginRequestDto loginRequestDto)
        {/*
            var user = await userManager.FindByEmailAsync(loginRequestDto.Username);

            if (user != null)
            {
                var checkPasswordResult = await userManager.CheckPasswordAsync(user, loginRequestDto.Password);

                if (checkPasswordResult)
                {
                    // Get Roles for this user
                    var roles = await userManager.GetRolesAsync(user);

                    if (roles != null)
                    {
                        // Create Token

                        //var jwtToken = tokenRepository.CreateJWTToken(user, roles.ToList());

                        var token = _tokenService.GenToken(loginRequestDto.Username,roles.ToList());


                        var response = new LoginResponseDto
                        {
                            JwtToken = token
                        };

                        return Ok(response);
                    }
                }
            }
            */
            return BadRequest("Username or password incorrect");
        }
    }
}
