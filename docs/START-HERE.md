# Documentation: start here

Every documentation file of this repository, with one line on what is in it. Last gone through on
2026-12-06 (8v8 `v0.1.22`); the 8v8 pages name `v0.1.23` and `v0.1.24` (both 2026-12-07) where they changed them.
On 2026-12-12 the 8v8 pages were brought up to `v0.1.25` (roadmap M13.84 to M13.86), released that day, and
the two settings pages were added. On 2026-12-16 the roadmap and the handover were brought up to `v0.1.26`
(M13.87 to M13.90).

**What is unfinished** is one section: *What is open*, at the top of [PVP-8V8-ROADMAP.md](PVP-8V8-ROADMAP.md).

**To look into a recorded evening:** [PVP-8V8-TOOLS.md](PVP-8V8-TOOLS.md), or its one-table
version to open in a browser, [PVP-8V8-TOOLS.html](PVP-8V8-TOOLS.html).

**If you read only three:** [PVP-8V8-QUICKSTART.md](PVP-8V8-QUICKSTART.md) to play,
[PVP-8V8-HANDOVER.md](PVP-8V8-HANDOVER.md) to build, install and undo by yourself, and
[../AGENTS.md](../AGENTS.md) before you or an AI assistant change anything.

There are two lines of versions. **0.37** (0.37, 0.37b, 0.37c) is the public Offline DAoC game
this fork starts from. **v0.1.x** is this fork's 8v8 work on top of it, released as source only
and installed on the owner's own game.

## 8v8: playing

| File | What is in it |
|---|---|
| [PVP-8V8-QUICKSTART.md](PVP-8V8-QUICKSTART.md) | The short player's page: first evening, every command and call, your seven companions, the zones, reviewing a fight. |
| [PVP-8V8-GUIDE.md](PVP-8V8-GUIDE.md) | The long player's guide: the ways to play, the kinds of guild and how each fights, realm abilities, group chat calls, the test commands. |
| [PVP-8V8-REALM-ABILITIES.md](PVP-8V8-REALM-ABILITIES.md) | The order each class of bot spends its realm ability points in, with costs and ranks. Written by a tool; do not edit by hand. |
| [PVP-8V8-REALM-ABILITY-MENU.md](PVP-8V8-REALM-ABILITY-MENU.md) | Every realm ability each class may train on this server, with levels, costs and prerequisites. Written by a tool. |
| [DAoC-1.65-8v8-RA-Progressions-v3.md](DAoC-1.65-8v8-RA-Progressions-v3.md) | The owner's realm ability priority lists: the file you edit to change what a class buys. |

## 8v8: running and changing it

| File | What is in it |
|---|---|
| [PVP-8V8-HANDOVER.md](PVP-8V8-HANDOVER.md) | Running it without an assistant: where everything is, build, test, install, undo, what to keep a copy of, the settings you are likely to change, each installed version and its backup, the recordings. |
| [PVP-8V8-SETTINGS.md](PVP-8V8-SETTINGS.md) | Every setting of `pvp-weights.json` (403), with its built-in value and what it does, and how the file is spelled and read. Written by `source/tools/pvp_weights_doc.py`; do not edit by hand. |
| [pvp-weights-defaults.json](pvp-weights-defaults.json) | The same settings as one file, all at their built-in values, to copy a piece from. Written by the same tool. |
| [PVP-8V8-TOOLS.md](PVP-8V8-TOOLS.md) | Every 8v8 tool and what it is for; how to get from a recorded evening to an answer, step by step; what each line of a recording means. |
| [SETTINGS-FILES.md](SETTINGS-FILES.md) | Every file and database table that holds a setting of the running game, 8v8 or not: where it is, who reads and writes it, its keys and their values. |
| [PVP-8V8-ROADMAP.md](PVP-8V8-ROADMAP.md) | The plan and the full record: every milestone (M0 to M13), what was built, when, from which of the owner's remarks, how it was tested. Its first section, *What is open*, lists everything unfinished. Very long; search it by `M13.76` or by a word. |
| [PVP-8V8-PLAYBOOK.md](PVP-8V8-PLAYBOOK.md) | How the bots are meant to fight: how a fight is read, the group's orders, what each role leans toward. Soft rules, not a rulebook. |
| [DAoC_8v8_Class_Playbook_Draft.md](DAoC_8v8_Class_Playbook_Draft.md) | An earlier review draft of class-by-class roles for the three main groups. Background for the playbook; not what is built. |
| [PVP-8V8-ANALYSIS-2026-11-18.md](PVP-8V8-ANALYSIS-2026-11-18.md) | One reading of 150 bot matches from 2026-11-18 and why Albion won most. A snapshot; the bots have changed a lot since. |
| `maps/` | Pictures drawn from recordings and zone data: each frontier zone's points and roads, and where groups went in some evenings. |

