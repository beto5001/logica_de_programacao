using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;

namespace ReportGenerator.Generators;

public class PDFReporterGenerator(List<Dictionary<string, string>> input) : ReportGeneratorBase(input)
{
    public override string GenerateReport()
    {
        if (Input == null || Input.Count == 0)
        {
            throw new Exception("Input de dados invalido");
        }

        using PdfWriter writer = new("report.pdf");
        using PdfDocument pdf = new(writer);
        using Document document = new(pdf);

        if (!string.IsNullOrWhiteSpace(Title))
        {
            Paragraph title = new Paragraph(Title)
                .SetFontSize(20)
                .SetBold()
                .SetMarginBottom(10);
            document.Add(title);
        }

        if (!string.IsNullOrWhiteSpace(HeadLine))
        {
            Paragraph headLine = new Paragraph(HeadLine)
                .SetFontSize(16)
                .SetItalic()
                .SetMarginBottom(10);
            document.Add(headLine);
        }

        Table table = new(Input.First().Keys.Count);

        foreach (string header in Input.First().Keys)
        {
            table.AddHeaderCell(new Cell().Add(new Paragraph(header).SetBold()));
        }

        foreach (Dictionary<string, string> record in Input)
        {
            foreach (string value in record.Values)
            {
                table.AddCell(new Cell().Add(new Paragraph(value)));
            }
        }

        document.Add(table);

        if (!string.IsNullOrWhiteSpace(FooterLine))
        {
            Paragraph footer = new Paragraph(FooterLine)
                .SetFontSize(12)
                .SetMarginTop(10);
            document.Add(footer);
        }

        return Path.GetFullPath("report.pdf");
    }
}