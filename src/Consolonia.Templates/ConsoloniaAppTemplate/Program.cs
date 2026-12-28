using Avalonia;
using Consolonia;

namespace ConsoloniaAppTemplate
{
    public static class Program
    {
        private static void Main(string[] args)
        {
            BuildAvaloniaApp()
                .UseAutoDetectedConsole()
                .StartWithConsoleLifetime(args);
        }

        // Setup shared by every head (console, browser); each head adds its own console.
        public static AppBuilder BuildAvaloniaApp()
        {
            return AppBuilder.Configure<App>()
                .UseConsolonia()
                .LogToException();
        }
    }
}