The Herald, the web report over the recordings (guild standings, rosters, guild against guild),
is its own project: `C:\Workspace\daoc-herald`, GitHub `FelixGagnonB/offlinedaoc-herald`
(private). Its `README.md` says how to run it.

## The game (0.37): playing

| File | What is in it |
|---|---|
| [../README.md](../README.md) | The repository's front page: what Offline DAoC is, the editions, where to download. |
| [PLAY.md](PLAY.md) | How to download, install, update and start the public game; what the PC needs. |
| [NEW-CLIENT.md](NEW-CLIENT.md) | The second game client (0.37c, Godot): what it is, how to get it, what differs from the original client. |
| [QUICK-COMMANDS.md](QUICK-COMMANDS.md) | The everyday Offline DAoC commands (travel, companions, gamebots) and the launcher's shortcuts. |
| [TRANSFER-PROGRESS.md](TRANSFER-PROGRESS.md) | Moving an account, characters, items and bots from a version older than 0.36 into a new folder. |
| [RELEASE-0.37.md](RELEASE-0.37.md) | What 0.37 is and what changed since 0.36; the first release that is an update. |
| [RELEASE-0.36.md](RELEASE-0.36.md) | What 0.36 was: the last full download, and the first with the new client. |
| [../CHANGELOG.md](../CHANGELOG.md) | Every change of the public game, newest first: the unreleased 0.38 at the top, back to 0.3. |
| [../older-versions/README.md](../older-versions/README.md) | Where each earlier release (0.3 to 0.36c) can still be downloaded. |
| `../READ ME FIRST.txt`, `../QUICK COMMANDS.txt`, `../ALL SERVER COMMANDS.txt`, `../RELEASE VERIFICATION.txt` | The text files that ship in a playable folder: first start, the quick commands, all 286 server commands, and how the 0.37 packages were tested. |

## Developing

| File | What is in it |
|---|---|
| [../AGENTS.md](../AGENTS.md) | The project's rules and layout for anyone changing it, human or AI (also loaded as `CLAUDE.md`). Read first. |
| [DEVELOPMENT.md](DEVELOPMENT.md) | How to build, test, deploy and package the server, the launcher and a release. |
| [LLM-QUICKSTART.md](LLM-QUICKSTART.md) | How to fork the game and change it with your own AI assistant. |
| [../DEVELOPMENT - START HERE.md](../DEVELOPMENT%20-%20START%20HERE.md) | A short pointer page for developers: the four pages to read first. |
| [../source/server/AGENTS.md](../source/server/AGENTS.md), [../source/server/CLAUDE.md](../source/server/CLAUDE.md) | Build commands, structure and code style of the server solution. |
| [../source/server/README.md](../source/server/README.md) | The upstream OpenDAoC server's own readme. |
| [../source/server/BotsUML.md](../source/server/BotsUML.md) | A class diagram of the companion bot system. |
| `../source/server/docs/reports/`, `../source/server/CHANGELOG-*.md` | Dated audit and repair reports from September 2026. History. |
| [../source/new-client/README.md](../source/new-client/README.md) | The new client's source: layout, how to run it, the content pipeline. |
| [../source/tools/release-baselines/README.md](../source/tools/release-baselines/README.md) | What each full release shipped, recorded so that later versions can be built as patches. |
| [../THIRD_PARTY.md](../THIRD_PARTY.md) | The projects this one is built on and their licenses. |

## Client art and models

| File | What is in it |
|---|---|
| [CLIENT-MODDING-GUIDE.txt](CLIENT-MODDING-GUIDE.txt) | Everything learned about changing the original client: models, skins, spell effects, icons, sounds, the catalog rules and past mistakes. Read before touching a client file. |
| [HELMET-FACE-FIX.md](HELMET-FACE-FIX.md) | Why some helmets show no face and how the server corrects it for display. |
| [../tools/pet-art/README.md](../tools/pet-art/README.md) | The scripts that made the private pet models, pet weapons and spell effects, each with a rollback. |
| [../tools/claude-version/README.md](../tools/claude-version/README.md) | Small database and client helper scripts from the 0.33 development copy. |
| `../tools/asset-tool/README - START HERE.txt` | The private texture tool: export a texture, edit it, preview and install it. |
| `../source/server/tools/navmesh_*/README.md`, `../source/development-tools/OpenDAoC-BuildNav/README.md` | Tools for building and repairing navigation meshes. |

## History

| File | What is in it |
|---|---|
| `history/RELEASE-0.31.md` to `history/RELEASE-0.35.md` | The release notes of each earlier version. |
| `history/VERIFICATION*.md`, `history/VERIFICATION-*.txt` | How each of those releases was tested. |
| [history/CHANGELOG-0.3-to-0.32b.md](history/CHANGELOG-0.3-to-0.32b.md) | The changelog of the first versions. |
