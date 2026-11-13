using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace JsonDiff.Web.Tests;

public sealed class DiffApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public DiffApiTests(WebApplicationFactory<Program> factory) => _factory = factory;

    private HttpClient Client() => _factory.CreateClient();

    [Fact]
    public async Task Index_serves_the_studio_page()
    {
        var res = await Client().GetAsync("/");
        res.EnsureSuccessStatusCode();
        Assert.Equal("text/html; charset=utf-8", res.Content.Headers.ContentType!.ToString());

        var html = await res.Content.ReadAsStringAsync();
        Assert.Contains("JSON", html);
        Assert.Contains("Studio", html);
        Assert.Contains("/api/diff", html);
    }

    [Fact]
    public async Task Healthz_returns_ok()
    {
        var res = await Client().GetAsync("/healthz");
        res.EnsureSuccessStatusCode();
        Assert.Equal("ok", await res.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Diff_reports_added_removed_and_changed()
    {
        var res = await Client().PostAsJsonAsync("/api/diff", new
        {
            left = """{"a": 1, "b": 2, "c": 3}""",
            right = """{"a": 1, "b": 20, "d": 4}""",
            ignoreArrayOrder = false,
        });

        res.EnsureSuccessStatusCode();
        var body = await res.Content.ReadFromJsonAsync<JsonElement>();

        Assert.False(body.GetProperty("identical").GetBoolean());
        var stats = body.GetProperty("stats");
        Assert.Equal(1, stats.GetProperty("added").GetInt32());    // d
        Assert.Equal(1, stats.GetProperty("removed").GetInt32());  // c
        Assert.Equal(1, stats.GetProperty("changed").GetInt32());  // b
        Assert.Equal(3, stats.GetProperty("total").GetInt32());

        var changes = body.GetProperty("changes");
        Assert.Equal(3, changes.GetArrayLength());
    }

    [Fact]
    public async Task Diff_reports_identical_documents()
    {
        var res = await Client().PostAsJsonAsync("/api/diff", new
        {
            left = """{"x": [1, 2, 3], "y": "same"}""",
            right = """{"x": [1, 2, 3], "y": "same"}""",
        });

        res.EnsureSuccessStatusCode();
        var body = await res.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(body.GetProperty("identical").GetBoolean());
        Assert.Equal(0, body.GetProperty("stats").GetProperty("total").GetInt32());
        Assert.Equal(0, body.GetProperty("changes").GetArrayLength());
    }

    [Fact]
    public async Task Diff_change_carries_old_and_new_values_and_path()
    {
        var res = await Client().PostAsJsonAsync("/api/diff", new
        {
            left = """{"user": {"age": 36}}""",
            right = """{"user": {"age": 37}}""",
        });

        res.EnsureSuccessStatusCode();
        var body = await res.Content.ReadFromJsonAsync<JsonElement>();
        var change = body.GetProperty("changes")[0];

        Assert.Equal("changed", change.GetProperty("kind").GetString());
        Assert.Equal("/user/age", change.GetProperty("path").GetString());
        Assert.Equal("36", change.GetProperty("oldValue").GetString());
        Assert.Equal("37", change.GetProperty("newValue").GetString());
    }

    [Fact]
    public async Task Diff_honours_ignore_array_order()
    {
        var left = """{"tags": ["a", "b"]}""";
        var right = """{"tags": ["b", "a"]}""";

        var ordered = await Client().PostAsJsonAsync("/api/diff", new { left, right, ignoreArrayOrder = false });
        var orderedBody = await ordered.Content.ReadFromJsonAsync<JsonElement>();
        Assert.False(orderedBody.GetProperty("identical").GetBoolean());

        var unordered = await Client().PostAsJsonAsync("/api/diff", new { left, right, ignoreArrayOrder = true });
        var unorderedBody = await unordered.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(unorderedBody.GetProperty("identical").GetBoolean());
    }

    [Fact]
    public async Task Diff_rejects_invalid_json_with_400()
    {
        var res = await Client().PostAsJsonAsync("/api/diff", new
        {
            left = "{not valid json",
            right = "{}",
        });

        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
        var body = await res.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Contains("Invalid JSON", body.GetProperty("error").GetString());
    }

    [Fact]
    public async Task Diff_rejects_empty_input_with_400()
    {
        var res = await Client().PostAsJsonAsync("/api/diff", new { left = "", right = "" });
        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
        var body = await res.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Contains("both sides", body.GetProperty("error").GetString());
    }

    [Fact]
    public async Task Diff_changes_are_ordered_by_kind_then_path()
    {
        var res = await Client().PostAsJsonAsync("/api/diff", new
        {
            left = """{"keep": 1, "drop": 2, "mod": 3}""",
            right = """{"keep": 1, "mod": 30, "new": 4}""",
        });

        res.EnsureSuccessStatusCode();
        var body = await res.Content.ReadFromJsonAsync<JsonElement>();
        var kinds = body.GetProperty("changes").EnumerateArray()
            .Select(c => c.GetProperty("kind").GetString())
            .ToList();

        // ChangeKind order is Added, Removed, Changed.
        Assert.Equal(new[] { "added", "removed", "changed" }, kinds);
    }
}
