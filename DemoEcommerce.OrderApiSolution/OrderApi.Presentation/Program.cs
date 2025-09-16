using Microsoft.EntityFrameworkCore;
using OrderApi.Application.DependencyInjection;
using OrderApi.Infrastructure.Data;
using OrderApi.Infrastructure.DependencyInjection;
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddInfrastructureService(builder.Configuration);
builder.Services.AddApplicationService(builder.Configuration);
//builder.Services.AddDbContext<OrderDbContext>(options =>
//    options.UseSqlServer(builder.Configuration.GetConnectionString("eCommerceConnection"))
//           .EnableSensitiveDataLogging()
//           .LogTo(Console.WriteLine, LogLevel.Information));


var app = builder.Build();
//app.UseInfrastructurePolicy();
app.UseSwagger();
app.UseSwaggerUI();


app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
