# Every file and table that holds a setting

Where each setting of the running game is kept, who reads and writes it, and what its keys mean.
Written 2026-12-12 from the source; nothing was built or started for it, so every line here is
read from the code and, where it says so, from the files of the two installs. The 8v8 files were
read line by line; the rest was gathered in one pass over the server, the launcher and the new
client, and its main findings were checked a second time. Where something was not found or not
looked at, the page says so.

In a playable folder (`D:\OfflineDAoC` is the game the owner plays, `D:\OfflineDAoC-scrim` the
copy for trying things):

- `runtime\server` holds the server and the files beside it. "Beside the server" below means
  this folder.
- `runtime\data\opendaoc.sqlite3.db` is the database: the world, the characters, and the
  settings that are kept in tables.

**Before you edit anything by hand: close the server** (the launcher's Stop, or close the game
you started with it). Several of these files are written back by the server while it runs, and
the database is open. Keep a copy of the file you change.

## At a glance

| File or table | What it sets | Who writes it | Edit by hand? |
|---|---|---|---|
| `pvp-weights.json` | Every number of the 8v8: the evening, the zones, how the bots choose | You | Yes: it is made for that |
| `pvp-players.json` | Your 8v8 choices, a character each: lead, drive, line-up, zone | The server, when you choose | Possible; the commands do the same |
| `pvp-teams.json` | The guilds of bots: kind, members, record | The server | Possible, with care; deleting it gives a new world |
| `pvp-rosters.json` | Names and realm points of your companions and of every guild's members | The server | Possible, with care |
| `pvp-test-commands.txt` | Opens the 8v8 test commands to a player | You | Yes: it only has to be there |
| `pvp-weights-old.json` | A second set of weights, to compare against in matches of bots | You or a tool | Scrim copy only |
| `bot-goals.json` | What the gamebots do, by level (not 8v8) | The launcher | Through the launcher, or by hand with the server closed |
| Table `ServerProperty` | The server's own switches and rates: the edition, experience rates, the gamebot population, announcements | The launcher, you | Yes, by its `Value` column |
| `config\serverconfig.xml` | Port, database, server name | Nobody | Leave it: the launcher and the new client count on port 10300 |
| `launcher-ui-scale.txt` | The size of the launcher's window | You | Yes |
| New client: `server_root.txt`, `dev_mode.txt`, `settings.cfg` | Which server it starts, developer keys, its display and sound | You; the client's options windows | Yes |
| Tables `offline_population_settings`, `offline_local_options` | Nothing the server reads: they are the launcher's own notes | The launcher | No use |

The files a tool or the server writes as a report, and that set nothing, are under *Not settings*
at the end.

## 8v8: `pvp-weights.json`

Optional. Names the settings you want to differ from what is built in; everything else stays as
built. All 403 settings, their built-in values, what each does, how the file is spelled and what
happens to one that cannot be read are in [PVP-8V8-SETTINGS.md](PVP-8V8-SETTINGS.md); the same
settings as one file are in [pvp-weights-defaults.json](pvp-weights-defaults.json); the dozen you
are likely to want are explained in plain words in [PVP-8V8-HANDOVER.md](PVP-8V8-HANDOVER.md),
*Changing a number without building*.

- **Read:** each time an evening, a match of bots or a session begins.
- **Check it after a change:** `python source\tools\pvp_weights_doc.py --file "<the file>"`. A
  file with a mistake is passed over whole and nothing on your screen says so.
- **On the game the owner plays, 2026-12-12:**

      {
        "Real": {
          "EightZone": "agramon, breifine, cruachan, collory, jamtland, uppland, yggdra, pennine, sauvage, snowdonia",
          "SorcererCharms": true,
          "RestRegainsPercentPerSecond": 5
        }
      }

## 8v8: `pvp-players.json`

What each of your characters chose, kept from one login to the next. One entry a character,
under the character's id in the database (a long code, not its name).

