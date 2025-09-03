using DotNET.ShiftsLogger.Data.DTO;
using DotNET.ShiftsLogger.Models;
using DotNET.ShiftsLogger.Services;
using Microsoft.AspNetCore.Mvc;

namespace DotNET.ShiftsLogger.Controllers;

[ApiController]
[Route("api/shifts")]
public class ShiftsController : Controller
{
    private readonly IShiftService _shiftService;

    public ShiftsController(IShiftService shiftService)
    {
        _shiftService = shiftService;
    }

    [HttpGet]
    public ActionResult<List<ShiftDto>> GetShifts()
    {
        return Ok(_shiftService.GetShifts());
    }

    [HttpGet("{shiftId}")]
    public ActionResult<ShiftDto> GetShift(Guid shiftId)
    {
        return Ok(_shiftService.GetShift(shiftId));
    }

    [HttpPost]
    public ActionResult<Shift> AddShift(ShiftCreateDto shift)
    {
        return Ok(_shiftService.CreateShift(shift));
    }

    [HttpPut("{shiftId}")]
    public ActionResult<Shift> UpdateShift(Guid shiftId, Shift shift)
    {
        return Ok(_shiftService.UpdateShift(shiftId, shift));
    }

    [HttpDelete("{shiftId}")]
    public ActionResult DeleteShift(Guid shiftId)
    {
        return Ok(_shiftService.DeleteShift(shiftId));
    }
}