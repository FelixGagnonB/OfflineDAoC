# 8v8: every setting of `pvp-weights.json`

Written by `source/tools/pvp_weights_doc.py` from the server's source; do not edit by hand. Run the tool again
after a change to the code (it builds nothing, so it can run while the game is open). This page lists all
403 settings with the value that is built in and the note the code has for each; the notes were written for
whoever changes the code, so they name methods and roadmap steps. The few settings you are most likely to want,
in plain words, are in [PVP-8V8-HANDOVER.md](PVP-8V8-HANDOVER.md), *Changing a number without building*; the
other files beside the server are in [SETTINGS-FILES.md](SETTINGS-FILES.md).

## How the file works

- **Where:** `runtime\server\pvp-weights.json` of an install (`D:\OfflineDAoC\runtime\server` for the game you
  play). The file is optional: without it every setting has its built-in value.
- **What goes in it:** only the settings you want to change. Anything the file does not name keeps its built-in
  value, so a later build that changes a built-in value still reaches you.

      {
        "MinScore": 50,
        "Real": { "EveningGroups": 12, "RealmPointRate": 5 },
        "Plan": { "Enabled": false }
      }

- **Spelling:** plain JSON. Names are exactly as written here, capitals included (`"real"` is not `"Real"` and is
  passed over without a word). No comments, and no comma after the last entry of a list.
- **A file that cannot be read** (a missing brace, a comment, a word where a number belongs) is not used at all:
  every setting then has its built-in value. The server's log says so in a line that begins `8v8 play weights:`
  or `8v8 scrim weights:`, with the reason; an evening that begins by itself writes no such line.
- **When it is read:** each time an evening, a match of bots or a session begins. Restarting the server is the
  sure way to have a change in.
- **Lists are replaced whole.** A setting that is a list or a table (`AnyClass`, `Interrupt.Means`,
  `QuickCast.SpentOn`, `Real.RestsOffTheRoadBy`) is taken as you write it, so give all of it. Three tables are
  filled in by name instead: in `ClassBase`, `BuildLean` and `HealsFirstBelow` a class or build you leave out
  keeps what is built in, but a class you do name is taken as you write it, with all of its kinds.
- **The kinds of guild start from this file.** A decent team plays by these settings as they are. Every other
  kind (bad, clingy, adder, hunter, strong, elite) plays by a copy of them with that kind's habits written over
  some: a bad group, for one, has `Peel.Enabled` false and `Kill.Assists` false whatever the file says. Which
  settings each kind writes over is in `bots/pvp/PvpStyles.cs`, and is not in any file.
- **`Human` is the seasoned level only.** The four other levels of play (bad, casual, sharp, elite) have their
  own numbers in the code (`PvpHumanWeights.For`, `bots/pvp/PvpNotice.cs`).
- **A second file, `pvp-weights-old.json`,** is for comparing two sets of weights in matches of bots
  (`pvp_batch.py --versus`): one team fights with each. It has the same settings. Not for the game you play.
- **To check a file before you start the server:**
  `python source\tools\pvp_weights_doc.py --file "D:\OfflineDAoC\runtime\server\pvp-weights.json"`. It reads
  the file as the server would and says whether the server can take it, which names it will pass over (with the
  name you probably meant) and what the file changes. It builds and starts nothing.
- **All of it at the built-in values** is in [pvp-weights-defaults.json](pvp-weights-defaults.json), to copy a
  piece from. Do not put that whole file beside the server: it would hold every setting at today's value and
  hide what later builds change.

Most of these are weights: a number added to the score of one thing a bot could do, so that none is a rule by
itself. Weight tuning has been parked on the owner's word since 2026-11-22; the settings under `Real` are the
ones meant to be changed.

## Contents

