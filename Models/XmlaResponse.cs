using System.Xml.Serialization;

namespace XmlaServer.Models;

[XmlRoot("Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
public class SoapResponse
{
    [XmlElement("Body")]
    public SoapResponseBody Body { get; set; } = new();
}

public class SoapResponseBody
{
    [XmlElement("DiscoverResponse", Namespace = "urn:schemas-microsoft-com:xml-analysis")]
    public DiscoverResponse? DiscoverResponse { get; set; }
    
    [XmlElement("ExecuteResponse", Namespace = "urn:schemas-microsoft-com:xml-analysis")]
    public ExecuteResponse? ExecuteResponse { get; set; }
    
    [XmlElement("Fault")]
    public SoapFault? Fault { get; set; }
}

public class DiscoverResponse
{
    [XmlElement("return")]
    public DiscoverReturn Return { get; set; } = new();
}

public class ExecuteResponse
{
    [XmlElement("return")]
    public ExecuteReturn Return { get; set; } = new();
}

public class DiscoverReturn
{
    [XmlAnyElement]
    public System.Xml.XmlElement[]? Data { get; set; }
}

public class ExecuteReturn
{
    [XmlAnyElement]
    public System.Xml.XmlElement[]? Data { get; set; }
}

public class SoapFault
{
    [XmlElement("faultcode")]
    public string FaultCode { get; set; } = string.Empty;
    
    [XmlElement("faultstring")]
    public string FaultString { get; set; } = string.Empty;
    
    [XmlElement("detail")]
    public FaultDetail? Detail { get; set; }
}

public class FaultDetail
{
    [XmlAnyElement]
    public System.Xml.XmlElement[]? Items { get; set; }
}