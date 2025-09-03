using ShiftLoggerUI.DTO;
using Spectre.Console;

namespace ShiftLoggerUI.Helpers;

public class UserInputs
{
    public ShiftCreateRecord NewShiftRecordInput(Guid workerId)
    {
        var description = AnsiConsole.Prompt(
            new TextPrompt<string>("Enter [green]description[/]:")
                .Validate(input =>
                    string.IsNullOrWhiteSpace(input)
                        ? ValidationResult.Error("[red]Description is required[/]")
                        : ValidationResult.Success()));

        var logDate = AnsiConsole.Prompt(
            new TextPrompt<DateTime>("Enter [green]log date[/] (yyyy-MM-dd):")
                .PromptStyle("blue")
                .DefaultValue(DateTime.Today)  
                .Validate(date =>
                    date >= DateTime.Today
                        ? ValidationResult.Success()
                        : ValidationResult.Error("[red]Date can not be in the past!![/]")));

        var start = AnsiConsole.Prompt(
            new TextPrompt<TimeOnly>("Enter [green]shift start[/] (HH:mm):")
                .PromptStyle("blue"));

        var end = AnsiConsole.Prompt(
            new TextPrompt<TimeOnly>("Enter [green]shift end[/] (HH:mm):")
                .PromptStyle("blue")
                .Validate(t => t > start
                    ? ValidationResult.Success()
                    : ValidationResult.Error("[red]End time must be after start time[/]")));
        
        return new ShiftCreateRecord(description, logDate, start, end, workerId);
    }

    public WorkerRecord NewWorkerRecordInput()
    {
        var name = AnsiConsole.Prompt(
            new TextPrompt<string>("Enter [green]worker name[/]:")
                .PromptStyle("blue")
                .Validate(input =>
                    string.IsNullOrWhiteSpace(input)
                        ? ValidationResult.Error("[red]Name is required[/]")
                        : ValidationResult.Success()));
        return new WorkerRecord(name);
    }
}