
using AutoMapper;
using BusinessLayer.Manegers.Implementation;
using BusinessLayer.Manegers.interfaces;
using BusinessLayer.Models;
using DataLayer;
using DataLayer.entities;
using DataLayer.Repositories;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.OpenApi.Models;
using System.Collections;
using Api.Controllers;
using Microsoft.AspNetCore.Identity;
using DataAccessLayer.entities;




var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>)); 
builder.Services.AddScoped<IPersonManager, PersonManager>();
builder.Services.AddScoped<IUserManager, BusinessLayer.Manegers.Implementation.UserManager>();
builder.Services.AddScoped<IVideoManager, VideoManager>();

builder.Services.AddAutoMapper(typeof(MappingProfile).Assembly);


builder.Services.AddIdentity<IdentityUser, IdentityRole>(options => {
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 4;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
}
    ).AddEntityFrameworkStores<AppDbContext>();

builder.Services.AddHttpContextAccessor();

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("constr"))
);


var app = builder.Build();

app.MapControllers();


app.Logger.LogInformation("1: " + typeof(Program).Assembly);
app.Logger.LogInformation("2: " + typeof(MappingProfile).Assembly);



// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.Run();

//app.MapGet("api/persons", (IPersonManager personmanager) =>
//{
//    return Results.Ok(personmanager.Get());
//});
//var summaries = new[]
//{
//    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
//};

//var people = new List<Person>();

//app.MapPost("/people", (Person person) =>
//{
//    people.Add(person);
//});

//app.MapGet("/people", () =>
//{
//    return people;
//});

//app.MapGet("/test-automapper", (IMapper mapper) =>
//{
//    PersonEntity e = new PersonEntity();
//    e.id = 3;
//    e.name = "Saeed";
//    e.age = 30;

//    return mapper.Map<Person>(e);
//});

//app.MapGet("/weatherforecast", () =>
//{
//    var forecast =  Enumerable.Range(1, 5).Select(index =>
//        new WeatherForecast
//        (
//            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
//            Random.Shared.Next(-20, 55),
//            summaries[Random.Shared.Next(summaries.Length)]
//        ))
//        .ToArray();
//    return forecast;
//})
//.WithName("GetWeatherForecast");



//record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
//{
//    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
//}
