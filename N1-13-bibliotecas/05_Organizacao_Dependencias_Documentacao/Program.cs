using ReportGenerator.Generators;

List<Dictionary<string, string>> input =
    [
        new() { ["João"] = "João" },
        new() { ["Maria"] = "Maria" },
        new() { ["José"] = "José" },
        new() { ["Ana"] = "Ana" },
        new() { ["Pedro"] = "Pedro" },
        new() { ["Lucas"] = "Lucas" }
    ];

PDFReporterGenerator pdfGenerator = new(input);
pdfGenerator.GenerateReport();