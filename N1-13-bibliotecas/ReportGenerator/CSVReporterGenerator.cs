using System.Text;

namespace ReportGenerator;

public class CSVReporterGenerator(List<Dictionary<string, string>> input) : IReportGenerator
{
    public List<Dictionary<string, string>> Input { get; set; } = input;
    public string Title { get; set; }
    public string HeadLine { get; set; }
    public string FooterLine { get; set; }

    public string GenerateReport()
    {
        if (Input == null || Input.Count == 0)
        {
            throw new Exception("Input de dados invalido");
        }

        StringBuilder report = new();

        if (!string.IsNullOrWhiteSpace(Title))
        {
            report.AppendLine(Title);
            report.AppendLine("");
        }

        if (!string.IsNullOrWhiteSpace(HeadLine))
        {
            report.AppendLine(HeadLine);
            report.AppendLine("");
        }

        string header = string.Join(';', Input.First().Keys);
        report.AppendLine(header);

        foreach (Dictionary<string, string> record in Input)
        {
            string line = string.Join(";", record.Values);
            report.AppendLine(line);
        }

        if(!string.IsNullOrWhiteSpace(FooterLine))
        {
            report.AppendLine("");
            report.AppendLine(FooterLine);
        }

        DateFormatter dateFormatter = new();
        report.Append(dateFormatter.FormatData(DateTime.Now.ToString()));

        File.WriteAllText("report.csv", report.ToString(), Encoding.UTF8);

        return Path.GetFullPath("report.csv");
    }
}