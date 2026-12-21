using System.Globalization;
using System.Text;
using PearlPetal.Web.ViewModels;

namespace PearlPetal.Web.Services;

public static class CsvWriter
{
    public static byte[] ProductSalesToBytes(IEnumerable<ProductSalesRow> rows)
    {
        var sb = new StringBuilder();
        sb.AppendLine(Line("Product ID", "Product", "Units sold", "Revenue"));

        foreach (var row in rows)
        {
            sb.AppendLine(Line(
                row.ProductId.ToString(CultureInfo.InvariantCulture),
                row.Name,
                row.UnitsSold.ToString(CultureInfo.InvariantCulture),
                row.Revenue.ToString("F2", CultureInfo.InvariantCulture)));
        }

        var preamble = Encoding.UTF8.GetPreamble();
        var body = Encoding.UTF8.GetBytes(sb.ToString());
        return preamble.Concat(body).ToArray();
    }

    private static string Line(params string[] fields) =>
        string.Join(",", fields.Select(Escape));

    private static string Escape(string? value)
    {
        var text = value ?? string.Empty;

        // Stops spreadsheets from running a cell that starts with = + - or @ as a formula.
        if (text.Length > 0 && "=+-@".Contains(text[0]))
        {
            text = "'" + text;
        }

        var needsQuotes = text.IndexOfAny(new[] { ',', '"', '\r', '\n' }) >= 0;
        return needsQuotes ? $"\"{text.Replace("\"", "\"\"")}\"" : text;
    }
}
