
public class OldReportGenerator
{
    public void generateReport(string data)
    {
        Console.WriteLine($"Данные: {data}");
        Console.WriteLine($"Сгенерировано старой системой");
    }
}

public interface IReportExporter
{
    void Export(string data);
}

public class NewReportExporter : IReportExporter
{
    public void Export(string data)
    {
        Console.WriteLine($"Данные: {data}");
        Console.WriteLine($"Экспортировано новой системой");
    }
}

public class ReportGeneratorAdapter : IReportExporter
{
    private OldReportGenerator oldGenerator;

    public ReportGeneratorAdapter(OldReportGenerator oldGenerator)
    {
        this.oldGenerator = oldGenerator;
    }

    public void Export(string data)
    {
        oldGenerator.generateReport(data);
    }
}

class Program
{
    static void Main(string[] args)
    {
        string data = "Важные бизнес-данные";
        IReportExporter newExporter = new NewReportExporter();
        IReportExporter adaptedExporter = new ReportGeneratorAdapter(new OldReportGenerator());

        Console.WriteLine("Новая система:");
        newExporter.Export(data);

        Console.WriteLine("\nСтарая система через адаптер:");
        adaptedExporter.Export(data);
    }
}