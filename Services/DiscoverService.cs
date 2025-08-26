using System.Xml;
using XmlaServer.Models;

namespace XmlaServer.Services;

public class DiscoverService : IDiscoverService
{
    private readonly ILogger<DiscoverService> _logger;

    public DiscoverService(ILogger<DiscoverService> logger)
    {
        _logger = logger;
    }

    public Task<DiscoverReturn> GetDataSourcesAsync(DiscoverRequest request)
    {
        _logger.LogInformation("Getting data sources");

        var xmlDoc = new XmlDocument();
        var root = xmlDoc.CreateElement("root", "urn:schemas-microsoft-com:xml-analysis:rowset");
        xmlDoc.AppendChild(root);

        var schema = CreateSchema(xmlDoc, new[]
        {
            ("DataSourceName", "string"),
            ("DataSourceDescription", "string"),
            ("URL", "string"),
            ("DataSourceInfo", "string"),
            ("ProviderName", "string"),
            ("ProviderType", "string"),
            ("AuthenticationMode", "string")
        });
        root.AppendChild(schema);

        var row = CreateRow(xmlDoc, new Dictionary<string, string>
        {
            ["DataSourceName"] = "LocalServer",
            ["DataSourceDescription"] = "XMLA Server Local Data Source",
            ["URL"] = "http://localhost:5000/xmla",
            ["DataSourceInfo"] = "Provider=XMLA;Data Source=LocalServer",
            ["ProviderName"] = "XMLA Server",
            ["ProviderType"] = "MDP",
            ["AuthenticationMode"] = "Unauthenticated"
        });
        root.AppendChild(row);

        return Task.FromResult(new DiscoverReturn { Data = new[] { root } });
    }

    public Task<DiscoverReturn> GetCatalogsAsync(DiscoverRequest request)
    {
        _logger.LogInformation("Getting catalogs");

        var xmlDoc = new XmlDocument();
        var root = xmlDoc.CreateElement("root", "urn:schemas-microsoft-com:xml-analysis:rowset");
        xmlDoc.AppendChild(root);

        var schema = CreateSchema(xmlDoc, new[]
        {
            ("CATALOG_NAME", "string"),
            ("DESCRIPTION", "string"),
            ("ROLES", "string"),
            ("DATE_MODIFIED", "dateTime")
        });
        root.AppendChild(schema);

        var row = CreateRow(xmlDoc, new Dictionary<string, string>
        {
            ["CATALOG_NAME"] = "SampleCatalog",
            ["DESCRIPTION"] = "Sample XMLA Catalog",
            ["ROLES"] = "Administrator",
            ["DATE_MODIFIED"] = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ")
        });
        root.AppendChild(row);

        return Task.FromResult(new DiscoverReturn { Data = new[] { root } });
    }

    public Task<DiscoverReturn> GetCubesAsync(DiscoverRequest request)
    {
        _logger.LogInformation("Getting cubes");

        var xmlDoc = new XmlDocument();
        var root = xmlDoc.CreateElement("root", "urn:schemas-microsoft-com:xml-analysis:rowset");
        xmlDoc.AppendChild(root);

        var schema = CreateSchema(xmlDoc, new[]
        {
            ("CATALOG_NAME", "string"),
            ("SCHEMA_NAME", "string"),
            ("CUBE_NAME", "string"),
            ("CUBE_TYPE", "string"),
            ("CUBE_GUID", "string"),
            ("CREATED_ON", "dateTime"),
            ("LAST_SCHEMA_UPDATE", "dateTime"),
            ("SCHEMA_UPDATED_BY", "string"),
            ("LAST_DATA_UPDATE", "dateTime"),
            ("DATA_UPDATED_BY", "string"),
            ("DESCRIPTION", "string"),
            ("IS_DRILLTHROUGH_ENABLED", "boolean"),
            ("IS_LINKABLE", "boolean"),
            ("IS_WRITE_ENABLED", "boolean"),
            ("IS_SQL_ENABLED", "boolean"),
            ("CUBE_CAPTION", "string")
        });
        root.AppendChild(schema);

        var row = CreateRow(xmlDoc, new Dictionary<string, string>
        {
            ["CATALOG_NAME"] = "SampleCatalog",
            ["SCHEMA_NAME"] = "SampleSchema",
            ["CUBE_NAME"] = "SampleCube",
            ["CUBE_TYPE"] = "CUBE",
            ["CUBE_GUID"] = Guid.NewGuid().ToString(),
            ["CREATED_ON"] = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ"),
            ["LAST_SCHEMA_UPDATE"] = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ"),
            ["SCHEMA_UPDATED_BY"] = "System",
            ["LAST_DATA_UPDATE"] = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ"),
            ["DATA_UPDATED_BY"] = "System",
            ["DESCRIPTION"] = "Sample OLAP Cube",
            ["IS_DRILLTHROUGH_ENABLED"] = "true",
            ["IS_LINKABLE"] = "false",
            ["IS_WRITE_ENABLED"] = "false",
            ["IS_SQL_ENABLED"] = "false",
            ["CUBE_CAPTION"] = "Sample Cube"
        });
        root.AppendChild(row);

        return Task.FromResult(new DiscoverReturn { Data = new[] { root } });
    }

