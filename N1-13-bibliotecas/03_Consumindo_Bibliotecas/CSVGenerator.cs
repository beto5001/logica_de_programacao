namespace _03_Consumindo_Bibliotecas;

using ReportGenerator.Generators;

internal class CSVGenerator(List<Dictionary<string, string>> input) : CSVReporterGenerator(input)
{
    public string GenerateCSV(string fileName)
    {
        GenerateReport();
        File.Move("report.csv", fileName);
        return Path.GetFullPath(fileName);
    }
}
