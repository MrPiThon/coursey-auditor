using Spectre.Console.Cli;
using ValidationResult = Spectre.Console.ValidationResult;

namespace CourseyAuditor.CourseyAuditor.Cli;

public sealed class AuditCommandSettings : CommandSettings {
    [CommandArgument(0, "<url>")] public string Url { get; set; } = "";
    [CommandOption("--depth <N>")] public int Depth { get; init; } = 2;
    [CommandOption("--max-pages <N>")] public int MaxPages { get; init; } = 50;

    public override ValidationResult Validate() {
        var errors = new List<string>();

        if (!Uri.TryCreate(Url, UriKind.Absolute, out var uri) ||
            (uri.Scheme != "http" && uri.Scheme != "https"))
            errors.Add("Url must be an absolute http/https URL.");

        // TODO: Config values for Depth, instead of hard coded 10.
        if (Depth is < 0 or > 10) errors.Add("Depth must be between 1 and 10.");

        // TODO: Config values for MaxPages, instead of hard coded 5,000.
        if (MaxPages is < 0 or > 5000) errors.Add("Max Pages must be between 1 and 5,000");

        return errors.Count == 0
            ? ValidationResult.Success()
            : ValidationResult.Error(string.Join(Environment.NewLine, errors));
    }
}