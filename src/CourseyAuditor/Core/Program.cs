using CourseyAuditor.CourseyAuditor.Cli;
using Spectre.Console;
using Spectre.Console.Cli;

namespace CourseyAuditor.CourseyAuditor.Core;

public class Program {
    private static int Main(string[] args) {
        AnsiConsole.MarkupLine("[green]Welcome to CourseyAuditor![/]");

        var app = new CommandApp();
        app.Configure(config => {
            config.AddCommand<AuditCommand>("audit")
                .WithDescription("Run a website audit");
        });

        return app.Run(args);
    }
}