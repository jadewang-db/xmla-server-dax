using XmlaServer.Models;

namespace XmlaServer.Services;

public interface IDaxService
{
    Task<DaxResult> ExecuteDaxAsync(DaxQuery query);
    bool IsDaxQuery(string statement);
    DaxQuery ParseDaxQuery(string statement);
    Task<string[]> GetAvailableTablesAsync();
    Task<DaxColumn[]> GetTableColumnsAsync(string tableName);
}