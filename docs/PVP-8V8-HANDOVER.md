# 8v8: running it yourself

Written 2026-11-25 for the owner, to keep the 8v8 going without an assistant; brought up to date
on 2026-12-06 for `v0.1.22`, on 2026-12-07 for `v0.1.23` and `v0.1.24`, and on 2026-12-12 for
`v0.1.25`, which is what the game runs. The commands and a how-to for playing are in
[PVP-8V8-QUICKSTART.md](PVP-8V8-QUICKSTART.md). Everything here is a command to type or a file to
look at; the why of each thing is in [PVP-8V8-GUIDE.md](PVP-8V8-GUIDE.md) (how it plays) and
[PVP-8V8-ROADMAP.md](PVP-8V8-ROADMAP.md) (what was built, when and from which of your remarks).
Every other page is listed in [START-HERE.md](START-HERE.md).

## What is where

| Thing | Where |
|---|---|
| The source, and these pages | `C:\Workspace\OfflineDAoC` (GitHub: your fork `FelixGagnonB/OfflineDAoC`; `main` is what is released, and tag `v0.1.25` is what the game you play runs) |
| The game you play | `D:\OfflineDAoC`: release 0.37b with the 8v8 build installed over it. Its versions and backups are in the next section. |
| The copy for trying things | `D:\OfflineDAoC-scrim` (has `pvp-test-commands.txt`, so every `/8v8` command answers there) |
| The 8v8 code | `source\server\GameServer\bots\pvp`, the command in `source\server\GameServer\commands\playercommands\Pvp8v8Command.cs` |
| The tools | `source\tools\pvp_*.py`, `source\tools\scrim_test.py`, `source\tools\scrim_server.py`, `source\server\tools\deploy_scrim.ps1`. Every one of them, with what it is for, is in [PVP-8V8-TOOLS.md](PVP-8V8-TOOLS.md). |
| The Herald (web report over your recordings) | `C:\Workspace\daoc-herald` (GitHub: `FelixGagnonB/offlinedaoc-herald`, private). See *The recordings and the Herald* below. |

Only one server can run at a time on the game's port (10300): close the scrim server before
starting the game you play, and the other way round. (`scrim_test.py` uses other ports and can
run beside the game: see below.)

## The versions on the game you play, and how to go back

Each install kept a backup of the six files it replaced, in `D:\OfflineDAoC\deployment-backups`.
A backup folder puts back **the build that was there before that install**:

    .\tools\deploy_scrim.ps1 -Runtime "D:\OfflineDAoC\runtime" -Rollback "D:\OfflineDAoC\deployment-backups\<folder>"

