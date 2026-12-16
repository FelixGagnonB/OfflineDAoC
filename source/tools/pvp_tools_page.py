"""Writes docs/PVP-8V8-TOOLS.html: every 8v8 tool in one table (tool, what it is for, an example).

    python pvp_tools_page.py            writes the page
    python pvp_tools_page.py --check    says whether a tool file is missing from the list below, writes nothing

The table is the list TOOLS in this file: a new tool gets one line there (and its section in
docs/PVP-8V8-TOOLS.md, which says more). The page needs nothing but a browser: double-click it.
"""
import glob
import html
import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.join(HERE, "..", "..", "docs", "PVP-8V8-TOOLS.html")

# (section, safe while the owner plays, [(tool, what it is for, example), ...])
TOOLS = [
    ("They read an evening's recording", True, [
        ("review_my_fights.cmd", "Your fights as pages in the browser: pick one, play it from above, read what happened.", "double-click it, or: review_my_fights.cmd --scrim"),
        ("pvp_fights_page.py", "What the line above runs; also for one recording or for a team of bots.", 'python pvp_fights_page.py <rec> --team "<guild>" --open'),
        ("pvp_myfights.py", "Your fights in text: a line each, or one in full (damage, healing, deaths, orders, calls).", "python pvp_myfights.py <rec> last"),
        ("pvp_group.py", "How each group held together, fight by fight: spread, out of heal reach, fell back, orders.", 'python pvp_group.py <rec> "<guild>"'),
        ("pvp_kinds.py", "What each kind of guild did, one line a kind, to see whether they play differently.", "python pvp_kinds.py <rec>"),
        ("pvp_prime.py", "The evening as a whole: each team's fights, kills, wipes, the draws for adding, chat.", "python pvp_prime.py <rec>"),
        ("pvp_roam.py", "The events and fights in order; a page to play the zone back; each two-team fight cut out as a match.", "python pvp_roam.py <rec> --html\npython pvp_roam.py <rec> --cut"),
        ("pvp_fight_draw.py", "A picture of one team's fight: where it stood and moved, and who was near.", 'python pvp_fight_draw.py <rec> "<guild>" 600 720 fight.png'),
        ("pvp_behind_driver.py", "How evenly the companion that drives ran, and how you followed.", "python pvp_behind_driver.py <rec>"),
        ("pvp_driver_turns.py", "How often your driver turned back from a fight, whether that fight was on its road, and how often it walked the same leg again.", "python pvp_driver_turns.py <rec>\npython pvp_driver_turns.py <rec> --each"),
        ("pvp_lines.py", "Any lines of a recording, picked and counted: for a question no other tool answers.", "python pvp_lines.py <rec>\npython pvp_lines.py <rec> cast n=<bot> --count spell\npython pvp_lines.py <rec> hit d=<you> --sum dmg --count a"),
        ("pvp_stuck.py", "Bots that travelled far slower than their group with nothing holding them. None is the healthy answer.", "python pvp_stuck.py <rec>"),
        ("pvp_reach.py", "Whether a group's called target was in reach of those who would attack it.", "python pvp_reach.py <rec>"),
        ("pvp_cures.py", "Whether cures reached a member that had the thing, and how each nearsight on a healer or caster ended (yours too).", "python pvp_cures.py <rec>\npython pvp_cures.py <folder of recordings> --each"),
    ]),
    ("They read a match (a lane fight, or a fight cut out of an evening)", True, [
        ("pvp_review.py", "One match as text, second by second.", "python pvp_review.py cuts\\<match>.jsonl --from 20 --to 60"),
        ("pvp_replay.py", "One match drawn from above, as a row of pictures.", "python pvp_replay.py cuts\\<match>.jsonl"),
        ("pvp_sessions.py", "A page listing your Practice and Real fights in the lane, each with its replay.", "python pvp_sessions.py"),
        ("pvp_referee.py", "Where every bot's time went, and whether a group did what a competent group does.", "python pvp_referee.py cuts"),
        ("pvp_insight.py", "A batch of matches read as a coach would watch them.", "python pvp_insight.py cuts"),
        ("pvp_analyze.py", "A batch of matches as a report of numbers.", "python pvp_analyze.py cuts --json out.json"),
        ("pvp_report.py", "The long report on a batch, as a page of text.", "python pvp_report.py <folder> --batch <prefix> --out report.md"),
        ("pvp_versus.py", "What one set of weights did against another, team by team, in a comparison batch.", "python pvp_versus.py <folder> --batch <prefix>"),
        ("pvp_count_focus.py", "How well a group's damage follows its own kill call.", "python pvp_count_focus.py <label> <files>"),
        ("pvp_count_ready.py", "What each realm's members start a fight with, and how long buffing took.", "python pvp_count_ready.py <files>"),
        ("pvp_count_roam.py", "How two roaming groups came upon each other: who knew first, from where, how spread.", "python pvp_count_roam.py <files>"),
    ]),
    ("They start a server or fights of bots", False, [
        ("scrim_test.py", "The check before a build goes to your game: build, unit tests, install on the copy, an evening of bots.", "python scrim_test.py --minutes 15"),
        ("scrim_server.py", "Start, stop and check the copy's server without its launcher.", "python scrim_server.py status"),
        ("deploy_scrim.ps1", "Installs a build with a backup, and puts a backup back. In source\\server\\tools.", ".\\deploy_scrim.ps1            (shows what would change)\n.\\deploy_scrim.ps1 -Rollback <backup folder>"),
        ("pvp_batch.py", "Series of matches side by side, unattended, with a report.", "python pvp_batch.py Pairs=alb-main:mid-main"),
        ("pvp_night.py", "A night of batches one after another, then the insight report.", "python pvp_night.py Varied=3 Plain=1"),
        ("pvp_watch.py", "Starts matches on a running copy, to watch them in the game.", "python pvp_watch.py Pairs=alb-main:mid-main\npython pvp_watch.py stop"),
        ("pvp_gate.py", "Plays a fixed set of matches and checks them against a baseline. Not used since tuning was parked.", "python pvp_gate.py <folder> --batch <prefix>"),
        ("pvp_test_calls.py", "One match in which a bot makes a player's calls, to see what the group does on them.", "python pvp_test_calls.py alb-main mid-main"),
        ("pvp_request.py", "Sends one command to the 8v8 of a running server and prints the answer. Some commands act: the copy only.", "python pvp_request.py D:\\OfflineDAoC-scrim\\runtime ping"),
    ]),
    ("Maps", True, [
        ("pvp_map_draw.py", "Draws a zone's points, legs and starts, or where each team went, on the client's own map.", "python pvp_map_draw.py <client app folder> maps.json <zone> out.png <rec>"),
        ("pvp_map_points.py", "Finds points to walk between in a frontier zone. Asks a running server.", "python pvp_map_points.py <game runtime> <region> <min x> <min y> <size> <start>"),
        ("pvp_map_pick.py", "Proposes a roam map for a zone: points, legs, where each realm comes in. Asks a running server.", "python pvp_map_pick.py <game runtime> <zone id> out.json"),
        ("pvp_map_more.py", "More points and legs for a zone that has a map; --write puts them into the code.", "python pvp_map_more.py emain"),
        ("pvp_leg_water.py", "Which legs of the maps run through water. Asks a running server.", "python pvp_leg_water.py --game D:\\OfflineDAoC-scrim"),
    ]),
    ("Realm abilities and settings", True, [
        ("pvp_ra_check.py", "Checks your realm ability lists against the server; changes nothing.", "python pvp_ra_check.py <progressions.md>"),
        ("pvp_ra_orders.py", "Puts your lists into the code and writes the page that shows them.", "python pvp_ra_orders.py <progressions.md>"),
        ("pvp_ra_menu.py", "Writes the page of what each class may train.", "python pvp_ra_menu.py ..\\..\\docs\\PVP-8V8-REALM-ABILITY-MENU.md"),
        ("pvp_weights_doc.py", "Writes the settings page from the code; checks a settings file as the server would read it.", 'python pvp_weights_doc.py --file "D:\\OfflineDAoC\\runtime\\server\\pvp-weights.json"'),
        ("pvp_tools_page.py", "Writes this page.", "python pvp_tools_page.py"),
    ]),
]

