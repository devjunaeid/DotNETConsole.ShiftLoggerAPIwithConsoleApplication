using DotNET.ShiftsLogger.Data.DTO;
using DotNET.ShiftsLogger.Models;
using DotNET.ShiftsLogger.Services;
using Microsoft.AspNetCore.Mvc;

namespace DotNET.ShiftsLogger.Controllers;

[ApiController]
[Route("api/workers")]
public class WorkersController : ControllerBase
{
    private readonly IWorkerService _workerService;

    public WorkersController(IWorkerService workerService)
    {
        _workerService = workerService;
    }

    [HttpGet("{workerId}/shifts")]
    public ActionResult<List<ShiftDto>> GetShifts(Guid workerId)
    {
        return Ok(_workerService.GetShifts(workerId));
    }

    [HttpGet]
    public ActionResult<List<Worker>> GetWorkers()
    {
        return Ok(_workerService.GetWorkers());
    }

    [HttpPost]
    public ActionResult<Worker> CreateWorker(Worker worker)
    {
        return Ok(_workerService.CreateWorker(worker));
    }

    [HttpPut("{workerId}")]
    public ActionResult<Worker> UpdateWorker(Guid workerId, Worker worker)
    {
        return Ok(_workerService.UpdateWorker(workerId, worker));
    }

    [HttpDelete("{workerId}")]
    public ActionResult<string?> DeleteWorker(Guid workerId)
    {
        return Ok(_workerService.DeleteWorker(workerId));
    }
}