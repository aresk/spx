using SpreeXp.API.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SpreeXp.API.Config;
using SpreeXp.API.Repositories;
using SpreeXp.API.Mappings;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using SpreeXp.API.Utiliy;
using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi.Models;
using System.Configuration;
using SpreeXp.API.Business.Interfaces;
using SpreeXp.API.Business.Services;
using SpreeXp.API.Models.Domain;
using Microsoft.AspNetCore.Mvc.Authorization;
using NZWalks.API.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore.Proxies;
using SpreeXp.API.Repositories.Interfaces;
using SpreeXp.API.Configuration;
using Microsoft.Net.Http.Headers;
using System.IdentityModel.Tokens.Jwt;
using SpreeXp.API.Filters;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();

//Add Swagger with options
//builder.Services.AddSwaggerGen();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "My API", Version = "v1" });

    // Register the schema filter
    options.SchemaFilter<DefaultValueSchemaFilter>();

    // Define the security scheme
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Please enter your token in the format **Bearer {token}**"
    });


    // Add a security requirement to apply the security scheme globally
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});

// Add Redis caching services
builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration.GetConnectionString("Redis");
    options.InstanceName = "SpxInstance:";
});

//Connection String
builder.Services.AddDbContext<SpreeXpDbContext>(options => 
options.UseNpgsql(builder.Configuration.GetConnectionString("ConnectionString")).EnableSensitiveDataLogging().UseLazyLoadingProxies()
);

//DIConfig.RegisterComponents(builder.Services);
builder.Services.AddScoped<IPersonRepository, PersonRepository>();
builder.Services.AddScoped<IPersonService, PersonService>();
builder.Services.AddScoped<ISchoolRepository, SchoolRepository>();
builder.Services.AddScoped<ISchoolService, SchoolService>();
builder.Services.AddScoped<IPersonSchoolRepository, PersonSchoolRepository>();
builder.Services.AddScoped<IPersonSchoolService, PersonSchoolService>();
builder.Services.AddScoped<IClassRepository, ClassRepository>();
builder.Services.AddScoped<IClassService, ClassService>();
builder.Services.AddScoped<IUnitRepository, UnitRepository>();
builder.Services.AddScoped<IUnitService, UnitService>();
builder.Services.AddScoped<ITaskRepository, TaskRepository>();
builder.Services.AddScoped<ITaskService, TaskService>();
builder.Services.AddScoped<IClassPersonRepository, ClassPersonRepository>();
builder.Services.AddScoped<IClassPersonService, ClassPersonService>();
builder.Services.AddScoped<IUnitTaskRepository, UnitTaskRepository>();

//mapping
builder.Services.AddAutoMapper(typeof(AutoMapperProfiles));


//Identity MS
/*builder.Services.AddIdentityCore<IdentityUser>()
    .AddRoles<IdentityRole>()
    .AddTokenProvider<DataProtectorTokenProvider<IdentityUser>>("Spx")
    .AddEntityFrameworkStores<SpreeXpAuthDbContext>()
    .AddDefaultTokenProviders();

builder.Services.Configure<IdentityOptions>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequiredLength = 6;
    options.Password.RequiredUniqueChars = 1;
});*/

//Configuration
//builder.Services.Configure<AppSettings>(builder.Configuration.GetSection("AppSettings"));

// Register TokenService 
builder.Services.AddSingleton<TokenService>();

string[] corsOriginsArray = "https://localhost,http://localhost:81,https://localhost:3002,http://localhost:3001,http://localhost:3003,http://localhost:3004,http://localhost:4001,http://localhost:4000,http://localhost:5001,http://localhost:5000"
    .Trim().Split(',').ToArray();

builder.Services.AddCors(options =>
{
    options.AddPolicy("CorsPolicy",
    builder => builder.WithOrigins(corsOriginsArray)
        .AllowAnyMethod()
        .AllowAnyHeader()
        .AllowCredentials()
        .Build());

    options.AddPolicy("WebsitebuttonPolicy",
    builder => builder.AllowAnyOrigin()
        .AllowAnyMethod()
        .AllowAnyHeader()
        .Build());
});

//IMPORTANT!!
// add this instead of using [authorize] for every controller
// Add services to the container
builder.Services.AddControllers(options =>
{
    // Add a global authorization filter
    //options.Filters.Add(new AuthorizeFilter());
});

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(o =>
{
    o.TokenValidationParameters = new TokenValidationParameters
    {
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey
        (Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"])),
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true
    };
   //This part is not functional at all right now, in case if we implement a second JWT can be used
}).AddPolicyScheme("ADDITIONAL_JWT", "ADDITIONAL_JWT", options =>
{
    options.ForwardDefaultSelector = context =>
    {
        string authorization = context.Request.Headers[HeaderNames.Authorization];
        if (!string.IsNullOrEmpty(authorization) && authorization.StartsWith("Bearer "))
        {
            var token = authorization.Substring("Bearer ".Length).Trim();
            var jwtHandler = new JwtSecurityTokenHandler();

            if (jwtHandler.CanReadToken(token))
            {
                var jwtToken = jwtHandler.ReadJwtToken(token);

                if (jwtToken.Issuer == "Jwt")
                {
                    return "JWT";
                }
            }
        }
        return "AdditionalJwt";
    };
});

builder.Services.AddControllers();

// Load configuration from appsettings.json
builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

// Configure email service
builder.Services.Configure<SpreeXp.API.Models.ServiceModel.EmailSettings>(builder.Configuration.GetSection("EmailSettings"));

// Register email sender service
builder.Services.AddTransient<SpreeXp.API.Utiliy.IEmailSender, EmailSender>();


builder.Services.AddScoped<IRoleService, RoleService>();
//builder.Services.AddSingleton<IAuthorizationHandler, SpreeXp.API.Filters.DynamicRoleHandler>();
builder.Services.AddTransient<IAuthorizationHandler, DynamicRoleHandler>();

builder.Services.AddScoped<CsvImporter>(); // Register CsvImporter with DI
//builder.Services.AddAuthorization();

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminPolicy", policy =>
        policy.RequireRole("Admin")); // Define a policy requiring the Admin role

    options.AddPolicy("CustomRolePolicy", policy =>
        policy.RequireRole("Admin", "User", "Manager"));

    options.AddPolicy("EveryoneRolePolicy", policy =>
       policy.RequireRole("Admin", "User", "Manager", "Student", "Teacher", "Parent"));

    // Define a dynamic role policy
    /*options.AddPolicy("DynamicRolePolicy", policy =>
    {
        // Retrieve roles dynamically
        var serviceProvider = builder.Services.BuildServiceProvider();
        var roleService = serviceProvider.GetService<IRoleService>();
        var roles = roleService.GetRoles();

        // Add roles to the policy
        policy.RequireRole(roles.ToArray());
    });*/

    options.AddPolicy("DynamicRolePolicy2", policy =>
    {
        policy.Requirements.Add(new SpreeXp.API.Filters.DynamicRoleRequirement());
    });

});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseCors("AllowLocalhost");
app.UseCors("CorsPolicy");


app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