| Tag | What it brought | The folder that puts this version back |
|---|---|---|
| (0.37b) | The game before any 8v8 build. | `scrim-20261125-082823` |
| `v0.1` | The first 8v8 build, 2026-11-25. | `scrim-20261125-085442` |
| `v0.1.1` | The fix of M13.9, an hour later. | `scrim-20261125-101034` |
| (between) | The evening as your session, emblems; not the 8v8 zone, not the twelve groups. | `scrim-20261125-121142` |
| `v0.1.2` | The work of the rest of that day. | `scrim-20261125-181254` |
| `v0.1.3` | That of its afternoon. **Do not go back to it:** it breaks a bot it frees from a patch. | `scrim-20261125-193110` |
| `v0.1.4` | What the first session with it found. | `scrim-20261125-214552` |
| `v0.1.5` | What an evening behind the driver on Agramon found. | `scrim-20261125-221243` |
| `v0.1.6` | Midgard's endurance buff from its own Shaman. | `scrim-20261125-231045` |
| `v0.1.7` | What a quarter of an hour on that found. The 8v8 zone is Agramon from here on. | `scrim-20261126-061919` |
| (between) | Two builds between `v0.1.7` and `v0.1.8`; the second without the driver's pace and with a server that stops for a moment every five seconds in a fight. | `scrim-20261126-071501`, `scrim-20261126-143501` |
| `v0.1.8` | The server no longer stops when a group comes out or in a fight, a Druid's pet, the driver's pace. | `scrim-20261126-170117` |
| `v0.1.9` | A group no longer stands at the end of its road, your group goes only for what it sees, who killed whom in the system window, the game's clock keeps up with the wall's, timers are cast again at a rest. | `scrim-20261126-184402` |
| `v0.1.10` | Your seven see 4,000 units, not 5,500; fighters under the group's own Extend keep to their back line; a group rests so that no timer runs out in a fight; it does not go back to one of its last three points; it walks to its resting place as one. | `scrim-20261127-005114` |
| `v0.1.11` | No way along a fight that is not the group's, a healer or caster hits a grey pet that is on it, a Bonedancer for Midgard (`mid-bd`, `/8v8 ready bd`). | `scrim-20261127-071145` |
| `v0.1.12` | An alchemist with potions beside your buffbot, the Bonedancer bot on its catalog build. | `scrim-20261127-083845` (then `pvp-weights.json` must name one zone again, `{"Real": {"EightZone": "agramon"}}`: an older build reads a list as no 8v8 zone) |
| `v0.1.13` | A pool of zones for the 8v8 zone, one drawn each evening. | `scrim-20261127-123513` |
| `v0.1.14` | More points and legs in the nine frontier zones, four groups a realm in the 8v8 zone, a group that goes for what you target. | `scrim-20261127-153435` |
| `v0.1.15` | The blow of a healer or caster at a pet that is on it. | `scrim-20261129-053051` (its `pvp-weights.json.before` is the settings file of that day) |
| `v0.1.16` | A Sorcerer that charms a pet, large shields that look small, the pieces of `/8v8 ready`, enemies shown by their realm rank. | one of the six folders from `scrim-20261129-054051` to `scrim-20261130-125323`: they hold `v0.1.16` and the untagged builds of 2026-11-29 and 30, each the build before its own install. Which one is exactly the tag was not written down. |
| (2026-11-30) | `main` as it was that day, not tagged: `/assist <name>`, dry roads, variety in the decent and strong teams, six groups a realm in the 8v8 zone. | `scrim-20261203-213646` |
| `v0.1.17` | A hurt 8v8 bot limps, as your own character does. | `scrim-20261205-145442` (it also holds `opendaoc.sqlite3.db.before-v0.1.18`, the game's database of that moment) |
| `v0.1.18` | Your own seven, a second spec for the classes, six more classes, guilds with a bench, debuffs. | `scrim-20261205-212146` |
| `v0.1.19` | The `/8v8 lineup` window: the group and the bench on one page. | `scrim-20261206-070827` |
| `v0.1.20` | The Reaver, Necromancer, Spiritmaster and Animist bots have a race their class can be; every 8v8 bot has spent the 30 creation points. | `scrim-20261206-085736` |
| `v0.1.21` | The casters among the 8v8 bots use Quickcast; a fight is found lost by who is left on each side, and a group that has lost keeps its realm abilities and instants for the next one. | `scrim-20261206-163537` |
| `v0.1.22` | From your evening as a Cleric: the shield fighter does not stand idle while somebody is on the back line and stops them before it takes your called target; under Extend nobody pushes out of the healers' reach; a caster low on power keeps it for the kill and its mezzes; the Necromancer stays by its servant. | `scrim-20261207-095124` |
| `v0.1.23` | A piece of the 8v8 gear keeps its procs and its charges; casters and healers wear two pieces that give power and discharge them, fighters two that give endurance and an elixir; a free Recharger beside your Alchemist, which your companions use too. | `scrim-20261207-195157` |
| `v0.1.24` | A group that waits for a fight to end stands 5,000 units off it and no longer in sight of it; a group that walks behind another does not follow it into a fight it has left alone; a group that goes to rest takes no place beside such a fight. | `scrim-20261211-082301` |
| (2026-12-11, 08:23) | Not tagged, the first of four builds that became `v0.1.25`; roadmap M13.84: nobody aims at a Necromancer's shade; your seven keep up when you lead; in the 8v8 zones a group roams by sight and stands by no fight; bots rest at a sitting player's pace and a rest waits for you; any character of your guild picks its emblem. | `scrim-20261211-090710` |
| (2026-12-11, 09:07) | Not tagged, from your first evening on it: a companion does not walk to your side in a fight; healers and casters that fall back spread out; `/8v8 evening <zone>`. | `scrim-20261211-172817` |
| (2026-12-11, 17:28) | Not tagged, M13.85: a group's plan from who is in it (the debuff for its own damage, nukes under it, a mezzer that nukes); a called target the group can reach; a sleeping servant is woken; a group that finds no way turns. | `scrim-20261212-062423` |
| `v0.1.25` | Installed 2026-12-12 at 06:24: the three builds above and M13.86, a slow that stayed after its root is taken off. The tag has three notes in the code and the pages of 2026-12-12 more than the file that was installed, and nothing that changes the game. | `scrim-20261213-083355` |
| (2026-12-13, 08:33) | Not tagged, roadmap M13.87, on your word: with a companion at the wheel your group turns back only from a fight its road passes, and no longer from one that is merely within 9,000 units. In the nine evenings you played on it with a companion at the wheel the group turned back from no fight that was off its road. | `scrim-20261216-091745` |
| `v0.1.26` | Installed 2026-12-16 at 09:17 on your word: the build above (M13.87) and M13.88 to M13.90. A cure goes to the member that has the thing, and you are cured of nearsight in a fight as a bot is; no piece of 8v8 gear has a proc that strikes an area; your group is on the field only in a zone of the evening or a frontier zone its road is in. **Installed now, and the newest released version.** The installed file is the one the unit tests (4,060) and an evening of bots ran on. | (made by the next install) |

Going back past `v0.1.18` has not been tried with the files a newer build has written beside the
server (`pvp-teams.json` holds each guild's bench since `v0.1.18`, `pvp-players.json` your own
seven). Copy those two and `pvp-rosters.json` somewhere first.

Files that are not in Git and that the game you play needs: `runtime\server\navmesh\zone163.nav`
(Agramon's, built for it, 34 MB; roadmap M13.27) and `runtime\server\pvp-weights.json` (below).
Delete that settings file and Thidranki is the 8v8 zone again, no Sorcerer charms, and bots rest
at a sitting player's pace.

## `v0.1.25`: what is on the game is what is released (2026-12-12)

**Since 2026-12-16 the game and the release are `v0.1.26`:** `v0.1.25` with M13.87 (the driver turns back only
from a fight its road passes, on the game since 2026-12-13) and M13.88 to M13.90 (a cure reaches the member that
has the thing and you are cured of nearsight as a bot is; no proc that strikes an area on 8v8 gear; your group
is on the field only where its road can be walked). It was built, unit-tested (4,060 passed) and tried in an
evening of bots that morning, with the server and your game closed, and the file on the game has the checksum
of that build. Nothing but its pages was changed between that build and the tag.

- **Counted in evenings you played:** M13.87 only (nine evenings, no turn back from a fight off its road).
- **Counted in evenings of bots only:** where cures went, and that no proc with a radius struck.
- **Seen by you the same day:** cured of nearsight in a fight ("Oh ya, cure nearsight works great"; as a
  Cabalist you were nearsighted 6 times and cured 4, `python source\tools\pvp_cures.py <the recording>`).
- **Unit-tested only:** that your group stays off a field its road is not on. It takes you in the game.
- **Your own weapon keeps its area proc** until you make the character ready again (`/8v8 ready <class>`).

To go back to `v0.1.25` with M13.87 (server and game closed), from `C:\Workspace\OfflineDAoC\source\server`:

    .\tools\deploy_scrim.ps1 -Runtime "D:\OfflineDAoC\runtime" -Rollback "D:\OfflineDAoC\deployment-backups\scrim-20261216-091745"

What follows is how `v0.1.25` itself was made.

Three steps of the roadmap (M13.84, M13.85, M13.86) were installed on the game you play on your
word between 2026-12-11 and 12, one after the other, and released together as `v0.1.25` on
2026-12-12 on your word ("Make sure that everything that is on play server has been committed, pushed, merged and released on github").

- **The installed file is the one built from that source.** `GameServer.dll` in
  `D:\OfflineDAoC\runtime\server` (built 2026-12-12 06:01) has the same checksum as the file the
  source tree built, and the only change to the server's source after that build is three notes
  above settings in `PvpRealmPoints.cs`, which change nothing the game does.
- **It was released without a new build.** You were in the game, so nothing was built or tested
  on the day of the release; the last run of the unit tests (4,056 passed) and the last evening of
  bots were those of the build of 06:01. The three notes have not been compiled.
- **`git stash list` shows two entries.** The newer, "draft, set aside 2026-12-12: a healer on its spot in a
  kite ...", is a change that was written and never built: you were not sure it was needed (roadmap, *What is
  open*). The older, "M13.84 working tree before the caster plan", is the work of M13.84 without M13.85,
  kept in case the plan was to come out again. It is of no use now: `git stash drop stash@{1}` removes it.

The steps of a release, for the next one, from `C:\Workspace\OfflineDAoC` in PowerShell (look at
what `git status` lists before the second line; nothing of your game may be among it):

    git status
    git add -A
    git commit -m "8v8: <what it is>"
    git push -u origin <the branch>
    gh pr create --fill
    gh pr merge --merge
    git switch main
    git pull
    git tag v0.1.27
    git push origin v0.1.27
    gh release create v0.1.27 --title "8v8 v0.1.27: <what it is>" --notes "<what it brought>"

To go back to `v0.1.24` (server and game closed):

    .\tools\deploy_scrim.ps1 -Runtime "D:\OfflineDAoC\runtime" -Rollback "D:\OfflineDAoC\deployment-backups\scrim-20261211-082301"

`"RestRegainsPercentPerSecond": 5` in `pvp-weights.json` can stay: 5 is what `v0.1.24` has built in.

## What to keep a copy of

None of these is in Git, and nothing makes a copy of them for you:

| What | Where | Why |
|---|---|---|
| Your characters and the world | `D:\OfflineDAoC\runtime\data\opendaoc.sqlite3.db` | The whole game: characters, items, guilds. Copy it with the server closed. |
| Your companions, the guilds, your choices, your settings | `pvp-rosters.json`, `pvp-teams.json`, `pvp-players.json`, `pvp-weights.json` in `D:\OfflineDAoC\runtime\server` | Names and realm points of your seven, the 108 guilds and their records, your line-ups, your settings. |
| Agramon's navigation mesh | `D:\OfflineDAoC\runtime\server\navmesh\zone163.nav` | Built for this fork, 34 MB; the game does not ship it. |
| The Herald's history | `C:\Workspace\daoc-herald\state\events` | The only record of an evening once its full recording is deleted. |
| The install backups | `D:\OfflineDAoC\deployment-backups` | Each puts an earlier version back. |
| The assistant's one-off scripts | `C:\Workspace\OfflineDAoC-session-scripts` | 130 short scripts that made the roadmap's counts from recordings, copied from a temporary folder on 2026-12-12. Examples only: not checked, not kept up. |
| The assistant's notes of your decisions | `C:\Users\Felix\.claude\projects\C--Workspace-OfflineDAoC\memory` | Some thirty short text files: what you decided and why, by date. Claude Code reads them at the start of each session in this folder; another assistant does not know of them. `AGENTS.md` has the short form. |

## Build, test, install

In PowerShell, from `C:\Workspace\OfflineDAoC\source\server`:

    dotnet build "Dawn of Light.sln" -c Release --nologo -v q
    dotnet test Tests/Tests.csproj -c Release --no-build --nologo

Try a build before it goes to the game you play, in one go:

    python source\tools\scrim_test.py

It builds, runs the unit tests (4,021 at `v0.1.24`; 4,056 at `v0.1.25`; 4,060 at `v0.1.26`), installs the build on the copy for trying
things (with a backup), starts that copy's server on its own ports (10310 and 10410, which no
game client uses), runs an evening of bots for eight minutes, reads the server's log and the
recording, stops everything again and says PASSED or FAILED; the same is kept in
`D:\OfflineDAoC-scrim\runtime\logs\scrim-test-last.txt`. `--minutes 15` is a longer evening,
`--groups 8` a smaller one, `--skip-build` tries what is built. It does not start while you are
on the copy yourself.

