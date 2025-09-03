using System.Text.Json;
using ShiftLoggerUI.DTO;
using ShiftLoggerUI.Helpers;
using ShiftLoggerUI.Enums;
using Spectre.Console;

namespace ShiftLoggerUI.Controllers;

public class MainMenuController
{
    private static bool IsRunning { get; set; }
    private UserInputs _userInput = new UserInputs();
    private UserViews _userViews = new UserViews();
    private ShiftsController _shiftsController = new ShiftsController();
    private WorkersController _workersController = new WorkersController();

    public MainMenuController()
    {
        IsRunning = true;
    }

    public async Task MainMenu()
    {
        while (IsRunning)
        {
            var workers = await _workersController.GetWorkers();
            var allShifts = await _shiftsController.GetAllShifts();
            _userViews.ShowProjectInfo();
            var choice = _userViews.GetUiSelection();
            switch (choice)
            {
                case MainUi.AddShift:
                    if (workers is null || workers.Count == 0)
                    {
                        Console.WriteLine("No Workers Found. Add a worker to log shift information.");
                    }
                    else
                    {
                        WorkerRecord selectedWorker = _userViews.SelectWorker(workers);
                        var getShift = _userInput.NewShiftRecordInput(selectedWorker.Id);
                        var loggingRes = await _shiftsController.LogNewShift(getShift);
                        Console.WriteLine(loggingRes.IsSuccessStatusCode
                            ? $"Successfully added shift record: {getShift.description}"
                            : $"Failed to add shift record: {getShift.description}");
                    }
                    _userViews.ContinueInput();
                    Console.Clear();
                    break;
                case MainUi.ViewAllShifts:
                    _userViews.DisplayShifts(allShifts);
                    _userViews.ContinueInput();
                    Console.Clear();
                    break;
                case MainUi.AddWorker:
                    var getWorker = _userInput.NewWorkerRecordInput();
                    var createWorkerRes = await _workersController.SaveWorkerRecord(getWorker);
                    Console.WriteLine(createWorkerRes.IsSuccessStatusCode
                        ? $"Successfully created new worker record: {getWorker.Name}"
                        : $"Failed to create new worker record: {getWorker.Name}");
                    _userViews.ContinueInput();
                    Console.Clear();
                    break;
                case MainUi.ViewAllWorkers:
                    _userViews.DisplayWorkers(workers);
                    _userViews.ContinueInput();
                    Console.Clear();
                    break;
                case MainUi.ViewWorkerShifts:
                    if (workers is null || workers.Count == 0)
                    {
                        Console.WriteLine("No Workers Found. Add a worker to View shift information.");
                    }
                    else
                    {
                        WorkerRecord selectedWorker = _userViews.SelectWorker(workers);
                        var workerShifts = await _workersController.GetWorkersShiftRecords(selectedWorker.Id);
                        _userViews.DisplayShifts(workerShifts);
                    }
                    _userViews.ContinueInput();
                    Console.Clear();
                    break;
                case MainUi.DeleteWorker:
                    if (workers is null || workers.Count == 0)
                    {
                        Console.WriteLine("No Workers Found to delete.");
                    }
                    else
                    {
                        WorkerRecord selectedWorker = _userViews.SelectWorker(workers);
                        var res = await _workersController.DeleteWorker(selectedWorker.Id);
                        Console.WriteLine(res.IsSuccessStatusCode
                            ? $"Successfully deleted worker record: {selectedWorker.Name}"
                            : $"Failed to delete worker record: {selectedWorker.Name}");
                    }
                    _userViews.ContinueInput();
                    break;
                case MainUi.DeleteShift:
                    if (allShifts is null || allShifts.Count == 0)
                    {
                        Console.WriteLine("No Shifts Found to delete.");
                    }
                    else
                    {
                        ShiftRecord selectedShift = _userViews.SelectShift(allShifts);
                        var res = await _shiftsController.DeleteShifts(selectedShift.Id);
                        Console.WriteLine(res.IsSuccessStatusCode
                            ? $"Successfully deleted shift record: {selectedShift.Description}"
                            : $"Failed to delete shift record: {selectedShift.Description}");
                    }
                    _userViews.ContinueInput();
                    break;
                case MainUi.Exit:
                    IsRunning = false;
                    Console.Clear();
                    break;
            }
        }
    }
}