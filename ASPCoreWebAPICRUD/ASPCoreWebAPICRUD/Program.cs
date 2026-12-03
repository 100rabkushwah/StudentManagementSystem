using ASPCoreWebAPICRUD.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var provider  = builder.Services.BuildServiceProvider(); //registered by me manually
var config = provider.GetRequiredService<IConfiguration>();  //registered by me manually
builder.Services.AddDbContext<MyDBContext>(item => item.UseSqlServer(config.GetConnectionString("dbcs")));  //registered by me manually

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