**Do it when you are not playing.** It was meant to run beside the game, but a build, the unit
tests or a second server froze your fights twice in late November, and two servers take the memory
of two (some 4 to 5 GB each).

Install the build by hand (the server and the game client of that folder must be closed; the
launcher may stay open, and so may the other game). The script runs the tests again, keeps a
backup of the six files it replaces and prints the line that undoes it:

    # the copy for trying things
    .\tools\deploy_scrim.ps1 -Apply
    # the game you play
    .\tools\deploy_scrim.ps1 -Runtime "D:\OfflineDAoC\runtime" -AllowPlayed -Apply

    # undo: the folder is the one the install printed
    .\tools\deploy_scrim.ps1 -Runtime "D:\OfflineDAoC\runtime" -Rollback "D:\OfflineDAoC\deployment-backups\<folder>"

Without `-Apply` it only says what would change. `-AllowPlayed` is needed once the folder has an
`account.txt`, which it has as soon as its launcher was opened. Only `GameServer.dll` and its
`.pdb` are replaced (in `server`, `server\lib` and `server\win-x64`): your characters, the world
and the files below are not touched.

**A change from start to release**, in the order you gave on 2026-12-03: switch to `main` and
pull; make a new branch; build and unit-test; `scrim_test.py`; read the recording to see that the
change does what it should; install on the game you play; then a pull request, merge, a tag
`v0.1.x` and a GitHub release (`gh release create v0.1.22 --title "..." --notes "..."`).

