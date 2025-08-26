using XmlaServer.Models;

namespace XmlaServer.Services;

public interface IXmlaService
{
    Task<DiscoverReturn> DiscoverAsync(DiscoverRequest request);
    Task<ExecuteReturn> ExecuteAsync(ExecuteRequest request);
}

public interface IDiscoverService
{
    Task<DiscoverReturn> GetDataSourcesAsync(DiscoverRequest request);
    Task<DiscoverReturn> GetCatalogsAsync(DiscoverRequest request);
    Task<DiscoverReturn> GetCubesAsync(DiscoverRequest request);
    Task<DiscoverReturn> GetDimensionsAsync(DiscoverRequest request);
    Task<DiscoverReturn> GetHierarchiesAsync(DiscoverRequest request);
    Task<DiscoverReturn> GetMeasuresAsync(DiscoverRequest request);
    Task<DiscoverReturn> GetMembersAsync(DiscoverRequest request);
    Task<DiscoverReturn> GetPropertiesAsync(DiscoverRequest request);
    Task<DiscoverReturn> GetSchemaRowsetsAsync(DiscoverRequest request);
}

public interface IExecuteService
{
    Task<ExecuteReturn> ExecuteMdxAsync(ExecuteRequest request);
    Task<ExecuteReturn> ExecuteStatementAsync(ExecuteRequest request);
}