| Key | Value | Built in | What it is | The command that sets it |
|---|---|---|---|---|
| `Lead` | `true` or `false` | `true` | Your companions fall back as one by themselves when too many are on the group | `/8v8 lead on` / `off` |
| `Drive` | `true`, `false` or `null` | `null` | A companion drives your group. `null`: you never said, and it goes by your class | `/8v8 drive on` / `off` |
| `Lineup` | text or `null` | `null` | Your group: a ready-made one by its name (`alb-main`, `mid-bd`, ...), or `custom:...` for your own seven. `null`: your realm's main group | `/8v8 lineup` |
| `Custom` | a list of seven builds, or `null` | `null` | The seven builds of your own group, as `/8v8 ready` names them (`"druid-regrowth"`, `"bard"`, ...) | `/8v8 lineup` |
| `Zone` | a zone's word or `null` | `null` | The zone your last evening began in. `null`: Emain Macha | `/8v8 go <zone>` |
| `Eight` | a zone's word or `null` | `null` | The 8v8 zone of your last evening, so that the next one draws another | (the server) |
| `Groups` | a whole number | `0` | Groups of each realm in your last evening. `0`: the server's number (`Real.EveningGroups`) | (the server; `/8v8 prime` on the scrim copy) |

- **Read:** each time the server needs a choice; **written** each time you make one.
- A file that cannot be read counts as no file: every character has the built-in choices, and
  the file is written anew at your next choice.
- The zone words: `emain`, `odin`, `hadrian`, `breifine`, `cruachan`, `collory`, `pennine`,
  `sauvage`, `snowdonia`, `jamtland`, `uppland`, `yggdra`, `agramon`, `thid`.

## 8v8: `pvp-teams.json`

The guilds of bots, the same from evening to evening. The file holds pools; `world` is the pool
your evenings use (108 guilds on the game the owner plays). Each guild:

| Key | Value | What it is |
|---|---|---|
| `Id` | text | The guild's code, such as `alb-...`. Its members are kept under it in `pvp-rosters.json`: do not change it. |
| `Guild` | text | Its name, as shown under its members. |
| `Realm` | `Albion`, `Midgard`, `Hibernia` | Its realm. |
| `Kind` | `Bad`, `Clingy`, `Adder`, `Decent`, `Strong`, `Elite`, `Hunter` | How it plays, walks and adds. A word that is none of these counts as `Decent`. |
| `Members` | a list of builds | Everybody in the guild, the eight of its making first, then its bench. Missing in a guild kept from before `v0.1.18`; the server then gives it a bench. |
| `Builds` | a list of eight builds | The eight it fields this evening, drawn from `Members`. |
| `SeedLevel` | a whole number | The realm level its members began at; what they earn comes on top. 1 for a guild made since 2026-11-24. |
| `Evenings`, `Fights`, `Kills`, `Deaths`, `Wipes` | whole numbers | Its record over all evenings. |
| `WipedByPlayer`, `WipedPlayer` | whole numbers | How often your group wiped it, and how often it was in the fight that wiped yours: what `/8v8 rivals` shows. |
| `Composed` | a whole number | The version of the rules its members were drawn by. Leave it. |

- **Read:** when an evening begins. **Written:** by the server through the evening.
- **Delete the file** (server closed) and the next evening makes a new world of guilds at realm
  rank 1 level 1; your rivals are forgotten.
- Changing a guild's `Kind` or its name by hand should work, since both are only read; changing
  `Builds` or `Members` to a build the catalogue does not have was never tried.

## 8v8: `pvp-rosters.json`

Who the bots are: one list of members under each owner.

| The owner's key | Whose members |
|---|---|
| `guild:<your guild's name, in small letters>` | Your companions, shared by every character of your guild |
| `<a character's id>` | The companions of a character that has no guild |
| `<pool>|<guild id>`, such as `world|alb-...` | The members of a guild of bots |

Each member:

| Key | Value | What it is |
|---|---|---|
| `Build` | text | Its build, as `/8v8 ready` names it. |
| `Place` | a whole number | Which of that build it is in its group: `0` for the first Blademaster, `1` for the second. |
| `Name` | text | Its name. |
| `Gender` | `0`, `1`, `2` | Neutral, male, female. |
| `RealmPoints` | a whole number | What it has earned; its realm rank follows from it. |

- **Read:** when a group is made. **Written:** by the server as realm points are earned.
- **Delete the file** (server closed) and you have seven new companions at rank 1, and every
  guild new members.
- A companion keeps its entry while it sits on the bench, so a roster can hold more than seven.

## 8v8: `pvp-test-commands.txt`

A file of this name beside the server opens every `/8v8` command to a player (`prime`, `stop`,
`status`, `setup`, a trial at a picked rank, and the rest of the test commands). What is in the
file does not matter; an empty one will do. It is looked for each time a command is typed.
Without it only a game master's account has those commands. The copy for trying things has it;
the game the owner plays does not.