After a change to a setting's class (`PvpWeights` and the classes it holds), write the settings
page again: `python source\tools\pvp_weights_doc.py`. It builds nothing.

## An evening on the game you play

1. Start the game with its launcher as always. Leave the gamebot population at 0.
2. A new character: `/8v8 ready` lists your realm's builds, `/8v8 ready <build> confirm` makes
   the character level 50 with that build. The evening begins at once, and from then on each
   time you come in: guilds of every kind in tonight's zones, everybody from realm rank 1
   level 1. You are not moved: `/8v8 go emain` takes you to the frontier, where your seven join
   you; out of the frontier they wait off the field and the evening goes on.
3. Once: `/8v8 guild <name>` (your seven wear it). A second character joins it with
   `/8v8 guild join <name>` and plays with the same companions.
4. Your seven: `/8v8 lineup` opens the window of your group and the bench. Click a companion and
   a build (either first) to change a place; `Main` and the other ready-made groups take a whole
   group in one click; `Bring them in` changes the group there and then, out of a fight.
5. In the evening: `/8v8 call ...` (push, regroup, hold, engage, extend, assist, control,
   retreat, rest, die, abilities), `/8v8 who`, `/8v8 go <zone>`, `/8v8 rivals`, `/8v8 ranks`,
   `/8v8 drive off|on`, `/8v8 lead off|on`, `/8v8 calls off|on`. `/8v8 evening <zone>` ends
   your evening and begins one with that zone as its 8v8 zone (not in a fight).
6. It ends when you leave the game. Everything earned is kept.

To have every `/8v8` command on the game you play too (`prime`, `stop`, `status`, `setup`, a
trial at rank 8 and so on), put an empty file `pvp-test-commands.txt` in
`D:\OfflineDAoC\runtime\server`.

## The files beside the server

In `runtime\server` of each install. They are your game: none of them belongs in Git. What is
in each of them, key by key, and every other file or table that holds a setting of the game, is
in [SETTINGS-FILES.md](SETTINGS-FILES.md).

