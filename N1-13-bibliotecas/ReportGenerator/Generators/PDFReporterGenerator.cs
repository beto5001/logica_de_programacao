using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;

namespace ReportGenerator.Generators;

public class PDFReporterGenerator(List<Dictionary<string, string>> input) : ReportGeneratorBase(input)
{
    /// <summary>
    /// Generates a PDF report based on the provided input data, title, headline, and footer.
    /// </summary>
    /// <remarks>
    /// This method creates a PDF file named "report.pdf" in the current working directory.
    /// The report includes: <list type="bullet"><item><description>An optional title displayed at the top of the document.</description></item><item><description>An optional headline displayed below the title.</description></item><item><description>A table containing the input data, with column headers derived from the keys of the first record.</description></item><item><description>An optional footer displayed at the bottom of the document.</description></item></list>The method throws an exception if the input data is null or empty. The generated PDF file's full path is returned as the result.
    /// </remarks>
    /// <returns>The full path to the generated PDF file.</returns>
    /// <exception cref="Exception">Thrown if the input data is null or contains no records.</exception>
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