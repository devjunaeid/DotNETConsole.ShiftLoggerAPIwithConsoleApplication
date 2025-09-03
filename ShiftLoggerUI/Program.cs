using ShiftLoggerUI.Controllers;

namespace ShiftLoggerUI;

public class Program
{
    public static async Task Main(string[] args)
    {
        DotNetEnv.Env.TraversePath().Load();

        MainMenuController mainMenuController = new MainMenuController();

        await mainMenuController.MainMenu();
    }
}
