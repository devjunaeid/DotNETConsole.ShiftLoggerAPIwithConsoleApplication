namespace DotNET.ShiftsLogger.Models;

public class Shift 
{
    public Guid Id { get; set; }
    public string Description { get; set; } = string.Empty;
    public DateTime LogDate { get; set; }
    public TimeOnly ShiftStart { get; set; }
    public TimeOnly ShiftEnd { get; set; }
    public Guid WorkerId { get; set; }
    public Worker Worker { get; set; } = null!;
}