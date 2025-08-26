using Microsoft.AspNetCore.Mvc;
using XmlaServer.Models;
using XmlaServer.Services;

namespace XmlaServer.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DaxController : ControllerBase
{
    private readonly IDaxService _daxService;
    private readonly ILogger<DaxController> _logger;

    public DaxController(IDaxService daxService, ILogger<DaxController> logger)
    {
        _daxService = daxService;
        _logger = logger;
    }

    [HttpPost("execute")]
    public async Task<IActionResult> ExecuteQuery([FromBody] DaxQueryRequest request)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.Query))
            {
                return BadRequest(new { Error = "Query cannot be empty" });
            }

            if (!_daxService.IsDaxQuery(request.Query))
            {
                return BadRequest(new { Error = "Not a valid DAX query" });
            }

            var daxQuery = new DaxQuery
            {
                Query = request.Query,
                Catalog = request.Catalog,
                DataSource = request.DataSource,
                Parameters = request.Parameters ?? new Dictionary<string, object>()
            };

            var result = await _daxService.ExecuteDaxAsync(daxQuery);

            if (!string.IsNullOrEmpty(result.Error))
            {
                return BadRequest(new { Error = result.Error });
            }

            return Ok(new DaxQueryResponse
            {
                Success = true,
                Tables = result.Tables,
                TotalRows = result.TotalRows,
                ExecutionTimeMs = result.ExecutionTime.TotalMilliseconds
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing DAX query: {Query}", request.Query);
            return StatusCode(500, new { Error = ex.Message });
        }
    }

    [HttpGet("tables")]
    public async Task<IActionResult> GetTables()
    {
        try
        {
            var tables = await _daxService.GetAvailableTablesAsync();
            return Ok(new { Tables = tables });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting available tables");
            return StatusCode(500, new { Error = ex.Message });
        }
    }

    [HttpGet("tables/{tableName}/columns")]
    public async Task<IActionResult> GetTableColumns(string tableName)
    {
        try
        {
            var columns = await _daxService.GetTableColumnsAsync(tableName);
            return Ok(new { TableName = tableName, Columns = columns });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting columns for table: {TableName}", tableName);
            return StatusCode(500, new { Error = ex.Message });
        }
    }

    [HttpPost("validate")]
    public IActionResult ValidateQuery([FromBody] DaxValidationRequest request)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.Query))
            {
                return Ok(new { Valid = false, Error = "Query cannot be empty" });
            }

            var isValid = _daxService.IsDaxQuery(request.Query);
            
            return Ok(new { 
                Valid = isValid, 
                QueryType = isValid ? "DAX" : "Unknown",
                Error = isValid ? null : "Not a recognized DAX query pattern"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error validating DAX query: {Query}", request.Query);
            return StatusCode(500, new { Error = ex.Message });
        }
    }
}

public class DaxQueryRequest
{
    public string Query { get; set; } = string.Empty;
    public string? Catalog { get; set; }
    public string? DataSource { get; set; }
    public Dictionary<string, object>? Parameters { get; set; }
}

public class DaxQueryResponse
{
    public bool Success { get; set; }
    public DaxTable[] Tables { get; set; } = Array.Empty<DaxTable>();
    public int TotalRows { get; set; }
    public double ExecutionTimeMs { get; set; }
    public string? Error { get; set; }
}

public class DaxValidationRequest
{
    public string Query { get; set; } = string.Empty;
}