| In the file | Settings | What it is |
|---|---|---|
| [At the top](#at-the-top) | 72 | The scored choice of a cast: what each class leans to, and what each situation adds or takes. |
| [`Peel`](#peel) | 26 | What a shield fighter weighs (docs/PVP-8V8-ROADMAP.md, M6.3). |
| [`Interrupt`](#interrupt) | 11 | Who interrupts, by what means, and how the pairs are weighed. |
| [`Spread`](#spread) | 4 | How far apart a group's healers and casters keep. |
| [`Purge`](#purge) | 14 | When Purge and Group Purge are worth their 30 minutes. |
| [`Heal`](#heal) | 30 | How the group's healers share out their patients. |
| [`Position`](#position) | 54 | Where a group's healers and casters stand in a fight. |
| [`Kill`](#kill) | 20 | What the choice of a kill target weighs. |
| [`Pets`](#pets) | 6 | What a group does about enemy pets (docs/PVP-8V8-ROADMAP.md). |
| [`Order`](#order) | 27 | How a group reads the fight into an order. |
| [`Kite`](#kite) | 32 | How a group gives ground as one (docs/PVP-8V8-ROADMAP.md, M12). |
| [`Real`](#real) | 27 | The settings of a real session (docs/PVP-8V8-ROADMAP.md, M9.1 and M1.5). |
| [`Human`](#human) | 18 | What a bot does not know as exactly as the server does (docs/PVP-8V8-ROADMAP.md, M10.1). |
| [`Abilities`](#abilities) | 29 | When an active realm ability is worth its fifteen or thirty minutes. |
| [`QuickCast`](#quickcast) | 5 | When an 8v8 bot presses Quickcast. |
| [`PowerCharge`](#powercharge) | 4 | When an 8v8 bot discharges a worn piece that gives power or endurance. |
| [`Lost`](#lost) | 5 | When a group finds its fight lost. |
| [`Servant`](#servant) | 4 | Where an 8v8 Necromancer stands, and what it asks of its servant from there. |
| [`Plan`](#plan) | 15 | What a group does because of who is in it (docs/PVP-8V8-ROADMAP.md, M13.85). |

## At the top

Written straight inside the outer braces: `{"MinScore": 60}`.

- **`MinScore`** = `50`. Nothing scoring lower than this is cast; the bot does something else with its turn.
- **`ClassBase`**. How much a class leans to each kind of action, before the situation is looked at.

  ```json
  {
    "ClassBase": {
      "Shaman": {
        "Disease": 90,
        "Root": 40
      },
      "Eldritch": {
        "Nearsight": 80,
        "Disease": 70,
        "Damage": 55,
        "Root": 30,
        "Stun": 20
      },
      "Cabalist": {
        "Nearsight": 60,
        "Disease": 70,
        "Damage": 55,
        "Root": 30,
        "Debuff": 45
      },
      "Runemaster": {
        "Nearsight": 75,
        "Damage": 60,
        "Root": 30,
        "AreaDamage": 40
      },
      "Theurgist": {
        "Pet": 70,
        "Damage": 30,
        "Root": 30
      },
      "Sorcerer": {
        "Mez": 120,
        "MezArea": 120,
        "CureMez": 130,
        "Damage": -10,
        "Root": 35,
        "Amnesia": 45,
        "Weaken": 40,
        "Slow": 40
      },
      "Bard": {
        "Mez": 120,
        "MezArea": 120,
        "CureMez": 130,
        "Damage": 40,
        "Amnesia": 60
      },
      "Healer": {
        "Mez": 110,
        "MezArea": 110,
        "CureMez": 140,
        "Stun": 70,
        "Amnesia": 45,
        "Root": 30
      },
      "Minstrel": {
        "CureMez": 130
      },
      "Druid": {
        "Root": 30
      },
      "Skald": {
        "Damage": 60,
        "Mez": 100,
        "Root": 35
      },
      "Enchanter": {
        "Damage": 60,
        "Stun": 20
      },
      "Wizard": {
        "Damage": 60
      },
      "Mentalist": {
        "Damage": 60,
        "Stun": 20,
        "DamageOverTime": 80
      },
      "Spiritmaster": {
        "Damage": 60
      },
      "Bonedancer": {
        "Damage": 60,
        "Root": 30,
        "Debuff": 45
      },
      "Valewalker": {
        "Damage": 60,
        "Root": 30
      },
      "Animist": {
        "Damage": 55,
        "Root": 30,
        "Debuff": 45
      }
    }
  }
  ```
- **`BuildLean`**. Added to the class's leaning for one build. The owner, 2026-11-17: the Pacification Healer weighs toward crowd control and the Mending or Augmentation Healer toward healing; the second still has its mez, stun and cure mez, for when nobody needs a heal.

  ```json
  {
    "BuildLean": {
      "healer-pac": {
        "Mez": 15,
        "MezArea": 15,
        "Stun": 10,
        "CureMez": 30
      },
      "healer-mend": {
        "Mez": -30,
        "MezArea": -30,
        "Stun": -20
      },
      "sorcerer-body": {
        "Mez": -200,
        "MezArea": -200,
        "Damage": 65
      },
      "mentalist-mind": {
        "Mez": 100,
        "CureMez": 130
      },
      "eldritch-light": {
        "MezArea": 10
      }
    }
  }
  ```
- **`AnyClass`** = `{"Debuff": 45, "Weaken": 50, "Slow": 50, "Sap": 50}`. The leaning of a class that has none of its own for a kind, for the kinds every class is asked for (`PvpActionChoice.KindsOfAnyClass`): a resistance debuff, and the instant debuffs. A class without such a spell simply never has the option.
- **`InstantDebuffOnKillTarget`** = `20`. An instant debuff on the group's kill target, and on an enemy fighter that is on the group's healers and casters.
- **`InstantDebuffOnPursuer`** = `20`. *(No note of its own in the code: it is written under `InstantDebuffOnKillTarget`, whose note may speak of it.)*
- **`SlowOnCaster`** = `15`. An instant debuff of dexterity on an enemy healer or caster: longer casts are what it is for.
- **`InstantDebuffPerPowerSpent`** = `0.5`. What an instant debuff loses for each hundredth of the caster's power that is spent: power is for its nukes, mezzes and heals first. Without it (six bot fights, 2026-12-05) the Light Eldritch cast 117 of them and was under 15% of its power a quarter of the time where it had never been, and the Sorcerer seven tenths of a fight.
- **`HealsFirstBelow`**. By build or class: the healing routine takes a healer's turn before its scored choice only while a member of the group in reach is below this health percent. Anyone not listed heals first always, as before. The owner, 2026-11-17: the Pacification Healer is for control and the Shaman for interrupts, with heals as a backup when the others are busy; both Healers have an instant heal and an instant group heal for emergencies. 40 and 50 were tried first and cost a quarter of the group's healing; at 75 nothing is lost (2026-11-17).

  ```json
  {
    "HealsFirstBelow": {
      "healer-pac": 75,
      "Shaman": 75,
      "Bard": 75,
      "mentalist-mind": 75,
      "Mentalist": 50
    }
  }
  ```
- **`NearsightOnCaster`** = `30`. *(The code has no note for this one; its name is all there is.)*
- **`NearsightOnHealer`** = `15`. *(No note of its own in the code: it is written under `NearsightOnCaster`, whose note may speak of it.)*
- **`NearsightOnEnemyController`** = `25`. More for the enemy's mezzer: nearsighted, its mez no longer outranges anybody's.
- **`DiseaseOnKillTarget`** = `40`. Disease halves the healing it receives.
- **`DiseaseOnFighter`** = `30`. Disease also slows and weakens: on a fighter it is worth more than on a caster. The owner's Cabalist, 2026-11-18: "disease enemy tanks and other relevant targets". Without this three in four went on healers and casters, which are free more often.
- **`DiseaseOnPursuer`** = `20`. More on a fighter that is on the group's healers and casters.
- **`DebuffOnKillTarget`** = `50`. A resistance debuff is for the kill target only, and goes on before the damage: with this it outscores a nuke on a target near full health and loses to one once the target is hurt.
- **`DamageOnKillTarget`** = `30`. *(No note of its own in the code: it is written under `DebuffOnKillTarget`, whose note may speak of it.)*
- **`DamageOffKillTarget`** = `-60`. Spread damage kills nobody.
- **`DamageOffKillTargetOutOfReach`** = `-5`. In place of the above while the kill target is beyond the spell's range, or none is called: the caster works on what it can reach. The owner, watching on 2026-11-19: the "Enchanter was standing most of the fight, not doing anything". Once the two back lines stood apart the fighters' target was beyond the casters' range for 34 to 62% of the turns a caster found nothing to cast, and damage on anybody else never reached the bar: an enemy fighter in range scored -4, a healer or caster 24, against 50. The Enchanter stood free to act for 24% of its life and cast for 17%.
- **`DamageOnPetOnBackline`** = `35`. Damage on an enemy pet that is in melee on one of the group's healers or casters, in place of the kill-target terms. The owner, watching Albion against Hibernia on 2026-11-19: two Albion casters had a Druid's pet on them, "and they just ran away and stood still. They could always quickcast or staff or someone dd or attack the pet. They are really weak". In that match a lynx was on the Cabalist for 71 seconds and attacked it 24 times; the Cabalist cast nothing in that time and nobody attacked the lynx. With this a nuke on such a pet outscores one on a kill target at full health. The Theurgist's pets are left to the point-blank spells (bots/pvp/PvpPetClear.cs).
- **`AreaDamagePerPet`** = `20`. A ranged area nuke on enemy pets that are on the group's healers and casters, for each pet inside it (two at least, and nobody asleep in it). The owner, 2026-11-19, on what Midgard did about a Theurgist: "Runemaster should have an AoE, similar to the Eldritch." On this server the Runemaster's is not point-blank: Odin's Hatred (level 44 of the Runecarving line) does 158 damage 350 units around a target up to 1,500 away. Albion's pets attacked Midgard's healers about 135 times a match with no answer.
- **`StaffThePetOnMe`** = `true`. A healer or caster that cannot cast because an enemy pet is hitting it hits the pet with its staff (the owner, the same day).
- **`HealerStaffWorkReach`** = `350`. A healer that has trained its weapon (the healing Friar, 40 Staff) uses it with nobody to heal: on an enemy pet that is on its group and on an enemy caster or healer, within this many units of where it stands; 0 = it stands. The owner, 2026-12-04: "The healing friar could help with pet clearing, interrupt when kiting". It does not walk to the group's kill target: as a healer that went to melee it swung three to ten times a fight, and its own swings kept it from its heals. And no farther than a few steps: with 600 units, in three bot fights of that day against two Animists, it walked to their turrets and casters, healed nothing in the first fight and died three times in it.
- **`DropsAWastedControlCast`** = `true`. A caster drops the mez, stun or root it is casting when its target has meanwhile been put to sleep, stunned or rooted by somebody else, or has become immune, as a player who sees the immunity go up stops casting. In 24 matches at rank 5, of 78 mezzes begun on an enemy fighter in the first fifteen seconds 19 were finished on a target that had become immune during the cast (another mez had landed and been purged): about two seconds each, for nothing.
- **`DamageBreaksRoot`** = `-60`. Damage on an enemy that a spell holds or slows, and that is not the kill target, sets it free.
- **`InstantDamageOnFreeCaster`** = `-20`. In place of the above for an instant on a healer or caster that is free to cast: a shout there is an interrupt, not spread damage. On one already interrupted it stays spread damage, which is what makes a Skald move on to the next caster.
- **`DamagePerMissingHealth`** = `0.5`. *(No note of its own in the code: it is written under `InstantDamageOnFreeCaster`, whose note may speak of it.)*
- **`PetOnCasterOrHealer`** = `30`. *(No note of its own in the code: it is written under `InstantDamageOnFreeCaster`, whose note may speak of it.)*
- **`PetOnMelee`** = `-50`. *(No note of its own in the code: it is written under `InstantDamageOnFreeCaster`, whose note may speak of it.)*
- **`OnAssignedTarget`** = `25`. *(No note of its own in the code: it is written under `InstantDamageOnFreeCaster`, whose note may speak of it.)*
- **`InterruptsACast`** = `30`. The target is a healer or caster in the middle of a cast that nothing is stopping.
- **`MezPerEnemyCaught`** = `30`. For each enemy a mez puts to sleep (one for a single mez).
- **`MezOnHealer`** = `15`. *(No note of its own in the code: it is written under `MezPerEnemyCaught`, whose note may speak of it.)*
- **`MezCatchesKillTarget`** = `-60`. An area mez that also lands on the kill target: the group's own damage wakes it and it comes out immune.
- **`StunOnKillTarget`** = `40`. *(No note of its own in the code: it is written under `MezCatchesKillTarget`, whose note may speak of it.)*
- **`StunBeforeItsNuke`** = `100`. For a class that both stuns and nukes (the Light base line's stun: Eldritch, Enchanter, Mentalist), on its kill target: the stun goes before the nuke. The owner, 2026-12-05: "Stun should be cast before, if possible or if they know their target has no stun immune, before casting their nuke". A nuke on the kill target reaches 140; the stun with this is at 160. (A stun the bot takes for useless is no option at all: `PvpActionChoice.Useful`.)
- **`ControlOnEnemyController`** = `40`. A mez or stun on one of the enemy's own mezzers: asleep, it mezzes nobody. The owner, 2026-11-17: a Healer has a hard time against a Sorcerer's mez range, so it goes in and puts its instant mez on the Sorcerer.
- **`ControlOnTrainer`** = `40`. A mez or stun on an enemy that is on the group's trained member, and a nearsight on a caster or healer that is: the owner, 2026-11-17, on being trained: all heals went to that member "until a peel, mez or stun" let it get away. Without this nothing told a mezzer which enemies those were; its control went wherever it caught the most.
- **`InstantOnCastingTarget`** = `40`. An instant mez or stun on a target that is casting: it lands before that cast does, a spell with a cast time would not.
- **`InstantSpent`** = `-10`. An instant mez or stun is gone for ten minutes once used, so the cast-time spell is taken when nothing presses.
- **`AmnesiaPerCastStopped`** = `45`. For each enemy inside an amnesia that is casting right now: it loses that spell.
- **`AmnesiaPerSleeperWoken`** = `-80`. For each mezzed enemy inside it: amnesia breaks mez.
- **`CureMezOnHealer`** = `40`. Waking a healer is worth the most: it then heals and, in Midgard, cures the others.
- **`CureMezOnCaster`** = `20`. *(No note of its own in the code: it is written under `CureMezOnHealer`, whose note may speak of it.)*
- **`CureMezOnController`** = `30`. Waking the group's own mezzer: it comes out immune to mez for a minute and can then do its work. In 32 recorded Albion matches the Sorcerer, mezzed in the first seconds, was never woken.
- **`TargetIsFree`** = `15`. The target is a healer or caster that nobody is keeping interrupted.
- **`RootAlreadyOnTarget`** = `-25`. *(No note of its own in the code: it is written under `TargetIsFree`, whose note may speak of it.)*
- **`RootTargetAlreadyInterrupted`** = `-15`. *(No note of its own in the code: it is written under `TargetIsFree`, whose note may speak of it.)*
- **`RootOnPursuer`** = `60`. A root on an enemy fighter that is on the group's healers and casters and is not slowed yet: the member it is on can then walk away from it. The owner, 2026-11-18: while kiting, a caster that is already far away casts its snare, area snare or root on the pursuers. Without this a root on a fighter never reached the bar. 60 since 2026-11-20, from two comparisons of 24 matches each against 30. At 100 with a stun on the pursuer at 70: a fighter that reached the back line was stopped within three seconds 63% of the time against 33%, but wins 43% and deaths 4.7 against 3.8. At 60 and no stun: stopped within three seconds 45% of 44 against 38% of 47, within six 66% against 57%, wins 13 against 11, deaths 4.5 against 5.3. A lean, not a proof.
- **`RootOnFleeingKillTarget`** = `40`. A fighter's instant snare on its own kill target when that one is moving and out of its reach, and is not slowed yet: the owner, 2026-12-04, of the Valewalker's snare, on an enemy that runs or kites. A first guess, to be looked at in a fight.
- **`ControlCalledByPlayer`** = `80`. "Control that one" (M9.3): a mez, stun, root or nearsight on the enemy the player has called for. Enough to put it ahead of the group's own first choice, not so much that a cast which would do nothing (the target immune, or a nearsight on a fighter) is made.
- **`StunOnPursuer`** = `0`. A stun on an enemy fighter that is on the group's healers and casters and is not held yet (the Pacification Healer's, for one). The owner, 2026-11-20: "It really comes down to pac healer 'knowing' enemies are pushing for me and kiting back while our fighter / caster try to crowd control and train enemies... Group should be aware of what the pac healer behavior / need". Counted that day over 616 fighters reaching a healer or caster in bots-only matches: 39% were stunned, mezzed or rooted within three seconds; of the rest two in three were immune to mez and one in nine to root, and on six in ten nobody began a control spell at all. A root on such a fighter was among the options with a median score of 60, and what was picked instead scored 122 (a nearsight, a disease, damage). 0: a stun is scored as before.
- **`RootOnPursuerWhileExtending`** = `30`. More of the same while the group's order is Extend.
- **`TargetMezzed`** = `-120`. Waking a mezzed enemy that is not the kill target.
- **`LowPowerPercent`** = `25`. *(No note of its own in the code: it is written under `TargetMezzed`, whose note may speak of it.)*
- **`DamageOnLowPower`** = `-30`. Keep what is left for control.
- **`SupportBelowPowerPercent`** = `40`. What is left of a caster's power is for the kill and for its mezzes: below this much power a resist debuff, a disease and an amnesia lose `SupportOnLowPower`, and damage on the kill target no longer loses `DamageOnLowPower` (`DamageOnKillTargetKeptOnLowPower`). The owner's evening of 2026-12-06, with five casters: "many were just standing idle. I did not pay attention if that was due to out of mana?" It was. They began each fight with 88 to 100% of their power and were under a tenth of it 24 to 190 seconds in, for 26 to 66% of the fight; the Cabalist had spent 24% of its power on diseases and 8% on resist debuffs, the two Sorcerers 21 and 45% on amnesia. The pool is the game's and stays as it is. 0: off. (80 takes a Cabalist's disease on a free kill target from 125 to 45, under the bar of 50, and its resist debuff from 110 to 30; an amnesia that stops two casts still scores 70.)
- **`SupportOnLowPower`** = `-80`. *(No note of its own in the code: it is written under `SupportBelowPowerPercent`, whose note may speak of it.)*
- **`DamageOnKillTargetKeptOnLowPower`** = `true`. *(No note of its own in the code: it is written under `SupportBelowPowerPercent`, whose note may speak of it.)*
- **`PowerScarcity`** = `3`. Power gets dearer as it runs out: an option loses this times its cost (percent of the pool) times the share of the pool already spent. A cast of 8% at 30% power loses 8 x 0.7 x this.
- **`PerHundredUnitsShort`** = `2`. Lost per 100 units the caster would first have to walk; picking such an option means walking.
- **`NeedsWalk`** = `-40`. Lost by any option the caster would first have to walk for, on top of the distance: what can be cast from where it stands comes first. The base of 2026-11-17 showed why: a Sorcerer whose area mez reaches 1,875 units walked on toward a healer in the enemy's back row while the enemy's front row was already in range, and was mezzed by an instant before it had cast anything. Measured overnight, 192 matches with one team at -40 and the other at 0: the team with it won 123 to 69, and every realm did better with it (Albion 78% against 54%, Midgard 54% against 18%, Hibernia 59% against 34%).
- **`WalkEndsNearFighter`** = `-30`. Lost by an option the caster would have to walk for, for each enemy fighter that is free to act within `WalkDangerWithin` of the place it would stop to cast (up to three). The owner, 2026-11-18: casters and healers stand near the edge of their range and away from enemy fighters. Recordings of that day: the Sorcerer, the Bard, the Enchanter and the Pacification Healer walked 1,000 to 1,900 units to cast on the enemy's back row, ended up halfway into the enemy and were the first to die; the Bard was dead 58% of the time one of its Druids was asleep and needed waking.
- **`WalkDangerWithin`** = `600`. *(No note of its own in the code: it is written under `WalkEndsNearFighter`, whose note may speak of it.)*
- **`WalkInsideEdgePerHundred`** = `16`. Lost by an option the caster would have to walk for, for every 100 units by which the place it would stop lies inside `PvpPositionWeights.EdgeDistance` of the nearest enemy healer or caster that is awake (a fighter there is the walk's danger, above). A target deep in the enemy's back row is in range only from among their front casters: in the twelve check matches of the night of 2026-11-18 a caster walked toward a target 23 times in the first minute, and the two back lines still closed from 1,180 units at twenty seconds to 875 at forty-five. 0 = as before. At 8 the lines still closed to 1,010; 16 is part of what kept them apart (`PvpPositionWeights.EdgeDistance`).
- **`ConsiderRange`** = `3500`. Enemies farther than this are not considered at all.
- **`BuffsInFight`** = `false`. Off: once the group's fight has begun no buff with a cast time is begun, on a member or on the caster itself, and a healer does not summon its pet (BotBrain.IsBuffHeldBackInFight). On: as it was until 2026-11-18.
- **`SightOverGround`** = `true`. A rise of the ground between two characters hides one from the other (bots/pvp/PvpSight.cs): for what a group spots on the road and knows in a fight. Off: only where nobody can walk hides anything, as it was until 2026-11-19.
- **`SightFrontArc`** = `200`. A bot on the move sees its whole range inside this arc in front of it (degrees), and `SightBehindPercent` of it outside: a group can be come upon from behind. Standing still it sees all round. 360 or 100: it sees all round always, as until 2026-11-20.
- **`SightBehindPercent`** = `40`. *(No note of its own in the code: it is written under `SightFrontArc`, whose note may speak of it.)*
- **`SongInFightEverySeconds`** = `20`. An 8v8 Bard in a fight starts its endurance song at most once in this many seconds, only that song, and not while it is being hit or a groupmate is asleep. 0: no song is started during a fight. -1: as it was from the morning of 2026-11-18, when the Bard was told to keep its songs up in combat: every song is a three-second cast, and in the 150 matches of that evening it began one 20 times a match (endurance and the three resistance songs in turn), finished 7, and was refused 13 times while being hit: about 22 of the 46 seconds it lived, from the first second of the fight. It cast cure mez 0.0 times a match against Albion.
- **`ClearMonsters`** = `true`. The monsters of the zone an 8v8 session or roam is held in are taken out of the world when it starts, and once a minute while a roam runs (PvpArena.ClearMonsters). The owner, 2026-11-22: "Could you remove all monsters from Emain Macha? useless for our tests." Nothing is deleted from the database: a restart brings them back.
- **`Drawn`** (not a setting). Written by the server for a set of weights it has drawn at random for one team of a match of bots. Leave it out.

## Peel

In the file: `{"Peel": { ... }}`. In the code: `PvpPeelWeights`, `bots/pvp/PvpPeel.cs`.

What a shield fighter weighs (docs/PVP-8V8-ROADMAP.md, M6.3). Part of `PvpWeights`, so the weights file can change any of it and every recording carries the values used.

- **`Enabled`** = `true`. False: nobody guards or peels. The group's shield fighter is one more fighter on the kill (the bad group, bots/pvp/PvpStyles.cs).
- **`WardIsHealer`** = `40`. *(No note of its own in the code: it is written under `Enabled`, whose note may speak of it.)*
- **`WardIsCaster`** = `20`. *(No note of its own in the code: it is written under `Enabled`, whose note may speak of it.)*
- **`WardPerAttacker`** = `35`. For each enemy in melee on that groupmate.
- **`WardPerMissingHealth`** = `0.3`. Counted only for a groupmate with an enemy in melee on it: guard blocks blows, and does nothing for one that spells are hurting.
- **`WardIsCurrent`** = `20`. Keeps guard from hopping between two groupmates in the same trouble.
- **`WardGuardedByAnother`** = `-60`. *(No note of its own in the code: it is written under `WardIsCurrent`, whose note may speak of it.)*
- **`WardPerHundredUnitsAway`** = `-3`. *(No note of its own in the code: it is written under `WardIsCurrent`, whose note may speak of it.)*
- **`OnWard`** = `100`. An enemy hitting the guarded groupmate: the reason the shield fighter is there.
- **`OnBackline`** = `60`. *(No note of its own in the code: it is written under `OnWard`, whose note may speak of it.)*
- **`Coming`** = `65`. An enemy fighter running at a healer or caster of the group and within `InterceptWithin` of it: the shield fighter goes to meet it. The owner, watching Hibernia against Midgard on 2026-11-18: "the Skald simply ran past everything to reach both Druids", with a Hero and two Blademasters there. Until then nothing looked at an enemy before it was within melee reach of its victim; in the recordings a fighter that reached a healer or caster in the opening was first stunned, rooted or mezzed a median of two to five seconds after it arrived, and a third not once in fifteen.
- **`InterceptWithin`** = `1200`. 0 = nobody is met on the way in.
- **`OnSelf`** = `40`. *(No note of its own in the code: it is written under `InterceptWithin`, whose note may speak of it.)*
- **`KillTarget`** = `55`. Helping with the kill, which is what a shield fighter does when nobody is on or coming for its healers and casters.
- **`KillPerHundredUnitsFromWard`** = `-1`. What distance from the ward costs the kill target, in place of `PerHundredUnitsFromWard`. That was -4, so a shield fighter helped with the kill only within 625 units of its ward, and once the two back lines stood 1,250 to 1,580 apart it never did: the Paladin had nobody to go for during 52% of its fights and stood beside its ward. The owner, watching on 2026-11-19: with one Blademaster stunned and the other mezzed the Paladin "could have went on another duty", and it stood beside a caster that enemy casters were hitting, "which was useless": guard blocks blows, not spells. An enemy on, or running at, the back line still scores higher, so the shield fighter comes back for it. Only while no enemy that is awake and free is on, or running at, any healer or caster of the group: then distance costs the kill target what it always did. Seen in the pictures of a Midgard fight the same day: the Warrior on the enemy's Druid, 800 units off, while a Blademaster killed the Healer it did not guard. That Blademaster scored 44 (on another member of the back line, 900 units from the Warrior's own ward) against 56 for the kill.
- **`CanStun`** = `20`. Slam would land on an enemy that is on the backline.
- **`Mezzed`** = `-120`. Waking a mezzed enemy that is not the kill target.
- **`Stunned`** = `-40`. An enemy that is stunned is dealt with for as long as that lasts: the next one comes first. The owner, watching Hibernia against Albion on 2026-11-19: two Blademasters on a Cleric, the Paladin "slam 1 and kept attacking it. Not handling the 2nd". The one it was on kept 115 (on the ward, and its current target) against 120 for the other, and the other being 125 units farther from the ward was enough to lose. In the 48 matches before, a shield fighter was on a stunned enemy while another enemy fighter was free on its healers and casters for a quarter of the time it spent on stunned enemies.
- **`PerHundredUnitsFromWard`** = `-4`. *(No note of its own in the code: it is written under `Stunned`, whose note may speak of it.)*
- **`IsCurrent`** = `15`. *(No note of its own in the code: it is written under `Stunned`, whose note may speak of it.)*
- **`MinScore`** = `30`. With no enemy scoring this much the shield fighter stays beside its ward.
- **`StayWithin`** = `150`. How close "beside its ward" is; guard reaches 256 units.
- **`ConsiderRange`** = `1500`. Enemies farther than this from the ward are not looked at.
- **`MeleeReach`** = `350`. An enemy counts as in melee on somebody within this distance of them.
- **`NeverIdleUnderThreat`** = `true`. With an enemy on, or running at, the group's healers and casters, and nobody that scores `MinScore`, the shield fighter does not stand beside its ward: it goes for the enemy that is in melee on one of them, and with none in melee, for the kill target as it would with nobody near them. The owner's evening of 2026-12-06, as a Cleric with a Paladin: "many time, the paladin was just sitting on me. I have to use the assist call to make him attack". A Savage that Slam would not stop was on the Cabalist 1,500 units from the Cleric, and it was the kill target: on the back line it scored 60 less 60 for the distance, as the kill target 55 less 60, and the Paladin stood beside the Cleric for sixteen seconds. It had no target for 16% of that evening's fights.
- **`CalledTargetAtAnyDistance`** = `true`. The target the player calls with /8v8 call assist scores `KillTarget` however far it is from the ward and whoever is on the back line (55, and 15 more once it is on it). An enemy on, or running at, the group's healers and casters that Slam would stop still scores higher near the ward and is stopped first; one that is stunned, or that Slam would not stop, is left for the called target. The owner, 2026-12-06: "My /8v8 call assist should override their extend and make then go for my target", and "If I call for an assist and something goes for our backline, tht target should get CC, slam (stun) being 1 type of cc." Until then the called target cost four a hundred units from the ward with an enemy on the back line: within 625 units only.

## Interrupt

In the file: `{"Interrupt": { ... }}`. In the code: `PvpInterruptWeights`, `bots/pvp/PvpInterruptDuty.cs`.

Part of `PvpWeights`: who interrupts, by what means, and how the pairs are weighed.

- **`Means`**. The owner's list of 2026-11-16: any caster, Skald, Minstrel, the Theurgist's pets, Shaman. A class left out, or set to "None", has no interrupt duty.

  ```json
  {
    "Means": {
      "Theurgist": "Pets",
      "Skald": "Melee",
      "Minstrel": "Melee",
      "Shaman": "Spells",
      "Cabalist": "Spells",
      "Runemaster": "Spells",
      "Eldritch": "Spells",
      "Enchanter": "Spells",
      "Wizard": "Spells",
      "Spiritmaster": "Spells",
      "Bonedancer": "Spells",
      "Mentalist": "Spells"
    }
  }
  ```
- **`OnHealer`** = `40`. *(The code has no note for this one; its name is all there is.)*
- **`OnCaster`** = `30`. *(No note of its own in the code: it is written under `OnHealer`, whose note may speak of it.)*
- **`OnController`** = `0`. The enemy is one of the other group's mezzers. Left alone, a mezzer got six or seven mezzes off in the first ten seconds (recordings of 2026-11-17). 0 until a comparison against the weights without it says what it is worth.
- **`Casting`** = `30`. *(No note of its own in the code: it is written under `OnController`, whose note may speak of it.)*
- **`Free`** = `15`. *(No note of its own in the code: it is written under `OnController`, whose note may speak of it.)*
- **`IsCurrent`** = `20`. Keeps an interrupter on the enemy it has, so the pairs do not reshuffle every second.
- **`PerHundredUnits`** = `-2`. *(No note of its own in the code: it is written under `IsCurrent`, whose note may speak of it.)*
- **`MinScore`** = `20`. A pair scoring less is not made; that interrupter does its ordinary work.
- **`Range`** = `2500`. Enemies farther than this from an interrupter are not given to it.
- **`HealersPetsInterrupt`** = `true`. A healer's pet (a Druid's) is sent at an enemy healer or caster (PvpInterruptDuty.PetOfAHealer). Until 2026-11-26 nothing sent it anywhere and it defended its owner. The owner, of a fight against Midgard: "Druid had their pets on fighter". The two pets hit the Berserker, the Savage, the Warrior and the Skald 57 times for 130 damage, and a caster or a healer twice. False: as it was.

## Spread

In the file: `{"Spread": { ... }}`. In the code: `PvpSpreadWeights`, `bots/pvp/PvpSpacing.cs`.

Part of `PvpWeights`: how far apart a group's healers and casters keep.

- **`MinSpacing`** = `400`. Healers and casters keep at least this far from one another; an area mez reaches 350. 0 turns spreading off.
- **`HealerSpacing`** = `1000`. The group's healers keep at least this far from one another, so that one enemy running in does not have both in front of it. Heals reach 2,000: each still reaches the other and the group. The owner, watching Hibernia against Midgard on 2026-11-18: "Both Druids are way too close to each other. The Skald ran in, instant mezzed one and the tanks trained the other." Until then two healers kept 400 apart like any two casters. 0 = as before.
- **`Step`** = `200`. How far one step apart is.
- **`RangeMargin`** = `50`. A caster walking into range stops this far inside it.

## Purge

In the file: `{"Purge": { ... }}`. In the code: `PvpPurgeWeights`, `bots/pvp/PvpPurge.cs`.

Part of `PvpWeights`: when Purge and Group Purge are worth their 30 minutes.

- **`Mezzed`** = `100`. *(The code has no note for this one; its name is all there is.)*
- **`Stunned`** = `45`. *(No note of its own in the code: it is written under `Mezzed`, whose note may speak of it.)*
- **`Nearsighted`** = `35`. A nearsighted healer or caster; never alone enough with the default threshold.
- **`IsHealer`** = `30`. *(No note of its own in the code: it is written under `Nearsighted`, whose note may speak of it.)*
- **`IsController`** = `30`. One of the group's mezzers: awake, it turns the fight.
- **`MinSecondsLeft`** = `6`. A mez or stun with less than this left is waited out.
- **`GroupPurgeComing`** = `-60`. A groupmate's Group Purge is about to free this member anyway.
- **`MinScore`** = `90`. *(No note of its own in the code: it is written under `GroupPurgeComing`, whose note may speak of it.)*
- **`GroupPerMezzed`** = `40`. Group Purge: for each member in reach that is mezzed, stunned, and each healer among them.
- **`GroupPerStunned`** = `15`. *(No note of its own in the code: it is written under `GroupPerMezzed`, whose note may speak of it.)*
- **`GroupPerHealerFreed`** = `20`. *(No note of its own in the code: it is written under `GroupPerMezzed`, whose note may speak of it.)*
- **`GroupMinScore`** = `100`. *(No note of its own in the code: it is written under `GroupPerMezzed`, whose note may speak of it.)*
- **`GroupRange`** = `1500`. Group Purge reaches this far (the ability's own range).
- **`HeldByPercent`** = `100`. The share of a group's members, in percent, that have Purge on their bar and press it; the others stay asleep until the mez runs out, they are hit or somebody cures them. Which members is settled by their names, so it is the same ones all evening. 100: everybody, which is every kind but the bad one (bots/pvp/PvpStyles.cs). Every bot buys Purge with its first realm points, and in the owner's fights of 2026-11-24 the members of two bad groups of rank 2 pressed it 8 times in 70 seconds, 15 in two minutes and 23 in six: they were asleep 2 to 4% of the time they were alive, under two Bards. The owner, after an evening on the build with their slow hands: "the bad still seems too good to me".

## Heal

In the file: `{"Heal": { ... }}`. In the code: `PvpHealWeights`, `bots/pvp/PvpHealPlan.cs`.

Part of `PvpWeights`: how the group's healers share out their patients.

- **`SavePowerBelowPercent`** = `30`. Power has to last the fight (the owner, 2026-11-17). A healer below this share of its power saves it: it heals a member only below `SavingHealBelowPercent`, and the member the enemy is training only below `SavingTrainedHealBelowPercent`, in place of the usual marks. In the recorded matches of 2026-11-18 a Rejuvenation Cleric spent 29% of the fight under a fifth of its power. 0 = it never saves.
- **`ResurrectWalkWithin`** = `0`. During a fight a healer walks to a dead member of its group that lies within this distance, to raise it; 0 = it raises only a corpse that is in reach already. The owner, 2026-11-19: "2 teams of equal skill could take 5-10 minutes. I've seen longer fights." Here a fight lasted two and a half minutes and the dead stayed dead: in 23 matches at rank 5 there were 8.5 deaths a match and 0.2 resurrections. Of 137 deaths with at least fifteen seconds of fight left, 41 had a healer alive and awake that was simply too far from the corpse (2,900 units at the median), and nothing walked a healer to a corpse while its group was in combat. Off (it was tried at 2,500 the same day): in 24 matches a healer set off for a corpse 3.0 times a match and the resurrections finished went from 0.2 to 0.4, while the two back lines stood 300 units nearer each other and a group's healers were within 800 units of each other 17% of the time against 12%: both healers walked to the same corpse, toward the enemy, and seldom got the spell off. It wants one healer sent, not both, and a look at what stops the cast on arrival, before it is switched on again. What stopped it, found 2026-11-20: the body was not there. Until that day a dead 8v8 bot's body was sent to its spawn place (ABrain.Stop), 700 to 9,000 units from where the client and this rule's caller saw it fall, so both trials above measured a walk to the wrong place. And now one healer goes: the walk takes the squad's claim on the body (PvpSquad.ClaimRaise), and nobody sets off while another healer is raising.
- **`ResurrectNoFighterWithin`** = `600`. It does not go while a free enemy fighter is this near the corpse.
- **`ResurrectIfNobodyBelow`** = `50`. Nor while a living member in its reach is below this health: the living come first.
- **`ResurrectInFight`** = `true`. Raising the dead in a fight, from where the bot stands. Until 2026-11-19 an 8v8 bot asked the rule written for raids, which lets a healer raise in combat only while a second free healer stands within the spell's reach of it (1,500 units): in 21 recorded matches, 183 deaths, no Cleric, Druid, Healer, Shaman or Bard began a resurrection once. Only the Paladin did (33 times, 5 finished: it is no healer, so the rule let it, in the middle of the melee). In 43 of those deaths a member who can raise stood within reach of the body, not interrupted and no enemy within 500 units, 34 of them with half their power or more. Now: within reach, not being hit, with the power, nobody alive in its reach badly hurt, no free enemy fighter at the body, and one healer at a time.
- **`ResurrectPowerPercent`** = `50`. The share of its power a member must have to raise (the spell takes a quarter).
- **`RebuffInFight`** = `true`. A member raised in a fight has none of its buffs, and once a fight has begun nobody begins a buff (PvpWeights.BuffsInFight). The owner, 2026-11-20, raised in a fight they then played on in: "I just never received buffs after rez but I assume druids were not finding downtime to buff me". There was no downtime to find: the rebuff was held back with every other buff. On: the group plan's buffs that a raised member lacks, and those a raised member had on others, are cast in a fight too, by the member whose buff it is, when it is not being hit, has the power, and nobody alive in its reach is below `RebuffIfNobodyBelow` (PvpSquad.WasRaised says who was raised). 24 matches of that day, one team of each with it and one without, before it was kept to the raised: 1.5 such casts a team-fight, wins 10 against 14, deaths 5.1 against 4.0.
- **`RebuffIfNobodyBelow`** = `70`. Higher than for a raise: a buff is worth less than a member standing.
- **`RebuffPowerPercent`** = `30`. *(No note of its own in the code: it is written under `RebuffIfNobodyBelow`, whose note may speak of it.)*
- **`RaisesWithFighterAtBody`** = `true`. On: a member raises from where it stands even with a free enemy fighter at the body. The raised member stands up at the raiser's place, not where it fell (ResurrectSpellHandler moves it), so the fighter at the body is no danger to it; the one on the raiser is "being hit". Counted over 61 matches of 2026-11-20, for a group's first two deaths: in the thirty seconds after one, the raiser nearest to raising was kept from it by a fighter at the body 24% of the time, by being out of range 26% (438 units short at the median), asleep or stunned 14%, being hit 12%. A group's first death was raised 24 times in 74, and the group that lost the first member lost the match 85% of the time. Compared that night, 24 matches with one team of each on it: 2.2 tries a team-fight against 1.1 and 0.58 members raised against 0.17; wins 11 against 13, deaths 5.0 against 4.0 (a member raised and killed again dies twice); a group that had lost the first member of the match won 3 times in 15 against 1 in 9. On: it is how the spell works, it shows no cost in wins, and being raised in a fight is what the owner called fun ("I died, got a rez and we still played"). Walking to a body still minds the fighter.
- **`SavingHealBelowPercent`** = `60`. *(The code has no note for this one; its name is all there is.)*
- **`SavingTrainedHealBelowPercent`** = `85`. *(No note of its own in the code: it is written under `SavingHealBelowPercent`, whose note may speak of it.)*
- **`DropHealAtPercent`** = `98`. A heal with a cast time is dropped when its target is at or above this health before it lands: somebody else healed it meanwhile. It is seldom needed (6 of 157 big heals in a check run of 2026-11-18; most heals that restore nothing are the instant group heal reaching members who were not hurt). Not for the member the enemy is training: damage is on its way to it. 0 = never dropped.
- **`BackupHealsBelowWhenHealersDown`** = `95`. A backup healer (Pacification Healer, Shaman, Bard) heals first only while a member is below its own mark (`PvpWeights.HealsFirstBelow`). While none of the group's healers that only heal can heal (dead, asleep, stunned, silenced or being interrupted), its mark rises to this: it takes over. Playbook, section 5: "When the Mending Healer is asleep, interrupted or dead, it turns to healing".
- **`SpreadHealMinHurt`** = `4`. A spread or group heal is cast when at least this many members in reach are hurt. 0 = never. Four since 2026-11-25, and whether or not somebody is trained, and also for a member that is out of the healer's sight: the owner, who played healers, asked when it reaches for them, "I usually use either when 4+ members are damage or I am not having LoS to heal as either group or spreadheal requires LoS" (they need none). Until then it was three hurt and nobody trained; in the owner's evening its companion Cleric cast neither once, and over all groups the bot Clerics cast one for 29 of their 1,422 heals where the owner cast one for 139 of 387.
- **`GroupHealOverTimeMinHurt`** = `2`. A healer with a heal over time for the group (the Friar's Encouragement) casts it once this many members in reach are below `SpreadHealBelowPercent` and the group does not have it; 0 = never. It runs beside the heals that follow, so it does not wait for the four of a spread heal. (A first value, 2026-12-04: in three bot fights neither Friar cast it once, there being nothing that did.)
- **`SpreadHealWhenTrained`** = `true`. The heal for several is cast with somebody trained too (false: the trained member has every heal singly, as until 2026-11-25).
- **`AreaHealWhenOutOfSight`** = `true`. The heal for several is cast for a hurt member the healer does not see: it needs no line of sight.
- **`SpreadHealBelowPercent`** = `80`. A member counts as hurt, for the spread heal, below this health.
- **`HealBelowPercent`** = `80`. A member is a patient while its health, with the heals already on their way, is below this percent.
- **`PatientIsHealer`** = `8`. A healer or caster is healed as if it were this many percent lower: it dies faster and matters more.
- **`PatientIsCaster`** = `4`. *(No note of its own in the code: it is written under `PatientIsHealer`, whose note may speak of it.)*
- **`KeepOwnChoice`** = `5`. The patient the healer had picked by itself keeps the heal unless another is worse off by more than this.
- **`TrainAttackers`** = `2`. The owner, who played healers, 2026-11-17: the hard part was knowing whether someone was being trained by the enemy's assist train; once that was called, all focus went to healing that one until a peel, mez or stun let it get away. A member counts as trained with this many enemies on it.
- **`TrainCountsEveryAttacker`** = `true`. Who counts as "on it": with this on, every enemy that hit the member in the last few seconds, a caster from range as much as a fighter, and an enemy whose pet hit it. Off, only enemy fighters in melee on it, as before. In the 150 matches of 2026-11-18 the Bard was Albion's kill target for 63% of its life and its own group saw it trained for 9%: the train on it was one fighter, the casters and the pets (1,090 damage a match from fighters, 669 from casters, 679 from pets).
- **`AnytimeHealPercentOfBig`** = `50`. The "anytime" heal restores at least this percent of what the big heal does. The owner healed with two spells, the spec line's Major heal and its Greater heal; the bots' second heal was the base line's Minor heal (119 health where the Major gives 387), picked for costing the least power per point healed.
- **`CureNearsightMaxCastTime`** = `4000`. Cure nearsight (owner, 2026-11-17: if the healers have it, it belongs on their list). It is cast on a nearsighted caster or healer of the group once nobody is below 65% health and a healer with a cure for mezz has no sleeper to wake first, and only a version that casts within this many milliseconds: the first one takes six seconds, the second three and a half, and neither is shortened by dexterity. 0 turns it off. It was off from 2026-11-18: measured overnight over 192 matches, with it at 4,000 Albion won 45% of its matches against 65% without and Hibernia 48% against 62% (Midgard 39% either way). The main Cleric cast it four times a match, 14 seconds not spent healing. On again at 4,000 since 2026-11-30, so that only the second version (3.5 seconds) is cast and the first (6 seconds) is not. The owner, that day, of a fight in which a Cabalist and a Theurgist stayed nearsighted from first blow to last: "Sorc, cleric, caster do need to get cured during fight, when possible".
- **`HealerLeavesCureMezToController`** = `true`. A healer built to heal leaves waking a mezzed member to the group's control healer, as long as that one is able to act, and wakes the control healer itself. The owner, 2026-11-17: in Midgard the Pacification Healer keeps interrupt, mez, demez and stun ahead of heals while knowing when to heal, and for the Mending Healer it is the other way round. In the recordings the Mending Healer cast 8 to 13 cure mezzes a match and 2 to 3 heals.
- **`TrainedHealBelowPercent`** = `97`. A trained member is healed as soon as it is below this percent, not only once it is hurt.
- **`PatientIsTrained`** = `25`. And it is healed as if it were this many percent lower than it is.

## Position

In the file: `{"Position": { ... }}`. In the code: `PvpPositionWeights`, `bots/pvp/PvpPositioning.cs`.

Part of `PvpWeights`: where a group's healers and casters stand in a fight.

- **`SafeDistance`** = `900`. A healer or caster wants every enemy fighter at least this far away. 0 turns positioning off.
- **`EdgeDistance`** = `1350`. And it wants every enemy of any kind at least this far away, as long as its work stays in reach: it stands at the edge of its range, not in the middle of it. The owner, watching on 2026-11-18: "The fight is way too tight. There are casters in the middle of melee." Recordings of that evening: the middles of the two groups' healers and casters were 1,870 units apart five seconds after contact, 1,125 at twenty and 850 at forty-five; casters began their casts from a median of 740 to 925 units with spells that reach 1,500. Nothing moved a caster back: only an enemy fighter within `SafeDistance` made it step. 0 = as before. Four sets of twelve matches in the night of 2026-11-19 (1,200 / 0.75 / a step every 4 s before): this distance and `WorkRange` wider, the edge counting 1 a unit with a step every 2.5 s, and walks costing double each moved the two back lines apart a little; only all three together passed the referee's marks (1,514 units apart at 20 s and 1,651 at 45 s, casts on healers and casters from a median of 1,346).
- **`PerUnitInsideEdge`** = `1`. What a unit inside that distance costs, against a unit gained from an enemy fighter.
- **`PerUnitOutOfReach`** = `1`. What a unit costs a caster that has no enemy of any kind within `WorkRange`: it steps back up to the edge. Without it nothing brought a caster forward again but a cast worth a walk, and with the back lines apart (above) casters stood with no enemy within 1,500 units for a third of their idle time, cast 17% of the time against 25%, and three matches of twelve ran to the time limit. Not while the group falls back or regroups, and not for a healer, whose work is its own group. 0 = as before.
- **`KillTargetRangeWeight`** = `0.1`. How much staying in range of the group's kill target counts when a caster chooses where to stand, against 1 for the enemy it is itself casting on, and the same for the enemy it has interrupt duty for. At 1 (as it was) being in range of a kill target in the enemy's back row outweighed the edge four to one and stood the casters among the enemy's front casters.
- **`DutyTargetRangeWeight`** = `0.5`. *(No note of its own in the code: it is written under `KillTargetRangeWeight`, whose note may speak of it.)*
- **`CurerStaysForSleeper`** = `true`. A member that can cure mez takes no step while a groupmate is asleep, unless it is being kept from casting: waking the groupmate is its turn (PvpSquad.StandOff).
- **`Step`** = `350`. How far one step is.
- **`LongStep`** = `700`. A longer step, taken when it is the better one: in the first runs a third of all steps were followed by another step, a caster walking away 350 units at a time and casting nothing in between. 0 leaves only the short step.
- **`MinGain`** = `150`. A step is only taken when it leaves the bot this much better off (in units of distance).
- **`WorkRange`** = `1420`. A caster stays within this of the enemy it is working on (its spells reach 1,500).
- **`HealRange`** = `1850`. A healer stays within this of the members it heals, and everyone within this of their healers (heals reach 2,000). 1,700 until the night of 2026-11-19: with the fighters on the enemy's healers, that margin of 300 was 300 units less between the two back lines.
- **`HealerFollowsAtMembersOutOfRange`** = `2`. A healer with this many living members of its group beyond `HealRange` follows them, without the wait between steps; 0 = it does not. The owner, watching on 2026-11-19: "Albion will call a regroup and Hibernia will push, but both Druids stay way too far and are out of range to almost any of their teammates". Recorded: a Druid stood still for 25 seconds while its group went after the enemy, until its fighters were 2,850 to 3,700 units away and only the other Druid was in reach. Nothing moved a healer forward: a step was taken to get away from an enemy, never to stay with the group, and the scored choice and the healing routine had nobody in range to act on.
- **`StepNearerTheirBackLineAtMost`** = `100`. No step ends nearer the enemy's healers and casters than the edge, or, for a member already inside it, more than this much nearer than it stands. A step is scored by what it gains from a fighter against what it costs in range to the member's work, and range to work counts double: in 24 matches of the night of 2026-11-19 four steps in ten taken to get away from an enemy fighter went toward the enemy's back line (a Sorcerer under Extend from 1,118 units of their nearest caster to 645; a Cleric following its fighters from 2,065 to 856), and such steps were half of all the times two back lines came within 1,000 units of each other. A cast worth walking in for is the caster's own choice, and pays for where the walk ends. Negative = as before.
- **`PinnedWithin`** = `600`. A free enemy fighter on the bot and this close pins it: both run at the same speed, so walking away gains nothing until the fighter is mezzed, stunned, rooted or slowed. The first recorded run (2026-11-18, pinned only inside 250) had 144 such steps: the fighter was farther away two seconds later after 43% of them, 7 units nearer at the median.
- **`KitesWhenPinned`** = `true`. A bot pinned like that kites back all the same, a step after another with no rest between (`KiteStepEveryMilliseconds`). The owner, 2026-11-20: "it really comes down to the Pac Healer knowing enemies are pushing for it and kiting back while our fighters and casters try to crowd control and train the enemies." Running gains no distance, as the count above says; it does spare blows. In 36 recorded matches a healer with an awake fighter on it stood for seven seconds in ten and finished 13 to 57% of the few casts it began; moving, the Pacification Healer took 0.48 melee hits a second against 0.66 standing, the Rejuvenation Cleric 0.35 against 0.65, the Bard 0.20 against 0.48 (five builds of eight took fewer). Off: it stands, as until 2026-11-20.
- **`LastStandAtMost`** = `2`. A group down to this many members, against at least `LastStandOutnumberedBy` times as many enemies, has lost: its healers and casters stop kiting, getting away and keeping their distance, and stand and do what they can. The owner, playing on 2026-11-20: "There's no point to keep the rules when the fight is almost done. When there are like 2 vs 6-8, the 2 could just stop moving instead of running around trying to kite or something." 0 turns it off.
- **`LastStandOutnumberedBy`** = `3`. *(No note of its own in the code: it is written under `LastStandAtMost`, whose note may speak of it.)*
- **`KiteStepEveryMilliseconds`** = `700`. *(The code has no note for this one; its name is all there is.)*
- **`RunsWhenOneAttackerIsHeld`** = `true`. With one of the enemy fighters on it mezzed, stunned, rooted or slowed, the bot is not pinned by the others: it runs, leaves that one behind, and whoever follows does so alone. The owner, watching Hibernia against Albion on 2026-11-19: both Blademasters had snared the Armsman that was on a Druid, the Paladin was on it too, "and the Druid just stood still. The Druid could have kited away. If the Paladin would have followed and extended, Hibs could have collapsed on it."
- **`PerUnitOutOfRange`** = `2`. What a unit outside work or heal range costs, against a unit gained from an enemy fighter.
- **`PerUnitCrowded`** = `1`. What a unit inside the keep-apart distance of a groupmate costs.
- **`HealerStaysIfMemberBelow`** = `60`. A healer does not step away while a member in its reach is below this health, unless the enemies on it are held.
- **`HealerBreaksOffAStepToHeal`** = `true`. And a healer that is on such a step breaks it off to heal, unless an enemy fighter is on it; nor does it take a step to keep apart from a groupmate then. Counted over the first death of each group in 24 matches at rank 5 (2026-11-19): in the six seconds before it the group's other healers spent 16% of their seconds walking, and half of that was a step to stand off, to keep range or to keep apart, not a healer running from a fighter. No heal at all landed on the one that died in 17 of the 30.
- **`StepEveryMilliseconds`** = `2500`. After a step the bot works from its new place for at least this long before the next one. A member running from fighters that are held does not wait.
- **`StepWaitCountsFromArrival`** = `true`. That wait counts from when the bot arrives, not from when it set off. A long step takes about three seconds to walk, so with the wait counted from the start the next step came as the bot arrived: in 24 matches of the night of 2026-11-19 the six casters took a step straight after a step, with no cast between, 20 times a match.
- **`ApproachLeftAloneMilliseconds`** = `3000`. A caster that set off toward a target to cast on it this recently is not stepped back to the edge of its range: its choice has already paid for where the walk ends (PvpWeights.WalkInsideEdgePerHundred). In the same 24 matches a walk in was followed within five seconds by a step back out, with nothing cast, 7.8 times a match. An enemy fighter beside it still moves it. 0 = as before.
- **`PerUnitAlongRetreat`** = `0.3`. Under Extend a place is worth this much more for each unit it lies farther along the group's line of retreat (straight away from the enemy), so that the healers and casters fall back the same way. Playbook, section 3: "a retreat is one group moving one way, not eight paths". 0 = each steps wherever it is safest for itself.
- **`CastersStandWithNothingToCast`** = `true`. A caster or control healer whose scored choice finds nothing worth casting stands where it is. Otherwise the old brain takes the turn and walks it to spell range of its attack target, which for a kill target in the enemy's back row means into the enemy: in the 150 matches of 2026-11-18 casters stood 41 to 56% of the way to where the enemy group had been, the Bard and the Pacification Healer died first, and with them the only cure for their healers' mez. It still walks when a cast that needs a walk is worth it.
- **`SprintInFights`** = `true`. Every member sprints, on the way to the enemy (on top of the speed song) and through the fight: 30% faster, as for a player. The owner, 2026-11-19: "we were always using speed 6 and sprinting. Everyone always has sprint on. One of the first realm abilities to get is Tireless, and you can perma sprint without issues." Until then no bot sprinted: in the recordings every class moved at 185 to 190 units a second in a fight, the plain run speed, and a bot's sprint did not change its speed at all (only a player's did). It costs no endurance, like all of a bot's movement, which stands in for Tireless and the endurance songs; a player in the group pays for sprint as the game has it. Since 2026-11-20 it costs endurance (`SprintCostPerSecond`), and the owner set when it is used: "No sprint when roaming, just speed from Bard/Skald/Minstrel. Sprint during fight when needed." (`SprintNeeded`).
- **`SprintBeyond`** = `400`. A bot with this far to go in a fight sprints: more than an ordinary step, to a target or a place.
- **`SprintUntilWithin`** = `150`. Once sprinting it sprints on until it is this near.
- **`SprintCostPerSecond`** = `5`. What a second of sprinting on the move takes from a bot's endurance, as it takes five from a player's each tick: with an endurance song or buff on it the bot gets as much back and sprints for ever, as players with Tireless and a Bard did; without one it runs dry in twenty seconds and is back to its run. The owner, 2026-11-20, after chasing a Healer across the basin: "the enemy outrunning us makes no sense. If they have no endurance, they can't sprint." (The recording: its endurance at 100 all the way.) 0: a bot's sprint is free, as until then.
- **`SprintsAgainAtPercent`** = `20`. A bot out of breath sprints again once it has this share of its endurance back.
- **`FighterKeepsEndurancePercent`** = `40`. A fighter stops sprinting when its endurance is down to this share and keeps the rest for its styles; a chase is the exception. In 24 matches of 2026-11-20, one team of each paying for sprint and one not: the fighters that paid were under 20% endurance for 17% of the fight against 1%, and 75% of their swings had a style against 82%. 0: a fighter sprints to its last breath like everybody else. Compared that evening at 40, 24 matches with one team of each on it: its fighters were under 20% endurance 5% of the fight against 21%, 79% of their swings had a style against 72%, wins 13 against 11, deaths 4.4 against 5.1. A fighter that reached the back line was stopped within three seconds 33% of the time against 49% (52 and 53 dives), so the shield fighter, whose work is getting to that fighter, keeps nothing back.
- **`RestWithin`** = `120`. A group that rests sits down together: each member within this of the place it rests at. The owner, 2026-11-25: "When we rest, the group is too spread out. Would it be possible to make each member closer?" A group rested where each member stood when the fight ended, or within 500 units of a place off its road. 0: as before.
- **`RestWalkInSeconds`** = `15`. A member walks in to the resting place for this long at the most; one that cannot get there sits where it is.
- **`RestComesInFromBeyond`** = `1000`. A member farther from the resting place than this keeps coming for as long as the rest lasts: it is on its way back to its group, not one that cannot get to its place. In the bot evening of 2026-12-11 a Druid and a Warden, back from their bind, stood 3,600 and 5,200 units from their group for the hundred seconds it rested.
- **`SprintOnTheRoadWithItsPlayer`** = `true`. On the road a player's companions sprint when their player does and it costs them nothing. The owner, 2026-11-25: "with hibernia, as we run 2 bards, wen bard driving, could we also be sprinting?" On the road nobody sprints (the owner, 2026-11-20: paid for there, the companions reached a fight at 2 to 20% endurance). With two Bards one holds speed and the other endurance all the way, and the song gives back the five a second a sprint takes: so behind a player who sprints, a companion with that much endurance coming back sprints too, the one at the wheel as well. The same holds under a Paladin's chant or a Shaman's buff. A group of bots alone does not sprint on the road. False: nobody sprints on the road, as before.
- **`FightersStepBehindStunned`** = `true`. A fighter with a style from behind walks behind a target that is stunned (bots/pvp/PvpWeaponSwap.cs). The owner, 2026-11-19: the Hero opens with Slam and then uses the level 50 Large Weapons style, which is a style from behind; a bot stood wherever it had arrived from, so it had that style only by chance.
- **`StepBehindDistance`** = `70`. How far behind the target the fighter goes to stand.
- **`StepBehindEveryMilliseconds`** = `3000`. The least time between two such walks by one fighter.
- **`HealerHangsBackAt`** = `2300`. On incoming a healer that only heals (Cleric, Druid, Mending Healer) walks no closer to the nearest enemy than this: outside the longest mez (1,875 and the width of its area), so the opening mez cannot catch it. 0 = it walks in with the others. The owner, 2026-11-17: a healer may run off on the incoming and come back into range afterwards, so as not to be targeted or mezzed.
- **`HealerHangsBackSeconds`** = `5`. It comes in this long after the first blow: the fight has settled and the opening mezzes are spent.
- **`BackRowStopsAt`** = `3200`. Before the first blow every healer and caster stops when the nearest enemy is within this, and lets its fighters go on; 0 = they run in with the fighters. Seen in the pictures of an opening drawn second by second (2026-11-19): with the speed song and sprint two groups close at about 1,000 units a second, the travelling formation aimed the back row at a place 700 units short of the middle of the enemy, and both back rows ran in with their fighters until they were about 1,000 units from the enemy's. So the fight was one ball 1,300 units across two seconds after the first blow, nothing could be cast on fighters that were coming in, and the enemy's fighters were on the healers at once. The distance allows for the second that passes before the order is given.
- **`OpeningMoves`** = `true`. On sighting the enemy nobody stops (PvpOpening): the back row and the healers that only heal are not stopped at range (`BackRowStopsAt`, `HealerHangsBackAt`); each takes a place of its own instead. The owner, 2026-11-29: "No one stops and waits." False = as before.
- **`OpeningAwayShare`** = `25`. The share of healers and casters (of a hundred) that run the other way first, and the share that take a flank.
- **`OpeningFlankShare`** = `30`. *(No note of its own in the code: it is written under `OpeningAwayShare`, whose note may speak of it.)*
- **`OpeningStandoff`** = `1700`. How far from the enemy's middle the rest of the back row stands, and how much that varies from one member to the next.
- **`OpeningStandoffJitter`** = `350`. *(No note of its own in the code: it is written under `OpeningStandoff`, whose note may speak of it.)*
- **`OpeningFlankDegrees`** = `50`. A flank is this many degrees off the line of approach.
- **`OpeningAwayDistance`** = `1000`. A member that goes away runs this far, for this long, then comes back in.
- **`OpeningAwaySeconds`** = `3.5`. *(No note of its own in the code: it is written under `OpeningAwayDistance`, whose note may speak of it.)*
- **`OpeningFighterStagger`** = `500`. Fighters stop up to this far short of their slot, each by its own amount.

## Kill

In the file: `{"Kill": { ... }}`. In the code: `PvpKillWeights`, `bots/pvp/PvpKillTarget.cs`.

What the choice of a kill target weighs. None of it is a rule (the owner, 2026-11-18: "maybe sometimes a good target would be a melee while other times it might be a caster"): a batch that draws its weights at random moves these like all the others.

- **`Assists`** = `true`. False: the group has no assist. Its call is made and nobody takes it: each fighter goes for the nearest enemy it sees, and a caster for whom it likes. That is the bad group of a prime-time evening (bots/pvp/PvpStyles.cs), and what the recorded fights of the old brain were: each fighter on seven to nine targets in two and a half minutes, and nobody died.
- **`OnHealer`** = `200`. *(No note of its own in the code: it is written under `Assists`, whose note may speak of it.)*
- **`OnCaster`** = `150`. *(No note of its own in the code: it is written under `Assists`, whose note may speak of it.)*
- **`OnFighter`** = `50`. *(No note of its own in the code: it is written under `Assists`, whose note may speak of it.)*
- **`PerMissingHealthPercent`** = `1`. For each percent of health the enemy has lost.
- **`Mezzed`** = `-120`. Hitting a mezzed enemy wakes it.
- **`PerHundredUnits`** = `-5`. For each hundred units from the middle of the group's damage dealers: running time, and the enemy's whole group to get through. It was -2.5 until 2026-11-18. In 150 matches Midgard and Hibernia then called an Albion Cleric before contact, from 3,200 units, and kept it as their target for 99 to 100% of the opening although it stood at the back, guarded and healed by the other Cleric; they lost 95 fights of 100. With -5 here and 5 for being out of position, in 48 matches with the two scores on opposite teams, their target was a caster 54 to 75% of the time and the new score won 28 fights to 20.
- **`PerHundredUnitsFromItsHealers`** = `5`. For each hundred units the enemy stands from its own healers, up to 2,000: out of position, it is harder to heal and easier to reach. The owner, 2026-11-17: the kill target is whoever is easiest to kill and out of position; a caster or healer that came too far forward is jumped.
- **`PerPetOnOurBackline`** = `25`. For each of the enemy's pets that is in melee on the group's healers and casters, up to four: whoever keeps the healers from healing is worth killing. Counted on 2026-11-19 over eight matches of Albion against Midgard at rank 5: the Theurgist lived 164 seconds a match, was being interrupted for 14% of them, called 21.6 pets, and its pets attacked Midgard's healers 100 times a match; Midgard's Savage and Berserker never had it as their target. With four pets out a Theurgist now outscores a healer.
- **`PerStaleSecond`** = `0`. A target that is not going down is given up sooner. For each second it has been the target beyond `StaleAfterSeconds` while its health stayed above `StaleIfHealthAbove`. Counted on 2026-11-19 over 48 matches at rank 5: of 467 kill calls 68% ended with the target dead, after a median of 9 seconds, and 31% were given up with the target alive, after a median of 27 seconds and at a median of 94% health; most were a Druid, Cleric or Healer that was healed, guarded or ran. The owner the same day: it is "the right timing to collapse on a target". Off (0; tried at -4 with -80 for a target just given up): in 24 matches a call was given up after 21 seconds against 25, there were 12 calls a match against 9 for the same number of kills, and a fighter running at the healers was stopped within three seconds 31% of the time against 45%. Giving up a little sooner and calling more often is not the cure; the question is whom to call, and when.
- **`StaleAfterSeconds`** = `10`. *(No note of its own in the code: it is written under `PerStaleSecond`, whose note may speak of it.)*
- **`StaleIfHealthAbove`** = `80`. *(No note of its own in the code: it is written under `PerStaleSecond`, whose note may speak of it.)*
- **`RecentlyAbandoned`** = `0`. A target given up alive is not called again for `AbandonedForSeconds`. Off with the above.
- **`AbandonedForSeconds`** = `20`. *(No note of its own in the code: it is written under `RecentlyAbandoned`, whose note may speak of it.)*
- **`CollapseOnCallSeconds`** = `0`. For this many seconds after the group calls a new kill target, every member whose job is damage leaves its interrupt duty and whoever it had turned on, and goes for the target: the group collapses on it. 0: each keeps its job, and the call is for whoever is free (which, counted on 2026-11-20, is often one member of eight).
- **`OutOfReach`** = `-300`. For a target that under half of the group's attackers can attack, by how far it falls short of that half: all of it when none can. The owner, 2026-12-11, of an evening's fight their caster group lost to a Midgard group: "There's no [point] in calling a target that is unreachable. They need to switch to a target they can reach / attack. In a caster group, like my albion group, casters also need to be able to attack it". Counted in that fight (703 seconds, four casters and a Minstrel): the call stood within spell range of at least two of the four casters for 57% of the time and of none for 23%; a Healer called for 110 seconds was in range of none for 58% of them, a Runemaster called for 82 seconds for 42%. For 245 of the seconds under half the casters reached the call while at least half reached another enemy that was awake (the Warrior 104 seconds, a Healer 83, a Runemaster 30, the Spiritmaster 19). Half, not all: a group of fighters with two casters still runs at a healer that its casters do not reach, as it did. 300 is more than a healer is worth over a fighter. 0: off.
- **`CasterReach`** = `1500`. How far a member that does not fight in melee attacks from: the range of a damage spell. Counted from where it stands, and a nearsighted one as if it saw: what it cannot reach then is everybody, and the call would change with every nearsight that lands and every cure.
- **`ReachKept`** = `200`. This much farther for the target being killed already: one step back by it, or by a caster, is not a new call.
- **`SwitchMargin`** = `60`. The current target is kept unless another scores this much higher.
- **`MaxDistance`** = `3500`. Enemies farther than this from the damage dealers are not called.

## Pets

In the file: `{"Pets": { ... }}`. In the code: `PvpPetWeights`, `bots/pvp/PvpPetClear.cs`.

What a group does about enemy pets (docs/PVP-8V8-ROADMAP.md). Part of `PvpWeights`.

- **`GatherAtPets`** = `3`. Enemy pets on the group's healers and casters before they gather; 0 = they never do.
- **`BlastAtPets`** = `2`. Pets inside the spell before it is cast; 0 = it never is.
- **`GatherWithin`** = `150`. How close to the caster a member comes to stand. The spells reach 300 units.
- **`GatherFromWithin`** = `1800`. A member farther from the caster than this does not come.
- **`NoGatherWithFighterWithin`** = `400`. A caster with a free enemy fighter this near is not gathered on.
- **`ConsiderRange`** = `2000`. Pets farther than this from the caster are not counted.

## Order

In the file: `{"Order": { ... }}`. In the code: `PvpOrderWeights`, `bots/pvp/PvpReading.cs`.

Part of `PvpWeights`: how a group reads the fight into an order.

- **`Enabled`** = `true`. False keeps every group on Engage.
- **`KeepSeconds`** = `3`. An order stands at least this long. Tried at 8 on 2026-11-19, because a group changed its order 3.8 times a minute and an order lasted a median of five to seven seconds (in the pictures of one fight Midgard's fighters went to and fro between their kill target and their own healers for a minute and a half). In twelve matches the changes fell only to 3.3 a minute, and a fighter running at the healers was stopped within three seconds 38% of the time against 58%: a group that had to wait to answer. Back at 3; the to and fro wants another cure than time.
- **`KeepCurrent`** = `15`. What the order in force scores above its reading, so the group does not flip on every small change. Not raised with `KeepSeconds`: at 25 a group that had gone to Extend never left it while the enemy's fighters were free, and one whose fighters were strung out no longer regrouped.
- **`PushBase`** = `-45`. *(The code has no note for this one; its name is all there is.)*
- **`PushPerEnemyHealerDown`** = `60`. Times the share of the enemy's healers that are dead, asleep, stunned or interrupted.
- **`PushPerEnemyFighterHeld`** = `30`. Times the share of the enemy's living fighters that are mezzed, stunned, rooted or slowed.
- **`PushPerMemberAhead`** = `10`. For each member the group has alive more than the enemy (less than, when negative).
- **`ExtendBase`** = `-45`. *(The code has no note for this one; its name is all there is.)*
- **`ExtendPerOwnHealerBusy`** = `60`. Times the share of the group's own healers that are alive but cannot heal. Dead healers do not count: there is nobody left to protect.
- **`ExtendPerEnemyFighterFree`** = `30`. Times the share of the enemy's living fighters that are free.
- **`ExtendPerBacklineUnderAttack`** = `15`. For each of the group's healers and casters with a free enemy fighter in melee on it.
- **`HoldRangeAdvantage`** = `0`. On incoming a group holds when its longest mez outranges the enemy's by at least this much (the Sorcerer's 1,875 against 1,500 for every Healer and Bard mez). 0 turns holding off, and the outranged group's wait with it. Off since 2026-11-19 (it was 200). The owner, watching on 2026-11-18: "Mids are just standing there, doing nothing, until the Sorcerer is in range"; and on 2026-11-19, of a match in which Albion held: it "made no sense", and of another: "Both stood still, waiting for the other to push in. Then at some point Albs pushed and mezzed all 3 fighters." And: "we were using speed + sprint all the time until initial contact." Nobody stood and waited in the open; until the opening is rebuilt (roadmap, open questions) both groups run in, and the mezzer casts when it is in range.
- **`HoldMaxSeconds`** = `10`. A hold ends after this long: the enemy is holding too, or not coming.
- **`HoldBreakDistance`** = `1200`. A hold ends when an enemy is this close to a member: they are on the group.
- **`HoldWhenOutrangedChance`** = `50`. The outranged group's answer. In this many matches of a hundred it stands as well and lets the holder come: its nearsight reaches 2,300, farther than any mez, so the enemy mezzer walking in can be nearsighted before it casts. In the rest it walks in as before. A chance and not a rule (owner, 2026-11-18: sometimes the answer is to work on them as they push in), so that recorded batches hold both openings and can be compared.
- **`HoldWhenOutrangedMaxSeconds`** = `25`. Such a wait lasts at most this long: longer than the holder's own hold, so the holder moves first.
- **`HoldWhenOutrangedBreakMargin`** = `500`. And it ends when the nearest enemy is within the enemy's mez reach plus this, when that is farther than `HoldBreakDistance`. The owner, watching Albion against Midgard on 2026-11-18: "Albion is running toward Mids and Mids are just standing there, doing nothing, until the Sorcerer is in range." The wait used to end at 1,200 units, and the Sorcerer mezzes from 1,875.
- **`ExtendSafeFactor`** = `1.4`. Under Extend, healers and casters want this many times the usual distance from enemy fighters.
- **`PushSafeFactor`** = `0.6`. Under Push they accept this share of it, to keep up with their fighters.
- **`SafeFactorAfterSeconds`** = `0`. An order moves the back line (it stands 1.4 times as far from enemy fighters under Extend, 0.6 times under Push) only once it has stood this many seconds. A group changes its order four or five times in the first minute of a fight and an order lasts five seconds at the median (26 team-fights of the owner's and 30 of bots, 2026-11-20); its healers and casters walked 42% of their time, and half their steps away from a fighter were taken under Extend. Its fighters answer an order at once either way. 0: the back line moves with the order from its first second, as before.
- **`ExtendFightersTurnOnPursuers`** = `true`. Under Extend the group's fighters leave the kill target for an enemy fighter that is on their healers and casters.
- **`ExtendFightersStayWithin`** = `1000`. Under Extend a fighter with nobody to turn on, and farther than this from the middle of its healers and casters, comes back to them: the group falls back as one. 0 turns it off.
- **`ExtendWithinOfHealers`** = `1600`. Under Extend nobody goes for an enemy that would take it this far from the nearest living healer of its group (`PvpOrders.ExtendKeepsFrom`): a Skald or Minstrel does not run to the enemy healer or caster it has to interrupt, and a caster does not walk in to cast. The owner, 2026-12-06: "If we extend, I don't expect any class to push and getting out of range from healer." In the owner's evenings of 2026-12-04 and 06, all three realms: under Extend a member was beyond its healers' 1,850 units for 5.2% of its time, the Skald for 16.4% and the Minstrel for 13.7%; four tenths of that time was interrupt duty, a quarter the kill target. Not for a target the player calls with /8v8 call assist. 0: off.
- **`RegroupBase`** = `-45`. Regroup (playbook, section 3): the group is strung out, a kill or a chase has pulled its fighters out of its healers' reach. Its score is this base plus the next weight times the share of its living fighters that are farther than `RegroupFighterIsFarAt` from the middle of its healers and casters: with these numbers, half of them.
- **`RegroupPerFighterFar`** = `130`. *(No note of its own in the code: it is written under `RegroupBase`, whose note may speak of it.)*
- **`RegroupFighterIsFarAt`** = `2300`. A fighter this far from the nearest living healer of its group is out of reach. It was 1,800 from the middle of the group's healers and casters. The owner, watching Hibernia against Albion on 2026-11-19: the two Blademasters "are mostly running forward then back then forward then back". In that match Hibernia went Engage, Regroup, Engage, Regroup, Engage, Regroup, Engage in the first 28 seconds and the Blademasters were called back 11 times. Since the two back lines stand 1,300 to 1,600 apart, a fighter on a target in the enemy's back row was always more than 1,800 from the middle of its own, so the group regrouped, the fighters came back to 1,100, the order lapsed, and they went again. Now it is measured from a healer, healers follow their group (`PvpPositionWeights.HealerFollowsAtMembersOutOfRange`), and regrouping is for a group that is really strung out.
- **`RegroupWithin`** = `1700`. Under Regroup a fighter farther than this from its nearest living healer leaves its target and comes back (it was 1,100 from the middle).

## Kite

In the file: `{"Kite": { ... }}`. In the code: `PvpKiteWeights`, `bots/pvp/PvpKite.cs`.

Part of `PvpWeights`: how a group gives ground as one (docs/PVP-8V8-ROADMAP.md, M12). The owner, 2026-11-24, after an elite eight had lost to two bad groups where it stood: "individually, the bots are OK for now. I guess it's time to work on the group reaction, awareness and cohesion." That eight had counted sixteen enemies, had been under the order Extend for 96 of 210 seconds, and was never more than 2,200 units from where the fight began: Extend moved its healers and casters a little farther from a fighter, each for itself, and moved the group nowhere.

- **`Enabled`** = `true`. False: no group falls back as one by its own choice.
- **`OutnumberedPercent`** = `125`. A group has more on it than it can stand against when the enemies that aim at it are this many to a hundred of its own side (its living members and those of its realm fighting beside it). An even fight has five or six of the enemy's eight aiming at the group, the rest looking at their own; two groups on one have ten to twelve.
- **`PressedBy`** = `2`. And it is pressed while this many free enemies are within `PressedWithin` of one of its healers and casters.
- **`PressedWithin`** = `1500`. *(No note of its own in the code: it is written under `PressedBy`, whose note may speak of it.)*
- **`Leg`** = `1800`. How far the group's place goes back at a time, and the least time from one leg to the next: the walk, and then a stand to work on whoever followed. First run at 700 units every 5.5 seconds (an evening of 36 teams, 2026-11-24): thirty kites that carried a group 500 to 4,000 units, and nothing gained by them. A group that fell back took 221 damage a second against 239 for one that stood with as many on it, and dealt 66 against 94; fourteen of the sixteen enemies stayed within 2,500 units of it all the way, and an enemy fighter on it was 1,466 units from its nearest healer, well inside the reach of a heal. Everybody runs at the same speed, so short legs shake nobody off.
- **`LegEveryMilliseconds`** = `14000`. *(No note of its own in the code: it is written under `Leg`, whose note may speak of it.)*
- **`CastersKiteFrom`** = `2`. A group of casters behind one shield fighter (`PvpLineupStyle.Casters`) does not wait until it has more on it than it can stand against: it falls back once this many free enemy fighters are within `CastersKiteWithin` of one of its healers and casters, and turns on whoever followed, as any group that falls back does. The owner, 2026-12-05: "If either realm pick more casters, they should have at least 1 peel fighter and kite a lot more to assist train which ever class is too close to them". The numbers are the assistant's. 0: it falls back as any other group.
- **`CastersKiteWithin`** = `700`. *(No note of its own in the code: it is written under `CastersKiteFrom`, whose note may speak of it.)*
- **`ArrivedWithin`** = `450`. A leg starts from the group's place, or from where the group really is when it has dropped this far behind it.
- **`StandsSeconds`** = `16`. The kite stands this long after its last leg; then the group decides for itself again.
- **`PlaceRadius`** = `600`. A healer or caster keeps the place it had in the group, but no farther than this from the group's place.
- **`MembersApart`** = `400`. Healers and casters that stood bunched when the group began to fall back are opened this far from each other (PvpKite.Apart); an area mez reaches about 350. 0: each keeps the place it had, however near the others. The owner's group, 2026-12-11, jumped while it rested within 120 units of its place: "we kept extending, but everyone were almost stuck to each others, intead of taking space". In that fight a member's nearest groupmate was 178 units away at the median and within 150 for 42% of its seconds (349 and 17% in the fight before, begun from the road).
- **`AtItsPlaceWithin`** = `150`. A member within this of its place has arrived.
- **`Screen`** = `300`. The fighters stand this far on the enemy's side of the group's place, this far from each other.
- **`ScreenSpacing`** = `250`. *(No note of its own in the code: it is written under `Screen`, whose note may speak of it.)*
- **`HealReach`** = `2000`. The turn. The owner, 2026-11-24, told that an elite eight had fallen back from two bad groups and still lost: "The group should pull back, fighter included, and then handle whichever enemies is closer. My understanding is that the expert team fighter would be ready to take on the ones over extending before thier healer would be in range." Counted over the three evenings before (1,109 seconds of groups falling back): four enemy fighters were at the group's healers and casters at the middle, and for three seconds in ten such a fighter was more than 2,000 units from the nearest healer of its own; a fifth of the group's damage went to those, two fifths to enemies that had not come up at all, its own fighters were on nobody for a third of the time, and it took its next leg by the clock. An enemy that has followed the group and has no healer of its realm awake within this is out of reach of a heal: the group turns on it.
- **`WalkAtMostMilliseconds`** = `9000`. A leg is walked once the middle of the healers and casters is within `ArrivedWithin` of the place, or after this long: then the group stands.
- **`StaysForPreyMilliseconds`** = `4000`. While it has somebody to turn on, the group does not take its next leg and its kite does not run out.
- **`PackWithin`** = `2000`. Standing after a leg, the group goes back again only when the pack itself has come up: when the free enemies within this of its healers and casters are too many for its side (`OutnumberedPercent`). Until then it fights those who came first. In the first evening with the turn (2026-11-24) the next leg was still taken when the enemies that aimed at the group, wherever they stood, were too many: 14 seconds after the last, about five of them standing, with two enemies killed in 23 kites and the group's fighters on nobody for 44% of the time.
- **`FightersReach`** = `1500`. A fighter goes for an enemy only within this of the middle of its healers and casters, wherever they have got to: for whoever followed.
- **`KillWithin`** = `1500`. And the group's kill target is called among the enemies within this of them.
- **`CorneredSeconds`** = `10`. With no open ground behind it the group stands for this long before it looks again.
- **`CoversMilliseconds`** = `3000`. At the start of a leg a healer or caster with no enemy fighter on it within `CoverNotWithin` works from where it stands for this long before it follows: on whoever is on its groupmates. 0: everybody sets off at once.
- **`CoverNotWithin`** = `600`. *(No note of its own in the code: it is written under `CoversMilliseconds`, whose note may speak of it.)*
- **`BreaksOffChancePercent`** = `35`. Breaking off. A group that has lost (bots/pvp/PvpLost.cs, by who is left on each side; until 2026-12-06 half of it or fewer alive, or none of its healers, against half again its number) leaves: everybody runs, nobody fights. (Its last two against three times their number stand and fight: PvpPositionWeights.LastStand.) In this many fights of a hundred that it loses; in the others it fights to its last. 0 turns it off. Drawn once for a fight. The first evening every group broke off that could (2026-11-24, 36 teams, 14 minutes): sixteen did, thirteen got away, and four teams were wiped where eighteen to twenty-two had been in the evenings before. A wipe is what a guild's record, its grudge and its logging off are counted in, and what the owner was told: "you would sometimes see a beaten group turn and run".
- **`LeaveLeg`** = `2500`. It runs for a point this far off, picked anew this often.
- **`LeaveLegEveryMilliseconds`** = `4000`. *(No note of its own in the code: it is written under `LeaveLeg`, whose note may speak of it.)*
- **`FollowedFor`** = `3000`. A team of bots follows a group that has broken off no farther than this from where it broke off.
- **`ClearBeyond`** = `2500`. It has got away once no enemy team has been within this of it for `ClearSeconds`.
- **`ClearSeconds`** = `3`. *(No note of its own in the code: it is written under `ClearBeyond`, whose note may speak of it.)*
- **`LeavesAtMostSeconds`** = `45`. After this long on the run it is away if nobody is at it, and turns to fight if somebody still is.
- **`NotGoneWithAPlayerWithin`** = `7500`. A group that is away goes back to its start by being taken off the field, as a team does that cannot raise its dead. Not while a player's group is within this of it: a player sees a bot from 6,000 units (WorldMgr.VISIBILITY_DISTANCE), and would see four of them vanish. It runs on.

## Real

In the file: `{"Real": { ... }}`. In the code: `PvpRealWeights`, `bots/pvp/PvpRealmPoints.cs`.

The settings of a real session (docs/PVP-8V8-ROADMAP.md, M9.1 and M1.5).

- **`RealmPointRate`** = `5`. What a kill is worth is multiplied by this. 1 is the game's own pace, at which rank 5 is some 500 kills shared by eight; 5 as built, so that an evening moves a rank (the owner, 2026-11-20: "We could earn rps at x5 or x10").
- **`EnemyKeepsUp`** = `true`. On: no member of an enemy group is of a lower rank than the average of the player's group, whatever that enemy group has earned itself. A group that never wins would otherwise stay at rank 1 while the player's climbs.
- **`EveningAtLogin`** = `true`. The evening begins when a player with an 8v8 character enters the game (bots/pvp/PvpEveningStart.cs), with this many groups of each realm (PvpTeamPool.MostGroups at the most). Twelve since 2026-11-25 (eight before): the owner, "I feel like the population is low".
- **`EnemyNamesHidden`** = `true`. On: a player sees an 8v8 bot of another realm by its realm rank's title ("Elding Herra"), not by its name, as the game shows an enemy player (AutonomousNameMask.ShownName); its guild stays under it. The owner, 2026-11-29. Off: names as before.
- **`SorcererCharms`** = `false`. On: an 8v8 Sorcerer, and since 2026-12-05 a Mentalist (AutonomousPetSupport.CharmsIn8v8; the owner: "Should charm a pet, like the sorcerer"), makes itself a monster and charms it, as a gamebot does (AutonomousPetSupport). Off as built: since 2026-11-25 no 8v8 bot charms (AutonomousPetSupport.MakesItsOwnCharmPet), and the owner, 2026-11-29: "before allowing the sorc to charm a pet, let's figure what's going on with the pet". A switch to try it on the scrim copy with.
- **`EveningGroups`** = `12`. How many groups of each realm an evening that begins at login has (EveningAtLogin). Twelve since 2026-11-25, eight before; PvpTeamPool.MostGroups (20) at the most: with 24 the server stalled for seconds at a time in a test.
- **`GuildsBeginAtTheBottom`** = `true`. The guilds a player's evenings are made with begin at realm rank 1 level 1, whatever their kind, and earn what they come to. The owner, 2026-11-24: "I do want everyone to start at realm rank 1 level 1 and grind it out. There could already be group profile regardeless of level at 'release'." Off: a guild begins at the rank of its kind (a bad group at 1 to 3, an elite team at 8 to 10), as the guilds made before that day did and as an evening of bots still has them.
- **`ShareWithin`** = `6000`. A member of the killing group this far from the one that died has no share.
- **`AddChancePercent`** = `15`. A roam: a bot team that comes on a fight that is on (its realm's other team's, or one between teams of the two other realms) joins it this often, in percent, and otherwise leaves the teams in it alone until the fight is over (unless it is attacked). The owner, 2026-11-20: "It could be random, like 30% would add 70% won't add or so. It always been a heated discussion, should we assjam or not an ongoing fight. Most of the respected 8v8 team were not." 30 until 2026-11-21, when the owner had played a roam of 48 minutes: "I feel like 30% add 70% run by is too high. I feel like it always ends up like a huge brawl with all the teams". Counted in its recording: 36 draws, 8 of them "joins"; and "joins after all" (PvpRoam.EvensTheOdds) had overturned 16 of the 28 others, so that two draws in three ended in an add, and three of the nine fights had all six teams in them. With four teams passing a fight, one in ten each is an add in a third of the fights where three in ten is one in three fights out of four. The owner's number: "maybe 15% add 85% run by".
- **`BuffsAtStartSeconds`** = `45`. A roam: a team of bots buffs at its start for this long and sets off, and each further team of bots of its realm follows that much later, so that a realm's two do not walk as one group of sixteen. The gap was ninety seconds until the owner's first roam (2026-11-21): "The 2nd hib team never left the spawn point". It did, 135 seconds in, and five seconds later the first Albion team, which needs about a hundred seconds to the south end of the middle, was at Hibernia's hill. With the player at the head of a realm's first team, the second is that realm's first team of bots.
- **`NextTeamFollowsAfterSeconds`** = `30`. *(No note of its own in the code: it is written under `BuffsAtStartSeconds`, whose note may speak of it.)*
- **`RaisesItsDeadForSeconds`** = `90`. A roam, after a fight: a team of bots with dead members does not walk on without them. With a member alive that can raise, it gathers at its dead and raises them, for up to the first number of seconds; with nobody to raise them, or when that time is up, it goes back to its start after the second (as players release and form up again) and stands up there as after a wipe. Until 2026-11-21 it walked on short, the dead left where they fell, until the next fight wiped it.
- **`ReformsAfterSeconds`** = `20`. *(No note of its own in the code: it is written under `RaisesItsDeadForSeconds`, whose note may speak of it.)*
- **`RestRegainsPercentPerSecond`** = `0`. Resting (the player's call, and a team of bots between two fights). At 0 a bot rests as a player sits: the game's own health and power every three seconds (15 and 12 points at level 50, with what its buffs and pieces add) and four points of endurance a second. Above 0 it regains that share of all three a second instead, where a companion of the other game modes regains a tenth. It was 5 until 2026-12-11, an empty caster full in twenty seconds, and called "as a player sitting does", which it was not: the owner, sitting, had 12 points every three seconds, a little under two minutes for 442. "My mana regen is much slower than a bot, even when I sit down. Bots are all full and ready to go before I am." Asked which pace: "Use #2: Bots rest at a sitting player's pace."
- **`TeamRestsBelowPercent`** = `60`. A roam: after a fight a team of bots with a member below this share of its health or power rests before it walks on, for at most the seconds below. It walked on as it was, and met its next enemy with what it had left.
- **`TeamRestsAtMostSeconds`** = `150`. *(No note of its own in the code: it is written under `TeamRestsBelowPercent`, whose note may speak of it.)*
- **`RestsOffTheRoadBy`** = `[7500, 5500]`. Before it rests a team of bots walks off the road it is on, to one side, as far as the first of these that the ground allows (a place that is there and that it can walk to without a long way round), and comes back to its road afterwards. The owner, 2026-11-22: "it would be nice a team decides to go hide somewhere off, or out of the route the teams make to meet each other and rest." A group sees another from 6,500 units. With no such place it rests where it is. Empty: it always does.
- **`RestEndsWithEnemyWithin`** = `5000`. A team that rests gets up when an enemy team is within this of it.
- **`PlayerGroupSeesWithin`** = `4000`. How far the player's seven see an enemy group: what they call ("INC! 1FG MIDS NORTH-WEST, 4,000!") and, with one of them at the wheel, what the group may go for (PvpDriver.KnowsOf). Ahead; less behind, and not through a hill (PvpSight). It was 5,500 (PvpRoam.SightingWithin). The owner, 2026-11-26, of a call at 5,500: "I am not sure we were seeing". In pvp-weights.json: {"Real": {"PlayerGroupSeesWithin": 4000}}.
- **`EightZone`** = `"thid"`. The 8v8 zone (PvpRoam.EightZone, M13.15): one zone of every evening where nobody adds. The owner, 2026-11-25: "Could we build a zone for dedicated 8v8 without adds? ... use an unuse zone and make it a dedicated 8v8 only zone". Which zone it is, by the word that names it ("thid", "collory", ...; empty: there is none), or several with commas between ("agramon, collory, thid"), and then each evening has one of them, not the one of the evening before (PvpRoam.EightZonePool, M13.56); how many guilds of each realm are in it at the most (a third of the realm's, and one at the least); and for how long after its fight a group that is not whole again is left alone by the kinds of group that wait (PvpRoam.WaitsForARestedGroup).
- **`CleanZonesHaveNoAdds`** = `true`. The clean zones of an evening (the nine frontier zones behind the three a realm ported to) are played as the 8v8 zone is: nobody joins a fight that is on, a group picks one enemy group, a group that has just fought is left to rest (M13.16). The owner, 2026-11-25: "I have yet to find a clean fight in any of the frontier zone"; in the clean zone of that evening a group that adds came into two of its three fights.
- **`EightZoneGroups`** = `6`. How many guilds of each realm are in the 8v8 zone at the most, and never more than a third of the realm's (PvpRoam.EightZoneGroups): two until 2026-11-27, four until 2026-11-30, six since.
- **`EightZoneRestSeconds`** = `120`. Where nobody adds: for how long after its fight a group that is not whole again is left alone by a group that saw it fight or sees it at rest and chooses to let it rest (PvpRoam.WaitsForARestedGroup).
- **`WipeStandsUpAfterSeconds`** = `30`. A roam: a team with nobody left alive stands up at its start point after this many seconds.
- **`StartIsClearBeyond`** = `5000`. A wiped team does not stand up while an enemy is this near its start point, for up to `WipeWaitsAtMostSeconds`: in the second roam of 2026-11-20 a Hibernian team stood up on its hill with the Albion team that had wiped it still there, and was in a fight twelve seconds later, before it had buffed.
- **`WipeWaitsAtMostSeconds`** = `120`. *(No note of its own in the code: it is written under `StartIsClearBeyond`, whose note may speak of it.)*
- **`StartIsSafeWithin`** = `3500`. A team of bots does not start a fight with a team that is this near its own start point: nobody camped a portal keep, whose guards saw to that. One it is already fighting it goes on fighting, and one that attacks it from there it answers. In the third roam of 2026-11-20 a Hibernian team waited its two minutes, stood up on its hill and was attacked a second later by the Albion team that had stayed there. 0: off. The player's team goes where the player takes it.

## Human

In the file: `{"Human": { ... }}`. In the code: `PvpHumanWeights`, `bots/pvp/PvpNotice.cs`.

What a bot does not know as exactly as the server does (docs/PVP-8V8-ROADMAP.md, M10.1).

- **`ImmunityEndNoticedAfterMinSeconds`** = `4`. A bot goes on thinking an enemy immune to mez or to stun for a while after the immunity has ended: between these two numbers of seconds, drawn each time, for each bot and each enemy. The owner, 2026-11-20: "I think the bots are too optimized with crowd control. It's crazy how stun, nearsight and mez land close to when immunity runs off. Humans are not that precise." Counted the same day over 209 bots-only matches: an enemy whose mez immunity had run out was mezzed again 55% of the time, a third of those within five seconds of the immunity ending and a tenth within two; after a stun immunity 64%, 15% within five seconds. (Nearsight was not: it came again a median 70 seconds after the last one ended, never within ten.) A bot read the immunity off the enemy, to the tick; a player keeps a rough count from when the mez broke and looks at something else meanwhile. Both 0: a bot knows at once, as it did.
- **`ImmunityEndNoticedAfterMaxSeconds`** = `20`. *(No note of its own in the code: it is written under `ImmunityEndNoticedAfterMinSeconds`, whose note may speak of it.)*
- **`ReactionMinMilliseconds`** = `400`. Reaction time: a bot answers something new only after a moment, drawn between these two for each bot and each thing. "Something new" is a groupmate put to sleep (the cure), the bot itself mezzed or stunned (its Purge), an enemy that has begun a cast (the interrupt), and an enemy fighter arrived on the group's healers and casters (the peel, the root, the stun). A bot read all of these off the server in the tick they happened. The owner, 2026-11-20: "the biggest one is reaction time and how the team cohesion behave in each situation". Both 0: at once, as it was.
- **`ReactionMaxMilliseconds`** = `1200`. *(No note of its own in the code: it is written under `ReactionMinMilliseconds`, whose note may speak of it.)*
- **`DistractedPercent`** = `15`. Attention: this often, in percent, the bot was looking at something else and its reaction takes `DistractedTimes` times as long.
- **`DistractedTimes`** = `3`. *(No note of its own in the code: it is written under `DistractedPercent`, whose note may speak of it.)*
- **`ChoiceNoise`** = `6`. Mistakes: every option a bot weighs is off by up to this many points either way, so that it does not always take the one the numbers say is best. The bar for casting at all is 50, and the leanings between kinds are 30 to 120 apart. 0: none.
- **`AssistSwitchMinMilliseconds`** = `400`. Assist discipline: a member goes for a newly called kill target after a moment drawn between these two, and meanwhile stays on the one it had. This often, in percent, it did not hear the call and stays on its old target for `KeepsOldTargetMilliseconds`. The owner, 2026-11-22, after three matches against Casual and Sharp: "I do not seem to find a difference". The levels changed four reactions by a second or two, and whether the kill target dies is decided by how fast the group's damage lands on it together. Every member took the call in the tick it was made. Both 0: at once, as it was.
- **`AssistSwitchMaxMilliseconds`** = `1200`. *(No note of its own in the code: it is written under `AssistSwitchMinMilliseconds`, whose note may speak of it.)*
- **`KeepsOldTargetPercent`** = `8`. *(No note of its own in the code: it is written under `AssistSwitchMinMilliseconds`, whose note may speak of it.)*
- **`KeepsOldTargetMilliseconds`** = `6000`. *(No note of its own in the code: it is written under `AssistSwitchMinMilliseconds`, whose note may speak of it.)*
- **`HurtNoticedBelowPercent`** = `90`. Healer attention: a healer sees that a member is hurt its reaction time (the same one, with the same distraction) after that member's health has gone below this. Once it has seen it, it watches that member until it is above this again. A healer read every health bar in the tick it moved. 0: at once, as it was.
- **`KiteCalledAfterMinMilliseconds`** = `2000`. The caller: a group that has more on it than it can stand against (bots/pvp/PvpKite.cs) falls back as one only once it has been so for a moment drawn between these two. A sharp group is on its way within a second and a half; a casual one stands in it for six to twelve seconds first.
- **`KiteCalledAfterMaxMilliseconds`** = `5000`. *(No note of its own in the code: it is written under `KiteCalledAfterMinMilliseconds`, whose note may speak of it.)*
- **`HesitatesPercent`** = `0`. Slow hands (bots/pvp/PvpHands.cs): in a fight, this often, in percent, a bot waits a moment drawn between the two before a cast that takes time; and this share of a fighter's swings is without a style. All 0: its hands are as quick as they were, which is every level but the bad one.
- **`HesitatesMinMilliseconds`** = `1000`. *(No note of its own in the code: it is written under `HesitatesPercent`, whose note may speak of it.)*
- **`HesitatesMaxMilliseconds`** = `3000`. *(No note of its own in the code: it is written under `HesitatesPercent`, whose note may speak of it.)*
- **`PlainSwingPercent`** = `0`. *(No note of its own in the code: it is written under `HesitatesPercent`, whose note may speak of it.)*

## Abilities

In the file: `{"Abilities": { ... }}`. In the code: `PvpRealmAbilityWeights`, `bots/pvp/PvpRealmAbilities.cs`.

Part of `PvpWeights`: when an active realm ability is worth its fifteen or thirty minutes.

- **`HurtBelow`** = `60`. A member below this is "hurt"; below the second, "badly hurt".
- **`BadlyHurtBelow`** = `40`. *(No note of its own in the code: it is written under `HurtBelow`, whose note may speak of it.)*
- **`GroupPurgeApartSeconds`** = `15`. An ability for the whole group is used by one member at a time: for this long after one has used it, no other member of the group uses the same one, and keeps it for the next time. The owner, 2026-11-24, after a fight in which both Druids of the group had purged it 2.4 seconds apart: "Only 1 bard should use it, and 2nd should keep it for another itme. In the same vein, druid should use group purge one at a time". Group Purge: fifteen seconds (whoever was freed cannot be put to sleep again for a minute). Speed of Sound: forty (it lasts thirty). The others that are for the whole group (Battery of Life, Bunker of Faith, Soldier's Barricade, Brilliant Aura, Ameliorating Melodies): thirty. 0: no turns are taken.
- **`SpeedOfSoundApartSeconds`** = `40`. *(No note of its own in the code: it is written under `GroupPurgeApartSeconds`, whose note may speak of it.)*
- **`GroupAbilityApartSeconds`** = `30`. *(No note of its own in the code: it is written under `GroupPurgeApartSeconds`, whose note may speak of it.)*
- **`SpeedOfSoundOnRetreat`** = `true`. Speed of Sound: on a called retreat with the enemy near, or with this many members rooted or snared in a fight.
- **`SpeedOfSoundRetreatMinAlive`** = `4`. On a retreat it needs at least this many of the group alive (0: any), and the enemy within this of its fighters (0: any distance); see `PvpRealmAbilities.RetreatIsWorthIt`.
- **`SpeedOfSoundRetreatEnemyWithin`** = `1500`. *(No note of its own in the code: it is written under `SpeedOfSoundRetreatMinAlive`, whose note may speak of it.)*
- **`SpeedOfSoundAtSlowed`** = `2`. *(No note of its own in the code: it is written under `SpeedOfSoundRetreatMinAlive`, whose note may speak of it.)*
- **`SpeedOfSoundHeldFighterBeyond`** = `350`. A member that is rooted or snared counts for that only when it needs its legs: a fighter farther than this from the enemy it is on (its target, or else the nearest one), a healer or caster with an enemy fighter on it. And not on fewer enemies than the group has members alive, as for getting in. The owner, 2026-11-26, of a fight against one group won with nobody lost: "Both bard used SoS, at different time, but not sure why". The first, thirty seconds in, eight against eight: a Druid rooted where it stood and healed, and one fighter snared 450 units from its target. The second a minute later, eight against six: two fighters snared on their way to the next target. Each is gone for thirty minutes. 0: any member that is held counts.
- **`SpeedOfSoundToCloseBeyond`** = `1200`. Speed of Sound to get in: the group pushes and its fighters are still farther than this from any enemy. And to get away: the group falls back (extend, regroup) with this many of its healers and casters under an enemy fighter. The owner, 2026-11-19: a group that is jumped uses it "to reposition or to run through", and a group that is kited uses it to get in. Until 2026-11-22 a bot used it on a called retreat or with two members held by the legs, and the owner had "not seen Speed of Sound" from anybody. 0: not for that.
- **`SpeedOfSoundNotToCloseOnFewer`** = `true`. Not to get in on fewer enemies than the group has members alive: the last of a fight that is won are walked down. The owner, 2026-11-24, of a fight against one group won with nobody lost: "There's a bard that used SoS at the end of the that fight. Is there a reason?" The reason was this rule: the group pushed, its kill target had just died and its fighters stood 1,200 units from the next of the three enemies left; the fight before, both Bards had used it one second apart on the last five of forty.
- **`SpeedOfSoundAtSoftMembersJumped`** = `2`. *(No note of its own in the code: it is written under `SpeedOfSoundNotToCloseOnFewer`, whose note may speak of it.)*
- **`ConcentrationHealerAtMemberBelow`** = `50`. Mastery of Concentration, a healer: interrupted, with a member below this.
- **`ConcentrationCasterAtHealthAbove`** = `40`. Mastery of Concentration, a caster: interrupted by a fighter on it, with at least this health left to cast through.
- **`BatteryAtHurt`** = `2`. Battery of Life (1,000 hit points for the others): this many hurt, and this much missing.
- **`BatteryAtMissingHealth`** = `1000`. *(No note of its own in the code: it is written under `BatteryAtHurt`, whose note may speak of it.)*
- **`BunkerAtMembersHitInMelee`** = `2`. Bunker of Faith and Soldier's Barricade: this many members with a fighter on them, and this many hurt.
- **`BunkerAtHurt`** = `2`. *(No note of its own in the code: it is written under `BunkerAtMembersHitInMelee`, whose note may speak of it.)*
- **`AuraAtEnemyCasters`** = `2`. Brilliant Aura of Deflection: this many enemy casters on the group, and somebody hurt.
- **`MelodiesAtHurt`** = `2`. Ameliorating Melodies (100 a member every 1.5 seconds for 30): this many hurt.
- **`FaithHealingAtBadlyHurt`** = `2`. Faith Healing (everybody to full): this many badly hurt.
- **`AvoidPainBelow`** = `60`. Avoid Pain and Armor of Faith: a fighter on it and its health below this.
- **`ArmorOfFaithBelow`** = `75`. *(No note of its own in the code: it is written under `AvoidPainBelow`, whose note may speak of it.)*
- **`EmptyMindBelow`** = `60`. The Empty Mind (resistances for 30 seconds): below this with nobody on it in melee, so the damage is magic.
- **`PerfectRecoveryRange`** = `1500`. Perfect Recovery: a dead member within this, a healer before anybody else.
- **`KeptInALostFight`** = `true`. A fight that is lost. The owner, 2026-12-06: "when a bit is losing (like 3 vs 8) there's no reason to use active realm abilities or any instant spells." Counted that day in the twelve recordings of the play install from 2026-12-02 on: of 5,179 active abilities pressed in a fight, 188 by a group with four or fewer alive against half again its number (Purge 90, Avoid Pain 33, The Empty Mind 29, Speed of Sound 16), each gone for the next fights; and 1,513 of 52,637 instants, of which the heals, mezzes, stuns and speed have timers of ten to twenty minutes on this server. Lost is weighed by who is left on each side (bots/pvp/PvpLost.cs), not by a count: the owner, the same day, of the first build's "half the group or fewer alive against twice its number": "It's more subtle than this, based on classes remaining vs which classes and how many." The group then keeps every active realm ability, but Speed of Sound on a retreat, which is what gets the rest of it away and has its own rule (`SpeedOfSoundRetreatMinAlive`).
- **`InstantsKeptInALostFight`** = `true`. And its instant spells, those with a timer of this many seconds or more (0: every one, as the owner said it; 60 would keep the ones with a long timer and let the others go on). A song or a chant is not one of them.
- **`InstantsKeptFromRecastSeconds`** = `0`. *(No note of its own in the code: it is written under `InstantsKeptInALostFight`, whose note may speak of it.)*

## QuickCast

In the file: `{"QuickCast": { ... }}`. In the code: `PvpQuickCastWeights`, `bots/pvp/PvpQuickCast.cs`.

Part of `PvpWeights`: when an 8v8 bot presses Quickcast. The owner, 2026-11-19, of the Eldritch that clears pets with its point-blank spell: "using quick cast if needed"; and on 2026-12-06: "We need to add quickcast to bots/companion".

- **`Enabled`** = `true`. False: no 8v8 bot presses it.
- **`AtPowerAbovePercent`** = `15`. Pressed with at least this share of its power left: the spell costs twice its power.
- **`SpentOn`**. What it is spent on: the kinds of spell (the game's spell types) a bot casts while it is up. The owner, 2026-12-06: "Quickcast should not be use for instant debuff or castable debuff." In the first evening of bots with it, of 93 spells begun after a press 34 were direct damage, 13 a nearsight, 9 a mez, 8 a disease, 7 a lifedrain, and a resistance debuff, a heal over time and pets of every kind were among the rest: it went on whatever the bot cast next. Now damage, a mez, stun or root, a nearsight, an amnesia, a cure or a heal for a friend, and the Theurgist's pet; any other spell with a cast time waits until it has lapsed or been taken back. (An instant never uses it: the game spends it on a spell with a cast time only.)

  ```json
  {
    "SpentOn": [
      "DirectDamage",
      "DirectDamageWithDebuff",
      "DamageSpeedDecrease",
      "Lifedrain",
      "Bolt",
      "Mesmerize",
      "Stun",
      "SpeedDecrease",
      "Nearsight",
      "Amnesia",
      "CureMezz",
      "Heal",
      "SummonTheurgistPet"
    ]
  }
  ```
- **`TakenBackWhenFree`** = `true`. Pressed, and then nothing keeps it from casting any more (it ran clear, or its attacker was put to sleep): it presses it again to take it back, as a player does, so that its next spell costs what it costs and the thirty seconds are not spent. The owner, 2026-12-06: "If the bot press quickcast, then run to gain space, will it press it again to cancel the quickcast?"
- **`PressedAgainAfterSeconds`** = `10`. Pressed and not used (the bot was moved, or had nothing to cast): not pressed again for this long.

## PowerCharge

In the file: `{"PowerCharge": { ... }}`. In the code: `PvpPowerChargeWeights`, `bots/pvp/PvpPowerCharge.cs`.

Part of `PvpWeights`: when an 8v8 bot discharges a worn piece that gives power or endurance. The owner, 2026-12-07, asked whether a bot is to do it: "Yes, bot should /use the item to regain power"; and of the fighters: "You can add the fighter endurence charge items. Elixir could also help".

- **`Enabled`** = `true`. False: no 8v8 bot discharges a piece or drinks an elixir.
- **`BelowPowerPercent`** = `40`. A caster or healer discharges with less than this share of its power left, in a fight.
- **`BelowEndurancePercent`** = `30`. A fighter discharges, or drinks, with less than this share of its endurance left, in a fight.
- **`DrinksElixir`** = `true`. False: a fighter drinks no elixir of endurance; its worn pieces are all it has.

## Lost

In the file: `{"Lost": { ... }}`. In the code: `PvpLostWeights`, `bots/pvp/PvpLost.cs`.

Part of `PvpWeights`: when a group finds its fight lost. One measure for the three things that follow from it: a group of bots breaks off (PvpKite.BreaksOff), a player's group says so (PvpCalls.Lost), and a bot keeps its timers for the next fight (PvpRealmAbilityWeights.KeptInALostFight). Until 2026-12-06 it was a count: half the group or fewer alive, or none of its healers, against half again its number. The owner, that day: "I am not sure to like this 'half group dead = we lost' thing. My companion bots also calls that he second we have 4 death. It's more subtle than this, based on classes remaining vs which classes and how many." So each side is weighed by who is left on it, a healer for more than anybody else, and a fight is lost when the enemy weighs this many to a hundred of the group's side; or when nobody is left on its side who can kill. Four left with both their healers against a whole eight fight on (6 against 10); four left with one healer, or five with none, have lost (5 against 10); three against eight have lost whoever they are; and four against five that have no healer left have not. What the recordings say (twelve evenings of the play install from 2026-12-02, 16,117 samples of a group with a member dead, by how its fight ended): they do not tell much apart, a group of bots with losses is wiped two times in three whatever is left. What does show: four left against seven or eight are wiped nine times in ten with one main healer or none and seven in ten with both; three or four against as many with no main healer are wiped four times in ten, six in ten when those have one; healers alone, nine in ten. The weights are from that and from the owner's words, not fitted.

- **`Enabled`** = `true`. False: no fight is ever found lost.
- **`MainHealerWeighs`** = `200`. What a living Cleric, Druid or Healer weighs, to a hundred for a fighter or a caster.
- **`SecondHealerWeighs`** = `150`. And a Shaman, Friar, Warden or Bard: the second healers.
- **`AgainstPercent`** = `200`. Lost when the enemies weigh this many to a hundred of the group's side.
- **`WithNobodyLeftToKill`** = `true`. And when only healers are left on its side, against more enemies than that.

## Servant

In the file: `{"Servant": { ... }}`. In the code: `PvpServantWeights`, `bots/pvp/PvpServant.cs`.

Where an 8v8 Necromancer stands, and what it asks of its servant from there. Part of `PvpWeights`. The servant casts from where it stands: the game checks its own range to the target, and that the target is in front of it, when its spell begins (SpellHandler.CheckBeginCast), and a player's shade is cut loose 1,500 to 2,000 units from its servant (NecromancerPetBrain.CheckTether, which a bot is spared). Nothing can strike the shade. An 8v8 Necromancer kept its distance from enemy fighters all the same, as a caster does, while its servant went into melee. The owner's evening of 2026-12-06, a group of fighters with a Necromancer: its servant was a median of 1,366 units from it and beyond 1,500 for 42% of the fight; it stepped away from fighters 41 times in 4.6 minutes, and all five of its servant's damage spells were refused (the other five Necromancers of that evening: a median of 99 to 1,058 units, 18 to 96 damage spells finished). Over three evenings a servant's spell with a cast time was refused 9 times in 21 from beyond 1,500 units and 58 in 369 from within.

- **`ShadeStaysByItsServant`** = `true`. False: the Necromancer stands where any caster would.
- **`ShadeStaysWithin`** = `1000`. Farther than this from its servant, the Necromancer walks to it.
- **`ShadeComesTo`** = `500`. And comes this near, so that it does not walk again at once.
- **`CommandsWithinTheServantsReach`** = `true`. A command is given only for a target within the reach of the servant itself.

## Plan

In the file: `{"Plan": { ... }}`. In the code: `PvpPlanWeights`, `bots/pvp/PvpPlan.cs`.

What a group does because of who is in it (docs/PVP-8V8-ROADMAP.md, M13.85). The owner, 2026-12-11, after an evening with a group of casters: "Is it possible to have group that are aware of their setup and behave to match it ? For example, an Albion melee group with a necro that debuff AF on kill target. Caster group that debuff and nuke the kill taret". Each of these is a leaning added to a score, as every other weight is: none is a rule.

- **`Enabled`** = `true`. False: every member chooses as it did before there was a plan.
- **`TrainFrom`** = `2`. A kind of damage is the group's own once this many of its living members nuke with it and one of them can lower the resistance to it (the debuffer counts when it nukes with it too).
- **`NukeCountsWithin`** = `0.8`. A member nukes with a kind of damage when its best nuke of that kind does at least this share of what its best nuke of any kind does for a second of its cast: the Light casters' base nuke (heat, 179 in 2.6 seconds) beside the nuke of their specialization (209 in 2.8).
- **`DebuffOfTheGroupsOwn`** = `35`. A resistance debuff for the group's own kind of damage, on the kill target: two seconds of one caster for fifteen of every nuker. Without it a Cabalist's debuff (60 to 83 in the first evening of bots with the plan, 2026-12-11) stood under its nearsight (89 to 170) and its disease (72 to 105) every time: one body debuff in two fights of two groups. With it, it comes before a nearsight on an enemy that is not casting, and about where the disease on the kill target is; an enemy in the middle of a cast is still nearsighted first. For a cast from where it stands only, as `DamageUnderItsDebuff` and `ControllerDamageCountedOn`: nobody walks after the kill target for the plan's sake.
- **`DebuffNeedsNukers`** = `2`. The group's debuff is cast for its nukers: the lift is there only while this many members that nuke with that kind of damage, the debuffer counted if it does, could nuke the kill target now (`PvpPlan.NukerIsReady`). In twelve matches of bots (2026-12-11) a debuff was followed by one or two nukes of its kind, where three casters have time for six to nine in its eight seconds: at that rate it costs more casting than it gains.
- **`DebuffLiftFromValue`** = `25`. And only a debuff that takes this much of the resistance: one of 15 (the Light Enchanter's heat debuff, which is of a line it has barely trained) makes a nuke a fifth stronger on a target with 26 in that resistance, one of 30 nearly two fifths. For its eight seconds and two nukers the weaker one gains less than the cast costs. It is still cast as it was before there was a plan, for its caster's own nukes.
- **`NukerWithin`** = `1600`. A nuker counts from this far of the kill target (a nuke reaches 1,500).
- **`NukerPowerPercent`** = `10`. And with this much of its power at the least: the cost of a nuke is about four hundredths of a pool.
- **`DamageUnderItsDebuff`** = `40`. Damage on the kill target while it carries a resistance debuff of that damage, or while a groupmate is casting one at it (a nuke begun then lands after the debuff): the fifteen seconds the debuff lasts are for nukes, not for a disease or a nearsight on somebody that is not casting. (A debuff of 30 on a target with 26 in that resistance is about two fifths more damage; of 50, a half more.)
- **`NukeUnderItsDebuff`** = `1.3`. And of its own nukes a caster takes one of the debuffed kind: for the choice among them (the most for a second of its cast) such a nuke counts this many times its damage.
- **`DebuffKeptOnLowPower`** = `true`. A resistance debuff for the group's own kind of damage is cast with little power left too (`PvpWeights.SupportOnLowPower` is not taken off it): it costs half a nuke and serves every nuke of the group for its length.
- **`ConstitutionOnKillTarget`** = `30`. An instant debuff that takes constitution, on the kill target whatever its class (`PvpActionKind.Sap`): added to the 50 every class has for it. A group of fighters has little else to bring a target down faster with (the owner, 2026-12-11: "And what about melee groups?").
- **`ControllerDamageCountedOn`** = `40`. A mezzer's nuke on the kill target, in a group that counts on its damage: one of casters behind a shield fighter (`PvpLineupStyle.Casters`), or one whose own kind of damage is the mezzer's nuke's. Its mezzes still score far above it; this is for the turns it has nobody to put to sleep. The owner's two Mind Sorcerers, 2026-12-11, in a fight of twelve minutes: 73 mezzes, 28 amnesias and 4 nukes between them.
- **`ControllerKeepsPowerPercent`** = `30`. Not under this much of its power: what is left is for its mezzes.
- **`SpareControllerDamage`** = `65`. A second mezzer of the same class in a group is there for its damage while the first is alive: its nuke leans as a Cabalist's does (with a Sorcerer's -10: 55), and it mezzes only while the first cannot cast.
