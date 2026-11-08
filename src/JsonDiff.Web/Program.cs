using System.Text.Json;
using JsonDiff.Core;
using JsonDiff.Web;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// The studio page. HTML is rendered in C# so the app is self-contained (no static-file root).
app.MapGet("/", () => Results.Content(Pages.Index(), "text/html; charset=utf-8"));

// Liveness probe.
app.MapGet("/healthz", () => Results.Text("ok"));

// The compute endpoint. Shared by the page (fetch) and anyone scripting against the API.
app.MapPost("/api/diff", (DiffRequest request) =>
{
    var left = request.Left ?? string.Empty;
    var right = request.Right ?? string.Empty;

    if (string.IsNullOrWhiteSpace(left) || string.IsNullOrWhiteSpace(right))
    {
        return Results.BadRequest(new ApiError("Provide JSON on both sides to compare."));
    }

    IReadOnlyList<Change> changes;
    try
    {
        var options = new JsonDiffOptions { IgnoreArrayOrder = request.IgnoreArrayOrder };
        changes = JsonComparer.Compare(left, right, options);
    }
    catch (JsonException ex)
    {
        return Results.BadRequest(new ApiError($"Invalid JSON: {ex.Message}"));
    }

    var stats = DiffReport.Summarize(changes);
    var payload = new DiffResponse(
        Identical: changes.Count == 0,
        Stats: new StatsDto(stats.Added, stats.Removed, stats.Changed, stats.Total),
        Changes: changes
            .OrderBy(c => c.Kind)
            .ThenBy(c => c.Path, StringComparer.Ordinal)
            .Select(c => new ChangeDto(c.Kind.ToString().ToLowerInvariant(), c.Path, c.OldValue, c.NewValue))
            .ToList());

    return Results.Json(payload);
});

app.Run();

namespace JsonDiff.Web
{
    /// <summary>Request body for <c>POST /api/diff</c>.</summary>
    public sealed record DiffRequest(string? Left, string? Right, bool IgnoreArrayOrder = false);

    public sealed record StatsDto(int Added, int Removed, int Changed, int Total);

    public sealed record ChangeDto(string Kind, string Path, string? OldValue, string? NewValue);

    public sealed record DiffResponse(bool Identical, StatsDto Stats, IReadOnlyList<ChangeDto> Changes);

    public sealed record ApiError(string Error);
}

// Exposed so the integration-test project can drive the app with WebApplicationFactory.
public partial class Program;
