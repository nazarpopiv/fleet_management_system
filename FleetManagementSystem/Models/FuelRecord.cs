namespace FleetManagementSystem.Models;

public class FuelRecord
{
    public int Id { get; set; }

    public int VehicleId { get; set; }

    public Vehicle? Vehicle { get; set; }

    public int DriverId { get; set; }

    public Driver? Driver { get; set; }

    public DateTime Date { get; set; } = DateTime.Now;

    public int Mileage { get; set; }

    public double Liters { get; set; }

    public decimal PricePerLiter { get; set; }

    public decimal TotalCost { get; set; }
}