| File | What it holds |
|---|---|
| `pvp-rosters.json` | Your companions, by guild: names, what they have earned |
| `pvp-teams.json` | The guilds: kind, their members (the eight of their making, then a bench), the rank they began at, their record against you (the pool `world` is the one your evenings use) |
| `pvp-players.json` | What you chose: lead and drive on or off, your group or your own seven, zone, number of groups |
| `pvp-test-commands.txt` | Its presence opens the test commands to a player |
| `pvp-weights.json` | Optional. Any number of the game's weights, to change one without a build (below) |
| `logs\roams\*.jsonl` | A recording of each evening (below) |

Deleting `pvp-teams.json` gives a fresh world of guilds at rank 1 level 1 on the next evening
(and forgets your rivals). Deleting `pvp-rosters.json` gives seven new companions at rank 1.

## Changing a number without building

A file `pvp-weights.json` beside the server replaces the weights it names; the rest stay as
built. **All 403 of them, with what is built in and what each does, are in
[PVP-8V8-SETTINGS.md](PVP-8V8-SETTINGS.md)**, a page a tool writes from the code; how the file is
spelled and what happens to one that cannot be read is at its top. The ones you are most likely
to want, with what is built in:

    {
      "Real": {
        "EveningAtLogin": true,
        "EveningGroups": 12,
        "GuildsBeginAtTheBottom": true,
        "RealmPointRate": 5,
        "EnemyKeepsUp": true,
        "EightZone": "thid",
        "EightZoneGroups": 6,
        "SorcererCharms": false,
        "EnemyNamesHidden": true,
        "EightZoneRestSeconds": 120,
        "CleanZonesHaveNoAdds": true,
        "RestRegainsPercentPerSecond": 0,
        "TeamRestsAtMostSeconds": 150
      },
      "Plan": {
        "Enabled": true
      },
      "Abilities": {
        "GroupPurgeApartSeconds": 15,
        "SpeedOfSoundApartSeconds": 40,
        "GroupAbilityApartSeconds": 30,
        "KeptInALostFight": true,
        "InstantsKeptInALostFight": true,
        "InstantsKeptFromRecastSeconds": 0
      },
      "Lost": {
        "Enabled": true,
        "MainHealerWeighs": 200,
        "SecondHealerWeighs": 150,
        "AgainstPercent": 200,
        "WithNobodyLeftToKill": true
      },
      "QuickCast": {
        "Enabled": true,
        "AtPowerAbovePercent": 15,
        "TakenBackWhenFree": true
      }
    }

The game you play has this one today (2026-12-12; the last line is your own of that morning):

    {
      "Real": {
        "EightZone": "agramon, breifine, cruachan, collory, jamtland, uppland, yggdra, pennine, sauvage, snowdonia",
        "SorcererCharms": true,
        "RestRegainsPercentPerSecond": 5
      }
    }

The copy for trying things has the first two and not the third: bots there rest at the built-in pace.

- `EveningGroups`: groups of each realm (20 at most: with 24 the server stalled for seconds at a
  time in a test; eight was the number until 2026-11-25).
- `CleanZonesHaveNoAdds`: the nine clean frontier zones are played as the 8v8 zone is.
- `RealmPointRate`: how many times the game's realm points a kill is worth.
- `EnemyKeepsUp`: no enemy fights below your group's average rank.
- `EightZone`: the zone where nobody adds, by the word `/8v8 go` takes (`""`: none; `"agramon"`
  needs `zone163.nav` in `runtime\server\navmesh`, which the game does not ship: roadmap M13.27).
  Several words with commas between make a pool of which each evening has one, not the one of
  the evening before (M13.56).
- `EightZoneGroups`: guilds of each realm in the 8v8 zone at the most, and never more than a
  third of the realm's (6 since 2026-11-30, 4 since `v0.1.14`, 2 before). With twelve groups a
  realm that is four.
- `EightZoneRestSeconds`: how long a group that has just fought is left alone there.
- `RestRegainsPercentPerSecond` (M13.84, M13.86): what a resting 8v8 bot regains of its health,
  power and endurance each second. 0, as built since `v0.1.25`, is a sitting
  player's pace (the game's own regeneration: a caster is full after two to three minutes); 5 is
  full in twenty seconds, which is what was built in up to `v0.1.24` and what the game you play
  has. Whatever it is, since `v0.1.25` a rest waits for you while you are not full and sit or cast.
- `TeamRestsAtMostSeconds`: how long a team of bots rests at the most (150; 40 up to `v0.1.24`).
- `Plan` (since `v0.1.25`; M13.85): `Enabled` false and every member
  chooses as it did before a group had a plan. Its fourteen other numbers are on the settings page.
- `Kill.OutOfReach` (-300, since `v0.1.25`): what a called target loses when under half of those who
  would attack it can reach it. 0 and a call is made as it was.
- `SorcererCharms`: on, an 8v8 Sorcerer or Mentalist makes itself a monster of level 48 and
  charms it before it sets off (off as built, on in the game you play since `v0.1.16`; M13.60).
