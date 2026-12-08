using ClosedXML.Excel;
using SimpleCensusSystem.Models;

namespace SimpleCensusSystem.Services;

/// <summary>
/// Exports census records to a formatted Excel (.xlsx) workbook using ClosedXML.
/// </summary>
public static class ExcelExporter
{
    public const string WorksheetName = "Census Records";

    public static void ExportResidents(
        IReadOnlyList<Resident> residents,
        string filePath,
        string filterDescription = "All Records")
    {
        ArgumentNullException.ThrowIfNull(residents);

        if (residents.Count == 0)
        {
            throw new ArgumentException("There are no census records to export.", nameof(residents));
        }

        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException("Export file path is required.", nameof(filePath));
        }

        string safeFilter = string.IsNullOrWhiteSpace(filterDescription) ? "All Records" : filterDescription.Trim();
        int firstDataRow = 8;
        int lastDataRow = firstDataRow + residents.Count - 1;

        using var workbook = new XLWorkbook();
        IXLWorksheet ws = workbook.Worksheets.Add(WorksheetName);

        // Title Banner (Row 1)
        IXLRange titleRange = ws.Range("A1:G1");
        titleRange.Merge();
        titleRange.Value = "NEIGHBORHOOD CENSUS REPORT";
        titleRange.Style.Font.Bold = true;
        titleRange.Style.Font.FontSize = 15;
        titleRange.Style.Font.FontColor = XLColor.White;
        titleRange.Style.Fill.BackgroundColor = XLColor.FromHtml("#1E3A5F");
        titleRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
        titleRange.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        ws.Row(1).Height = 30;

        // Subtitle / Metadata (Row 2)
        IXLRange subtitleRange = ws.Range("A2:G2");
        subtitleRange.Merge();
        subtitleRange.Value = $"Generated: {DateTime.Now:yyyy-MM-dd hh:mm tt}   |   Filter: {safeFilter}";
        subtitleRange.Style.Font.Italic = true;
        subtitleRange.Style.Font.FontSize = 9.5;
        subtitleRange.Style.Font.FontColor = XLColor.FromHtml("#475569");
        subtitleRange.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        ws.Row(2).Height = 20;

        // Summary KPI Cards (Rows 4-5) with live Excel formulas
        WriteKpiCard(ws, "B", "Total Residents", $"=COUNTA(F{firstDataRow}:F{lastDataRow})", "#E2E8F0", "#0F172A");
        WriteKpiCard(ws, "C", "Owners", $"=COUNTIF(F{firstDataRow}:F{lastDataRow},\"Owner\")", "#DCFCE7", "#166534");
        WriteKpiCard(ws, "D", "Renters", $"=COUNTIF(F{firstDataRow}:F{lastDataRow},\"Renter\")", "#FEF3C7", "#92400E");
        WriteKpiCard(ws, "E", "Sharers", $"=COUNTIF(F{firstDataRow}:F{lastDataRow},\"Sharer\")", "#DBEAFE", "#1E40AF");
        ws.Row(4).Height = 18;
        ws.Row(5).Height = 24;

        // Table Headers (Row 7)
        string[] headers =
        {
            "No.",
            "First Name",
            "Middle Name",
            "Last Name",
            "House No.",
            "Occupancy Status",
            "Date Recorded"
        };

        for (int col = 1; col <= headers.Length; col++)
        {
            IXLCell headerCell = ws.Cell(7, col);
            headerCell.Value = headers[col - 1];
            headerCell.Style.Font.Bold = true;
            headerCell.Style.Font.FontColor = XLColor.White;
            headerCell.Style.Fill.BackgroundColor = XLColor.FromHtml("#2563EB");
            headerCell.Style.Alignment.Horizontal = col is 1 or 5 or 6
                ? XLAlignmentHorizontalValues.Center
                : XLAlignmentHorizontalValues.Left;
            headerCell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            headerCell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            headerCell.Style.Border.OutsideBorderColor = XLColor.FromHtml("#1D4ED8");
        }
        ws.Row(7).Height = 24;

