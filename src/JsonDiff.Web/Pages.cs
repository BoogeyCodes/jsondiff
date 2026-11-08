using System.Net;
using System.Text;
using System.Text.Json;

namespace JsonDiff.Web;

/// <summary>Renders the single studio page. HTML lives in C# so the app needs no static-file root.</summary>
public static class Pages
{
    public static string Index()
    {
        var first = Samples.All[0];
        var defaultLeft = WebUtility.HtmlEncode(first.Left);
        var defaultRight = WebUtility.HtmlEncode(first.Right);

        var options = new StringBuilder();
        foreach (var sample in Samples.All)
        {
            options.Append($"<option value=\"{WebUtility.HtmlEncode(sample.Id)}\">{WebUtility.HtmlEncode(sample.Label)}</option>");
        }

        var samplesMap = Samples.All.ToDictionary(
            s => s.Id,
            s => new { left = s.Left, right = s.Right });
        var samplesJson = JsonSerializer.Serialize(samplesMap);

        return """
        <!doctype html>
        <html lang="en">
        <head>
        <meta charset="utf-8" />
        <meta name="viewport" content="width=device-width, initial-scale=1" />
        <title>JSONDiff Studio</title>
        <style>
          :root {
            --bg: #0e1117; --panel: #161b22; --panel2: #1c232d; --line: #2a313c;
            --ink: #e6edf3; --muted: #93a1b0; --accent: #58b2dc;
            --add: #3fb950; --add-bg: #10361c; --rem: #f85149; --rem-bg: #3c1618;
            --chg: #d29922; --chg-bg: #3a2d10; --mono: ui-monospace, "SFMono-Regular", Menlo, Consolas, monospace;
          }
          * { box-sizing: border-box; }
          body {
            margin: 0; background: var(--bg); color: var(--ink);
            font: 15px/1.5 -apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, Helvetica, Arial, sans-serif;
          }
          header { padding: 28px 16px 10px; max-width: 1180px; margin: 0 auto; }
          h1 { margin: 0; font-size: 26px; letter-spacing: -0.4px; }
          h1 span { color: var(--accent); }
          .tag { color: var(--muted); margin: 6px 0 0; font-size: 14px; }
          main { max-width: 1180px; margin: 0 auto; padding: 8px 16px 60px; }
          .controls {
            display: flex; flex-wrap: wrap; gap: 10px; align-items: center;
            background: var(--panel); border: 1px solid var(--line); border-radius: 12px;
            padding: 12px; margin: 14px 0;
          }
          .controls label { color: var(--muted); font-size: 13px; }
          select, button {
            font: inherit; color: var(--ink); background: var(--panel2);
            border: 1px solid var(--line); border-radius: 8px; padding: 8px 12px; cursor: pointer;
          }
          select:hover, button:hover { border-color: var(--accent); }
          button.primary { background: var(--accent); color: #04161f; border-color: var(--accent); font-weight: 650; }
          .check { display: inline-flex; align-items: center; gap: 7px; color: var(--muted); cursor: pointer; }
          .check input { accent-color: var(--accent); width: 15px; height: 15px; }
          .spacer { flex: 1; }
          .editors { display: grid; grid-template-columns: 1fr 1fr; gap: 14px; }
          .editor { display: flex; flex-direction: column; }
          .editor h2 {
            font-size: 12px; text-transform: uppercase; letter-spacing: 1px; color: var(--muted);
            margin: 0 0 6px; font-weight: 650;
          }
          textarea {
            width: 100%; min-height: 300px; resize: vertical; tab-size: 2;
            background: var(--panel); color: var(--ink); border: 1px solid var(--line);
            border-radius: 12px; padding: 14px; font-family: var(--mono); font-size: 13px; line-height: 1.55;
          }
          textarea:focus { outline: none; border-color: var(--accent); }
          .error {
            display: none; margin: 14px 0; padding: 12px 14px; border-radius: 10px;
            background: var(--rem-bg); border: 1px solid var(--rem); color: #ffb4b0; font-family: var(--mono); font-size: 13px;
          }
          .tiles { display: grid; grid-template-columns: repeat(4, 1fr); gap: 12px; margin: 18px 0 10px; }
          .tile { background: var(--panel); border: 1px solid var(--line); border-radius: 12px; padding: 14px 16px; }
          .tile .n { font-size: 30px; font-weight: 700; line-height: 1; }
          .tile .k { color: var(--muted); font-size: 12px; text-transform: uppercase; letter-spacing: 1px; margin-top: 8px; }
          .tile.add .n { color: var(--add); } .tile.rem .n { color: var(--rem); } .tile.chg .n { color: var(--chg); }
          .bar { display: flex; height: 12px; border-radius: 6px; overflow: hidden; background: var(--panel2); margin: 6px 0 20px; border: 1px solid var(--line); }
          .bar i { display: block; height: 100%; }
          .bar .s-add { background: var(--add); } .bar .s-rem { background: var(--rem); } .bar .s-chg { background: var(--chg); }
          .identical {
            margin: 20px 0; padding: 18px; border-radius: 12px; text-align: center;
            background: var(--add-bg); border: 1px solid var(--add); color: #86efac; font-weight: 600;
          }
          .group { margin: 18px 0; }
          .group h3 { font-size: 13px; text-transform: uppercase; letter-spacing: 1px; margin: 0 0 8px; color: var(--muted); }
          .rows { display: flex; flex-direction: column; gap: 6px; }
          .row {
            display: grid; grid-template-columns: 22px 1fr; gap: 10px; align-items: start;
            background: var(--panel); border: 1px solid var(--line); border-left-width: 3px;
            border-radius: 9px; padding: 9px 12px;
          }
          .row.add { border-left-color: var(--add); } .row.rem { border-left-color: var(--rem); } .row.chg { border-left-color: var(--chg); }
          .row .glyph { font-family: var(--mono); font-weight: 700; text-align: center; }
          .row.add .glyph { color: var(--add); } .row.rem .glyph { color: var(--rem); } .row.chg .glyph { color: var(--chg); }
          .path { font-family: var(--mono); font-size: 13px; color: var(--ink); word-break: break-all; }
          .vals { margin-top: 4px; font-family: var(--mono); font-size: 12.5px; display: flex; flex-wrap: wrap; gap: 6px; align-items: center; }
          .chip { padding: 2px 8px; border-radius: 6px; max-width: 100%; overflow-wrap: anywhere; }
          .chip.old { background: var(--rem-bg); color: #ffb4b0; }
          .chip.new { background: var(--add-bg); color: #86efac; }
          .arrow { color: var(--muted); }
          .hint { color: var(--muted); font-size: 13px; }
          footer { max-width: 1180px; margin: 0 auto; padding: 0 16px 50px; color: var(--muted); font-size: 13px; }
          footer code { font-family: var(--mono); background: var(--panel2); padding: 2px 6px; border-radius: 5px; }
          @media (max-width: 760px) {
            .editors { grid-template-columns: 1fr; }
            .tiles { grid-template-columns: repeat(2, 1fr); }
          }
        </style>
        </head>
        <body>
        <header>
          <h1>JSON<span>Diff</span> Studio</h1>
          <p class="tag">Structurally compare two JSON documents &mdash; every added, removed and changed value, located by path.</p>
        </header>
        <main>
          <div class="controls">
            <label for="preset">Example</label>
            <select id="preset">{{presetOptions}}</select>
            <label class="check"><input type="checkbox" id="ignoreOrder" /> Ignore array order</label>
            <span class="spacer"></span>
            <button id="swap" title="Swap the two sides">&#8646; Swap</button>
            <button class="primary" id="compare">Compare</button>
          </div>

          <div class="editors">
            <div class="editor">
              <h2>Left &mdash; original</h2>
              <textarea id="left" spellcheck="false">{{defaultLeft}}</textarea>
            </div>
            <div class="editor">
              <h2>Right &mdash; updated</h2>
              <textarea id="right" spellcheck="false">{{defaultRight}}</textarea>
            </div>
          </div>

          <div class="error" id="error"></div>
          <div id="results"></div>
        </main>
        <footer>
          Powered by the same engine as the <code>jsondiff</code> CLI. Scriptable API:
          <code>POST /api/diff</code> with <code>{ left, right, ignoreArrayOrder }</code>.
        </footer>

        <script>
          const SAMPLES = {{samplesJson}};
          const $ = (id) => document.getElementById(id);
          const esc = (s) => String(s).replace(/[&<>]/g, (c) => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;' }[c]));

          $('preset').addEventListener('change', (e) => {
            const s = SAMPLES[e.target.value];
            if (s) { $('left').value = s.left.trim(); $('right').value = s.right.trim(); compare(); }
          });
          $('swap').addEventListener('click', () => {
            const l = $('left').value; $('left').value = $('right').value; $('right').value = l; compare();
          });
          $('compare').addEventListener('click', compare);

          function showError(msg) {
            const el = $('error'); el.textContent = msg; el.style.display = 'block'; $('results').innerHTML = '';
          }

          async function compare() {
            $('error').style.display = 'none';
            let data;
            try {
              const res = await fetch('/api/diff', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({
                  left: $('left').value,
                  right: $('right').value,
                  ignoreArrayOrder: $('ignoreOrder').checked,
                }),
              });
              data = await res.json();
              if (!res.ok) { showError(data.error || 'Comparison failed.'); return; }
            } catch (err) {
              showError('Could not reach the server: ' + err.message); return;
            }
            render(data);
          }

          function render(data) {
            const r = $('results');
            if (data.identical) {
              r.innerHTML = '<div class="identical">&#10003; The two documents are structurally identical.</div>';
              return;
            }
            const st = data.stats;
            const pct = (n) => st.total ? (n / st.total * 100) : 0;
            let html = '<div class="tiles">'
              + tile('', st.total, 'Total changes')
              + tile('add', st.added, 'Added')
              + tile('rem', st.removed, 'Removed')
              + tile('chg', st.changed, 'Changed')
              + '</div>';
            html += '<div class="bar">'
              + '<i class="s-add" style="width:' + pct(st.added) + '%"></i>'
              + '<i class="s-rem" style="width:' + pct(st.removed) + '%"></i>'
              + '<i class="s-chg" style="width:' + pct(st.changed) + '%"></i>'
              + '</div>';

            html += group('Added', 'add', data.changes.filter((c) => c.kind === 'added'));
            html += group('Removed', 'rem', data.changes.filter((c) => c.kind === 'removed'));
            html += group('Changed', 'chg', data.changes.filter((c) => c.kind === 'changed'));
            r.innerHTML = html;
          }

          function tile(cls, n, k) {
            return '<div class="tile ' + cls + '"><div class="n">' + n + '</div><div class="k">' + k + '</div></div>';
          }

          function group(title, cls, items) {
            if (!items.length) return '';
            const glyph = cls === 'add' ? '+' : cls === 'rem' ? '−' : '~';
            let rows = '';
            for (const c of items) {
              let vals = '';
              if (cls === 'add') vals = '<span class="chip new">' + esc(c.newValue) + '</span>';
              else if (cls === 'rem') vals = '<span class="chip old">' + esc(c.oldValue) + '</span>';
              else vals = '<span class="chip old">' + esc(c.oldValue) + '</span><span class="arrow">&rarr;</span><span class="chip new">' + esc(c.newValue) + '</span>';
              rows += '<div class="row ' + cls + '"><div class="glyph">' + glyph + '</div>'
                + '<div><div class="path">' + esc(c.path) + '</div><div class="vals">' + vals + '</div></div></div>';
            }
            return '<div class="group"><h3>' + title + ' (' + items.length + ')</h3><div class="rows">' + rows + '</div></div>';
          }

          compare();
        </script>
        </body>
        </html>
        """
        .Replace("{{presetOptions}}", options.ToString())
        .Replace("{{defaultLeft}}", defaultLeft)
        .Replace("{{defaultRight}}", defaultRight)
        .Replace("{{samplesJson}}", samplesJson);
    }
}
