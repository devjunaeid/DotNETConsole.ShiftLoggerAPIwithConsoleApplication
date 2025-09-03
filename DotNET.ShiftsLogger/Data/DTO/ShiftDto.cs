namespace DotNET.ShiftsLogger.Data.DTO;

public class ShiftDto
{
    public Guid Id { get; set; }
    public string Description { get; set; } = null!;
    public DateTime LogDate { get; set; }
    public TimeOnly ShiftStart { get; set; }
    public TimeOnly ShiftEnd { get; set; }
    public Guid WorkerId { get; set; }
    public string WorkerName { get; set; } = null!;
}