## 8v8: `pvp-weights-old.json`

A second set of weights with the same settings as `pvp-weights.json`. When it is beside the
server, a comparison of bots (`source\tools\pvp_batch.py --versus <file>`) lets one team of each
match fight with each set. For the scrim copy only; it has no place on the game you play.

## 8v8: what is not in any file

These are in the code and need a build to change:

| What | Where |
|---|---|
| The realm ability orders of each class | Your lists in [DAoC-1.65-8v8-RA-Progressions-v3.md](DAoC-1.65-8v8-RA-Progressions-v3.md), put into the code by `source\tools\pvp_ra_orders.py` (handover page, *Changing the realm ability orders*) |
| The builds and the ready-made groups | `PvpBuildCatalog.cs` |
| What each kind of guild is like, and what it changes of the weights | `PvpPrimeTime.cs`, `PvpStyles.cs` |
| How often each kind leaves a resting group alone | `PvpRoam.LetsRestPercent` |
| The levels of play other than seasoned | `PvpHumanWeights.For`, in `PvpNotice.cs` |
| Each realm's core and the benches | `PvpGuildBench.cs` |
| The race of each class | `PvpBuildCatalog.RaceOf` |
| The size of a pack (3), the most groups a realm (20) | `PvpTeamPool.PackMost`, `PvpTeamPool.MostGroups`, in `PvpPrimeTime.cs` |
| The zones, their points and roads | `PvpRoamZones.cs` |

## The gamebots: `bot-goals.json`

What share of the gamebots of each level range does what. Not used by the 8v8 (the owner's game
has a gamebot population of 0 and no such file, which is the same as the built-in values).

    {
      "Version": 1,
      "Levels1To19":  { "SoloPve": 60, "GroupPve": 40, "RvR": 0,  "Battlegrounds": 0 },
      "Levels20To49": { "SoloPve": 40, "GroupPve": 40, "RvR": 20, "Battlegrounds": 0 },
      "Level50":      { "SoloPve": 20, "GroupPve": 40, "RvR": 40, "Battlegrounds": 0 }
    }

- **The rules:** `Version` is 1. Every number is from 0 to 100 and each row adds up to exactly
  100. `Levels1To19.RvR` and `Level50.Battlegrounds` must be 0. No other name may be in the file.
- **Read:** once, when the server starts. **Written:** by the launcher's Bot Goals Setting panel,
  with the server stopped.
- **A file that breaks a rule stops the server from starting.** The launcher looks at it first
  and says "Correct Bot Goals Setting before starting".
- No file: the values above. The file ships in no release.

## In the database: the table `ServerProperty`

The server's own switches and rates, about 475 rows, most of them the stock ones of the OpenDAoC
server. A row has a `Category`, a `Key`, a `Description`, a `DefaultValue` and a `Value`; the
`Value` is what counts.

- **To change one:** with the server closed, open `runtime\data\opendaoc.sqlite3.db` in a SQLite
  editor and set the row's `Value`. Or, on a running server and as an administrator, change the
  row and type `/serverproperties refresh`. There is no command that sets a value.
- A value the server cannot read (a word where a number belongs) is written to the log and the
  setting keeps what it had.
- The launcher sets a few of them for you, with the server stopped: the experience rates, the
  two announcement switches, and the gamebot population (below).

The ones this project added or uses as switches:

