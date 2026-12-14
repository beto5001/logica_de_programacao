namespace ReportGenerator;

public interface IReportGenerator
{
    List<Dictionary<string, string>> Input { get; set; }
    string Title { get; set; }
    string HeadLine { get; set; }
    string FooterLine { get; set; }
    string GenerateReport();
}
