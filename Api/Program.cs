using Application.Interfaces;
using Infrastructure.Repositories;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

//builder.Services.AddScalarApiReference(options =>
//{
//    options.ApiName = "Employee API";
//    options.ApiVersion = "v1";
//    options.ApiDescription = "API for managing employees.";
//    options.ApiContactName = "Your Name";
//    options.ApiContactEmail = "your.email@example.com";
//}); 

builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}


app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
