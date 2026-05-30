namespace FleetManagementSystem.Models;

public class Vehicle
{
    public int Id { get; set; }

    public string Brand { get; set; } = string.Empty;

    public string Model { get; set; } = string.Empty;

    public string LicensePlate { get; set; } = string.Empty;

    public string Vin { get; set; } = string.Empty;

    public string FuelType { get; set; } = string.Empty;

    public int CurrentMileage { get; set; }

    public string Status { get; set; } = "Доступний";

    public int LastServiceMileage { get; set; }

    public int ServiceIntervalKm { get; set; } = 10000;
}