- `EnemyNamesHidden`: an 8v8 bot of another realm is shown by its realm rank's title, its guild
  under it (M13.63).
- `Lost` (since `v0.1.21`, M13.80): when a group finds its fight lost. A living Cleric, Druid or
  Healer weighs `MainHealerWeighs` to a hundred for anybody else, a Shaman, Friar, Warden or Bard
  `SecondHealerWeighs`; lost when the enemy weighs `AgainstPercent` to a hundred of your side.
  Raise `AgainstPercent` (to 250, say) and "THIS ONE IS LOST!" comes later; `Enabled` false and
  it is never said, no guild breaks off and no bot holds its timers back.
- `KeptInALostFight`, `InstantsKeptInALostFight`: what a lost group keeps for its next fight.
  `InstantsKeptFromRecastSeconds` 60 would keep only the instants with a timer of a minute or more.
- Since `v0.1.23` (M13.82): `PowerCharge.BelowPowerPercent` (40) and `PowerCharge.BelowEndurancePercent` (30):
  under that share of its power a caster or healer discharges a worn piece in a fight, under that share of
  its endurance a fighter does, or drinks its elixir. `PowerCharge.DrinksElixir` false and a fighter has its
  worn pieces only; `PowerCharge.Enabled` false and no bot discharges or drinks anything.
- Since `v0.1.22` (M13.81): `Order.ExtendWithinOfHealers` (1,600; 0 and nobody is held to its healers under
  Extend) and `Order.ExtendFightersStayWithin` (1,000; now the shield fighter's reach for the kill target
  under Extend too). `Peel.NeverIdleUnderThreat` and `Peel.CalledTargetAtAnyDistance`: false and the
  shield fighter chooses as it did. `SupportBelowPowerPercent` (40; 0 is off) and `SupportOnLowPower`
  (-80): what a resist debuff, a disease and an amnesia lose when the caster's power is low.
  `Servant.ShadeStaysByItsServant` false and the Necromancer stands where any caster would;
  `Servant.ShadeStaysWithin` (1,000) is how far it lets its servant get.
- `QuickCast` (since `v0.1.21`): `Enabled` false and no bot presses it. `SpentOn` is the list of
  the game's spell types it is used for; to take nearsight out, give the whole list without it:
  `"SpentOn": ["DirectDamage", "DirectDamageWithDebuff", "DamageSpeedDecrease", "Lifedrain",
  "Bolt", "Mesmerize", "Stun", "SpeedDecrease", "Amnesia", "CureMezz", "Heal",
  "SummonTheurgistPet"]`.

The file is read each time an evening begins, so by the code leaving the game and coming in
again is enough (not tried); restarting the server is the sure way. A file with a mistake in it
is not used at all and nothing on your screen says so, so check it after each change:

    python source\tools\pvp_weights_doc.py --file "D:\OfflineDAoC\runtime\server\pvp-weights.json"

It says whether the server can read the file, which names it will pass over (a misspelled
setting, with the one you probably meant) and what the file changes. It starts nothing. Not in
that file (they are in the code): how often each kind of guild leaves a resting group alone
(`PvpRoam.LetsRestPercent`: elite 95 in a hundred, strong 90, decent 80, hunter 50, adder 25,
clingy 20, bad 10), the size of a pack
(`PvpTeamPool.PackMost`, 3), what each kind is like (`PvpPrimeTime.cs`, `PvpStyles.cs`), the five
levels of play (`PvpNotice.cs`), the builds and ready-made groups (`PvpBuildCatalog.cs`), each
realm's core and the benches (`PvpGuildBench.cs`), the race of each class
(`PvpBuildCatalog.RaceOf`).

## Changing the realm ability orders

