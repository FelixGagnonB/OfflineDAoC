# 8v8: how to play it

You and seven companion bots against groups of eight. Everything is typed as `/8v8 ...` or picked
in a window. This is the long player's guide, gone through on 2026-12-06 for `v0.1.19` (`v0.1.20`, of the same day, changed the bots' races and attributes only; `v0.1.21` added Quickcast and "When a fight is lost", both under Realm abilities; `v0.1.22` is the section *What the bots do since `v0.1.22`*, `v0.1.23` the section *Procs, charges and the Recharger since `v0.1.23`*; `v0.1.24` is three sentences under *Where they go*; `v0.1.25` is the section *What the bots do since `v0.1.25`*); the short
one is [PVP-8V8-QUICKSTART.md](PVP-8V8-QUICKSTART.md), the plan and what is still unfinished are
in [PVP-8V8-ROADMAP.md](PVP-8V8-ROADMAP.md), and every other page is listed in
[START-HERE.md](START-HERE.md).

## In short

On the game you play:

1. `/8v8 ready <build> confirm` once: your character becomes level 50 with that build's class,
   spec and gear (`/8v8 ready` alone lists your realm's builds).
2. The evening begins by itself, then and at every login. `/8v8 go <zone>` takes you to a fight.
3. `/8v8 lineup` opens the window of your seven companions.

On a server with the test commands (the copy for trying things), also:

1. `/8v8 setup`: pick a single fight or a roam, then click **Start**.
2. `/8v8 stop` ends whatever is running and removes every 8v8 bot.

## Playing an evening (the play install, from v0.1)

Built 2026-11-24. It is how the owner has played since 2026-11-25.

- **You come in and the evening begins.** With an 8v8 character (level 50, made with
  `/8v8 ready <build> confirm`, typed once) it begins a few seconds after you enter the game:
  guilds of every kind come out in tonight's zones and everything earned is kept. You are not
  moved: in a frontier zone your seven are with you, elsewhere they join you when you get there.
  The number of groups and your line-up are the ones of your last evening.
- **Everybody begins at realm rank 1 level 1**, your group and every guild, whatever its
  kind. A bad pack is a pack and an elite team plays as one from the first evening; their
  ranks are what they earn while you are in the game.
- **It is your session, not your place.** It begins at your login, where you stand, and ends
  when you leave the game. Out of the frontier (the capital, a trainer) it goes on: your seven
  wait off the field, where nobody can attack them, and are beside you again when you are back in
  a frontier zone, on foot or with `/8v8 go <zone>`.
- **What you type:** `/8v8 evening`, `/8v8 call ...`, `/8v8 calls`, `/8v8 lead`, `/8v8 drive`,
  `/8v8 guild <name>`, `/8v8 guild join <name>`, `/8v8 guild emblem`, `/8v8 lineup`, `/8v8 who`,
  `/8v8 go <zone>`, `/8v8 rivals`, `/8v8 ranks`,
  `/8v8 corpse`, `/8v8 ready`. Everything else in this guide (`prime`, `roam`, `play`,
  `setup`, `status`, `stop` and the rest) is for trying things: it answers on a server that
  has the file `pvp-test-commands.txt` beside it (the scrim server has), or for a game
  master.
- **`/8v8 who`** says, for each zone of the evening, how many groups every realm has in it
  and of what kinds: "Emain Macha (you are here): Albion 3: 2 bad, 1 decent. Midgard 1: 1
  casual. Hibernia 2: yours, 1 elite."

## The three ways to play

| | What it is | Groups | Rank and realm points |
|---|---|---|---|
| **Practice** (Lane or Basin) | One fight against one enemy group, for trying things. | 2 | Everybody at the rank you pick. Your timers are reset. Nothing is earned. |
| **Real** (Lane or Basin) | The same one fight, for keeps. | 2 | Everybody at the rank it has earned, from rank 1. Kills earn realm points that are kept. No timer is reset. |
| **Roam** (Emain Macha or Thidranki) | A session that goes on from fight to fight until you stop it. | 6: two of each realm, yours one of them | Always the Real rules. |
| **Prime time** (the frontiers) | An evening: guilds of every kind out in three of the twelve frontier zones (more zones with more groups). | 24 by default: eight of each realm, yours one of them | Always the Real rules. Each guild has the rank of its kind and of what it has earned. |

Picking **Real** does not start the roam: Real and Practice are the rules of a single fight. The
six groups are the **Roam** and **Thidranki** starts. Prime time is typed (`/8v8 prime`); it is
not in the setup window yet.

### A single fight: Lane or Basin

- **Lane**: face to face, 6,000 units apart. The quickest way to a fight.
- **Basin**: opposite ends of a basin in Emain Macha, out of sight. The enemy patrols and you find
  each other.
- The same command or **Start** again is the rematch.

Typed: `/8v8 play mid` (practice, lane), `/8v8 play mid 5 basin` (rank 5, basin),
`/8v8 play mid real` (real rules). Add `follow` to let your Bard, Skald or Minstrel lead on the
road while you stick to it.

### The roam

`/8v8 roam` (Emain Macha) or `/8v8 roam thid` (Thidranki), or the **Roam** and **Thidranki**
starts of the setup window.

- **Six groups**: yours, a second one of your realm, and two of each other realm. Each is its
  realm's main line-up. A group fights any group of another realm.
- **Where they start.** Emain Macha: Albion and Midgard in front of their portal keeps, Hibernia
  in front of Dun Crauchon, each a similar walk from the middle of the zone. Thidranki: each realm in front of its
  portal keep, round a middle; the groups there meet sooner and more often two by two.
- **You lead, and you pick the fights.** Your seven travel behind you, the Bard on its speed
  song, and pass by any enemy group you do not take on. Target an enemy within sight (6,500
  units), or get attacked, and they take their rows, the Bard goes to its endurance song, and
  the group fights.
- **Adding on a fight.** A group of bots that comes on a fight already going on joins it about
  one time in seven (15%) and otherwise stands off until it is over. If the other side adds on its
  realm-mate in a fair fight, it joins after all. Your own group does what you do.
- **Walking by a fight.** Groups that are fighting each other leave you alone as you pass. They
  turn on you only if you attack one of them.
- **A wipe.** About thirty seconds after your whole group is down you all stand up at your start,
  without resurrection sickness. `/release` takes you there at once; your group stands up there
  when the rest of it is down too.
- **Nobody is fought at its own start.** A group of bots leaves a group alone that stands within
  3,500 units of its own start point, unless that group attacks it.
- **What the others are doing.** `/8v8 status` lists every group of the roam: at its start buffing (and when it
  leaves), roaming, fighting whom, resting, waiting by a fight, or wiped (and when it stands up), with how
  many of it are alive and how far and which way it is from you ("16,900 north-west of you").
- **Resting.** After a fight a group of bots with a member under 60% walks off its road to a place out of
  the way, rests there for up to forty seconds, and comes back. It gets up if an enemy comes within 5,000
  units.
- **Realm points.** A kill is worth what a player of that level and rank is worth, five times
  over, shared among the members of the groups that were fighting the dead one's group and are
  near. Standing by a fight earns nothing. Yours go on your character.
  Every group keeps what it earns from one session to the next: `/8v8 ranks` lists them.

### Prime time

`/8v8 prime` starts an evening in the old frontiers by hand. The evening that begins at your
login on the game you play is the same thing, with twelve groups a realm and an 8v8 zone, and it
is what the owner plays; the command is for trying things.

- `/8v8 prime [zone] [number] [one|all]`. *zone* is where you begin: `emain` if you give none;
  `thid` is Thidranki alone. *number* is the groups of each realm: 8 if you give none, 16 at
  most. `one` keeps the evening in that one zone; `all` puts it in all twelve.
- **To try things:** add `rank` and a realm rank, `/8v8 prime emain 8 rank 8`. Your seven come at
  that rank with its realm abilities, you are raised to it with the points to spend at `/train`,
  and your group earns nothing that evening. Your next real fight or evening puts you back at
  what you have earned (realm abilities bought above it are handed back). *Automated test only.*
- **The zones.** Twelve, four in each realm's frontier:

  | Frontier | The zone the others ported to | The zones behind it |
  |---|---|---|
  | Hibernia | `emain` (Emain Macha) | `breifine`, `cruachan` (Cruachan Gorge), `collory` (Mount Collory) |
  | Midgard | `odin` (Odin's Gate) | `jamtland` (Jamtland Mountains), `uppland`, `yggdra` (Yggdra Forest) |
  | Albion | `hadrian` (Hadrian's Wall) | `pennine` (Pennine Mountains), `sauvage` (Forest Sauvage), `snowdonia` |

  An evening is not in all of them: it has one zone for every four groups of a realm, so two
  with eight groups, three with twelve, four with sixteen (and the 8v8 zone besides). They are the zone you begin in, Emain
  Macha, and others drawn anew each evening, Odin's Gate and Hadrian's Wall four times as
  readily as a zone behind them. `/8v8 who` begins with the zones of the evening.
- **What a zone is like.** Emain Macha is where **the crowd** is. Odin's Gate and Hadrian's Wall
  are **mixed**. The nine behind them are **clean**: no pack and no group that stays near others
  goes there, a group that adds seldom. In a zone behind, the realm whose frontier it is starts
  in front of one of its keeps; the two others had no keep and no porter there, so each comes in
  at a place of its own at the edge. A keep's guards leave the bots alone. They do not leave you
  alone when the keep is not your realm's, and the points keep 9,000 away from every keep.
- **Who is out.** Guilds, each with a name its members wear, a kind, its own eight and a rank.
  They are kept from evening to evening (`pvp-teams.json` beside the server), with their records.
  The names are invented; you can put guilds you remember in the file.

  | Kind | Share | Walks | Adds on a fight | Its eight | Rank it began at | Where it is |
  |---|---|---|---|---|---|---|
  | Bad | 30% | in a pack of two to three | always, and without counting the enemy | one or two healers, speed six times in ten, anybody | 1 to 3 | the crowd; sometimes a mixed zone; never a clean one |
  | Casual, stays near others | 15% | 1,800 to 3,500 behind a group of its realm (maybe yours) | nine times in ten | two healers, speed, anybody | 2 to 4 | where its group is; it picks none in a clean zone |
  | Casual 8v8 | 15% | alone | eight times in ten | the main group with one or two changed | 3 to 5 | the crowd and the mixed zones; a clean one now and then |
  | Decent 8v8 | 15% | alone | never | the main group | 4 to 6 | everywhere |
  | Strong 8v8 | 15% | alone | never | the main group | 6 to 8 | the clean zones first, then the mixed |
  | Elite 8v8 | 5% | alone, leaning to the quiet ground | never | the main group | 8 to 10 | the clean zones; never the crowd |
  | Elite, hunts the zerg | 5% | alone, toward the nearest enemy groups that walk together and that nobody is fighting yet | never: a pack somebody is on already is theirs | the main group | 8 to 10 | the crowd; sometimes a mixed zone; never a clean one |

  **A guild is more than eight** (since `v0.1.18`, 2026-12-05; run with bots only before the
  owner's session of 2026-12-06). The table's "its eight" is the eight a guild was made with.
  Each guild now keeps ten to twelve members, those eight first and then a bench, and picks
  eight every evening and each time it logs in again; a member keeps its name and realm points
  while it sits out and earns nothing that evening.
  - *The core.* Decent, strong and elite guilds and the hunters always field their realm's core.
    Albion: the Enhancement Cleric, the Mind Sorcerer, the Minstrel and the Paladin, with a
    second healer that is the Rejuvenation Cleric or the healing Friar. Midgard: both Healers,
    the Shaman and the Skald. Hibernia: the Nurture Druid and the Bard, with a second healer that
    is the Regrowth Druid or the Warden.
  - *Built around something.* The other seats make the group a **train** (two fighters or more,
    one caster at the most; the Necromancer only here), a **mixed** group (two fighters and two
    casters or more, as the main groups are), or **casters** behind one shield fighter (the
    Animist only here). A group of casters falls back sooner: once two free enemy fighters are
    within 700 units of its healers and casters, whatever the numbers.
  - *By kind.* Elite guilds and hunters have a bench of two and field the eight of their making
    two evenings in three. Strong and decent guilds have a bench of three from classes they did
    not have. Casual and bad guilds have a bench of three of anybody and no core.
  - *Never* two Wardens or two Friars in a group.

  A guild's rank does not follow yours: an elite team outranks a new character by a lot. Rank
  here is realm rank: a bad group's members begin between rank 1 and rank 3, an elite team's
  between 8 and 10, and what a guild earns over its evenings comes on top.
- **How each kind plays.** Since 2026-11-24 a kind also fights in its own way (run with bots
  only; every number behind it is a first guess):

  | Kind | Level of play | Whom it attacks | Where it stands | Heals | Control | Guard, peel, interrupt |
  |---|---|---|---|---|---|---|
  | Bad | bad | no assist: each fighter the nearest enemy; wakes sleepers | healers and casters in the melee, in one clump; nobody is called back | late; raises in the fight | its mezzer mostly does damage | none |
  | Casual, stays near others | casual | the nearest, whatever its class; slow to switch | one clump, too near; fighters chase far | a little late | mezzes, then breaks it | guards, does not peel; interrupts the nearest |
  | Casual 8v8, adds | casual | the most hurt | as decent, fighters go too far for a kill | as decent | as decent | peels once a healer is hit; interrupts healers only |
  | Decent | seasoned | healers and casters, and whoever is out of position | spread out at the edge of range | below 80% | mez, root on whoever is on its healers | all three |
  | Strong | sharp | as decent, all on a new call for four seconds | regroups sooner | the one being attacked first | the enemy's mezzer first | meets a fighter before it arrives |
  | Elite | elite | as strong, out of position sooner | as strong | raises nobody with somebody hurt | as strong | as strong |
  | Elite, hunts the zerg | elite | who is near, not the healer at the back of a pack | as strong; falls back, then turns | as elite | as strong | as strong |

  The five levels: bad answers in 1.5 to 4 seconds and is looking elsewhere almost half the
  time; casual in 0.9 to 2.5; seasoned in 0.4 to 1.2; sharp in 0.15 to 0.45; elite in 0.1 to
  0.3. An elite team leaves a fight a second enemy group has come into.

  A bad group also has slow hands (since the evening of 2026-11-24, after the owner found the
  bad groups "not that bad"; run with bots only): in a fight its casters and healers wait one
  to three seconds before half their casts, and four swings in ten of its fighters are without
  a style. Until then a bad group's member did as much damage a minute as an elite team's. It
  walks in a pack of two to three (two to five until 2026-11-24, when three or four of them
  were in most of its fights).

  And one member in four of a bad group has Purge on its bar (the same ones all evening); the
  others sleep a mez out until it ends, they are hit or somebody cures them. Until then every
  one of them purged a mez within seconds, and a pack under two Bards was asleep 2 to 4% of
  the time. **Automated tests only; not yet run with bots or seen in a client.**
- **Where they go.** Nobody walks a fixed round. At each point a guild picks where to go next,
  not back the way it came. One that does not add stands by a fight it comes on for 45 seconds
  for it to end, then turns back, or walks on round the fight, 4,500 units from its middle
  (round it since the evening of 2026-11-24, when one walked through the owner's group;
  automated tests only). While it waits it stands no nearer to that fight than 4,000 units: a
  fight that begins beside it, or comes to it, has it step back to 5,000 from the fight's
  middle first. And a group that walks behind another (a pack, a group that stays near others)
  does not follow it into a fight it has left alone: it stands off the same way until that
  fight is over (both since `v0.1.24`, 2026-12-07; bot evenings only). **Since `v0.1.25` it does not stand by
  a fight at all:** it walks on at once, round the fight, back
  the way it came, or on along its road when the fight is off it. It has left you alone and your
  companions leave it alone. While
  you are in a fight, clicking one of its members or tabbing to it does nothing: it comes in
  only when you hit one of them, or call your group on one (`/8v8 call assist`,
  `/8v8 call control`). Out of a fight your target is still how you pick the group yours takes
  on (automated tests only). One that does not count heads (the bad
  groups, and the hunters) walks into anything; the others do not start on more groups than
  they have together.
- **A guild with too many on it falls back as one.** When ten or more aim at its eight and they
  are on its healers and casters, its caller moves the whole group back 1,800 units at a time,
  away from the enemy and toward its start where the ground allows: healers and casters run to
  their spots without casting, the fighters stand between them and the enemy and take whoever
  follows, nobody is raised. The leg walked, it stands and turns on whoever followed out of the
  reach of its own healers, and it goes back again only when the pack itself has come up. A sharp guild
  is on its way within a second and a half, a casual one after six to twelve; a bad group does
  not do it at all. Run with bots only; it carries a group thousands of units and has not yet
  made eight beat sixteen. With too many on it a guild raises nobody. Your own group still moves
  back only on your call, unless you turn `/8v8 lead on` (see "Talking to your group").
- **A guild that has lost breaks off.** When the enemy that is left outweighs what is left of it
  two to one ("When a fight is lost", under Realm abilities), the ones left stop fighting and run,
  in about one such fight in three: away from the enemy,
  or toward their start when the enemy is all round them. A team of bots follows them 3,000
  units and no farther; you may follow as far as you like. Once no enemy team has been near them
  for a few seconds they are gone, and the guild stands up whole at its start half a minute
  later, as after a wipe; it does not count as one. A bad group does not break off, and the last
  two of any group against three times their number stand and fight. Run with bots only.
- **The evening moves.** Guilds come out one by one over the first minutes. A guild logs off
  when it has been wiped three times, or after 25 to 50 minutes, and another of its realm comes
  out. A guild that walks alone and is wiped ports one time in three to another zone of the
  evening that its kind goes to.
- **What you know.** Of your own realm: `/8v8 who` (the zones of the evening and what each is
  like, then the guilds that are out, rank, classes, zone, whom they walk with) and
  `/8v8 status` (what each is doing). Of the others: how many groups are out, and what your
  realm calls out in realm chat when it sees them, such as "2fg albs at south road (Emain)",
  "fighting 1fg mids at north road (Odin's)", "wiped at Crimthain (Breifine), 3fg mids", and when a group breaks off, "running from 2fg albs at
  south road (Emain)" or "4 mids on the run at south road (Emain)". The
  names of the places are made up: in the zones behind, a point is called by the keep it is
  near or by its side of the zone. The points of those zones lie 15,000 to 18,000 units apart,
  so since 2026-11-24 a spot more than 3,000 units from its point is called by its side of it
  ("2fg mids south-west of Crimthain (Breifine)"), and a line about the zone you are in ends
  with how far and which way the spot is from you, to the nearest 500: "[16,000 north-west of
  you]". North is the top of the map. The groups move: a line is where they were when it was
  said. **Automated tests and a bots' evening only.**
- **Going elsewhere.** `/8v8 go <zone>` with one of the zones of the evening: your group ports
  to your realm's start there. Not out of a fight. Walking from one zone into the next one of
  the evening also makes your group of that zone; the bots do not cross a zone's border on foot.
- **Grudges.** A guild your group has wiped twice in an evening comes looking for you. One you
  added on (you came into a fight it had with somebody else) comes looking too, and joins the
  next fight of yours it comes on, whatever its kind. `/8v8 rivals` lists the enemy guilds you
  have wiped or been wiped by, over all evenings.
- **How the groups held together.** `source/tools/pvp_group.py` reads a recording of an evening:
  each kind's spread, how far its fights carried, every time a group fell back as one, and every
  time one broke off and whether it got away.
- **Your fights, one by one.** `source/tools/pvp_myfights.py <recording> [last | 3 | all]`: a
  line for each fight of your group in a recorded evening, and in full: who was against you
  (kind of team, level of play, rank), who of your realm came by and whether it joined, damage
  and healing, who died when and by whom, your group's orders, what you called, what each enemy
  group did (fell back, turned on somebody, broke off) and whom it called.
- **One fight, close up.** `source/tools/pvp_fight_draw.py <recording> "<team>" <from s> <to s> <out.png>`
  draws a team's fight on a grid of 1,000 units: its middle with the time along it, its members
  every five seconds, the teams near it, where its place went back a leg, where it broke off and
  who died where.
- **Pictures.** `source/tools/pvp_map_draw.py` draws a zone's points and legs on the client's map
  of it, and, from a recording of an evening, where every team went, fought and was wiped.

## Your group

- **`/8v8 lineup`** opens the window of your seven companions (since `v0.1.19`): the group at
  the top, one companion a line with its build, name and rank, and under it the bench, every
  build of your realm. Click a companion and a build, in either order, to change a place;
  `Main`, your realm's other ready-made groups (Hibernia: `hib-2bard` with two Bards; Midgard:
  `mid-bd` with the Bonedancer) and `My own` take a whole group in one click; in a running
  evening `Bring them in` changes the group there and then, out of a fight. The window says when
  nobody heals or nobody has the speed song. Your own class takes its place in the group. The
  setup window has one line for the seven and `Change group`, which opens the same window.
  [PVP-8V8-QUICKSTART.md](PVP-8V8-QUICKSTART.md), *Your seven companions*, has it step by step.
- **The builds.** Every class of the three realms but the stealthers and archers has a build,
  most have two (68 in all, the three buffbots among them). The Warden has one, a healer that
  swings only at a pet that is on its group; the Enchanter has one, Light.
  On a prime-time evening the line-up's name goes in the command, anywhere after `prime`:
  `/8v8 prime emain 8 rank 8 hib-2bard` (two Druids, two Bards, Hero, two Blademasters,
  Eldritch). The evening then says "Your group is the line-up hib-2bard."; a word the command
  does not know, or `rank` without its number, starts nothing and is named to you.
- **One at a time.** What is for the whole group is used by one member at a time: after one
  Druid's Group Purge the other keeps its own for fifteen seconds, after one Bard's Speed of
  Sound the other keeps its own for forty, and the same for Battery of Life, Bunker of Faith,
  Soldier's Barricade, Brilliant Aura and Ameliorating Melodies (thirty). In every group, yours
  and the guilds'. **Built 2026-11-24, automated tests only.**
- Your companions keep their names from one session to the next.
- **Two Bards share the songs** (the line-up `hib-2bard`; since 2026-11-24, automated tests
  only). The first of the two by name holds the speed song, on the road, on the way in and on
  a retreat, and plays nothing in a fight, where it has its mez to cast; the second holds the
  endurance song all the time. When one of them is dead the other holds endurance in a fight,
  on a retreat, at rest and with an enemy in sight, and speed only on an empty road. A group
  with one Bard plays as before: speed on the road and on a retreat, endurance in a fight.
- **A guild of your own.** `/8v8 guild <name>` forms a guild with you as its guildmaster,
  wherever you stand and at no cost (letters and spaces, thirty at most, not a name a guild
  has already). Your seven companions wear its name under theirs, the ones that are out at
  once and every later group when it is made, and from the next prime-time evening you start
  your group goes by it in `/8v8 who`, `/8v8 status` and the recording. `/8v8 guild` alone
  says what guild you have. It is an ordinary guild: `/gc quit` leaves it, and the game's own
  `/gc form` at a guild registrar (one gold piece) does the same with your companions in the
  group. Built 2026-11-24; the owner tried it in a game on 2026-11-30 and it worked. A second
  character of yours joins the same guild with `/8v8 guild join <name>` and plays with the same
  companions.
- **Emblems.** `/8v8 guild emblem` opens the game's emblem window wherever you stand, at no
  cost, as often as you like (the game's own way is the emblem keeper in the capital: a second
  emblem is 200 gold there, and 5 gold for each cloak or shield). What you pick goes on your
  cloak and shields, worn or carried, and your companions wear it. Every guild of bots wears
  an emblem made from its name, the same every evening. **Built 2026-11-25, automated tests
  only; whether every made emblem has a picture in the client is not known.**

## Realm abilities

A bot has the realm ability points of its rank (one a realm level: 10 at rank 2, 40 at rank 5) and
spends them in a fixed order for its class. A step it cannot pay for yet is passed over and comes
first again when the points are there, as if a respec were free.

Since 2026-11-25 the orders are the owner's own, up to the cap of 130 points (rank 14 level 0), written in
[DAoC-1.65-8v8-RA-Progressions-v3.md](DAoC-1.65-8v8-RA-Progressions-v3.md). Every class's order, with what each step
costs and the rank from which a bot holds it, is in [PVP-8V8-REALM-ABILITIES.md](PVP-8V8-REALM-ABILITIES.md); what a
class may train at all is in [PVP-8V8-REALM-ABILITY-MENU.md](PVP-8V8-REALM-ABILITY-MENU.md).

To change an order: edit the list in the progressions file, then

    python source/tools/pvp_ra_check.py docs/DAoC-1.65-8v8-RA-Progressions-v3.md     (checks it, changes nothing)
    python source/tools/pvp_ra_orders.py docs/DAoC-1.65-8v8-RA-Progressions-v3.md    (writes the game's lists and the page)

and build, test and install the server as for any change. Every passive and every ability to press in those lists
has its effect on a bot (read in the code on 2026-11-25, not measured in a fight).

Speed of Sound is the Bard's and the Skald's as well as the Minstrel's (10 points, from rank 3 level 1);
a player of those classes can train it too.

When a bot presses what it has bought (all of it only in a fight; the numbers are in
`pvp-weights.json` under `Abilities`):

| Ability | When |
|---|---|
| Purge, Group Purge | A mez or stun worth it (a healer or a mezzer first; two or more members for the group one). |
| Speed of Sound | On your `/8v8 call retreat` when it is worth it (four or more of the group alive and an enemy within 1,500); with two members rooted or snared; on a push while the group's fighters are still more than 1,200 units from any enemy; when the group falls back (extend, regroup) with two of its healers and casters under an enemy fighter. |
| Mastery of Concentration | A healer that is interrupted while a member is below half; a caster interrupted by a fighter on it. |
| Battery of Life | Two members hurt and 1,000 hit points missing. |
| Bunker of Faith, Soldier's Barricade | Two members with a fighter on them and two hurt. |
| Brilliant Aura of Deflection | Two enemy casters on the group and somebody hurt. |
| Ameliorating Melodies | Two members hurt. |
| Faith Healing | Two members below 40%. |
| Perfect Recovery | A dead member within 1,500, a healer first. |
| Ignore Pain | Below 30%. |
| Avoid Pain, Armor of Faith | A fighter on it and its health below 60% (75%). |
| The Empty Mind | Below 60% with no fighter on it. |
| Mystic Crystal Lore, Raging Power, Second Wind, First Aid | Out of power; out of endurance; hurt after the fight. |

**When a fight is lost** (since 2026-12-06). It used to be a count: half the group or fewer alive, or none of
its healers, against half again its number. Now each side is weighed by who is left on it: a Cleric, Druid or
Healer counts for two, a Shaman, Friar, Warden or Bard for one and a half, anybody else for one. A group that
has somebody dead has lost when the enemy weighs twice its side (its realm fighting beside it counts on its
side), or when only healers are left of it against more enemies than that. Against a whole eight with two
healers (10):

| Left of the group | Weighs | |
|---|---|---|
| Four, both healers among them | 6 | fights on |
| Four, one healer | 5 | lost |
| Five, no healer | 5 | lost |
| Five, one healer | 6 | fights on |
| Six, no healer | 6 | fights on |
| Three, whoever they are | 5 at most | lost |

And four with one healer against five enemies that have no healer left (5 against 5) fight on. Three things
follow from the one measure: a guild of bots may break off, your companions say "THIS ONE IS LOST!", and a bot
keeps its timers (below). The numbers are under `Lost` in `pvp-weights.json`: `MainHealerWeighs` (200),
`SecondHealerWeighs` (150), `AgainstPercent` (200), `WithNobodyLeftToKill`. They come from the owner's words
and from what twelve recorded evenings show, and are a first setting, not a tuned one.

**In a lost fight a bot keeps its timers** (since 2026-12-06). It presses no active realm ability and casts no
instant spell: they are kept for the next fight. Speed of Sound on a retreat is the exception, since it is
what gets the rest away, and songs and chants go on. The switches are `KeptInALostFight`,
`InstantsKeptInALostFight` and `InstantsKeptFromRecastSeconds` under `Abilities` (0 keeps every instant; 60
would keep only those with a long timer, such as the instant heals, mezzes and stuns, and let the others go on).

**Quickcast** (since 2026-12-06) is the class ability, not a realm ability, and an 8v8 bot has it as a player of
its class does: the casters (Wizard, Theurgist, Sorcerer, Cabalist, Runemaster, Spiritmaster, Bonedancer,
Eldritch, Enchanter, Mentalist, Animist, Bainshee, Sluaghbinder) and none of the healers. The mechanic is the
game's: the next spell with a cast time takes two seconds, cannot be interrupted and costs twice its power;
unused, it lapses after three seconds; it is back thirty seconds after its spell. What the bot chooses:

- **When it presses it:** an enemy's blow or spell keeps it from casting, it is in a fight, standing still and
  able to cast, it has 15% of its power or more, and it did not press it in the last ten seconds. Never to
  cast faster with nothing on it.
- **What it spends it on:** damage, a mez, stun or root, a nearsight, an amnesia, a cure or a heal for a
  friend, and the Theurgist's pet. Not a debuff, a disease, a damage over time, a buff or any other pet: with
  Quickcast up those wait. (An instant never uses it, in the game as here.)
- **When it takes it back:** pressed, and then nothing keeps it from casting any more (it ran clear, or its
  attacker was put to sleep), it presses it again, so its next spell costs what it costs and the thirty
  seconds are not spent.

The numbers are under `QuickCast` in `pvp-weights.json`: `Enabled`, `AtPowerAbovePercent`, `SpentOn` (the list
of the game's spell types), `TakenBackWhenFree`, `PressedAgainAfterSeconds`.

No bot buys the realm abilities it does not know how to use: the areas of damage or control
(Volcanic Pillar, Negative Maelstrom, Rune of Decimation, Thornweed Field, Ichor of the Deep,
Static Tempest, Wrath of the Champion, Bladedance, Whirling Dervish), the melee ones (Trip,
Grapple, Battle Yell, the style abilities, the Rains, Fury of the Gods, Hail of Blows), the pet
ones, Majestic Will and Concentration.

**Your own group abilities reach your companions.** Group Purge, Speed of Sound, Bunker of Faith,
Soldier's Barricade, Brilliant Aura of Deflection, Ameliorating Melodies and Faith Healing used to
look for the players of the group only, so they did nothing for seven bots.

## Talking to your group

Your companions say in group chat what the group is doing: the assist target, an order (push,
regroup, hold, extend), "3 on you!", a member out of power, a mez that put two or more of the enemy
to sleep, a Purge used. `/8v8 calls off` silences them.

Since 2026-11-24 an order of their own that moves the group is said four times in capitals:
"PUSH! PUSH! ALL ON THEM!", "EXTEND! FALL BACK AND KITE!", "REGROUP! BACK TO THE HEALERS!". One
such shout in twenty seconds; an order that comes sooner is said once in ordinary words, as
before, and so is an order you called yourself. And in a roam, with ten or more aiming at your
eight for a few seconds, they say "TOO MANY! 13 ON OUR 8! CALL IT: KITE OR RETREAT!" (again no
sooner than 25 seconds later, and not while a call of yours stands): they stay where you are,
and what to do is yours to call. When the fight is lost by who is left on each side ("When a fight
is lost", under Realm abilities; no longer the moment the fourth of you dies), it is
"THIS ONE IS LOST! 3 OF US LEFT, 14 OF THEM! RETREAT?" instead
(with `/8v8 lead on` too): they never run by themselves.

In a roam they also tell you what they see, as a group of players does on its way: out of a
fight, "INC! 2FG MIDS NORTH-WEST, 4,500!" (twice) for the enemy groups of a realm they see
within 5,500 units, on which side of you and how far, said again when more have come or after 45
seconds; in a fight, "ADD! 8 MORE MIDS FROM THE NORTH!" (four times) for each further group that
comes into your fight (one that aims at you, not one you went for yourself) or is seen coming
for it. They see farther ahead than behind and not
through a hill, so a group can still come up unseen. **All of this paragraph and the one above:
automated tests, and for "INC" and "ADD" one evening of bots in which a team of bots stood in
for a player's group and the lines were written to the recording. Nobody has seen any of it in a
client.**

The guilds of bots see an add coming too (since 2026-11-24): a team in a fight has an enemy
group that comes for it among its enemies from 4,500 units off, and an elite team leaves then,
before the second group is on it.

`/8v8 lead` is on unless you turn it off, and what you set is kept from one login to the next
(it was off at every login until 2026-11-24). It lets your companions' own caller move the group in a roam or a prime-time evening:
when ten or more aim at your eight and they are on your healers and casters, your seven fall back
1,800 units as one, as the guilds of bots do, and say so four times in capitals in group chat
("KITE BACK! 12 ON OUR 8! KITE BACK!"), then "BACK AGAIN! KEEP MOVING!" for each further leg and
"STAND AND FIGHT HERE!" when they stop. It is off unless you turn it on, because a group that
moves by itself leaves you behind if you miss the call; a call of your own for anything else
(push, regroup, hold, engage, retreat) stands over it. They never break off by themselves: the
retreat is yours to call. **Built 2026-11-24. The owner had it on in two fights that evening: in
the second the seven fell back four legs in fifty seconds, seven against sixteen, and were wiped;
how it looked has not been said.**

You can call too (make macros of these). Calling the same thing several times does no harm:
each call starts its time again (an order stands 12 seconds, an assist 45, a control 20, a
retreat 30) and is answered once more. Any other call ends a retreat, and a call for a rest
ends an order. A retreat is run with you, so one you call when you are dead cannot be
followed: your group answers "You are down: nobody to run with. We fight on."

| Command | What the group does |
|---|---|
| `/8v8 call assist` | The damage dealers go for your target while it lives (45 seconds at most). |
| `/8v8 call control` | A mez, stun, root or nearsight goes to your target first (20 seconds). Also `mez`, `cc`. |
| `/8v8 call push` | Everybody presses forward. An order stands 12 seconds. |
| `/8v8 call rest` | After a fight: everybody recasts the buffs it keeps up (its own, the group's resistances, its pet), then rests where you stand and regains health, power and endurance, about twenty seconds from empty to full; the Bard plays its endurance song. It ends after two minutes, when you walk on, call something else, or somebody is attacked. Before they sit, your healers take disease, poison and nearsight off everybody, you too (automated tests only). Also `sit`, `buff`. |
| `/8v8 call regroup` | Everybody comes back to you and goes on fighting from there. Also `back`. |
| `/8v8 call retreat` | Everybody drops what it is doing and runs with you: no attack, no cast, no answer to an attack, the speed song on. Your companions sprint while it stands, as long as their endurance lasts (they did not until 2026-11-24; automated tests only). It stands 30 seconds; call it again to keep running, or any other call to end it. Also `run`, `follow`. |
| `/8v8 call die` | When you are dead and the fight is lost: the group gives it up, counts as wiped, and stands up at its start as after a wipe, without waiting for the last of it to fall. Also `wipe`, `giveup`. Automated tests only. |
| `/8v8 call hold` | The group stands where it is and lets them come. |
| `/8v8 call engage` | Back to a normal fight: close, mez, kill the called target. |
| `/8v8 call extend` | The kite: your healers and casters step back, straight away from the enemy, again and again while an enemy is within 1,800 units, casting between steps; your fighters turn on whoever follows and stay with the group. It stands 12 seconds; call it again to keep kiting. Also `kite`. |

## The dead

A dead companion or enemy is meant to lie where it fell, to be clicked and raised like a dead
player. That display has not been confirmed in a client yet: if a dead bot stands, vanishes or
cannot be clicked, `/8v8 corpse` switches how it is shown (`player`, `body`, `fall`, `ghost`,
`off`).

## Recordings

Every fight and every roam is recorded beside the server (`runtime/server/logs/scrims` and
`logs/roams`). They are your own play data and are not part of any release.

- `python source/tools/pvp_roam.py <logs/roams>` counts the newest roam: its events, every fight,
  and a line for each group. `--html` writes the roam as a page for the browser: the zone from
  above with every member as a dot, to play and scrub, and a view that follows one group.
  `--cut` writes each fight of exactly two groups as a match.
- `python source/tools/pvp_replay.py`, `pvp_referee.py` and `pvp_analyze.py` read a match.
- Every tool, the way from a recorded evening to an answer, and what each line of a recording
  means: [PVP-8V8-TOOLS.md](PVP-8V8-TOOLS.md).

## What the bots do since `v0.1.17`

Short, and from fights of bots counted in their recordings; the roadmap (M13.74 to M13.76) has
the numbers.

- **A hurt bot limps.** Under a third of its health a bot slows down as your own character does,
  to a fifth of its speed with none left; sprint and songs come on top.
- **Debuffs.** A caster puts the resistance debuff for its own kind of damage on the kill target
  (or when two others of its group nuke with it). Instant strength, attack speed and melee
  damage debuffs go on enemy fighters, instant dexterity debuffs on enemy healers and casters;
  one of a sort on an enemy at a time, fewer as the caster's power runs low. They stop no cast.
- **The Light casters** (Mentalist, Enchanter, Eldritch) cast their own line's nuke, and the
  Light stun on the kill target before it. The Mentalist heals as a backup, cures mez, casts its
  damage over time and charms a pet where the Sorcerer does. The Light Eldritch casts its area
  mez when no mezzer of its group is able to.
- **Pets.** The Animist's damage turrets shoot whoever is in their reach, asleep or not, as in
  the game; its main turret goes for the kill target. The Necromancer's servant is given
  Facilitate Painworking when it is hit, casts the stronger of its two armor debuffs and is
  called again when it dies.
- **Fighters.** A weapon line's stun style is swung for its damage on a target it cannot stun.
  The Reaver uses its absorption aura, the Thane its Thunder Roar on two enemies or pets, and a
  Paladin's or Warden's chant stays on when they are struck.

## What the bots do since `v0.1.22`

From the owner's evening of 2026-12-06 as a Cleric; the roadmap (M13.81) has the counts.

- **The shield fighter does not stand idle while somebody is on your back line.** A Paladin,
  Warrior or Hero guards a healer or caster and goes for whoever is on, or running at, the back
  line, and for the kill target when nobody is. An enemy on a caster far from the one it guards
  used to score too low to go for, and so did the kill target while that enemy was there: it
  stood beside its ward. Now it goes for the enemy that is in melee on a healer or caster, and
  with none in melee, for the kill target up to 2,500 units from its ward.
- **Under Extend the shield fighter stays near, as your other fighters do.** It goes for the
  kill target only within 1,000 units of the one it guards (1,250 for the one it is already
  on); an enemy in melee on your healers and casters it still goes for.
- **`/8v8 call assist` goes before Extend.** Your damage dealers, fighters and casters, drop
  what they are on and go for the target you call, whatever the order and however far it is,
  for 45 seconds or until it is dead. Healers keep healing, and the Sorcerer, Bard and Theurgist
  keep their own work.
- **On your call the shield fighter still stops whoever goes for your back line.** Its blows
  kill nobody; its Slam is what it is for. An enemy on, or running at, your healers and casters
  that Slam would stop comes first, and then it goes for your target, however far that is. An
  enemy that is already stunned, or that Slam would not stop and that is not on the one it
  guards, it leaves for your target. Until now your target counted for it only within about 625
  units of the one it guards while anybody was on the back line.
- **Under Extend nobody pushes out of the healers' reach.** Your fighters keep within 1,000
  units of the back line, as before. New: a Skald or Minstrel no longer runs to the enemy
  healer or caster it has to interrupt when that would take it more than 1,600 units from your
  nearest healer, and a caster does not walk in to cast from beyond that. A fighter still turns
  on an enemy that followed onto your back line, and your `/8v8 call assist` goes before all of
  it. A member that is mezzed, stunned or rooted can still be left behind
  as the healers fall back.
- **What is left of a caster's power is for the kill and for its mezzes.** Under two fifths of
  its power a caster leaves out its resist debuff, its disease and an amnesia that would stop
  only one cast, and its damage on the kill target is no longer held back. The pool itself is
  the game's: at realm rank 1 a caster has about a dozen nukes in it, and it will still run dry
  in a long fight.
- **The Necromancer stays by its servant.** Nothing can strike the shade, and its servant casts
  from where it stands, so the Necromancer no longer keeps a caster's distance from enemy
  fighters: farther than 1,000 units from its servant it walks to it, and it gives a command
  only for a target its servant reaches.

## Procs, charges and the Recharger since `v0.1.23`

From 2026-12-07; the roadmap (M13.82) has what was read and counted. None of it has been seen in
a client yet.

- **A piece keeps its procs and its charges.** The 8v8 gear is drawn from the game's items and
  then given your build's bonuses. Until now every proc and every charge was taken off on the
  way; now the piece keeps them, an ablative among them. Which ones a character has is as its
  pieces fell. Your own pieces change when you type `/8v8 ready` again.
- **A bot's weapon procs.** The game looked a weapon's proc up for a player only; it does for an
  8v8 bot now. Armour's procs always went off for anybody.
- **Casters and healers wear two pieces that give power.** Their realm's level 50 stone (120
  power, one charge) and its Twinkling Tiara (a fifth of their power, ten charges) where the
  head takes it (Cleric, Healer, Shaman, Druid, Warden), else its Darkspire Arcane Cloak (30
  power, ten charges). In a fight, under two fifths of its power, a bot discharges the one that
  gives it the most of what it lacks.
- **Fighters wear two pieces that give endurance, and carry an elixir.** Their realm's level 50
  stone (all of their endurance, one charge), its Darkspire Mighty Belt (20, ten charges), and
  the Alchemist's Elixir of Instant Endurance (40, ten charges). In a fight, under three tenths
  of its endurance, a fighter discharges or drinks the one that gives it the most.
- **The game's times hold for a bot as for you.** After a worn piece, no other for two minutes;
  the elixir has its own three minutes; nothing while stunned or mesmerized. A worn piece's
  charge lands at once in this game, also where its spell is listed with a cast.
- **The Recharger.** It stands beside your Alchemist, comes and goes with your buffbot, and
  fills every piece you wear or carry for nothing when you right-click it (or the one piece you
  hand it). Not potions, as in the game. Your companions, and any bot of your realm, fill
  their worn pieces when they stand within 600 units of it and are not in a fight.
- **When a bot's pieces are full again.** A group that is wiped stands up at its start as newly
  made bots: every charge full, a new elixir. A bot that is raised in a fight has what it had
  left. Enemy groups have no Recharger.

## What the bots do since `v0.1.25`

Built on 2026-12-11 and 12 from your evenings of 4 to 12 December; the roadmap (M13.84, M13.85,
M13.86) has the counts and your words. Tested by unit tests and by evenings and matches of bots; what you have and have
not said about each is in the handover page.

- **Nobody aims at a Necromancer's shade.** Nothing can strike it. A shaded Necromancer now
  counts as its servant for everything a group chooses: the kill target, a mez, an interrupt.
  A servant that is put to sleep is woken by its group's Sorcerer, Minstrel or healer, as any
  sleeper is.
- **With you at the wheel your seven keep up.** Their places are set two seconds ahead of you
  while you move, and they go at the speed that brings them there. They used to run in bursts
  and trail.
- **In the 8v8 zones a group roams by sight.** It knows of a fight or a group only when one of
  its members sees it or saw it in the last twenty seconds, never stands waiting by a fight, and
  leaves a resting group alone by a roll for its kind (the quickstart page has the numbers).
- **A rest.** A resting bot regains what a sitting player does, unless the settings file gives
  it a pace (yours does: 5% a second). Its healers heal and raise before they sit. A team of
  bots rests two and a half minutes at the most. Your rest waits for you while you sit or cast.
- **A companion does not walk to your side in a fight,** or while a companion drives. Healers
  and casters that fall back from a bunch are set 400 units apart.
- **A group that finds no way on turns.** One that has not got 300 units in 25 seconds on its
  road, with nothing to stand for, makes for the nearest other point of its zone.
- **A group's plan follows from who is in it** (`Plan` in the settings; `Enabled` false switches
  all of it off). When two or more members nuke with the same kind of damage and one can lower
  the resistance to it, that one debuffs the kill target and the others nuke under the debuff.
  The mezzer of a group of casters nukes the kill target between its mezzes; a second Sorcerer
  nukes and leaves the mez to the first. Fighters' groups put a constitution debuff on the kill
  target. The group counts you as a nuker when you play one.
- **A called target the group can reach.** A group counts who would attack its call and who of
  them can reach each enemy now; an enemy that under half of them can reach is seldom called.
  Your own `/8v8 call assist` stands as it did.
- **Builds.** The Body Sorcerer (`sorcerer-body`) has 45 Body, 29 Matter, 6 Mind, for Mind Flay:
  a character made before needs `/8v8 ready sorcerer-body confirm` again. New: an Earth
  Theurgist (`theurgist-earth`: 45 Earth, 29 Wind, 6 Cold), which has fought no match yet.
- **A slow that stayed after its root** (your Eldritch that only walked) is taken off: the
  cause is closed where it was read in the code, and once a second any such slow that no spell
  holds is removed and written to the recording as `stale`.
- **`/8v8 evening <zone>`** and the emblem for every character of your guild: see the quickstart
  page.

## What has and has not been tried in a client

Played by the owner: Practice and Real fights in the lane and the basin, the roam in Emain
Macha, and since 2026-11-25 the evening that begins at login, on most days. What of the newest
versions had not been seen in a client on 2026-12-06 is listed in
[PVP-8V8-HANDOVER.md](PVP-8V8-HANDOVER.md), *What nobody has seen in a client yet*.

The notes "automated tests only" and "run with bots only" further up in this guide were written
when each thing was built, most of them on 2026-11-24 and 25. The owner has played many evenings
since, but which of those things were looked at was not written down each time, so the notes
were left as they are.
