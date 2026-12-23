namespace MotoFinder.Models;

public class Motorcycle
{
    public int Id { get; set; }
    public string Make { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int Year { get; set; }
    public int HorsePower { get; set; }
    public double Torque { get; set; }
    public int CC { get; set; }
    public int Cylinders { get; set; }
    public double SeatHeight { get; set; }
    public int TopSpeed { get; set; }
    public double Looks { get; set; }
    public int Reliability { get; set; }
    public int Practicality { get; set; }
    public int Comfort { get; set; }
    public int Electronics { get; set; }
    public double FuelCap { get; set; }
    public int Weight { get; set; }
    public int MSRP { get; set; }
    public double AvgMPG { get; set; }
    public string Fearings { get; set; } = string.Empty;
    public string ImageLink { get; set; } = string.Empty;
    public bool Favorite { get; set; }
    public double Category { get; set; }
    public bool Compare { get; set; }
    public double Dificulty { get; set; }
}
