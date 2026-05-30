namespace FleetManagementSystem.Models;

public class Driver
{
    public int Id { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;

    public string LicenseCategory { get; set; } = string.Empty;

    public int? VehicleId { get; set; }

    public Vehicle? Vehicle { get; set; }
}