They are your lists in [DAoC-1.65-8v8-RA-Progressions-v3.md](DAoC-1.65-8v8-RA-Progressions-v3.md).
Edit a list there, then from `source\tools`:

    python pvp_ra_check.py ..\..\docs\DAoC-1.65-8v8-RA-Progressions-v3.md     (checks it, changes nothing)
    python pvp_ra_orders.py ..\..\docs\DAoC-1.65-8v8-RA-Progressions-v3.md    (writes the game's lists and the page)

then build, test and install. What a class may train at all is in
[PVP-8V8-REALM-ABILITY-MENU.md](PVP-8V8-REALM-ABILITY-MENU.md). A bot only presses the abilities
it has a rule for; the check says so if a list has another. The lists of the Friar,
Necromancer, Reaver, Thane, Animist, Valewalker, Bonedancer and the healing Warden are the
assistant's, from what each may train here: yours to correct.

## Looking at a fight afterwards

To watch a fight in your browser, double-click `source\tools\review_my_fights.cmd`; how to read
the page is in [PVP-8V8-QUICKSTART.md](PVP-8V8-QUICKSTART.md), *Reviewing your fights*. In text:

From `source\tools`, with a recording of the install you played on:

    python pvp_myfights.py "D:\OfflineDAoC\runtime\server\logs\roams\<file>.jsonl"          (your fights, one line each)
    python pvp_myfights.py "D:\OfflineDAoC\runtime\server\logs\roams\<file>.jsonl" last     (the last one in full)
    python pvp_kinds.py "D:\OfflineDAoC\runtime\server\logs\roams\<file>.jsonl"             (what each kind of guild did)

The newest file in `logs\roams` is the evening you just played.

Every other way into a recording (how the groups held together, a picture of a fight, the whole
zone to play back, and `pvp_lines.py` for a question of your own such as "what did my Sorcerer
cast") is in [PVP-8V8-TOOLS.md](PVP-8V8-TOOLS.md), with what each line of a recording means.

## The recordings and the Herald

Every evening writes one file to `D:\OfflineDAoC\runtime\server\logs\roams`, 100 to 370 MB for
a long evening. On 2026-12-06 there were 59 of them, 12 GB.

**Who reads them:**

- The fight pages (`review_my_fights.cmd`) and the text tools above read the full recording.
  A page that is written stays as a file in `D:\OfflineDAoC\runtime\logs\fights`, but the list
  is made from the recordings that are still there.
- The Herald reads each recording once and keeps a slim copy of it (about 0.4% of its size) in
  `C:\Workspace\daoc-herald\state\events`. All of its pages are rebuilt from those slim copies.
  On 2026-12-06 every finished recording had one.

So a full recording can be deleted once the Herald has its slim copy and you no longer want to
replay that evening or have it analysed second by second. Nothing deletes them for you. A
sensible habit: keep the last two or three weeks, delete older ones by hand with the server
closed, and keep a copy of `C:\Workspace\daoc-herald\state\events` (40 MB) somewhere safe, since
it is then the only history of those evenings. That folder is not in Git.

**Running the Herald:** in `C:\Workspace\daoc-herald`, `docker compose up -d --build`, then
`http://localhost:8080`; or without Docker, in PowerShell:

    $env:DAOC_ROAMS="D:\OfflineDAoC\runtime\server\logs\roams"; $env:DAOC_ROSTERS="D:\OfflineDAoC\runtime\server\pvp-rosters.json"; $env:DAOC_STATE="C:\Workspace\daoc-herald\state"; python -m herald

It never writes to the game. The Docker container (`daoc-herald`) has been running since
2026-12-01 and was seen on 2026-12-06 to pick up that morning's evening six minutes after it ended.

**The copy for trying things** was cleaned on 2026-12-06: its 326 oldest build backups and its
bot-only recordings from before 2026-12-04 were deleted (53 GB). Every recording you played in
there was kept. Its backups and bot recordings can be deleted again whenever you like; they
are only test output.

## What nobody has seen in a client yet

As of the morning of 2026-12-06, before your session of that day, with the builds since added on
top. Built and tested by the automated tests and by fights and evenings of bots on the copy for
trying things:

- **`v0.1.26`, installed 2026-12-16 at 09:17 (M13.88 to M13.90; its M13.87 you have played nine evenings
  on):** you played one evening on it as a Cabalist that day and said the cure of nearsight works great.
  Nothing written down from you on the rest: cures landing on the member that is mezzed or diseased; no area proc on
  a bot's weapon or on pieces from `/8v8 ready`; your seven waiting off the field while you stand in a
  frontier zone that is not of the evening, and "/8v8 go <zone>" told to you there. Nobody has said how the
  driver of M13.87 looked from behind it.

- **`v0.1.25`, installed in four builds between 2026-12-11 08:23 and 2026-12-12 06:24 (M13.84 to
  M13.86):** you have played three evenings on them (a Cleric with a caster group twice on 2026-12-11, a Hero on 2026-12-12). What
  you reported from them is in the roadmap and was built on. Nothing was written down from you on
  whether any of this looked right: your seven keeping up when you lead; a rest going on while
  you sit ("We are ready. Sit until you are; stand up when you want to go."); the emblem on a
  character that joined your guild; `/8v8 evening <zone>`; enemies hitting a Necromancer's servant
  and not its shade; groups in the 8v8 zone walking on and not standing by a fight; your Cabalist
  debuffing before the nukes; a call moving off a target your casters cannot reach. Cannot be
  shown by bots at all, and so read in the code and unit-tested only: you at the wheel, the rest
  that waits for you, the emblem, your own nukes counted for the group's plan. The slow that
  stayed on your Eldritch was not reproduced; the fix was made from reading the code.

- **`v0.1.18`, not yet played on the game you play:** the Friar, Necromancer, Reaver, Thane,
  Animist and Valewalker and the second specs; the healing Warden; guilds picking eight from a
  bench (your 108 guilds get their benches the first time an evening begins on this build); a
  group of casters falling back sooner; the Mentalist's stun, heals, charm and damage over time;
  the Light Eldritch's area mez; instant debuffs. On the copy for trying things you saw an
  Eldritch or Enchanter debuff a fighter before its nuke.
- **`v0.1.24`, installed 2026-12-07 at 19:51 and not yet played:** everything in it (M13.83). Counted in
  recordings of bots only (five evenings): how near a group that is in no fight stood to a fight, and the
  groups that stepped back from one. Not seen in any of them, so read in the code and its unit test only: a
  group that walks behind another standing off the fight that one is in. To look for in your evenings: an
  enemy group standing in sight of your fight, and "steps back from the fight it waits by" in the recording.
- **`v0.1.23`, installed 2026-12-07 at 09:51 and not yet played:** everything in it (M13.82). Counted in
  recordings of bots only: the pieces each build wears, what was discharged and drunk and for how much, the
  game's two minutes between two pieces, a weapon's procs. Not tried at all, since it takes a client: speaking
  to the Recharger and handing it a piece, your own pieces after `/8v8 ready`, and your companions filling
  theirs beside it (bots of a group without a player did, on the copy for trying things). Not counted: the
  procs of armour and the ablatives, which a recording does not name; whether fighters run out of endurance
  less (one evening of bots, within what it was before).
- **`v0.1.22`, installed 2026-12-06 at 16:35 and not yet played:** everything in it (M13.81). Counted in
  recordings of bots only: the shield fighter's choice, the reach under Extend, what casters cast when low
  on power, the Necromancer by its servant. Run in no evening at all, since no evening of bots has a player
  in it: what your shield fighter does on `/8v8 call assist` (it stops whoever is on your back line, then
  takes your target however far). Not measured for want of time under Extend: the Minstrel, about two
  minutes in all.
- **`v0.1.21`, installed 2026-12-06 at 08:57 and not yet played:** Quickcast for the casters
  (when it is pressed, what it is spent on, taking it back), the new measure of a lost fight,
  and a lost group keeping its realm abilities and instants. Read in recordings of bots only.
  The "THIS ONE IS LOST!" call of your own seven by the new measure has run in no evening at
  all: no evening of bots has a player in it. To change its weights without building, see
  `Lost` and `QuickCast` in *Changing a number without building*.
- **`v0.1.20`, installed 2026-12-06 after your morning's evening and not yet played:** the
  races of the Reaver, Necromancer, Spiritmaster and Animist bots, and the bots' creation
  points. Read in recordings of bots only; nobody has looked at these bots in a client.
- **`v0.1.19`:** you tried the `/8v8 lineup` window on the copy for trying things ("Ok it seems
  to work"); whether `Bring them in` was tried in a running evening was not said.
- **`v0.1.17`:** the limp of a hurt bot was installed before your evenings of 2026-12-04;
  nothing was written down about how it looked.
- **Of the list of 2026-11-25:** the evening at login, `/8v8 guild` and `/8v8 who` have been
  played since. Nothing was written down about `/8v8 call die`, a click in a fight no longer
  bringing a group that stands by, your companions sprinting on a called retreat, cures at rest,
  the two Bards sharing speed and endurance, or the test commands kept from a player.

## Known and left as they are

- Your own character runs about 305 to 320 on the road where your companions run 390 with the
  same song; not explained.
- Speed of Sound is 189% of a walk, slower than the Bard's best song (204%); it replaces the song
  for its thirty seconds. The server's stock number.
- Only the Hero peels in the Hibernian line-ups; in your group that is you.
- A group's order (push, extend, regroup) changes two to four times a minute in an even fight.
- The kinds' habits, the levels of play and the slow hands of a bad group are first guesses.
- Thirteen of your realm ability lists cost more than the cap gives (their last steps are never
  bought) and eight end short of it; the page of the orders says which.
- The Sorcerer is under 15% of its power for half of a fight and more.
- A group of casters that falls back leaves the Animist's turrets behind, as in the game.
- A group that never left its start was seen once (2026-11-26, an Eldritch that stood for nine
  minutes); the cause is not known (roadmap M13.44, closed unread on the owner's word, 2026-12-06).
- The number of groups out in an evening stays what it was: a population that rises and thins
  is not built (M11.4, closed on the owner's word, 2026-12-06: guilds that log off and the bench do enough).
- A raised bot has no resurrection sickness and no six seconds without damage; a raised player
  has both. Left on your word (2026-12-06: "let's ignore it for the bots/companions").
- In the 8v8 zone a bad or casual group attacks a group that has just fought (2026-12-07: "That's
  fine as is, they are bad/casual, just like it was back in the days with real humans").
- Under Speed of Sound a stunned or mezzed character keeps running and cannot attack: the game's
  1.65 behaviour, on your word (2026-12-07).
- A called Push or Engage does not take the nearest enemy group your seven see (2026-12-11:
  "Let's leave the push or engage as is for now").
- Albion's group of fighters with a Necromancer lost six of six matches of bots: the Necromancer
  had no servant for 43% of its time in a fight (M13.85). Not fixed.
- A Theurgist is under 30 power for a quarter to a half of a fight (M13.85). Nothing built for it.
- The creation points of the Minstrel, the Skald and the Valewalker bots are spent as a melee
  class's (15 strength, 10 constitution). That was the assistant's choice: those three were in
  none of the lists the owner answered (roadmap M13.79). The character you play is not changed
  by any of this.
