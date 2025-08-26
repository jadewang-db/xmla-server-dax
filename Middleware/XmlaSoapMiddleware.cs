using System.Text;
using System.Xml;
using System.Xml.Serialization;
using XmlaServer.Models;
using XmlaServer.Services;

namespace XmlaServer.Middleware;

public class XmlaSoapMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<XmlaSoapMiddleware> _logger;

    public XmlaSoapMiddleware(RequestDelegate next, ILogger<XmlaSoapMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, IXmlaService xmlaService)
    {
        // Only handle POST requests to /xmla endpoint
        if (context.Request.Method != "POST" || !context.Request.Path.StartsWithSegments("/xmla"))
        {
            await _next(context);
            return;
        }

        try
        {
            // Read the SOAP request
            context.Request.EnableBuffering();
            var requestBody = await new StreamReader(context.Request.Body, Encoding.UTF8).ReadToEndAsync();
            context.Request.Body.Position = 0;

            _logger.LogInformation("Received XMLA request: {RequestBody}", requestBody);

            // Parse SOAP envelope
            var soapEnvelope = DeserializeSoapRequest(requestBody);
            
            // Process the request
            var response = await ProcessXmlaRequest(soapEnvelope, xmlaService);
            
            // Return SOAP response
            await SendSoapResponse(context, response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing XMLA request");
            await SendSoapFault(context, ex);
        }
    }

    private static SoapEnvelope DeserializeSoapRequest(string requestBody)
    {
        var serializer = new XmlSerializer(typeof(SoapEnvelope));
        using var stringReader = new StringReader(requestBody);
        return (SoapEnvelope)serializer.Deserialize(stringReader)!;
    }

    private static async Task<SoapResponse> ProcessXmlaRequest(SoapEnvelope envelope, IXmlaService xmlaService)
    {
        var response = new SoapResponse();
        
        if (envelope.Body.Discover != null)
        {
            var result = await xmlaService.DiscoverAsync(envelope.Body.Discover);
            response.Body.DiscoverResponse = new DiscoverResponse { Return = result };
        }
        else if (envelope.Body.Execute != null)
        {
            var result = await xmlaService.ExecuteAsync(envelope.Body.Execute);
            response.Body.ExecuteResponse = new ExecuteResponse { Return = result };
        }
        else
        {
            throw new InvalidOperationException("Unknown XMLA request type");
        }
        
        return response;
    }

    private static async Task SendSoapResponse(HttpContext context, SoapResponse response)
    {
        var serializer = new XmlSerializer(typeof(SoapResponse));
        var settings = new XmlWriterSettings
        {
            Indent = true,
            Encoding = Encoding.UTF8,
            OmitXmlDeclaration = false
        };

        context.Response.ContentType = "text/xml; charset=utf-8";
        
        await using var memoryStream = new MemoryStream();
        await using var xmlWriter = XmlWriter.Create(memoryStream, settings);
        
        serializer.Serialize(xmlWriter, response);
        await xmlWriter.FlushAsync();
        
        var responseBody = Encoding.UTF8.GetString(memoryStream.ToArray());
        await context.Response.WriteAsync(responseBody);
    }

    private static async Task SendSoapFault(HttpContext context, Exception ex)
    {
        var fault = new SoapResponse
        {
            Body = new SoapResponseBody
            {
                Fault = new SoapFault
                {
                    FaultCode = "Server",
                    FaultString = ex.Message
                }
            }
        };

        context.Response.StatusCode = 500;
        await SendSoapResponse(context, fault);
    }
}