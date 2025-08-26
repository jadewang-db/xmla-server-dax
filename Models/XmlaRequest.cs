using System.Xml.Serialization;

namespace XmlaServer.Models;

[XmlRoot("Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
public class SoapEnvelope
{
    [XmlElement("Body")]
    public SoapBody Body { get; set; } = new();
}

public class SoapBody
{
    [XmlElement("Discover", Namespace = "urn:schemas-microsoft-com:xml-analysis")]
    public DiscoverRequest? Discover { get; set; }
    
    [XmlElement("Execute", Namespace = "urn:schemas-microsoft-com:xml-analysis")]
    public ExecuteRequest? Execute { get; set; }
}

public class DiscoverRequest
{
    [XmlElement("RequestType")]
    public string RequestType { get; set; } = string.Empty;
    
    [XmlElement("Restrictions")]
    public Restrictions? Restrictions { get; set; }
    
    [XmlElement("Properties")]
    public Properties? Properties { get; set; }
}

public class ExecuteRequest
{
    [XmlElement("Command")]
    public Command Command { get; set; } = new();
    
    [XmlElement("Properties")]
    public Properties? Properties { get; set; }
}

public class Command
{
    [XmlElement("Statement")]
    public string Statement { get; set; } = string.Empty;
}

public class Restrictions
{
    [XmlElement("RestrictionList")]
    public RestrictionList? RestrictionList { get; set; }
}

public class RestrictionList
{
    [XmlAnyElement]
    public System.Xml.XmlElement[]? Items { get; set; }
}

public class Properties
{
    [XmlElement("PropertyList")]
    public PropertyList? PropertyList { get; set; }
}

public class PropertyList
{
    [XmlElement("DataSourceInfo")]
    public string? DataSourceInfo { get; set; }
    
    [XmlElement("Catalog")]
    public string? Catalog { get; set; }
    
    [XmlElement("Format")]
    public string? Format { get; set; }
    
    [XmlElement("Content")]
    public string? Content { get; set; }
}