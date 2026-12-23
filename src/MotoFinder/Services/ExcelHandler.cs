using ClosedXML.Excel;

namespace MotoFinder.Services;

public sealed class ExcelHandler
{
    private readonly string path;
    private readonly object gate = new();

    public ExcelHandler(IWebHostEnvironment environment, IConfiguration configuration)
    {
        path = Path.GetFullPath(configuration["WorkbookPath"] ?? "App_Data/MotorcycleDatabase.xlsx",
            environment.ContentRootPath);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        if (!File.Exists(path))
            File.Copy(Path.Combine(AppContext.BaseDirectory, "data", "MotorcycleDatabase.sample.xlsx"), path);
    }

    public T Read<T>(Func<IXLWorksheet, T> query)
    {
        lock (gate)
        {
            using var workbook = new XLWorkbook(path);
            return query(workbook.Worksheet(1));
        }
    }

    public void Update(Action<IXLWorksheet> edit)
    {
        lock (gate)
        {
            using var workbook = new XLWorkbook(path);
            edit(workbook.Worksheet(1));
            workbook.Save();
        }
    }
}