    public Task<DiscoverReturn> GetDimensionsAsync(DiscoverRequest request)
    {
        _logger.LogInformation("Getting dimensions");
        return Task.FromResult(CreateEmptyRowset("MDSCHEMA_DIMENSIONS"));
    }

    public Task<DiscoverReturn> GetHierarchiesAsync(DiscoverRequest request)
    {
        _logger.LogInformation("Getting hierarchies");
        return Task.FromResult(CreateEmptyRowset("MDSCHEMA_HIERARCHIES"));
    }

    public Task<DiscoverReturn> GetMeasuresAsync(DiscoverRequest request)
    {
        _logger.LogInformation("Getting measures");
        return Task.FromResult(CreateEmptyRowset("MDSCHEMA_MEASURES"));
    }

    public Task<DiscoverReturn> GetMembersAsync(DiscoverRequest request)
    {
        _logger.LogInformation("Getting members");
        return Task.FromResult(CreateEmptyRowset("MDSCHEMA_MEMBERS"));
    }

    public Task<DiscoverReturn> GetPropertiesAsync(DiscoverRequest request)
    {
        _logger.LogInformation("Getting properties");
        return Task.FromResult(CreateEmptyRowset("MDSCHEMA_PROPERTIES"));
    }

    public Task<DiscoverReturn> GetSchemaRowsetsAsync(DiscoverRequest request)
    {
        _logger.LogInformation("Getting schema rowsets");

        var xmlDoc = new XmlDocument();
        var root = xmlDoc.CreateElement("root", "urn:schemas-microsoft-com:xml-analysis:rowset");
        xmlDoc.AppendChild(root);

        var schema = CreateSchema(xmlDoc, new[]
        {
            ("SchemaName", "string"),
            ("SchemaGuid", "string"),
            ("Restrictions", "string"),
            ("Description", "string")
        });
        root.AppendChild(schema);

        var schemaRowsets = new[]
        {
            ("DISCOVER_DATASOURCES", "Data Sources"),
            ("DBSCHEMA_CATALOGS", "Catalogs"),
            ("MDSCHEMA_CUBES", "Cubes"),
            ("MDSCHEMA_DIMENSIONS", "Dimensions"),
            ("MDSCHEMA_HIERARCHIES", "Hierarchies"),
            ("MDSCHEMA_MEASURES", "Measures"),
            ("MDSCHEMA_MEMBERS", "Members"),
            ("MDSCHEMA_PROPERTIES", "Properties")
        };

        foreach (var (schemaName, description) in schemaRowsets)
        {
            var row = CreateRow(xmlDoc, new Dictionary<string, string>
            {
                ["SchemaName"] = schemaName,
                ["SchemaGuid"] = Guid.NewGuid().ToString(),
                ["Restrictions"] = "",
                ["Description"] = description
            });
            root.AppendChild(row);
        }

        return Task.FromResult(new DiscoverReturn { Data = new[] { root } });
    }

    private static DiscoverReturn CreateEmptyRowset(string schemaName)
    {
        var xmlDoc = new XmlDocument();
        var root = xmlDoc.CreateElement("root", "urn:schemas-microsoft-com:xml-analysis:rowset");
        xmlDoc.AppendChild(root);

        return new DiscoverReturn { Data = new[] { root } };
    }

    private static XmlElement CreateSchema(XmlDocument doc, (string Name, string Type)[] columns)
    {
        var schema = doc.CreateElement("xsd", "schema", "http://www.w3.org/2001/XMLSchema");
        schema.SetAttribute("targetNamespace", "urn:schemas-microsoft-com:xml-analysis:rowset");
        schema.SetAttribute("elementFormDefault", "qualified");

        var complexType = doc.CreateElement("xsd", "complexType", "http://www.w3.org/2001/XMLSchema");
        complexType.SetAttribute("name", "row");

        var sequence = doc.CreateElement("xsd", "sequence", "http://www.w3.org/2001/XMLSchema");

        foreach (var (name, type) in columns)
        {
            var element = doc.CreateElement("xsd", "element", "http://www.w3.org/2001/XMLSchema");
            element.SetAttribute("name", name);
            element.SetAttribute("type", $"xsd:{type}");
            element.SetAttribute("minOccurs", "0");
            sequence.AppendChild(element);
        }

        complexType.AppendChild(sequence);
        schema.AppendChild(complexType);

        return schema;
    }

    private static XmlElement CreateRow(XmlDocument doc, Dictionary<string, string> values)
    {
        var row = doc.CreateElement("row");

        foreach (var kvp in values)
        {
            var element = doc.CreateElement(kvp.Key);
            element.InnerText = kvp.Value;
            row.AppendChild(element);
        }

        return row;
    }
}