| Category / Key | Value | Built in | What it does |
|---|---|---|---|
| `classes` / `enable_sluaghbinder` | `True` / `False` | `True` | The edition switch: off, nobody can make a Sluaghbinder and no gamebot is one. The launcher reads it too and starts the new client with `--custom-class=off`. |
| `rates` / `xp_rate` | a number | 1 | Experience for players. The launcher offers 1, 2, 3, 5, 10. |
| `rates` / `bot_xp_rate` | a number | 1 | Experience for gamebots only. Same choices in the launcher. |
| `pvp` / `relic_players_required_on_pad` | a whole number | 8 | Players, gamebots and companions needed on a relic pad. |
| `autonomous_population` / `population_enabled` | `True` / `False` | `False` | Gamebots are brought into the world. The launcher sets it when you make gamebots. Read from the table every few seconds, so a change counts at once. |
| `autonomous_population` / `startup_ramp_minutes` | a whole number | 15 | Over how many minutes the gamebots come in after a start. 0: all at once. Also read live. |
| `autonomous` / `rvr_battleground_announcements` | `True` / `False` | `True` | Realm-wide lines for keeps and relics taken and sieges begun. Launcher, Options. |
| `autonomous` / `pve_realm_event_announcements` | `True` / `False` | `True` | Lines for raids forming and their last bosses. Launcher, Options. |
| `autonomous` / `bot_route_threat_awareness` | `True` / `False` | `True` | Gamebots look ahead and pull, avoid or walk round aggressive monsters. |
| `autonomous` / `bot_use_town_teleporters` | `True` / `False` | `True` | Gamebots may use their realm's free town teleporters. |
| `autonomous` / `neutral_raid_encounter_level_cap` | a whole number | 0 | A level cap for the Summoner's Hall and Darkness Falls raid encounters. 0: as they are. |
| `autonomous` / `rvr_siege_staged_assault` | `True` / `False` | `True` | A siege gathers at a camp and attacks together. |
| `autonomous` / `rvr_siege_defense_ratio` | a number | 0.5 | Bot defenders as a share of the attackers. |
| `autonomous` / `player_keep_defense_horn_sound` | a whole number | 219 | The client sound when your attack on a keep raises a defense. 0: none. |
| `autonomous_diagnostics` / `bot_goal_attempt_tracking`, `bot_equipment_upgrade_tracking`, `bot_training_tracking` | `True` / `False` | `True` | Lines in the log about what gamebots try, wear and train. |
| `pve` / `baf_companion_bots_count` | `True` / `False` | `True` | Companion bots count for Bring A Friend; gamebots never do. |

Seven more rows of `autonomous_population` (`active_target`, `hard_active_cap`,
`initial_cohort_size`, `active_only`, `allow_character_deletion`, `ai_budget_ms`,
`world_actor_only`) are declared and nothing in the server reads them. How many gamebots there
are is the roster the launcher keeps, not a number in a row.

A release starts from stock values with some changed by the setup tool
(`source\tools\OfflineDaoc.Setup\Program.cs`: the rates at 1, the expansions after Shrouded Isles
off, housing off, the classes and races of later expansions off). `ALL SERVER COMMANDS.txt` has
`/serverproperties`.

## In the database: the two `offline_*` tables

**Neither is read by the server.** Changing a row in them changes nothing in the game.

- `offline_population_settings` (`PopulationEnabled`, `ActiveTarget`, `HardActiveCap`,
  `StartupRampMinutes`, `ExperienceRate`, `RulesetPatch` and seven more) is a copy the launcher
  and the release tools write. What the server reads is the `ServerProperty` rows above.
- `offline_local_options` has `MakeMeGM` (`true` / `false`) and `KeepRelicResetUtc` (when keeps
  and relics were last reset). `MakeMeGM` is the launcher's memory of its checkbox; what makes
  you a game master is `Account.PrivLevel` (2 on, 1 off), which the launcher sets in the same
  step. Use the launcher's Options checkbox, with the server stopped.

Two more tables look like settings and are not, as far as the code shows: `offline_auction_settings`
(the Realm Exchange; no reader was found) and `bot_settings` (companion bots; only `CombatMode` is
read back, the rest is overwritten at each save).

## The server's own files: `runtime\server\config`

| File | What it is | Read |
|---|---|---|
| `serverconfig.xml` | Port (10300), region and UDP port (10400), addresses (127.0.0.1), the server's name, the database (`../data/opendaoc.sqlite3.db`), autosave every 10 minutes, `AutoAccountCreation` (True, needed for the first login). | Once at start |
| `logconfig.xml` | Where the logs go and how long they are kept (`runtime\server\logs`, seven days). | Once at start |
| `invalidnames.txt` | Names a character may not have: a line is a piece of text, or `/a pattern/`; `#` begins a comment. | Once at start |

Leave the port alone: the launcher looks for a running server on 10300 and the new client
connects to it there. `source\tools\scrim_server.py` gives a scrim copy other ports.

## Switches that are an empty file beside the server

Each is a file of that name in `runtime\server`; what is in it does not matter.

