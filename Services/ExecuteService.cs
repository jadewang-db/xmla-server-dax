using System.Xml;
using XmlaServer.Models;

namespace XmlaServer.Services;

public class ExecuteService : IExecuteService
{
    private readonly ILogger<ExecuteService> _logger;
    private readonly IDaxService _daxService;

    public ExecuteService(ILogger<ExecuteService> logger, IDaxService daxService)
    {
        _logger = logger;
        _daxService = daxService;
    }

    public async Task<ExecuteReturn> ExecuteMdxAsync(ExecuteRequest request)
    {
        _logger.LogInformation("Executing MDX query: {Statement}", request.Command.Statement);

        // This is a basic implementation that returns sample data
        // In a real implementation, you would parse and execute the MDX against your data source
        
        var xmlDoc = new XmlDocument();
        var root = xmlDoc.CreateElement("root", "urn:schemas-microsoft-com:xml-analysis:mddataset");
        xmlDoc.AppendChild(root);

        // Add OlapInfo section
        var olapInfo = CreateOlapInfo(xmlDoc);
        root.AppendChild(olapInfo);

        // Add Axes section
        var axes = CreateAxes(xmlDoc);
        root.AppendChild(axes);

        // Add CellData section
        var cellData = CreateCellData(xmlDoc);
        root.AppendChild(cellData);

        return await Task.FromResult(new ExecuteReturn { Data = new[] { root } });
    }

    public async Task<ExecuteReturn> ExecuteStatementAsync(ExecuteRequest request)
    {
        _logger.LogInformation("Executing statement: {Statement}", request.Command.Statement);

        // Check if this is a DAX query
        if (_daxService.IsDaxQuery(request.Command.Statement))
        {
            return await ExecuteDaxQueryAsync(request);
        }

        // Basic implementation for other statements
        var xmlDoc = new XmlDocument();
        var root = xmlDoc.CreateElement("root");
        xmlDoc.AppendChild(root);

        var result = xmlDoc.CreateElement("result");
        result.InnerText = "Statement executed successfully";
        root.AppendChild(result);

        return await Task.FromResult(new ExecuteReturn { Data = new[] { root } });
    }

    private async Task<ExecuteReturn> ExecuteDaxQueryAsync(ExecuteRequest request)
    {
        _logger.LogInformation("Executing DAX query: {Statement}", request.Command.Statement);

        var daxQuery = _daxService.ParseDaxQuery(request.Command.Statement);
        
        // Add properties from XMLA request
        if (request.Properties?.PropertyList?.Catalog != null)
            daxQuery.Catalog = request.Properties.PropertyList.Catalog;
        if (request.Properties?.PropertyList?.DataSourceInfo != null)
            daxQuery.DataSource = request.Properties.PropertyList.DataSourceInfo;

        var result = await _daxService.ExecuteDaxAsync(daxQuery);

        if (!string.IsNullOrEmpty(result.Error))
        {
            throw new InvalidOperationException($"DAX query failed: {result.Error}");
        }

        return CreateDaxExecuteReturn(result);
    }

