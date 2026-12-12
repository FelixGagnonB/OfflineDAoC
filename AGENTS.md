# Offline DAoC — instructions for AI assistants and developers

Read this first, then [docs/DEVELOPMENT.md](docs/DEVELOPMENT.md). This file is also loaded by
Claude Code as `CLAUDE.md`. Every documentation file is listed, with one line on each, in
[docs/START-HERE.md](docs/START-HERE.md).

## What this is

Offline DAoC is a single-player DAoC server (OpenDAoC fork, .NET 10, SQLite) with autonomous
gamebots, companion bots and a Windows launcher. The current release is **0.37**, the first one
shipped as an **update** to the 0.36 base (0.36 / 0.36b / 0.36c stay the full downloads). It comes in
three editions:
- **0.37b:** the custom Hibernian Sluaghbinder class is on.
- **0.37:** the class is off. The server setting `classes / enable_sluaghbinder` is `False`, and
  the client is the 0.37b `game.dll` without its two Sluaghbinder patches.
- **0.37c:** the 0.37b or 0.37 game plus the **new client** (Godot 4, C#) in `new-client\`. Its launcher
  runs that game's own server, so both clients share one account, bot roster and world. On a 0.37
  game the launcher starts it with `--custom-class=off` and it offers the classic classes only.

From 0.37 on a version is a game patch (both editions) plus a new-client patch, built by
`source/tools/make_patch.py` against `source/tools/release-baselines/0.36/` and applied by
`source/tools/OfflineDaoc.Patcher` (see [release-baselines/README.md](source/tools/release-baselines/README.md)).

## Current focus: 8v8

The owner of this fork plays 8v8 group PvP only (one player with seven companion bots against an
enemy group of eight) and does no PvE. [docs/PVP-8V8-ROADMAP.md](docs/PVP-8V8-ROADMAP.md) is the
plan and the progress tracker: read it before bot work, and tick its steps as they are finished.
The 8v8 code lives in `source/server/GameServer/bots/pvp`. For that work the gameplay rules below
(earned armor, economy, selling) do not apply; the data, deployment and honesty rules do.

The 8v8 work is released as source-only tags `v0.1.x` (the newest is `v0.1.25`, 2026-12-12) and
installed on the owner's game in `D:\OfflineDAoC`; `D:\OfflineDAoC-scrim` is the copy for trying
builds. [docs/PVP-8V8-HANDOVER.md](docs/PVP-8V8-HANDOVER.md) has the commands for all of it.

What is unfinished is one list: *What is open*, at the top of the roadmap. Start there.

The settings of the 8v8 (`pvp-weights.json`) are listed in
[docs/PVP-8V8-SETTINGS.md](docs/PVP-8V8-SETTINGS.md), which `source/tools/pvp_weights_doc.py`
writes from the code: run it after changing `PvpWeights` or a class it holds, and write a `///`
note above every new setting, since the note is what the page shows. Every other settings file
and table is in [docs/SETTINGS-FILES.md](docs/SETTINGS-FILES.md).

Every 8v8 tool, and what each line of a recording holds, is in
[docs/PVP-8V8-TOOLS.md](docs/PVP-8V8-TOOLS.md). A script written to count something in a
recording belongs in `source/tools` with a header that says what it counts and how it is run,
in that page, and in the list of `source/tools/pvp_tools_page.py` (run it: it writes the
one-table page `docs/PVP-8V8-TOOLS.html`); a count quoted in the roadmap from a script that was not kept cannot be made
again. `source/tools/pvp_lines.py` picks and counts the lines of a recording without a new script.

How the owner wants 8v8 work done (said between 2026-11-16 and 2026-12-12; the roadmap has the
words and the dates):

- **The order of a fix:** switch to `main`, pull, new branch, build and unit-test, try it on the
  scrim copy (`source/tools/scrim_test.py`), read the recording, install on the play install
  (server and client closed, with a backup), then pull request, merge, tag and GitHub release.
  The play install and the release each need the owner's word for that fix.
- **Not while the owner plays.** No build, no unit tests and no scrim start while the owner's game
  client is connected: it froze their fights twice. Batches of bot fights stay short, because the
  owner drops in to play unannounced. The scrim server holds about 5 GB of memory.
- **Stay true to the game.** Game mechanics stay as DAoC has them; only the bots' choices are
  shaped. Read the handler and count in a recording before building a rule on a mechanic.
- **Soft rules, no radar.** The playbook is leanings, not hard rules. The player's group knows of
  enemies only by sight, realm chat and death lines. Since 2026-12-11 the same holds for every
  group of bots in the 8v8 zones: a rule may use only what one of the group's members sees, and
  no rule makes a group stand and wait.
- **Judge by effects.** Count hits, casts and positions in recordings, not decision records or
  win rates; in a recording a spell that "missed" includes arrivals on an immune target.
- **The bar** is no plainly dumb play and no death within seconds of contact; deaths and wipes
  are expected. Weight tuning, levels and realm balance are parked (2026-11-22): the bots are
  strong enough and should feel human, not exact.
- **The owner's settings file is the owner's.** `pvp-weights.json` on the play install holds
  values the owner set by hand (the rest's pace, 2026-12-12). Do not change it, or a built-in
  value it overrides, without asking.
- **The owner's own experience** is as a healer (Druid, Cleric, Healer). Their healing guidance is
  first-hand; treat the rest as from memory, and show a fix before running batches on it.

## Layout

| Path | What it is |
|---|---|
| `source/server` | Game server, all bot AI, tests (`Tests/`). The solution is `Dawn of Light.sln`. |
| `source/server/GameServer/bots` | Companion bots, class AI, bot brains |
| `source/server/GameServer/bots/autonomous` | Autonomous gamebots: goals, camps, groups, travel, watchdog |
| `source/tools/OfflineDaoc.Launcher` | Launcher (the in-game version label is `MainForm.DisplayVersion`) |
| `source/tools/OfflineDaoc.ProgressImport` | Progress transfer tool (`progress-policy.json` lists the saved-progress tables) |
| `source/tools/build_release_037.py` | Builds the clean 0.37 reference package from a local install (then `assemble_release_037.py`); `*_036.py` built the 0.36 full downloads |
| `source/tools/make_patch.py` | Builds the update patches (game + new client, world updates per edition) and their download manifests |
| `source/tools/OfflineDaoc.Patcher` | The patcher shipped in every patch: checks, backs up, applies files and world updates, rolls back |
| `source/tools/find_changes_since_release.py` | Lists what changed since a released base (input for the next patch) |
| `source/tools/build_newclient_037.py` | Builds the 0.37c new-client reference package (`build_newclient_036.py` + `seal_newclient_036.py` made the 0.36c full download) |
| `source/tools/make_downloaders_037.py` | Makes the downloader zips (`Download-OfflineDAoC-v0.37*.zip`) |
| `source/tools/smoke_release_037.py` | Starts a package's server and logs in, as a player would |
| `source/tools/release-world-defaults.json` | The default keep owners, levels and doors every release world starts with |
| `source/new-client` | The new client: Godot 4 project (`godot/`), its C# network client and the content pipeline. Converted game content is not in Git. |
| `source/tools/*_035.py`, `*_02.py` | Earlier releases' pipelines, kept for reference |
| `tools/pet-art` | Art pipeline for the private pet models and skins, pet weapons and spell effects. Each install step has a rollback. |
| `docs/` | Player and developer guides; `docs/history/` holds earlier versions' notes |

In a playable folder:
- `runtime/server`: the server binaries and navigation meshes
- `runtime/data/opendaoc.sqlite3.db`: world data plus the player's saves
- `runtime/client-opendaoc/app`: the original game client
- `new-client/` (0.37c only): `godot/` (the new client), `tools/godot_net/` (the engine),
  `runtime/` (its launcher; `server_root.txt` points it at `..\..\runtime`) and `save/` (its settings)

## Rules

- **Protect player data.**
  - Never commit or publish a played database, `account.txt`, logs, bot rosters, backups or
    credentials.
  - Public packages are built only by `build_release_0xx.py`, which empties every saved-progress
    table, restores the default world (keeps, doors, relics) and verifies it. No account ships;
    automatic account creation is on.
  - Never ship DXVK (`d3d9.dll`, `dxvk.conf`), diagnostics switches or the new client's
    `dev_mode.txt`.
- **Keep the owner's gameplay rules.** Preserve these unless the owner asks otherwise:
  - real loot, inventories, coins and equipment upgrades
  - the Realm Exchange
  - stablemaster routes
  - selling only at natural task breaks
  - gamebots start without armor and earn it
  - Darkness Falls is open to solo bots
- **Tell bot types apart.** Real players, companion bots and autonomous gamebots are different.
  Check which one a change affects.
- **Don't start or deploy without permission.**
  - Never start a server or copy builds over a running install without asking.
  - Only one server can use port 10300 at a time.
- **Build and test separately.** Deploy only tested outputs, with a backup of what you replace:
  `GameServer.dll` goes to `runtime/server`, `runtime/server/lib` and `runtime/server/win-x64`.
- **Client files:**
  - Keep hash guards on any binary patch; never patch an unverified `game.dll`.
  - Private art is added under new IDs; stock models, skins and effects are never edited in place.
  - `tools/pet-art` shows the pattern: byte copies of NIFs with same-length texture renames, and
    new catalog rows.
- **Navigation:** don't rebuild or replace navmeshes globally to fix one route without evidence.
- **Be honest in reports.** Report automated tests separately from real in-game checks. Don't
  describe Darkness Falls raid AI, Legion or the hardest level 70+ encounters as implemented.
- **Keep the old releases.** v0.3–v0.36c stay available as legacy releases, and their branches
  and tags are not rewritten.

## Useful facts

- **Edition switch:**
  - The switch is `ServerProperties.Properties.ENABLE_SLUAGHBINDER`. It defaults to on, is read
    from the database and is honored by the bot generator, character creation and launcher bot
    batches.
  - The Sluaghbinder uses the client's Hibernian Mauler slot (class 62), and the novice is stored
    as Acolyte (16) until promotion to class 63.
- **Item model chain:** `objects.csv` model ID → `items.csv` row → `items/<nif>`.
  - Shields that carry an emblem take their base texture from a `pskins.csv` override.
  - `tools/pet-art/nif4_geom.py` reads the old 4.x item NIFs that pyffi can't.
- **Client art, spells and sounds:** read [docs/CLIENT-MODDING-GUIDE.txt](docs/CLIENT-MODDING-GUIDE.txt)
  before changing models, meshes, skins, spell effects, icons or NPC sounds. It lists the client's
  catalog rules (no blank lines, terminators, Expansion Only, ID order), confirmed and unconfirmed
  limits, every tool, and past mistakes.
- **Helmets with no face:** see [docs/HELMET-FACE-FIX.md](docs/HELMET-FACE-FIX.md) and
  `tools/claude-version/helmet_face_check.py`.
- **Two clients, one server (0.36c and later):** the launcher switches to its new-client mode when
  `..\godot\project.godot` exists beside it (`MainForm.IsNewClientFolder`). Both launchers read
  the same `runtime/account.txt` (`PortableCredentials`), so either client logs in to the same
  account.
- **Server settings:** every file and table that holds a setting is listed, key by key, in
  [docs/SETTINGS-FILES.md](docs/SETTINGS-FILES.md). The server reads its switches from the
  `ServerProperty` table and from `runtime/server/bot-goals.json`; the tables
  `offline_population_settings` and `offline_local_options` are written by the launcher and the
  release tools and read by no server code (checked 2026-12-12).

The owner may customize their fork's rules. These are safety defaults, not a ban on changes the
owner asks for.