STYLE = """
:root { --bg:#fbfaf7; --fg:#1f2328; --soft:#5b636d; --line:#dcd8cf; --head:#efece4; --code:#f1eee6; --ok:#2b6a3d; --no:#a3341f; }
@media (prefers-color-scheme: dark) {
  :root { --bg:#17191c; --fg:#e4e2dc; --soft:#a1a7b0; --line:#34383e; --head:#22262b; --code:#22262b; --ok:#7fc494; --no:#f08a72; }
}
* { box-sizing: border-box; }
body { margin: 0; padding: 28px 20px 60px; background: var(--bg); color: var(--fg);
       font: 15px/1.5 "Segoe UI", system-ui, sans-serif; }
main { max-width: 1180px; margin: 0 auto; }
h1 { font-size: 24px; margin: 0 0 6px; }
p { margin: 6px 0; max-width: 78ch; color: var(--soft); }
p b { color: var(--fg); }
code, pre { font: 13px/1.45 Consolas, "Cascadia Mono", monospace; }
code { background: var(--code); padding: 1px 5px; border-radius: 4px; }
input { width: 100%; max-width: 380px; margin: 16px 0 10px; padding: 8px 10px; font: inherit;
        color: var(--fg); background: var(--bg); border: 1px solid var(--line); border-radius: 6px; }
.scroll { overflow-x: auto; border: 1px solid var(--line); border-radius: 8px; }
table { width: 100%; border-collapse: collapse; }
th, td { text-align: left; vertical-align: top; padding: 9px 12px; border-bottom: 1px solid var(--line); }
thead th { background: var(--head); font-weight: 600; }
tr.section th { background: var(--head); font-weight: 600; padding-top: 14px; }
tr.section span { font-weight: 400; margin-left: 10px; font-size: 13px; }
.ok { color: var(--ok); } .no { color: var(--no); }
td.tool { white-space: nowrap; font: 13px/1.6 Consolas, "Cascadia Mono", monospace; font-weight: 600; }
td.what { min-width: 260px; }
td pre { margin: 0; white-space: pre; }
tbody tr:last-child td { border-bottom: 0; }
"""

