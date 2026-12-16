# 8v8: the tools, and how to read a recording

Every tool made for the 8v8, what each is for and how it is started; how to get from a recorded
evening to an answer; and what each line of a recording means. Written 2026-12-12.

**The short version is one table:** [PVP-8V8-TOOLS.html](PVP-8V8-TOOLS.html) (double-click it in
the `docs` folder): each tool, one line on what it is for, and an example to copy.

All of them are in `source\tools` and are run with Python from a PowerShell window:

    cd C:\Workspace\OfflineDAoC\source\tools
    python pvp_myfights.py "D:\OfflineDAoC\runtime\server\logs\roams\<file>.jsonl"

Each tool says what it does and how it is started at the top of its own file; open the file, or
read the first lines here. **A tool that only reads a recording can be run while you play.** The
tools that start a server or matches of bots (marked below) cannot: they froze your fights
twice.

## Insight from a recording: where to start

**Where the recordings are.** Every evening writes one file to
`D:\OfflineDAoC\runtime\server\logs\roams` (the copy for trying things has its own in
`D:\OfflineDAoC-scrim\...`). The newest file is the evening you just played. A name such as
`20261212-100724-prime-play-4zones.jsonl` is the day and the time the evening began, in UTC (five
hours ahead of your clock in winter); `play` means a player was in it, and without it the evening
was of bots only.

Start with the first that answers your question:

| You want | Do this |
|---|---|
| **To watch your fights** | Double-click `source\tools\review_my_fights.cmd`. It writes a page for each of your newest evenings and opens the list in your browser: pick a fight, play it from above, drag through it, read each member's health and power at that second and what happened in plain sentences. How to read the page: [PVP-8V8-QUICKSTART.md](PVP-8V8-QUICKSTART.md), *Reviewing your fights*. |
| **Your fights in text** | `python pvp_myfights.py <recording>` gives a line a fight. Add `last`, a number, or `all` for a fight in full: who was against you, the damage and healing, who died when and by whom, what your group was ordered, what you called, how long each side was held by control. `--team "<guild>"` does the same for a team of bots. |
| **How the groups held together** | `python pvp_group.py <recording> ["<team>"]`: for every fight of every team, how spread it was, how often a fighter was out of its healers' reach, how far it fell back, the longest time on one kill target, the changes of order. |
| **Whether the kinds of guild play differently** | `python pvp_kinds.py <recording>`: one line for each kind (damage on its call, targets a minute, whom it called, sleepers woken, healers in melee, peels, mezzes, fell back, broke off, wiped). |
| **The evening as a whole** | `python pvp_prime.py <recording>`: each team's fights, adds, kills, deaths and wipes, the draws for adding by kind, the fights by zone, the legs walked, realm chat. `python pvp_roam.py <recording>` lists the events in order and every fight. |
| **A picture of one fight** | `python pvp_fight_draw.py <recording> "<team>" <from second> <to second> out.png`: where the team stood and moved, with every other team near it. |
| **The whole zone to play back** | `python pvp_roam.py <recording> --html`: one page with every member as a dot, to play and drag through, with a view that follows one team. |
| **An answer nothing above gives** | `python pvp_lines.py <recording> ...` (next section). |
| **A bot that only walks** | `python pvp_stuck.py <recording>`: bots that travelled far slower than their group with nothing holding them. None listed is the healthy answer. |
| **Whether you, or anybody, got cured** | `python pvp_cures.py <recording, or the folder of them>`: every finished Cure Nearsight, Cure Mez and Cure Disease, and whether its target had the thing; every nearsight on a healer or caster and whether it was cured, the member died with it or it ran out, with yours apart. `--each` lists your own. |
| **Whether calls were on targets the group could reach** | `python pvp_reach.py <recording>`. |
| **Whether your driver ran evenly** | `python pvp_behind_driver.py <recording>`. |
| **Whether your driver went back and forth by a fight** | `python pvp_driver_turns.py <recording> --each`: every turn of the group with a companion at the wheel, and how far the fight it turned from was from its way. A turn back from a fight off its road is a turn for nothing. |
| **Many evenings at once** | The Herald (`C:\Workspace\daoc-herald`; handover page, *The recordings and the Herald*): guild standings, rosters, guild against guild, over every evening it has read. |

