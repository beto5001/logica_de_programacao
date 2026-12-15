namespace ReportGenerator.Generators;

public abstract class ReportGeneratorBase(List<Dictionary<string, string>> input) : IReportGenerator 
{
    public List<Dictionary<string, string>> Input { get; set; } = input;
    public string Title { get; set; }
    public string HeadLine { get; set; }
    public string FooterLine { get; set; }

    public abstract string GenerateReport();
}
