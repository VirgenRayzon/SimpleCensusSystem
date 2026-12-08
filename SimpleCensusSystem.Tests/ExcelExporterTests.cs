using ClosedXML.Excel;
using Google.Cloud.Firestore;
using SimpleCensusSystem.Models;
using SimpleCensusSystem.Services;
using Xunit;

namespace SimpleCensusSystem.Tests;

public class ExcelExporterTests
{
    [Fact]
    public void ExportResidents_CreatesFormattedWorkbookWithKpiFormulasAndTextHouseNo()
    {
        var residents = new List<Resident>
        {
            new()
            {
                Id = "1",
                FirstName = "Juan",
                MiddleName = "Dela",
                LastName = "Cruz",
                HouseNumber = 189,
                HouseLetter = "B",
                OccupancyStatus = "Owner",
                CreatedAt = Timestamp.FromDateTime(new DateTime(2026, 12, 2, 10, 0, 0, DateTimeKind.Utc))
            },
            new()
            {
                Id = "2",
                FirstName = "Ana",
                MiddleName = "",
                LastName = "Reyes",
                HouseNumber = 204,
                HouseLetter = "",
                OccupancyStatus = "Renter",
                CreatedAt = Timestamp.FromDateTime(new DateTime(2026, 12, 2, 11, 0, 0, DateTimeKind.Utc))
            }
        };

        string tempPath = Path.Combine(Path.GetTempPath(), $"census_test_{Guid.NewGuid():N}.xlsx");
        try
        {
            ExcelExporter.ExportResidents(residents, tempPath, "Status = All");

            Assert.True(File.Exists(tempPath));

            using var workbook = new XLWorkbook(tempPath);
            IXLWorksheet ws = workbook.Worksheet(ExcelExporter.WorksheetName);

            Assert.Equal("NEIGHBORHOOD CENSUS REPORT", ws.Cell("A1").GetString());
            Assert.Equal("No.", ws.Cell("A7").GetString());
            Assert.Equal("House No.", ws.Cell("E7").GetString());
            Assert.Equal("189-B", ws.Cell("E8").GetString());
            Assert.Equal("@", ws.Cell("E8").Style.NumberFormat.Format);
            Assert.Equal("204", ws.Cell("E9").GetString());
            Assert.Equal("Owner", ws.Cell("F8").GetString());
            Assert.Equal("Renter", ws.Cell("F9").GetString());
            Assert.Equal("COUNTA(F8:F9)", ws.Cell("B5").FormulaA1);
            Assert.Equal("COUNTIF(F8:F9,\"Owner\")", ws.Cell("C5").FormulaA1);
            Assert.Equal("COUNTIF(F8:F9,\"Renter\")", ws.Cell("D5").FormulaA1);
            Assert.Equal("COUNTIF(F8:F9,\"Sharer\")", ws.Cell("E5").FormulaA1);
        }
        finally
        {
            if (File.Exists(tempPath))
            {
                File.Delete(tempPath);
            }
        }
    }

    [Fact]
    public void ExportResidents_EmptyList_ThrowsArgumentException()
    {
        string tempPath = Path.Combine(Path.GetTempPath(), $"census_empty_{Guid.NewGuid():N}.xlsx");
        Assert.Throws<ArgumentException>(() => ExcelExporter.ExportResidents(Array.Empty<Resident>(), tempPath));
    }
}
