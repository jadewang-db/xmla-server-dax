using XmlaServer.Services;
using XmlaServer.Middleware;
using XmlaServer.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure XMLA settings
builder.Services.Configure<XmlaConfiguration>(
    builder.Configuration.GetSection("XmlaServer"));

// Register XMLA services
builder.Services.AddScoped<IXmlaService, XmlaService>();
builder.Services.AddScoped<IDiscoverService, DiscoverService>();
builder.Services.AddScoped<IExecuteService, ExecuteService>();
builder.Services.AddScoped<IDataSourceService, DataSourceService>();
builder.Services.AddScoped<IDaxService, DaxService>();
builder.Services.AddScoped<IDaxParser, DaxParser>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();

// Add security middleware
app.UseMiddleware<SecurityMiddleware>();

// Add XMLA SOAP endpoint middleware
app.UseMiddleware<XmlaSoapMiddleware>();

app.MapControllers();

app.Run();

// Make Program class public for testing
public partial class Program { }