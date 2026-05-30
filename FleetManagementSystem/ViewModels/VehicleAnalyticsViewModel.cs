namespace FleetManagementSystem.ViewModels;

public class VehicleAnalyticsViewModel
{
    public int VehicleId { get; set; }

    public string VehicleName { get; set; } = string.Empty;

    public string LicensePlate { get; set; } = string.Empty;

    public int CurrentMileage { get; set; }

    public int LastServiceMileage { get; set; }

    public int ServiceIntervalKm { get; set; }

    public int KmUntilService { get; set; }

    public string ServiceStatus { get; set; } = string.Empty;

    public decimal FuelCost { get; set; }

    public decimal ServiceCost { get; set; }

    public decimal TotalCost { get; set; }
}