using System.Text;

namespace ReportGenerator;

public class ReporterGenerator(List<Dictionary<string, string>> input)
{
    public List<Dictionary<string, string>> Input { get; set; } = input;

    public string GenerateReport()
    {
        if (Input == null || Input.Count == 0)
        {
            throw new Exception("Input de dados invalido");
        }

        StringBuilder report = new();
        string header = string.Join(';', Input.First().Keys);
        report.AppendLine(header);

        foreach (Dictionary<string, string> record in Input)
        {
            string line = string.Join(";", record.Values);
            report.AppendLine(line);
        }

        File.WriteAllText("report.csv", report.ToString());

        return Path.GetFullPath("report.csv");
    }
}