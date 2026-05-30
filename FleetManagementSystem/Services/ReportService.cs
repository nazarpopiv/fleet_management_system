using ClosedXML.Excel;
using FleetManagementSystem.ViewModels;

namespace FleetManagementSystem.Services;

public class ReportService
{
    public void GenerateVehicleAnalyticsReport(
        List<VehicleAnalyticsViewModel> analytics,
        string filePath,
        DateTime? startDate = null,
        DateTime? endDate = null,
        string serviceStatusFilter = "Усі статуси")
    {
        using var workbook = new XLWorkbook();

        var worksheet = workbook.Worksheets.Add("Звіт по автопарку");

        worksheet.Cell(1, 1).Value = "Звіт по автопарку";
        worksheet.Range(1, 1, 1, 10).Merge();
        worksheet.Cell(1, 1).Style.Font.Bold = true;
        worksheet.Cell(1, 1).Style.Font.FontSize = 16;

        worksheet.Cell(2, 1).Value = $"Період: {GetPeriodText(startDate, endDate)}";
        worksheet.Range(2, 1, 2, 10).Merge();
        worksheet.Cell(2, 1).Style.Font.Italic = true;

        worksheet.Cell(3, 1).Value = $"Статус ТО: {serviceStatusFilter}";
        worksheet.Range(3, 1, 3, 10).Merge();
        worksheet.Cell(3, 1).Style.Font.Italic = true;

        worksheet.Cell(5, 1).Value = "Автомобіль";
        worksheet.Cell(5, 2).Value = "Номер";
        worksheet.Cell(5, 3).Value = "Пробіг";
        worksheet.Cell(5, 4).Value = "Останнє ТО";
        worksheet.Cell(5, 5).Value = "Інтервал ТО";
        worksheet.Cell(5, 6).Value = "Залишилось до ТО";
        worksheet.Cell(5, 7).Value = "Статус ТО";
        worksheet.Cell(5, 8).Value = "Пальне";
        worksheet.Cell(5, 9).Value = "Сервіс";
        worksheet.Cell(5, 10).Value = "Загальні витрати";

        var headerRange = worksheet.Range(5, 1, 5, 10);
        headerRange.Style.Font.Bold = true;
        headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;
        headerRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        headerRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

        var row = 6;

        foreach (var item in analytics)
        {
            worksheet.Cell(row, 1).Value = item.VehicleName;
            worksheet.Cell(row, 2).Value = item.LicensePlate;
            worksheet.Cell(row, 3).Value = item.CurrentMileage;
            worksheet.Cell(row, 4).Value = item.LastServiceMileage;
            worksheet.Cell(row, 5).Value = item.ServiceIntervalKm;
            worksheet.Cell(row, 6).Value = item.KmUntilService;
            worksheet.Cell(row, 7).Value = item.ServiceStatus;
            worksheet.Cell(row, 8).Value = item.FuelCost;
            worksheet.Cell(row, 9).Value = item.ServiceCost;
            worksheet.Cell(row, 10).Value = item.TotalCost;

            row++;
        }

        if (row > 6)
        {
            var dataRange = worksheet.Range(5, 1, row - 1, 10);
            dataRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            dataRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
        }
        else
        {
            var headerOnlyRange = worksheet.Range(5, 1, 5, 10);
            headerOnlyRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            headerOnlyRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
        }

        worksheet.Columns().AdjustToContents();

        workbook.SaveAs(filePath);
    }

    private static string GetPeriodText(DateTime? startDate, DateTime? endDate)
    {
        if (startDate.HasValue && endDate.HasValue)
            return $"з {startDate.Value:dd.MM.yyyy} по {endDate.Value:dd.MM.yyyy}";

        if (startDate.HasValue)
            return $"з {startDate.Value:dd.MM.yyyy}";

        if (endDate.HasValue)
            return $"до {endDate.Value:dd.MM.yyyy}";

        return "увесь період";
    }
}
