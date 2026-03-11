using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using WebAppCoreDemo;
using WebAppCoreDemo.Controllers;
using WebAppCoreDemo.Repository;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IUserRepository,UserRepository>();

builder.Services.AddOpenApi();

builder.Services.AddCors(policy =>
{
    policy.AddPolicy("SPACorsPolicy", options =>
    {
        options.WithOrigins(["http://localhost:3000"]);

    });
});

// ENtity framework COre SQL  
builder.Services.AddDbContext<AppDBContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultSQLConn")));

// JWT AUTH 1 & 2 
builder.Services.AddAuthentication("Bearer").AddJwtBearer("Bearer",options =>
{
    options.TokenValidationParameters = new TokenValidationParameters()
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateIssuerSigningKey = false, //optional
        ValidIssuer = "azure-client-id",
        ValidAudience = "azure-tenant-id",
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("KEY")),
        RequireExpirationTime = true,
    };
});
 
// dotnet add package Microsoft.AspNetCore.Diagnostics.HealthChecks
//builder.Services.AddHealthChecks()
//    .AddSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"), name: "SQL Server")
//    .AddRedis(builder.Configuration.GetConnectionString("Redis"), name: "Redis");

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

//LOGGING 
// - Server : AppINsights 
// - Controller :  ILogger Depedency INjection
// - Serilog for productionfile
// Configure Serilog
//Log.Logger = new LoggerConfiguration()
//    .MinimumLevel.Debug()
//    .WriteTo.Console()
//    .WriteTo.File("Logs/log-.txt", rollingInterval: RollingInterval.Day)
//    .CreateLogger();

//builder.Host.UseSerilog();

// - Logging Exceptions Globally - MiddelWare 
//   Use middleware for global exception logging:
//app.UseExceptionHandler(errorApp =>
//{
//    errorApp.Run(async context =>
//    {
//        var exceptionHandlerPathFeature = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerPathFeature>();
//        var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
//        logger.LogError(exceptionHandlerPathFeature?.Error, "Unhandled exception");

//        context.Response.StatusCode = 500;
//        await context.Response.WriteAsync("An error occurred!");
//    });
//});

//How to monitor or Telemetry / mETRIC - PROMETHUS gRAFANA 

//app.UseMiddleware<MyCustomAuthMiddleware>();

//// Health check endpoint
// app.MapHealthChecks("/health");

app.UseCors("SPACorsPolicy");

app.UseHttpsRedirection();

//CUSTME MIDDELWARES
//app.UseMiddleware<MyCustomLogMiddlware>();

//AUTH 
app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
