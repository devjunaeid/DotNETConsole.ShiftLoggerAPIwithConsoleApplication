using DotNET.ShiftsLogger.Data;
using DotNET.ShiftsLogger.Data.DTO;
using DotNET.ShiftsLogger.Models;
using Microsoft.EntityFrameworkCore;

namespace DotNET.ShiftsLogger.Services;

public interface IWorkerService
{
    public List<ShiftDto> GetShifts(Guid workerId);
    public List<Worker> GetWorkers();
    public Worker? GetWorker(Guid workerId);
    public Worker CreateWorker(Worker worker);
    public Worker? UpdateWorker(Guid workerId, Worker worker);
    public string? DeleteWorker(Guid workerId);
}

public class WorkerService : IWorkerService
{
    private readonly ShiftsLoggerDbContext _dbContext;

    public WorkerService(ShiftsLoggerDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public List<ShiftDto> GetShifts(Guid workerId)
    {
        return _dbContext.Shifts.Where(s => s.WorkerId == workerId).Include(s => s.Worker).Select(s => new ShiftDto
        {
            Id = s.Id,
            Description = s.Description,
            LogDate = s.LogDate,
            ShiftStart = s.ShiftStart,
            ShiftEnd = s.ShiftEnd,
            WorkerId = s.WorkerId,
            WorkerName = s.Worker.Name
        }).ToList();
    }

    public List<Worker> GetWorkers()
    {
        return _dbContext.Workers.ToList();
    }

    public Worker? GetWorker(Guid workerId)
    {
        return _dbContext.Workers.FirstOrDefault(w => w.Id == workerId);
    }

    public Worker CreateWorker(Worker worker)
    {
        var savedWorker = _dbContext.Workers.Add(worker);
        _dbContext.SaveChanges();
        return savedWorker.Entity;
    }

    public Worker? UpdateWorker(Guid workerId, Worker worker)
    {
        var targetWorker = _dbContext.Workers.FirstOrDefault(w => w.Id == workerId);
        if (targetWorker == null)
        {
            return null;
        }
        _dbContext.Entry(targetWorker).CurrentValues.SetValues(worker);
        _dbContext.SaveChanges();
        return worker;
    }

    public string? DeleteWorker(Guid workerId)
    {
        var targetWorker = _dbContext.Workers.FirstOrDefault(w => w.Id == workerId);
        if (targetWorker == null)
        {
            return null;
        }

        _dbContext.Remove(targetWorker);
        _dbContext.SaveChanges();
        return $"{targetWorker.Id} deleted!!";
    }
}