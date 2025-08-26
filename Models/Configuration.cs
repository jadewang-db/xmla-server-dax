namespace XmlaServer.Models;

public class XmlaConfiguration
{
    public DataSource[] DataSources { get; set; } = Array.Empty<DataSource>();
    public SecurityConfiguration Security { get; set; } = new();
    public PerformanceConfiguration Performance { get; set; } = new();
}

public class DataSource
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ConnectionString { get; set; } = string.Empty;
    public string Type { get; set; } = "Sample";
}

public class SecurityConfiguration
{
    public bool EnableAuthentication { get; set; } = false;
    public string[] AllowedOrigins { get; set; } = Array.Empty<string>();
    public bool RequireHttps { get; set; } = false;
}

public class PerformanceConfiguration
{
    public int MaxConcurrentRequests { get; set; } = 100;
    public int RequestTimeoutSeconds { get; set; } = 300;
    public bool EnableCaching { get; set; } = true;
    public int CacheExpirationMinutes { get; set; } = 30;
}