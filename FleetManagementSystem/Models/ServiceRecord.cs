namespace FleetManagementSystem.Models;

public class ServiceRecord
{
    public int Id { get; set; }

    public int VehicleId { get; set; }

    public Vehicle? Vehicle { get; set; }

    public DateTime Date { get; set; } = DateTime.Now;

    public int Mileage { get; set; }

    public string WorkType { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public decimal Cost { get; set; }
}