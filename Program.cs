using GovAuto.Mapping;
using GovAuto.Repositories.Implementations;
using GovAuto.Repositories.Interfaces;
using GovAuto.Services.Implementations;
using GovAuto.Services.Interfaces;
using GovAuto.UOW;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using MongoDB.Driver;
using SendGrid;
using StackExchange.Redis;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// --------------------
// 1??  Add Core Services
// --------------------
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "GovAuto API",
        Version = "v1",
        Description = "Digital Intake Form Submission API"
    });

    // ? ????? Security Definition ????? ???? ???? Authorize
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your JWT token like: **Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...**"
    });

    // ? ????? Requirement ????? Swagger ?????? ?????? ?????
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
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
            Array.Empty<string>()
        }
    });
});


// --------------------
// 2??  AutoMapper
// --------------------
builder.Services.AddAutoMapper(typeof(MappingProfile).Assembly);

// --------------------
// 3??  MongoDB Configuration
// --------------------
var mongoConnection = builder.Configuration["MongoSettings:ConnectionString"];
var mongoDatabaseName = builder.Configuration["MongoSettings:DatabaseName"];

var mongoClient = new MongoClient(mongoConnection);
var mongoDatabase = mongoClient.GetDatabase(mongoDatabaseName);

builder.Services.AddSingleton(mongoDatabase);

// --------------------
// 4??  SendGrid Email
// --------------------
builder.Services.AddSingleton<ISendGridClient>(
    _ => new SendGridClient(builder.Configuration["SendGrid:ApiKey"])
);

// --------------------
// 5??  Redis Configuration
// --------------------
builder.Services.AddSingleton<IConnectionMultiplexer>(
    _ => ConnectionMultiplexer.Connect(builder.Configuration["Redis:ConnectionString"])
);

// --------------------
// 6??  JWT Authentication
// --------------------
var jwtSettings = builder.Configuration.GetSection("Jwt");
var key = Encoding.UTF8.GetBytes(jwtSettings["Key"]);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false; // ?? ?????? ??????
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Issuer"], // ? ??????? ??? ?????? ?? ???? Audience ?????
        IssuerSigningKey = new SymmetricSecurityKey(key)
    };
});

// --------------------
// 7??  Dependency Injection
// --------------------
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// ?? Repositories
//builder.Services.AddScoped<IUserRepository, UserRepository>();
//builder.Services.AddScoped<IOtpRepository, OtpRepository>();

// ?? Services
builder.Services.AddScoped<IOtpService, OtpService>();
builder.Services.AddScoped<JwtService>();
builder.Services.AddScoped<IIntakeFormService, IntakeFormService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IAdminFormService, AdminFormService>();

// --------------------
// 8??  CORS (??? ???? ??? Angular)
// --------------------
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

// --------------------
// 9??  Build the App
// --------------------
var app = builder.Build();

// --------------------
// ?? Middleware Pipeline
// --------------------
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// CORS ???? ???? ??? ??? Authentication
app.UseCors("AllowAll");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// --------------------
// ?? Optional: MongoDB Connection Test
// --------------------
try
{
    var dbs = await mongoClient.ListDatabaseNamesAsync();
    Console.WriteLine("? MongoDB Connected Successfully!");
}
catch (Exception ex)
{
    Console.WriteLine($"? MongoDB Connection Failed: {ex.Message}");
}

// --------------------
// ?? Run the App
// --------------------
app.Run();
