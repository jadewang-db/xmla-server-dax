using XmlaServer.Models;

namespace XmlaServer.Services;

public class XmlaService : IXmlaService
{
    private readonly IDiscoverService _discoverService;
    private readonly IExecuteService _executeService;
    private readonly ILogger<XmlaService> _logger;

    public XmlaService(
        IDiscoverService discoverService,
        IExecuteService executeService,
        ILogger<XmlaService> logger)
    {
        _discoverService = discoverService;
        _executeService = executeService;
        _logger = logger;
    }

    public async Task<DiscoverReturn> DiscoverAsync(DiscoverRequest request)
    {
        _logger.LogInformation("Processing Discover request: {RequestType}", request.RequestType);

        return request.RequestType.ToUpperInvariant() switch
        {
            "DISCOVER_DATASOURCES" => await _discoverService.GetDataSourcesAsync(request),
            "DBSCHEMA_CATALOGS" => await _discoverService.GetCatalogsAsync(request),
            "MDSCHEMA_CUBES" => await _discoverService.GetCubesAsync(request),
            "MDSCHEMA_DIMENSIONS" => await _discoverService.GetDimensionsAsync(request),
            "MDSCHEMA_HIERARCHIES" => await _discoverService.GetHierarchiesAsync(request),
            "MDSCHEMA_MEASURES" => await _discoverService.GetMeasuresAsync(request),
            "MDSCHEMA_MEMBERS" => await _discoverService.GetMembersAsync(request),
            "MDSCHEMA_PROPERTIES" => await _discoverService.GetPropertiesAsync(request),
            "DISCOVER_SCHEMA_ROWSETS" => await _discoverService.GetSchemaRowsetsAsync(request),
            _ => throw new NotSupportedException($"Discover request type '{request.RequestType}' is not supported")
        };
    }

    public async Task<ExecuteReturn> ExecuteAsync(ExecuteRequest request)
    {
        _logger.LogInformation("Processing Execute request: {Statement}", request.Command.Statement);

        // Determine if this is an MDX query or other statement
        var statement = request.Command.Statement.Trim();
        
        if (IsMdxQuery(statement))
        {
            return await _executeService.ExecuteMdxAsync(request);
        }
        else
        {
            return await _executeService.ExecuteStatementAsync(request);
        }
    }

    private static bool IsMdxQuery(string statement)
    {
        var upperStatement = statement.ToUpperInvariant();
        return upperStatement.StartsWith("SELECT") || 
               upperStatement.StartsWith("WITH") ||
               upperStatement.Contains("ON COLUMNS") ||
               upperStatement.Contains("ON ROWS");
    }
}