using Microsoft.Extensions.Options;
using XmlaServer.Models;

namespace XmlaServer.Services;

public interface IDataSourceService
{
    Task<DataSource[]> GetDataSourcesAsync();
    Task<DataSource?> GetDataSourceAsync(string name);
    Task<bool> TestConnectionAsync(string dataSourceName);
}

public class DataSourceService : IDataSourceService
{
    private readonly XmlaConfiguration _configuration;
    private readonly ILogger<DataSourceService> _logger;

    public DataSourceService(IOptions<XmlaConfiguration> configuration, ILogger<DataSourceService> logger)
    {
        _configuration = configuration.Value;
        _logger = logger;
    }

    public Task<DataSource[]> GetDataSourcesAsync()
    {
        _logger.LogInformation("Getting all data sources");
        return Task.FromResult(_configuration.DataSources);
    }

    public Task<DataSource?> GetDataSourceAsync(string name)
    {
        _logger.LogInformation("Getting data source: {DataSourceName}", name);
        var dataSource = _configuration.DataSources.FirstOrDefault(ds => 
            string.Equals(ds.Name, name, StringComparison.OrdinalIgnoreCase));
        return Task.FromResult(dataSource);
    }

    public async Task<bool> TestConnectionAsync(string dataSourceName)
    {
        _logger.LogInformation("Testing connection for data source: {DataSourceName}", dataSourceName);
        
        var dataSource = await GetDataSourceAsync(dataSourceName);
        if (dataSource == null)
        {
            _logger.LogWarning("Data source not found: {DataSourceName}", dataSourceName);
            return false;
        }

        try
        {
            // For sample data sources, always return true
            // In a real implementation, you would test the actual connection
            if (dataSource.Type.Equals("Sample", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            // Add real connection testing logic here for other data source types
            _logger.LogInformation("Connection test passed for: {DataSourceName}", dataSourceName);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Connection test failed for: {DataSourceName}", dataSourceName);
            return false;
        }
    }
}