        // Data Rows
        for (int i = 0; i < residents.Count; i++)
        {
            int row = firstDataRow + i;
            Resident resident = residents[i];
            bool isAlternate = i % 2 == 1;
            XLColor rowBackground = isAlternate ? XLColor.FromHtml("#F8FAFC") : XLColor.White;

            ws.Cell(row, 1).Value = i + 1;
            ws.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            ws.Cell(row, 2).Value = resident.FirstName;
            ws.Cell(row, 3).Value = string.IsNullOrWhiteSpace(resident.MiddleName) ? "-" : resident.MiddleName;
            ws.Cell(row, 4).Value = resident.LastName;

            // Keep house numbers like "189-B" strictly as text so Excel never auto-converts them.
            IXLCell houseCell = ws.Cell(row, 5);
            houseCell.Style.NumberFormat.Format = "@";
            houseCell.Value = resident.FormattedHouseNo;
            houseCell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            IXLCell statusCell = ws.Cell(row, 6);
            statusCell.Value = resident.OccupancyStatus;
            statusCell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            statusCell.Style.Font.Bold = true;

            ws.Cell(row, 7).Value = resident.FormattedCreatedAt;

            IXLRange rowRange = ws.Range(row, 1, row, 7);
            rowRange.Style.Fill.BackgroundColor = rowBackground;
            rowRange.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            rowRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            rowRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            rowRange.Style.Border.InsideBorderColor = XLColor.FromHtml("#CBD5E1");
            rowRange.Style.Border.OutsideBorderColor = XLColor.FromHtml("#CBD5E1");

            ApplyStatusBadgeStyle(statusCell, resident.OccupancyStatus);
            ws.Row(row).Height = 21;
        }

        // AutoFilter, Freeze Header, and Column Widths
        ws.Range(7, 1, lastDataRow, 7).SetAutoFilter();
        ws.SheetView.FreezeRows(7);
        ws.Columns(1, 7).AdjustToContents();

        for (int col = 1; col <= 7; col++)
        {
            ws.Column(col).Width = Math.Max(ws.Column(col).Width + 3, col == 1 ? 8 : 14);
        }

        workbook.SaveAs(filePath);
    }

    private static void WriteKpiCard(
        IXLWorksheet ws,
        string columnLetter,
        string label,
        string formula,
        string bgHex,
        string textHex)
    {
        IXLCell labelCell = ws.Cell($"{columnLetter}4");
        labelCell.Value = label;
        labelCell.Style.Font.Bold = true;
        labelCell.Style.Font.FontSize = 9;
        labelCell.Style.Font.FontColor = XLColor.FromHtml("#334155");
        labelCell.Style.Fill.BackgroundColor = XLColor.FromHtml(bgHex);
        labelCell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        labelCell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        labelCell.Style.Border.TopBorder = XLBorderStyleValues.Thin;
        labelCell.Style.Border.LeftBorder = XLBorderStyleValues.Thin;
        labelCell.Style.Border.RightBorder = XLBorderStyleValues.Thin;
        labelCell.Style.Border.TopBorderColor = XLColor.FromHtml("#CBD5E1");
        labelCell.Style.Border.LeftBorderColor = XLColor.FromHtml("#CBD5E1");
        labelCell.Style.Border.RightBorderColor = XLColor.FromHtml("#CBD5E1");

        IXLCell valueCell = ws.Cell($"{columnLetter}5");
        valueCell.FormulaA1 = formula;
        valueCell.Style.Font.Bold = true;
        valueCell.Style.Font.FontSize = 13;
        valueCell.Style.Font.FontColor = XLColor.FromHtml(textHex);
        valueCell.Style.Fill.BackgroundColor = XLColor.FromHtml(bgHex);
        valueCell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        valueCell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        valueCell.Style.Border.BottomBorder = XLBorderStyleValues.Thin;
        valueCell.Style.Border.LeftBorder = XLBorderStyleValues.Thin;
        valueCell.Style.Border.RightBorder = XLBorderStyleValues.Thin;
        valueCell.Style.Border.BottomBorderColor = XLColor.FromHtml("#CBD5E1");
        valueCell.Style.Border.LeftBorderColor = XLColor.FromHtml("#CBD5E1");
        valueCell.Style.Border.RightBorderColor = XLColor.FromHtml("#CBD5E1");
    }

    private static void ApplyStatusBadgeStyle(IXLCell statusCell, string status)
    {
        if (status.Equals("Owner", StringComparison.OrdinalIgnoreCase))
        {
            statusCell.Style.Fill.BackgroundColor = XLColor.FromHtml("#DCFCE7");
            statusCell.Style.Font.FontColor = XLColor.FromHtml("#166534");
        }
        else if (status.Equals("Renter", StringComparison.OrdinalIgnoreCase))
        {
            statusCell.Style.Fill.BackgroundColor = XLColor.FromHtml("#FEF3C7");
            statusCell.Style.Font.FontColor = XLColor.FromHtml("#92400E");
        }
        else if (status.Equals("Sharer", StringComparison.OrdinalIgnoreCase))
        {
            statusCell.Style.Fill.BackgroundColor = XLColor.FromHtml("#DBEAFE");
            statusCell.Style.Font.FontColor = XLColor.FromHtml("#1E40AF");
        }
    }
}
