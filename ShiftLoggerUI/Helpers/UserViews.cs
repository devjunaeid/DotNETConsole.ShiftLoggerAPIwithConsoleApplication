using ShiftLoggerUI.DTO;
using Spectre.Console;
using ShiftLoggerUI.Enums;

namespace ShiftLoggerUI.Helpers;

public class UserViews
{
    public void ShowProjectInfo()
    {
        var appName = new FigletText("Shift Logger")
            .Color(Color.Cyan1)
            .Centered();
        AnsiConsole.Write(appName);
        AnsiConsole.Write(new Align(new Markup("-[orange3 italic] Log work hours...[/]"), HorizontalAlignment.Center, VerticalAlignment.Top));
    }
    
    public MainUi GetUiSelection()
    {
        MainUi choice = AnsiConsole.Prompt(new SelectionPrompt<MainUi>()
            .Title("Select [green]options from the menu.[/]?").AddChoices(new List<MainUi>((MainUi[])Enum.GetValues(typeof(MainUi)))));
        return choice;
    }

    public WorkerRecord SelectWorker(List<WorkerRecord> workers)
    {
        WorkerRecord choice = AnsiConsole.Prompt(new SelectionPrompt<WorkerRecord>()
            .Title("Select worker [green] from the menu.[/]?").AddChoices(workers));
        return choice;
    }
    
    public ShiftRecord SelectShift(List<ShiftRecord> shifts)
    {
        ShiftRecord choice = AnsiConsole.Prompt(new SelectionPrompt<ShiftRecord>()
            .Title("Select shift [green] from the menu.[/]?").AddChoices(shifts));
        return choice;
    }
    
    public void DisplayShifts(List<ShiftRecord>? shifts)
    {
        if (shifts == null || shifts.Count == 0)
        {
            AnsiConsole.Markup("[red]No shifts found.[/]");
            return;
        }
        var table = new Table();

        table.Border = TableBorder.Rounded;
        table.Title = new TableTitle("[bold yellow]Shift Schedule[/]");
        table.AddColumn("[bold]Date[/]");
        table.AddColumn("[bold]Worker[/]");
        table.AddColumn("[bold]Description[/]");
        table.AddColumn("[bold green]Shift Start[/]");
        table.AddColumn("[bold red]Shift End[/]");

        foreach (var shift in shifts)
        {
            table.AddRow(
                shift.LogDate.ToString("yyyy-MM-dd"),
                shift.WorkerName,
                shift.Description,
                shift.Start.ToString("HH:mm"),
                shift.End.ToString("HH:mm")
            );
        }

        AnsiConsole.Write(table);
    }
    
    public void DisplayWorkers(List<WorkerRecord>? workers)
    {
        if (workers == null || workers.Count == 0)
        {
            AnsiConsole.Markup("[red]No workers found.[/]");
            return;
        }
        var table = new Table();

        var counter = 1;
        table.Border = TableBorder.Rounded;
        table.Title = new TableTitle("[bold yellow]Workers[/]");
        table.AddColumn("[bold]Sl[/]");
        table.AddColumn("[bold]Name[/]");

        foreach (var worker in workers)
        {
            table.AddRow(
                counter.ToString(),
                worker.Name
            );
            counter++;
        }

        AnsiConsole.Write(table);
    }

    public bool ContinueInput(string? extraMessage = null)
    {
        if (extraMessage != null)
        {
            AnsiConsole.MarkupLineInterpolated($"\n[blue]{extraMessage}[/]");
        }

        AnsiConsole.MarkupLine("[green]Press ESC to continue...[/]");

        while (true)
        {
            var keyPressed = AnsiConsole.Console.Input.ReadKey(true);
            if (keyPressed is { Key: ConsoleKey.Escape })
            {
                return true;
            }
        }
    }
}