SCRIPT = """
const box = document.getElementById('find');
box.addEventListener('input', () => {
  const words = box.value.toLowerCase().split(/\\s+/).filter(Boolean);
  let section = null, shown = 0;
  for (const row of document.querySelectorAll('tbody tr')) {
    if (row.classList.contains('section')) { if (section) section.hidden = !shown; section = row; shown = 0; continue; }
    const hit = words.every(word => row.textContent.toLowerCase().includes(word));
    row.hidden = !hit; if (hit) shown++;
  }
  if (section) section.hidden = !shown;
});
"""


def missing():
    listed = {tool for _, _, rows in TOOLS for tool, _, _ in rows}
    files = {os.path.basename(path) for pattern in ("pvp_*.py", "scrim_*.py") for path in glob.glob(os.path.join(HERE, pattern))}
    return sorted(files - listed), sorted(tool for tool in listed - files if tool.endswith(".py"))


def page():
    esc = html.escape
    rows = []
    for section, safe, tools in TOOLS:
        mark = '<span class="ok">safe while you play</span>' if safe else '<span class="no">not while you play</span>'
        rows.append(f'<tr class="section"><th colspan="3">{esc(section)}{mark}</th></tr>')
        for tool, what, example in tools:
            rows.append(f'<tr><td class="tool">{esc(tool)}</td><td class="what">{esc(what)}</td><td><pre>{esc(example)}</pre></td></tr>')
    count = sum(len(tools) for _, _, tools in TOOLS)
    return f"""<!DOCTYPE html>
<html lang="en">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<title>8v8 tools</title>
<style>{STYLE}</style>
</head>
<body>
<main>
<h1>8v8 tools</h1>
<p>The {count} tools of the 8v8, each with what it is for and an example. Run them in a PowerShell window from
<code>C:\\Workspace\\OfflineDAoC\\source\\tools</code>.</p>
<p><b>&lt;rec&gt;</b> stands for the path of a recording, in quotes: the newest file in
<code>D:\\OfflineDAoC\\runtime\\server\\logs\\roams</code> is the evening you just played.
<b>cuts</b> is the folder that <code>pvp_roam.py &lt;rec&gt; --cut</code> writes beside the recording.</p>
<p>More on each tool, and what every line of a recording means, is in <code>PVP-8V8-TOOLS.md</code> beside this page.
This page is written by <code>pvp_tools_page.py</code>.</p>
<input id="find" type="search" placeholder="Find a tool: type a word" aria-label="Find a tool">
<div class="scroll">
<table>
<thead><tr><th>Tool</th><th>What it is for</th><th>Example</th></tr></thead>
<tbody>
{chr(10).join(rows)}
</tbody>
</table>
</div>
</main>
<script>{SCRIPT}</script>
</body>
</html>
"""


def main():
    not_listed, not_there = missing()
    for name in not_listed:
        print(f"Not in the list: {name}")
    for name in not_there:
        print(f"In the list, and no such file: {name}")
    if "--check" in sys.argv:
        print("Every tool file is in the list." if not (not_listed or not_there) else "The list is behind the tools folder.")
        return 1 if not_listed or not_there else 0
    with open(OUT, "w", encoding="utf-8", newline="\n") as file:
        file.write(page())
    print(f"Wrote {os.path.normpath(OUT)}: {sum(len(tools) for _, _, tools in TOOLS)} tools.")
    return 0


if __name__ == "__main__":
    sys.exit(main())
