namespace DotNET.ShiftsLogger.Data.DTO;

public class ShiftCreateDto
{
    public Guid Id { get; set; }
    public string Description { get; set; } = null!;
    public DateTime LogDate { get; set; }
    public TimeOnly ShiftStart { get; set; }
    public TimeOnly ShiftEnd { get; set; }
    public Guid WorkerId { get; set; }
}