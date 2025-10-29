using LoggingDemo.Data;
using LoggingDemo.Models;
using Microsoft.EntityFrameworkCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configue Serilog
// Read configuration from appsettings.json using builder.Configuration
// Set up logging to the console and to a file

// Configure the host to use Serilog as the logging provider before building the host.
// This setup reads all the Serilog settings from appsettings.json.

// context: An instance of HostBuilderContext that provides access to the application's configuration and environment, such as environment variables or appsettings.json values.
// services:  The application's IServiceProvider, used for dependency injection.
// configuration: An instance of LoggerConfiguration used to configure Serilog.
builder.Host.UseSerilog((context,services,configuration)=>
{
    // Reads configuration settings for Serilog from the appsettings.json file or any other configuration source
    // This enables setting options such as log levels, sinks, and output formats directly from configuration files.
    configuration.ReadFrom.Configuration(context.Configuration);
    // Integrate with the dependency injection container, enabling sinks to use other registered services.
    // This is useful if any of the logging sinks require dependencies such as database or HTTP context.
    configuration.ReadFrom.Services(services);

    configuration.WriteTo.Async(a =>
    {
        a.Console();  // Wrap Console sink asynchronously.
        a.File("logs/log-.txt",
               rollingInterval: RollingInterval.Day,
               retainedFileCountLimit: 30);  // Wrap File sink asynchronously.
    });

});// This is ensures Serilog handles all logging
    

builder.Services.AddDbContext<LoggingDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();




// --- Register the Custom Logger Provider ---
// Define the file path where logs will be stored.
string logFilePath = "Logs/logs.txt";
// Retrieve the IServiceScopeFactory from the app's services.
var scopeFactory = app.Services.GetRequiredService<IServiceScopeFactory>();
// Add our custom logger provider to the logging factory.
// You can choose the minimum log level you want (e.g., LogLevel.Information).
var loggerFactory = app.Services.GetRequiredService<ILoggerFactory>();
loggerFactory.AddProvider(new CustomLoggerProvider(logFilePath, LogLevel.Information, scopeFactory));

app.Run();