    private static ExecuteReturn CreateDaxExecuteReturn(DaxResult daxResult)
    {
        var xmlDoc = new XmlDocument();
        var root = xmlDoc.CreateElement("root", "urn:schemas-microsoft-com:xml-analysis:mddataset");
        xmlDoc.AppendChild(root);

        // Add execution metadata
        var metadata = xmlDoc.CreateElement("Metadata");
        var executionTime = xmlDoc.CreateElement("ExecutionTime");
        executionTime.InnerText = daxResult.ExecutionTime.TotalMilliseconds.ToString("F2");
        metadata.AppendChild(executionTime);
        
        var totalRows = xmlDoc.CreateElement("TotalRows");
        totalRows.InnerText = daxResult.TotalRows.ToString();
        metadata.AppendChild(totalRows);
        root.AppendChild(metadata);

        // Add table data
        foreach (var table in daxResult.Tables)
        {
            var tableElement = xmlDoc.CreateElement("Table");
            tableElement.SetAttribute("Name", table.Name);

            // Add columns metadata
            var columnsElement = xmlDoc.CreateElement("Columns");
            foreach (var column in table.Columns)
            {
                var columnElement = xmlDoc.CreateElement("Column");
                columnElement.SetAttribute("Name", column.Name);
                columnElement.SetAttribute("DataType", column.DataType);
                columnElement.SetAttribute("Ordinal", column.Ordinal.ToString());
                columnsElement.AppendChild(columnElement);
            }
            tableElement.AppendChild(columnsElement);

            // Add row data
            var rowsElement = xmlDoc.CreateElement("Rows");
            foreach (var row in table.Rows)
            {
                var rowElement = xmlDoc.CreateElement("Row");
                for (int i = 0; i < row.Length; i++)
                {
                    var cellElement = xmlDoc.CreateElement($"C{i}");
                    cellElement.InnerText = row[i]?.ToString() ?? "";
                    rowElement.AppendChild(cellElement);
                }
                rowsElement.AppendChild(rowElement);
            }
            tableElement.AppendChild(rowsElement);
            root.AppendChild(tableElement);
        }

        return new ExecuteReturn { Data = new[] { root } };
    }

    private static XmlElement CreateOlapInfo(XmlDocument doc)
    {
        var olapInfo = doc.CreateElement("OlapInfo");
        
        var cubeInfo = doc.CreateElement("CubeInfo");
        var cube = doc.CreateElement("Cube");
        var cubeName = doc.CreateElement("CubeName");
        cubeName.InnerText = "SampleCube";
        cube.AppendChild(cubeName);
        cubeInfo.AppendChild(cube);
        olapInfo.AppendChild(cubeInfo);

        var axesInfo = doc.CreateElement("AxesInfo");
        
        // Column axis info
        var axisInfo = doc.CreateElement("AxisInfo");
        axisInfo.SetAttribute("name", "Axis0");
        var hierarchyInfo = doc.CreateElement("HierarchyInfo");
        hierarchyInfo.SetAttribute("name", "Measures");
        hierarchyInfo.SetAttribute("type", "Measures");
        axisInfo.AppendChild(hierarchyInfo);
        axesInfo.AppendChild(axisInfo);
        
        olapInfo.AppendChild(axesInfo);

        var cellInfo = doc.CreateElement("CellInfo");
        var valueElement = doc.CreateElement("Value");
        valueElement.SetAttribute("name", "VALUE");
        valueElement.SetAttribute("type", "xsd:double");
        cellInfo.AppendChild(valueElement);
        olapInfo.AppendChild(cellInfo);

        return olapInfo;
    }

    private static XmlElement CreateAxes(XmlDocument doc)
    {
        var axes = doc.CreateElement("Axes");
        
        var axis = doc.CreateElement("Axis");
        axis.SetAttribute("name", "Axis0");
        
        var tuples = doc.CreateElement("Tuples");
        var tuple = doc.CreateElement("Tuple");
        
        var member = doc.CreateElement("Member");
        member.SetAttribute("Hierarchy", "Measures");
        
        var uniqueName = doc.CreateElement("UName");
        uniqueName.InnerText = "[Measures].[Sample Measure]";
        member.AppendChild(uniqueName);
        
        var caption = doc.CreateElement("Caption");
        caption.InnerText = "Sample Measure";
        member.AppendChild(caption);
        
        var lName = doc.CreateElement("LName");
        lName.InnerText = "[Measures].[Sample Measure]";
        member.AppendChild(lName);
        
        var lNum = doc.CreateElement("LNum");
        lNum.InnerText = "0";
        member.AppendChild(lNum);
        
        tuple.AppendChild(member);
        tuples.AppendChild(tuple);
        axis.AppendChild(tuples);
        axes.AppendChild(axis);

        return axes;
    }

    private static XmlElement CreateCellData(XmlDocument doc)
    {
        var cellData = doc.CreateElement("CellData");
        
        var cell = doc.CreateElement("Cell");
        cell.SetAttribute("CellOrdinal", "0");
        
        var value = doc.CreateElement("Value");
        value.InnerText = "12345.67";
        cell.AppendChild(value);
        
        cellData.AppendChild(cell);

        return cellData;
    }
}