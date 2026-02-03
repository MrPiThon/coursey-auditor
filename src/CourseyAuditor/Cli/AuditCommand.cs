using AngleSharp.Html.Parser;
using Spectre.Console;
using Spectre.Console.Cli;

namespace CourseyAuditor.CourseyAuditor.Cli;

public sealed class AuditCommand : AsyncCommand<AuditCommandSettings> {
    public override async Task<int> ExecuteAsync(CommandContext context, AuditCommandSettings settings,
        CancellationToken cancellationToken) {
        using var http = new HttpClient();

        var html = await http.GetStringAsync(settings.Url, cancellationToken);
        var parser = new HtmlParser();
        var document = await parser.ParseDocumentAsync(html, cancellationToken);

        var title = document.Title?.Trim();
        var description = document.QuerySelector("h1")?.TextContent?.Trim();
        var fallback = new Uri(settings.Url).Host;

        AnsiConsole.MarkupLine($"[green]Website:[/] {(string.IsNullOrEmpty(title) ? fallback : title)}");
        AnsiConsole.MarkupLine($"[grey]{(string.IsNullOrEmpty(description) ? "N/A" : description)}[/]");

        return 0;
    }
}