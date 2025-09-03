using DotNET.ShiftsLogger.Data;
using DotNET.ShiftsLogger.Data.DTO;
using DotNET.ShiftsLogger.Models;
using Microsoft.EntityFrameworkCore;

namespace DotNET.ShiftsLogger.Services;

public interface IShiftService
{
    public List<ShiftDto> GetShifts();
    public Shift? GetShift(Guid shiftId);
    public Shift CreateShift(ShiftCreateDto shift);
    public Shift? UpdateShift(Guid shiftId, Shift shift);
    public string? DeleteShift(Guid shiftId);
}

public class ShiftService : IShiftService
{
    private readonly ShiftsLoggerDbContext _dbContext;

    public ShiftService(ShiftsLoggerDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public List<ShiftDto> GetShifts()
    {
        var shift = _dbContext.Shifts.Include(e => e.Worker).Select(e => new ShiftDto
        {
            Id = e.Id,
            Description = e.Description,
            LogDate = e.LogDate,
            ShiftStart = e.ShiftStart,
            ShiftEnd = e.ShiftEnd,
            WorkerId = e.WorkerId,
            WorkerName = e.Worker.Name
        }).ToList();
        
        return shift;
    }

    public Shift? GetShift(Guid shiftId)
    {
        return _dbContext.Shifts.Find(shiftId);
    }

    public Shift CreateShift(ShiftCreateDto shift)
    {
        var savedShift = _dbContext.Shifts.Add(new Shift
        {
            Description = shift.Description,
            LogDate = shift.LogDate,
            ShiftStart = shift.ShiftStart,
            ShiftEnd = shift.ShiftEnd,
            WorkerId = shift.WorkerId,
        });
        _dbContext.SaveChanges();
        return savedShift.Entity;
    }

    public Shift? UpdateShift(Guid shiftId, Shift shift)
    {
        var targetShift = _dbContext.Shifts.Find(shiftId);
        if (targetShift == null)
        {
            return null;
        }
        _dbContext.Entry(targetShift).CurrentValues.SetValues(shift);
        _dbContext.SaveChanges();
        return targetShift;
    }

    public string? DeleteShift(Guid shiftId)
    {
        var targetShift = _dbContext.Shifts.FirstOrDefault(s => s.Id == shiftId);
        if (targetShift == null)
        {
            return null;
        }

        _dbContext.Remove(targetShift);
        _dbContext.SaveChanges();
        return $"{targetShift.Id} deleted!!";
    }
}