**A fight of exactly two teams, second by second.** The older tools read a *match* (one fight of
two groups). `python pvp_roam.py <recording> --cut` writes each two-team fight of an evening as a
match, into a folder `cuts` beside the recording. Then:

    python pvp_review.py cuts\<match>.jsonl --from 20 --to 60      (the fight as text, second by second)
    python pvp_replay.py cuts\<match>.jsonl                         (drawn from above, as pictures)
    python pvp_referee.py cuts                                      (where every bot's time went)
    python pvp_insight.py cuts                                      (read as a coach would)

## Asking the recording your own question: `pvp_lines.py`

A recording is a text file with one event a line. `pvp_lines.py` shows what is in it and picks
out the lines you ask for; it changes nothing.

    python pvp_lines.py <recording>                          every kind of line, how many, and its fields
    python pvp_lines.py <recording> hit                      the fields of one kind, with an example of each
    python pvp_lines.py <recording> hit a=Garen              the lines where a field has that value
    python pvp_lines.py <recording> hit a=Garen --count st   counted by a field
    python pvp_lines.py <recording> hit a=Garen --sum dmg --count d     a field added up, by another
    python pvp_lines.py <recording> any n=Garen --from 600 --to 610     every kind of line, ten seconds

`--from` and `--to` are seconds since the evening began (`pvp_myfights.py` gives each fight's).
`field~text` matches when the text is anywhere in the value, `field=*` when the field has any
value. Questions it answers, with your own names in place of these:

| Question | Command |
|---|---|
| What did my Sorcerer cast in that fight, and how often? | `pvp_lines.py <rec> cast n=<name> --from 600 --to 900 --count spell` |
| Which of its casts did not finish, and why? | `pvp_lines.py <rec> stop n=<name> --count why` |
| Who did the damage to me? | `pvp_lines.py <rec> hit d=<my name> --sum dmg --count a` |
| What did my group do damage with? | `pvp_lines.py <rec> hit at="<my guild>" --sum dmg --count st` |
| Whom did my group call, and for how long? | `pvp_lines.py <rec> squad team="<my guild>" kill=* --count kill` (each line is a second) |
| What orders was it under? | `pvp_lines.py <rec> squad team="<my guild>" --count order` |
| Who woke the enemy we had mezzed? | `pvp_lines.py <rec> wake byTeam="<my guild>" --count by` |
| When did groups rest, break off, give up? | `pvp_lines.py <rec> ev what=rest` (or `breakoff`, `wipe`, `dirty`, `letrest`, `noway`) |
| What sorts of event did the evening have? | `pvp_lines.py <rec> ev --count what` |
| What was said in realm and group chat? | `pvp_lines.py <rec> ev what=chat --limit 0` |
| Was a slow taken off a bot that no spell held? | `pvp_lines.py <rec> stale` (no such line is the healthy answer) |
| What did one bot choose, and what else could it have done? | `pvp_lines.py <rec> dec n=<name> --from 600 --to 620` |

**Before you believe a count** (these cost real mistakes):

- **Count what happened, not what was decided.** A `dec` line is a choice; a `cast`, `hit` or
  `heal` line is what came of it. A rule looked fine in its decisions once and struck almost
  nothing.
- **A spell that "missed" may have met an immunity.** A `hit` line with `res` of `Missed`
  includes a mez on a target that was immune. Look at `mezImm`, `stunImm` or `snareImm` in the
  target's `snap` line of that second before quoting a resist rate.
- **A team with no enemy near is written every fifth second,** so its members move in steps
  there and a count of seconds must not treat each line as one second outside a fight.
- **A `dec` line keeps the best few options only,** not every option the bot had.
- **A player has the same lines as a bot,** with `aim`, `ward`, `duty` and `state` empty: nobody
  knows what a player decided.
- **A few fights show a direction and prove nothing.** One evening of bots has 40 to 65 fights.

**With an assistant.** Give it this page, the path of the recording and your question in your
own words ("why did my Eldritch only walk", "what did the Necromancer do in the second fight").
The format below is all it needs; `AGENTS.md` has the rules for how counts are to be reported.

## What a recording holds

One JSON object a line. `k` is the kind of line and `t` the time in milliseconds since the
evening began. A bot is named by `n` and its team by `team`; where two take part, `a` and `at`
are the attacker and its team, `d` and `dt` the target and its team. `pet` (or `dpet`) names the
pet when the one acting (or struck) was a pet of that bot. Fields that do not apply are left out
or are `null`.

| `k` | When | What is in it |
|---|---|---|
| `roam` | The first line | `v` the format (4), `label`, `utc` when it began, `weights` every setting in force, `teams` each team (name, guild id, realm, its player or none, level of play, kind). A match has `match` here instead, with sides `A` and `B`. |
| `spawn` | A team comes out or stands up again | `team`, and `bots`: each member's name, build, class, hit points, power, attributes, and what it has bought. |
| `snap` | Each bot, every second | Where it is (`x`, `y`, `z`), `hp`, `pow` (power), `end` (endurance), `alive`; what holds it: `mez`, `stun`, `root` (a root or snare), `ns` (nearsight), `dis` (disease), `sil` (silence), `intr` (interrupted just now); immunities `mezImm`, `stunImm`, `snareImm`; `combat`, `moving`, `casting` (the spell), `target`; what its brain has it on: `aim` (the enemy it was given), `ward` (whom it guards), `duty` (whom it keeps from casting), `state`; `song` (the song or chant it has running), `er` and `erb` (endurance regained a tick, and what songs add to it), `sw` (in water); its pet: `petName`, `petGap` (how far from it), `petSpeed`, `petHp`, `petMez`, `petStun`. |
| `squad` | Each team, every second | `kill` (the called kill target), `trained` (its member the enemy is on), `known` (enemies it knows of), `order` (`Engage`, `Hold`, `Push`, `Extend`, `Regroup`), `own` and `theirs` (the reading the order came from: `fh` fighters held, `cf` casters free, `hf` healers free, `alive`), `incoming`, `side` and `on` (its own number and how many aim at it), `kite`, `legs`, `leaving`, `stands` (falling back as one), `prey`, `lost` (it finds the fight lost), `style` and `train` (what kind of group it is and the kind of damage its plan is built on). |
| `team` | Each team, every second | `state` (`Buffing`, `Roaming`, `Fighting`, `Down`, `Away`), `x`, `y`, `alive`, `wp` (the point it walks to), `fighting` (the teams it fights), `zone`; for a team with a player, what the player's client said: `px`, `py`, `pmoving`, `gap`, `pn`, `pslow`, `pfast`, `pmax`, `pace`. |
| `begin` | A cast begins | `n`, `spell`, `st` (the game's spell type), `d` the target, `castTime` in milliseconds. |
| `cast` | A cast finishes | The same, with `lvl`, `val`, `dmg`, `pow` (its cost), `radius`. |
| `stop` | A cast ends without finishing | `spell`, `why` (`attacked`, `refused by the game`, `dropped by the caster`, `not begun: no target`, ...), `by` and `byTeam` who caused it. |
| `hit` | A blow or a spell arrives | `a`, `d`, `res` (the game's result: `HitUnstyled`, `HitStyle`, `Missed`, `Evaded`, `Parried`, `Blocked`, `TargetDead`, ...), `type` (Spell, melee, ...), `dmg`, `crit`, `resisted` (what resistance took or added), `spell` and `st`, `style`, `turned` (a miss that could not have hit), `guardFor` (whom a guard took it for). |
| `heal` | A heal lands | `n`, `d`, `asked` (what the spell would give) and `got` (what was restored). |
| `wake` | A mez is broken | `n` who was woken, `by` and `byTeam` who broke it, with what (`spell`, `style`, `type`). |
| `death` | Somebody dies | `n`, `team`, `by`, `byTeam`. |
| `plant` | A turret or other fixed pet is set | Who, which, where, and for how long. |
| `dec` | A bot chooses (scored choices only) | `pick` (what it chose and its score), `opts` (the best other options with their scores and what was known of each), `blocked` (what stood in the way). |
| `call` | A team's kill target changes | `d` the new one, `was` the old, `score`, and `opts`: every enemy weighed, with `InReach` and `Attackers` since `v0.1.25`. |
| `ev` | Something happens to a team | `text` says it in a sentence; `ev.what` is the sort (table below), with `team` and what else applies. |
| `stale` | A slow that no spell holds is taken off a bot (since `v0.1.25`) | `n`, `spell`, `share` (the share of its speed it was held to). Seldom or never there. |
| `end` | The last line | How long it lasted, and for each team its fights, kills, deaths, wipes. Missing in the recording of an evening that is still running or that ended with the server. |

The sorts of event (`ev.what`), each with its sentence in `text`:

| `what` | It says |
|---|---|
| `join`, `logoff`, `out` | A guild comes into the evening, logs off, is out. |
| `setoff`, `leg`, `port`, `company` | A team sets off, takes a leg of its road, enters a zone, walks with another team. |
| `noway`, `freed` | A team that found no way on turns to another point; a bot is put off ground it could not leave. |
| `pick`, `pointed`, `fight` | A team picks an enemy team, goes for the one its player points out, a fight begins. |
| `draw`, `addseen`, `addedon`, `evens`, `dirty` | The draw for joining a fight that is on; a team sees another coming for its fight; it was added on; it evens out a fight; it leaves a fight that is no longer clean. |
| `turn`, `wait`, `standoff`, `letrest` | A team turns away from a fight or walks round it; waits; steps back from a fight; leaves a team to rest after its fight. |
| `breakoff`, `caught`, `away`, `wipe`, `standup`, `reform` | A team breaks off; cannot get away and turns; gets away; is wiped; stands up at its start; gathers at its dead. |
| `rest`, `hide` | A team rests; walks off its road to rest. |
| `driven`, `undriven`, `absent`, `present`, `lineup` | Who is at the wheel of the player's team; the player out of or back in the frontier; the player changes its group. |
| `pay` | Realm points paid for a kill: who died, to which team, the share. |
| `chat`, `inccall`, `addcall` | What was said in chat, and the calls of enemies sighted. |

The recorder itself is `source\server\GameServer\bots\pvp\PvpRecorder.cs`; a field it gains is
found fastest with `pvp_lines.py <recording> <kind>`.

## Every tool

### They read an evening's recording (`logs\roams`); safe while you play

| Tool | What it is for |
|---|---|
| `review_my_fights.cmd`, `pvp_fights_page.py` | The pages of your fights for the browser. `--scrim` for the copy for trying things, `--team "<guild>"` for a team of bots, `--last N`, `--redraw`. |
| `pvp_myfights.py` | Your fights, one a line or in full. |
| `pvp_group.py` | How each group held together and reacted, fight by fight. |
| `pvp_kinds.py` | What each kind of guild did. |
| `pvp_prime.py` | The evening as a whole: teams, draws, fights by zone, legs, chat. |
| `pvp_roam.py` | The events and fights in order; `--html` a page to play back; `--cut` each two-team fight as a match. |
| `pvp_fight_draw.py` | A picture of one team's fight. |
| `pvp_behind_driver.py` | How evenly the companion that drives ran and how you followed. |
| `pvp_driver_turns.py` | The driver's turns at fights it left alone: on its road or off it, and legs walked again (2026-12-12, roadmap M13.87). |
| `pvp_lines.py` | Any lines of a recording, picked and counted (2026-12-12). |
| `pvp_stuck.py` | Bots stuck slow with nothing holding them (2026-12-12, roadmap M13.86). |
| `pvp_cures.py` | Whether cures reached a member that had the thing, and how each nearsight on a healer or caster ended (2026-12-13, roadmap M13.88). |
| `pvp_reach.py` | Whether a called target was in reach of those who would attack it (2026-12-11, roadmap M13.84). Its classes and distances are written into the file. |

### They read a match (`logs\scrims`, or the `cuts` of an evening); safe while you play

| Tool | What it is for |
|---|---|
| `pvp_review.py` | One match as text, second by second (`--from`, `--to`, `--bot`). |
| `pvp_replay.py` | One match drawn from above, as a row of pictures. |
| `pvp_sessions.py` | A page listing your Practice and Real fights in the lane, each with its replay. |
| `pvp_referee.py` | Where every bot's time went, and whether a group did what a competent group does. |
| `pvp_insight.py` | A batch of matches read as a coach would watch them. |
| `pvp_analyze.py` | A batch of matches as a report of numbers (`--json`). |
| `pvp_report.py` | The long report on a batch, as a page of text (the tables of `PVP-8V8-ANALYSIS-2026-11-18.md` are its). |
| `pvp_versus.py` | What one set of weights did against another, team by team, in a comparison batch. |
| `pvp_count_focus.py` | How well a group's damage follows its own kill call: `python pvp_count_focus.py <label> <files>`. |
| `pvp_count_ready.py` | What each realm's members start a fight with, and how long buffing took: `python pvp_count_ready.py <files>`. |
| `pvp_count_roam.py` | How two roaming groups came upon each other: who knew first, from where, how spread. |

### They start a server or fights of bots; **not while you play**

| Tool | What it is for |
|---|---|
| `scrim_test.py` | The check before a build goes to your game: build, unit tests, install on the copy, an evening of bots, PASSED or FAILED (`--minutes`, `--groups`, `--skip-build`). |
| `scrim_server.py` | Start, stop and check the copy's server without its launcher (`start`, `stop`, `status`; `--test` for the test ports). |
| `..\server\tools\deploy_scrim.ps1` | Installs a build with a backup, and undoes it (handover page). For the copy by default; your game with `-Runtime ... -AllowPlayed`. |
| `pvp_batch.py` | Series of matches side by side, unattended, with a report (`--versus <weights file>` compares two sets; `--test` runs on the test ports). |
| `pvp_night.py` | A night of batches one after another, then the insight report. |
| `pvp_watch.py` | Starts matches on a running copy, to watch them in the game; `stop` ends them. |
| `pvp_gate.py` | Plays a fixed set of matches and checks them against `pvp-gate-baseline.json`. Not used since tuning was parked (2026-11-22). |
| `pvp_test_calls.py` | One match in which a bot makes a player's calls, to see what the group does on them. |
| `pvp_request.py` | Sends one command to the 8v8 of a running server and prints the answer: `python pvp_request.py <game folder>\runtime ping`. The commands are the `case` lines of `PvpControlChannel.cs`. Some only ask (`ping`, `roam-status`, `scrim-status`, `audit-builds`, `roam-maps`, `leg-water`, `nav-route`); some act (`roam-start`, `scrim-start`, `scrim-stop`, `spawn-group`, `stop-server`). Send those that act to the copy only, never to the game you are playing. |

### Maps

| Tool | What it is for |
|---|---|
| `pvp_map_draw.py` | Draws a zone's points, legs and starts, or where each team went in a recording, on the client's own map. The pictures in `docs\maps` are its. |
| `pvp_map_points.py`, `pvp_map_pick.py` | Find points to walk between in a frontier zone and propose a roam map for it. They ask a running server. |
| `pvp_map_more.py` | More points and legs for a zone that has a map (`--write` puts them into `PvpRoamZones.cs`). |
| `pvp_leg_water.py` | Which legs of the maps run through water. |

### Realm abilities and settings

| Tool | What it is for |
|---|---|
| `pvp_ra_check.py` | Checks your realm ability lists against the server; changes nothing. |
| `pvp_ra_orders.py` | Puts your lists into the code and writes [PVP-8V8-REALM-ABILITIES.md](PVP-8V8-REALM-ABILITIES.md). |
| `pvp_ra_menu.py` | Writes [PVP-8V8-REALM-ABILITY-MENU.md](PVP-8V8-REALM-ABILITY-MENU.md): what each class may train. |
| `pvp_tools_page.py` | Writes [PVP-8V8-TOOLS.html](PVP-8V8-TOOLS.html), the one-table page of the tools, from the list in its own file: a new tool gets a line there. `--check` says whether a tool file is missing from it. |
| `pvp_weights_doc.py` | Writes [PVP-8V8-SETTINGS.md](PVP-8V8-SETTINGS.md) from the code; `--file <pvp-weights.json>` checks a settings file as the server would read it; `--check` says whether the page is behind the code. |

## What is not in the repository

Most counts in the roadmap were made with short scripts written for one question in one
session and never kept in the project; the roadmap names two of them, which are now
`pvp_stuck.py` and `pvp_reach.py`. The other 130, from 2026-11-30 to 2026-12-12, were in a
temporary folder of the assistant and were copied on 2026-12-12 to
`C:\Workspace\OfflineDAoC-session-scripts`, one folder a session, with a note. They are not in
Git, not checked and not kept up: many have a recording's path or a bot's name written into
them, and those named `edit_*` changed source files at the time and must not be run again. They
are there as examples of how a count was made. What they counted can be counted again with
`pvp_lines.py`, or by a new script over the format above.
