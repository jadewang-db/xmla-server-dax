using Microsoft.AspNetCore.Mvc;
using XmlaServer.Services;

namespace XmlaServer.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    private readonly IDataSourceService _dataSourceService;
    private readonly ILogger<HealthController> _logger;

    public HealthController(IDataSourceService dataSourceService, ILogger<HealthController> logger)
    {
        _dataSourceService = dataSourceService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        try
        {
            var dataSources = await _dataSourceService.GetDataSourcesAsync();
            var health = new
            {
                Status = "Healthy",
                Timestamp = DateTime.UtcNow,
                DataSources = dataSources.Length,
                Version = "1.0.0"
            };

            return Ok(health);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Health check failed");
            return StatusCode(500, new { Status = "Unhealthy", Error = ex.Message });
        }
    }

    [HttpGet("datasources")]
    public async Task<IActionResult> GetDataSources()
    {
        try
        {
            var dataSources = await _dataSourceService.GetDataSourcesAsync();
            var result = dataSources.Select(ds => new
            {
                ds.Name,
                ds.Description,
                ds.Type,
                Available = _dataSourceService.TestConnectionAsync(ds.Name).Result
            });

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get data sources");
            return StatusCode(500, new { Error = ex.Message });
        }
    }
}