| File | What it does | Looked for |
|---|---|---|
| `pvp-test-commands.txt` | Opens the 8v8 test commands to a player (above). | At each command |
| `gc-diagnostics.off` | Turns the server's memory sampling and heap snapshots off. | At server start |
| `gc-snapshots.on` | Allows heap snapshots; each one stops the server for seconds. | At server start |
| `memory-census.on` | A count of the world's objects in the log, for hunting a leak. | At server start |

None of the last three ships in a release. Three environment variables do similar things for a
test run: `OFFLINE_DAOC_BOT_GOALS` (another goals file), `OFFLINE_DAOC_BOT_TELEPORTERS=1`,
`OFFLINE_DAOC_UI_SCALE`.

## The launcher

| File | Where | What it is |
|---|---|---|
| `launcher-ui-scale.txt` | Beside `OfflineDAoC.exe` (`runtime\`, or `new-client\runtime\`) | One number, for a screen where the launcher is too small: `150`, `150%` or `1.5`. From 100 to 300 percent; anything else is passed over. Read when the launcher starts. |
| `account.txt` | `runtime\` | Your login. Made at the first start and never replaced; both launchers read it. Never publish or copy it into Git. |

The launcher has no settings file of its own beyond these. Before each start of the original
client it sets `fullscreen_windowed=1` in that client's `user.dat` under
`%APPDATA%\Electronic Arts\Dark Age of Camelot`.

## The new client (0.37c)

| File | Where | What it is |
|---|---|---|
| `server_root.txt` | `new-client\runtime\` | The folder whose server the new client's launcher starts: the first line that is not empty and does not begin with `#`. Ships as `..\..\runtime`. |
| `dev_mode.txt` | `new-client\godot\` | An empty file turns the developer keys on (Ctrl+F12 debug text, Ctrl+F11 bot inspector). Never shipped. |
| `settings.cfg`, `keybinds.cfg` | `new-client\save\`, in the folder Godot makes there | What the client's Options windows write: display (`window_mode`, `resolution`, `fps_cap`), graphics (`view_distance`, `shadows`, `msaa`, `render_scale`, `grass_distance` and ten more), sound, mouse, keys. Read when the client starts. The exact folder under `save\` was not looked at on a disk. |

Whether the class picker shows the Sluaghbinder follows the database (`enable_sluaghbinder`),
not a file. [NEW-CLIENT.md](NEW-CLIENT.md) and `source\new-client\README.md` have the rest.

## Data beside the server that shapes the gamebots

Written by tools, not meant for editing by hand; listed so that you know what they are.

| File | What it is | Read |
|---|---|---|
| `navmesh\roads.json` | A graph of roads a zone, for long walks. | Once, at first use |
| `navmesh\seams.json` | Where a zone's border can be crossed on foot. | Once, at first use |
| `navmesh\pockets.json` | Walled-off places a bot is taken out of. | Once, at first use |
| `classic-quests.json` | The classic quests' steps, monsters and rewards. | At start, and again whenever the file changes |
| `classic-quest-guides.json` | The text of the Quest Guide. | Whenever the file changes |
| `classic-otd.json` | A list of ten codes. Nothing was found that reads it. | Not known |

`AGENTS.md` has the rule for the navigation files: no global rebuild to fix one route.

## Not settings: what the server and the tools write

Reports and messages. Changing them changes nothing, and most are written over.

| File (in `runtime\server` unless said) | What it is |
|---|---|
| `pvp-request.json`, `pvp-result.json` | A tool's command to the 8v8 on a running server and the answer (`source\tools\pvp_request.py`, `scrim_test.py`, `pvp_batch.py`). |
| `logs\roams\*.jsonl`, `logs\scrims\*.jsonl` | The recording of each evening and of each match of bots. |
| `bot-world.request`, `bot-world.json` | The launcher asks for the gamebots' state; the server answers. |
| `rvr-world.json` | The state of keeps, relics and battlegrounds, for the launcher. |
| `realm-events.request.json`, `realm-events.result.json` | The launcher starts or stops a realm event; the answer. |
| `realm-event-records.sqlite3` | The history of realm events, shown in the launcher. |
| `bot-ai-delay.json` | How long the bots' thinking took, once a minute. |
| `logs\server.log`, `warn.log`, `error.log` | The server's logs. `runtime\logs\server-console.log` is the launcher's copy of its console. |
| `runtime\ruleset.txt` | A description written at setup. Nothing reads it, and its text is out of date. |
