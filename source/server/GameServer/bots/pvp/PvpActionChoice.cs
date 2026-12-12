using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace DOL.GS
{
    /// <summary>What a caster can spend its turn on in an 8v8 fight.</summary>
    public enum PvpActionKind
    {
        Nearsight,
        Disease,
        /// <summary>Direct damage or a lifedrain.</summary>
        Damage,
        /// <summary>A root or snare. It is cast even on a target that already has it or is immune: the cast still interrupts.</summary>
        Root,
        /// <summary>A Theurgist pet sent at the target.</summary>
        Pet,
        /// <summary>A mez on one enemy.</summary>
        Mez,
        /// <summary>A mez on everyone around the target, or around the caster.</summary>
        MezArea,
        Stun,
        /// <summary>Waking a mezzed member of the caster's own group. The target is a friend, not an enemy.</summary>
        CureMez,
        /// <summary>Makes every enemy around the target lose the spell it is casting (Bard's Lullaby, Healer, Sorcerer).</summary>
        Amnesia,
        /// <summary>Lowers the target's resistance to the kind of damage the caster's own spells do.</summary>
        Debuff,
        /// <summary>A ranged area nuke, cast on enemy pets that are on the group's healers and casters.</summary>
        AreaDamage,
        /// <summary>
        /// A damage over time with a cast time, on one enemy healer or caster. It stops a cast when it lands, as any spell
        /// does; its ticks do not (on this server only a monster's do: DamageOverTimeECSEffect), but they wake a sleeper,
        /// so it is not for an enemy the group's mezzer could still put to sleep.
        /// </summary>
        DamageOverTime,
        /// <summary>
        /// An instant debuff of strength, constitution, attack speed or melee damage, on an enemy fighter that is the kill
        /// target or is on the group. Every class that has one uses it (the owner, 2026-12-05: "every classes that have
        /// instant stats decrease should use them. I don't remember seeing any").
        /// </summary>
        Weaken,
        /// <summary>
        /// An instant debuff of dexterity, on an enemy healer or caster and on nobody else (the owner, 2026-12-05: "These
        /// should not be spam as they are available but to slow down casters when possible"): its casts take a twelfth longer (a cast is 1/600 longer for each point of dexterity
        /// lost, and these take 48 to 70). It stops no cast: the owner, 2026-12-05, "I am not sure it interrupt anyway",
        /// and it does not (<c>StatDebuffECSEffect.TryDebuffInterrupt</c> is for a few listed spells; of 83 casts in
        /// twelve bot fights that only such a debuff landed on, 67 were finished, as 82% of those nothing landed on).
        /// </summary>
        Slow,
        /// <summary>
        /// An instant debuff that takes constitution, on the kill target whatever its class (PvpPlanWeights): its hit points
        /// go down with it. A point of constitution is a hundredth of a level's base hit points (GamePlayer.CalculateMaxHealth:
        /// 2.8 for a caster of level 50, 4.4 for a fighter), and health over the new maximum is gone with the next blow
        /// (GameLiving.Health): the Champion's 73 is about 200 on a caster and 320 on a fighter, and it cannot be healed
        /// back for the minute it lasts. <see cref="Weaken"/> is for enemy fighters only and takes the highest spell, which
        /// for a Sorcerer or a Spiritmaster is not the one with constitution.
        /// </summary>
        Sap,
    }

    /// <summary>One thing the caster could do now: this kind of spell on this enemy, and what is known about the enemy.</summary>
    public readonly record struct PvpOption(
        PvpActionKind Kind,
        int TargetId,
        PvpBuffArchetype Archetype,
        bool IsKill,          // the group's called kill target
        bool IsAssigned,      // the enemy this bot was told to keep interrupted
        int HealthPercent,
        bool HasEffect,       // already nearsighted, diseased or rooted
        bool Casting,
        bool Interrupted,     // cannot cast right now: it was hit or had a spell cast on it moments ago
        bool Mezzed,
        int PowerPercent,     // the caster's own power
        int CostPercent = 0,  // what this cast takes, as a share of the caster's whole pool
        int Short = 0,        // how far the caster must still walk before it can cast this; 0 = castable now
        int Caught = 1,       // area mez: how many awake enemies it puts to sleep, the kill target not counted
        bool CatchesKill = false, // area mez: the kill target is inside it
        int Wakes = 0,        // amnesia: mezzed enemies inside it, the kill target not counted; it wakes them
        bool Instant = false, // an instant spell: it lands now and cannot be interrupted, but mezzes and stuns of this sort come back after ten minutes
        bool OnController = false, // the target is one of the enemy's mezzers
        bool Pursuer = false,     // an enemy fighter in melee on one of the group's healers or casters
        bool Extending = false,   // the group's order is Extend
        int WalkDanger = 0,       // free enemy fighters near the place the caster would have to walk to
        bool OnTrained = false,   // one of the enemies on the member of the group that is being trained
        int WalkInsideEdge = 0,   // how far inside the edge distance of the nearest awake enemy the walk would end
        bool KillOutOfReach = false, // no kill target is called, or it is beyond this spell's range from where the caster stands
        bool Rooted = false,      // held by a root or slowed by a spell, which damage would break
        bool PetOnBackline = false, // the target is an enemy pet in melee on one of the group's healers or casters
        bool Called = false,      // the player of the group has called for control on this enemy (/8v8 call control)
        bool Flees = false,       // the kill target of a fighter, moving and out of its reach: a snare lets the fighter catch it
        bool LeftToTheMezzer = false, // a damage over time: the group has a mezzer alive and this enemy is not known to be immune to a mez
        bool LeftToTheController = false, // a mez of a caster that is not its group's mezzer (or stands behind it), while a mezzer of the group is able to cast
        bool UnderItsDebuff = false,  // damage: the target carries a resistance debuff of this nuke's kind of damage (PvpPlanWeights)
        bool ServesTrain = false,     // a resistance debuff of the group's own kind of damage (PvpPlan.TrainType)
        bool CountedOn = false,       // damage of a mezzer whose group counts on it (PvpPlan.CountsOnItsController)
        bool Spare = false);          // damage of a second mezzer of its class, while the first is alive (PvpPlan.MainControllerOf)

    /// <summary>
    /// The numbers behind the choice. Every one is a weight added to an option's score, so none is
    /// a rule by itself; the recorder writes each decision with its scores, and these are what a
    /// batch of recorded matches is used to tune (docs/PVP-8V8-ROADMAP.md, M5.7 and M6.4).
    /// A file <c>pvp-weights.json</c> beside the server replaces any of them without a rebuild.
    /// </summary>
    public sealed class PvpWeights
    {
        public const string FileName = "pvp-weights.json";

        /// <summary>Nothing scoring lower than this is cast; the bot does something else with its turn.</summary>
        public int MinScore { get; set; } = 50;

        /// <summary>How much a class leans to each kind of action, before the situation is looked at.</summary>
        public Dictionary<string, Dictionary<string, int>> ClassBase { get; set; } = new()
        {
            // The owner's tendencies of 2026-11-16: a Shaman spams disease and roots to interrupt;
            // an Eldritch nearsights casters, then diseases, then nukes the called target; a
            // Theurgist keeps pets on enemy healers and casters; a Sorcerer controls and interrupts
            // and joins the kill only when it is close.
            ["Shaman"] = new() { ["Disease"] = 90, ["Root"] = 40 },
            // Root, for the casters that have one: low, so that it is cast on a fighter that is on
            // their healers and casters (RootOnPursuer) and seldom otherwise.
            // The Eldritch has no root; its snare nuke stands in for one.
            // Stun: the stun of the Light base line (Prismatic Strobe, nine seconds), on the target it is about to nuke
            // (StunBeforeItsNuke); the Enchanter and the Mentalist have the same one.
            ["Eldritch"] = new() { ["Nearsight"] = 80, ["Disease"] = 70, ["Damage"] = 55, ["Root"] = 30, ["Stun"] = 20 },
            // Debuff (owner, 2026-11-18): the tri-spec Cabalist has a body resistance debuff, for
            // when the casters kill a target together.
            ["Cabalist"] = new() { ["Nearsight"] = 60, ["Disease"] = 70, ["Damage"] = 55, ["Root"] = 30, ["Debuff"] = 45 },
            ["Runemaster"] = new() { ["Nearsight"] = 75, ["Damage"] = 60, ["Root"] = 30, ["AreaDamage"] = 40 },
            ["Theurgist"] = new() { ["Pet"] = 70, ["Damage"] = 30, ["Root"] = 30 },
            // Main mezzers (owner, 2026-11-16): Sorcerer, Bard, Pacification Healer. The Healer's entry
            // serves both its specs: the Mending Healer simply has fewer of the spells.
            // Cure mez (owner, 2026-11-16): Midgard's two Healers, Albion's Sorcerer and Minstrel. A class
            // without the spell simply never has the option.
            // Amnesia (owner, 2026-11-17): the Bard's is instant with a ten-second recast, the other two take a two-second cast.
            // (Its instant debuffs a little under any class's: its power is its group's mezzes.)
            ["Sorcerer"] = new() { ["Mez"] = 120, ["MezArea"] = 120, ["CureMez"] = 130, ["Damage"] = -10, ["Root"] = 35, ["Amnesia"] = 45, ["Weaken"] = 40, ["Slow"] = 40 },
            ["Bard"] = new() { ["Mez"] = 120, ["MezArea"] = 120, ["CureMez"] = 130, ["Damage"] = 40, ["Amnesia"] = 60 },
            ["Healer"] = new() { ["Mez"] = 110, ["MezArea"] = 110, ["CureMez"] = 140, ["Stun"] = 70, ["Amnesia"] = 45, ["Root"] = 30 },
            // Albion's second cure mez (owner, 2026-11-16). The Minstrel had the spell and never cast it:
            // the old brain reaches cure mez only through its healing routine, and a Minstrel has no heals.
            // Only this is scored for it; its mezzes, shouts and melee stay with the old brain.
            // Scoring its shouts and mez as well was tried on 2026-11-18 and taken back: its single mez
            // is a song that began ninety times a match and never finished, where the old brain had
            // been landing six mezzes a match with its area lullaby.
            ["Minstrel"] = new() { ["CureMez"] = 130 },
            // A Druid's base line has a 70-second root with the range of a nuke. The owner, watching on
            // 2026-11-18: "the Druid has a Skald on himself and never tried to cast a root while the
            // Skald was running toward him." Heals still come first; with nobody to heal, a root on a
            // fighter that is on, or running at, the group's healers and casters reaches the bar
            // (30 here and RootOnPursuer), and one on a fighter that is on nobody does not.
            ["Druid"] = new() { ["Root"] = 30 },
            // The owner, 2026-11-18: the Skald is an interrupt class. Target a caster, instant damage
            // shout, switch to another caster, healer or mezzer, second shout; a snare on a fighter in
            // passing; its instant mez on a free enemy that is not a fighter. Changing target often
            // is right for it. All of these are instants, so they cost it no swing.
            ["Skald"] = new() { ["Damage"] = 60, ["Mez"] = 100, ["Root"] = 35 },
            ["Enchanter"] = new() { ["Damage"] = 60, ["Stun"] = 20 },
            ["Wizard"] = new() { ["Damage"] = 60 },
            // The owner, 2026-12-05, of the Mentalist: "a caster, but with backup heals option. It can also cure mezz, etc.
            // It should be able to do everthing when needed"; its damage over time on enemy healers and casters to
            // interrupt them: "Yes good idea"; the stun: "yes they should".
            // (Damage over time at 80: it is cast on an enemy healer or caster that is free and casting, and otherwise the
            // nuke on the kill target goes first: 8 of them in four bot fights against 81 nukes. 110 was tried, 14 in two
            // fights, and the enemy's healers were kept from casting no more than before, 51% of their seconds against 50%:
            // only its landing stops a cast, and every one of them is a nuke less on the kill target.)
            ["Mentalist"] = new() { ["Damage"] = 60, ["Stun"] = 20, ["DamageOverTime"] = 80 },
            ["Spiritmaster"] = new() { ["Damage"] = 60 },
            // The Bonedancer: its lifedrain that needs no cast, and its root of the base line on a fighter that follows.
            ["Bonedancer"] = new() { ["Damage"] = 60, ["Root"] = 30, ["Debuff"] = 45 },
            // The Valewalker with a scythe (the owner, 2026-12-04): "it's a melee spec, it should prioritize melee but still have
            // instant damage and root", and its instant haste in combat only. Until then it had no entry and the old brain cast its
            // lifedrain (2.5 seconds) as a caster does: in the owner's fight of that day 21 begun and 15 swings in 190 seconds, its
            // snare and its haste never. Here its instants are scored as the Skald's are: the damage over time on the kill target or
            // on a free caster; the snare (Root) on a caster in the middle of a cast, on a fighter that is on the group's healers
            // and on its own kill target when that one runs (RootOnFleeingKillTarget). A spell with a cast time only when it is
            // held and nobody is in its reach (FighterCasts); the haste by BotBrain.TryPvpCombatHaste.
            ["Valewalker"] = new() { ["Damage"] = 60, ["Root"] = 30 },
            // The Animist (reviewed with the owner, 2026-12-04). Until then it had no entry, and the old brain picked at random
            // between its lifedrain and its root bomber on the group's kill target: in three bot fights 39 of 51 roots that
            // arrived met a root immunity, and no bomber that does damage was ever cast. Here it casts as the other casters
            // do: its lifedrain on the kill target; its root (a bomber) on a fighter that is on the group's healers and
            // casters; and its fire wisp, a bomber whose damage lowers the resistance that its turrets, its pet and the
            // wisp itself strike (Debuff), on a kill target that does not have that yet.
            ["Animist"] = new() { ["Damage"] = 55, ["Root"] = 30, ["Debuff"] = 45 },
        };

        /// <summary>
        /// Added to the class's leaning for one build. The owner, 2026-11-17: the Pacification
        /// Healer weighs toward crowd control and the Mending or Augmentation Healer toward healing;
        /// the second still has its mez, stun and cure mez, for when nobody needs a heal.
        /// </summary>
        public Dictionary<string, Dictionary<string, int>> BuildLean { get; set; } = new()
        {
            ["healer-pac"] = new() { ["Mez"] = 15, ["MezArea"] = 15, ["Stun"] = 10, ["CureMez"] = 30 },
            ["healer-mend"] = new() { ["Mez"] = -30, ["MezArea"] = -30, ["Stun"] = -20 },
            // The Body Sorcerer (Mind Magic 4): its damage as a Cabalist's, and no mez; its root and its amnesia as the class's.
            ["sorcerer-body"] = new() { ["Mez"] = -200, ["MezArea"] = -200, ["Damage"] = 65 },
            // The Mind Mentalist (Mentalism 45): its mez on one enemy (68 seconds) and its cure for mez, as the other
            // classes that have them weigh theirs; its nuke as the class's. Until 2026-12-05 it had the class's leaning only,
            // and in two bot fights it cast its level 50 base nuke 27 times and nothing else, with a groupmate asleep for 41
            // member-seconds. The assistant's reading of the build; the owner has not said how a Mentalist is to play.
            ["mentalist-mind"] = new() { ["Mez"] = 100, ["CureMez"] = 130 },
            // The Light Eldritch has an area mez of its specialization (Paralyzing Sphere at Light 45: 26 seconds, 350
            // around its target). The owner, 2026-12-05: "Light eld should cast it's area mez if needed, ie bards are
            // busy and can't interupt. Probably should not value it over stun nuke, but still value it". It is an option
            // only while no mezzer of its group is able to cast (PvpOption.LeftToTheController); with this, two enemies
            // caught are worth 70, under a nuke on the kill target (90 to 140) and the stun before it (160), three 100.
            ["eldritch-light"] = new() { ["MezArea"] = 10 },
        };

        /// <summary>
        /// The leaning of a class that has none of its own for a kind, for the kinds every class is asked for
        /// (<see cref="PvpActionChoice.KindsOfAnyClass"/>): a resistance debuff, and the instant debuffs. A class without
        /// such a spell simply never has the option.
        /// </summary>
        public Dictionary<string, int> AnyClass { get; set; } = new() { ["Debuff"] = 45, ["Weaken"] = 50, ["Slow"] = 50, ["Sap"] = 50 };
        /// <summary>An instant debuff on the group's kill target, and on an enemy fighter that is on the group's healers and casters.</summary>
        public int InstantDebuffOnKillTarget { get; set; } = 20;
        public int InstantDebuffOnPursuer { get; set; } = 20;
        /// <summary>An instant debuff of dexterity on an enemy healer or caster: longer casts are what it is for.</summary>
        public int SlowOnCaster { get; set; } = 15;
        /// <summary>
        /// What an instant debuff loses for each hundredth of the caster's power that is spent: power is for its nukes, mezzes
        /// and heals first. Without it (six bot fights, 2026-12-05) the Light Eldritch cast 117 of them and was under 15% of
        /// its power a quarter of the time where it had never been, and the Sorcerer seven tenths of a fight.
        /// </summary>
        public double InstantDebuffPerPowerSpent { get; set; } = 0.5;

        /// <summary>
        /// By build or class: the healing routine takes a healer's turn before its scored choice
        /// only while a member of the group in reach is below this health percent. Anyone not
        /// listed heals first always, as before. The owner, 2026-11-17: the Pacification Healer is
        /// for control and the Shaman for interrupts, with heals as a backup when the others are
        /// busy; both Healers have an instant heal and an instant group heal for emergencies. 40 and 50
        /// were tried first and cost a quarter of the group's healing; at 75 nothing is lost (2026-11-17).
        /// </summary>
        public Dictionary<string, int> HealsFirstBelow { get; set; } = new()
        {
            ["healer-pac"] = 75,
            ["Shaman"] = 75,
            // A mezzer first; it heals when somebody is hurt. (The assistant's reading of the class,
            // not the owner's word: the question is open in the playbook.)
            ["Bard"] = 75,
            // The Mind Mentalist has a healer's large heal (387) and is not one of the group's healers: it heals when
            // somebody is hurt, as the Bard does. (Also the assistant's reading.)
            ["mentalist-mind"] = 75,
            // Every Mentalist has a heal (231 in its base line) and is a caster first: the owner, 2026-12-05, "Mentalist
            // shoul be consider a caster, but with backup heals option." Half health is the assistant's mark for the builds
            // that nuke: at 75 a group in a fight always has somebody under it.
            ["Mentalist"] = 50,
        };

        /// <summary>The threshold for a build, by its id first and its class second; above 100 means heals always come first.</summary>
        public int HealsFirstBelowFor(string build, eCharacterClass characterClass) =>
            build != null && HealsFirstBelow.TryGetValue(build, out int byBuild) ? byBuild
            : HealsFirstBelow.TryGetValue(characterClass.ToString(), out int byClass) ? byClass : 101;

        public int NearsightOnCaster { get; set; } = 30;
        public int NearsightOnHealer { get; set; } = 15;
        /// <summary>More for the enemy's mezzer: nearsighted, its mez no longer outranges anybody's.</summary>
        public int NearsightOnEnemyController { get; set; } = 25;
        public int DiseaseOnKillTarget { get; set; } = 40;     // disease halves the healing it receives
        /// <summary>
        /// Disease also slows and weakens: on a fighter it is worth more than on a caster. The
        /// owner's Cabalist, 2026-11-18: "disease enemy tanks and other relevant targets". Without
        /// this three in four went on healers and casters, which are free more often.
        /// </summary>
        public int DiseaseOnFighter { get; set; } = 30;
        /// <summary>More on a fighter that is on the group's healers and casters.</summary>
        public int DiseaseOnPursuer { get; set; } = 20;
        /// <summary>
        /// A resistance debuff is for the kill target only, and goes on before the damage: with
        /// this it outscores a nuke on a target near full health and loses to one once the target is hurt.
        /// </summary>
        public int DebuffOnKillTarget { get; set; } = 50;
        public int DamageOnKillTarget { get; set; } = 30;
        public int DamageOffKillTarget { get; set; } = -60;    // spread damage kills nobody
        /// <summary>
        /// In place of the above while the kill target is beyond the spell's range, or none is
        /// called: the caster works on what it can reach. The owner, watching on 2026-11-19: the
        /// "Enchanter was standing most of the fight, not doing anything". Once the two back
        /// lines stood apart the fighters' target was beyond the casters' range for 34 to 62% of
        /// the turns a caster found nothing to cast, and damage on anybody else never reached the
        /// bar: an enemy fighter in range scored -4, a healer or caster 24, against 50. The
        /// Enchanter stood free to act for 24% of its life and cast for 17%.
        /// </summary>
        public int DamageOffKillTargetOutOfReach { get; set; } = -5;
        /// <summary>
        /// Damage on an enemy pet that is in melee on one of the group's healers or casters, in
        /// place of the kill-target terms. The owner, watching Albion against Hibernia on
        /// 2026-11-19: two Albion casters had a Druid's pet on them, "and they just ran away and
        /// stood still. They could always quickcast or staff or someone dd or attack the pet.
        /// They are really weak". In that match a lynx was on the Cabalist for 71 seconds and
        /// attacked it 24 times; the Cabalist cast nothing in that time and nobody attacked the
        /// lynx. With this a nuke on such a pet outscores one on a kill target at full health.
        /// The Theurgist's pets are left to the point-blank spells (bots/pvp/PvpPetClear.cs).
        /// </summary>
        public int DamageOnPetOnBackline { get; set; } = 35;
        /// <summary>
        /// A ranged area nuke on enemy pets that are on the group's healers and casters, for each
        /// pet inside it (two at least, and nobody asleep in it). The owner, 2026-11-19, on what
        /// Midgard did about a Theurgist: "Runemaster should have an AoE, similar to the
        /// Eldritch." On this server the Runemaster's is not point-blank: Odin's Hatred (level 44
        /// of the Runecarving line) does 158 damage 350 units around a target up to 1,500 away.
        /// Albion's pets attacked Midgard's healers about 135 times a match with no answer.
        /// </summary>
        public int AreaDamagePerPet { get; set; } = 20;
        /// <summary>
        /// A healer or caster that cannot cast because an enemy pet is hitting it hits the pet
        /// with its staff (the owner, the same day).
        /// </summary>
        public bool StaffThePetOnMe { get; set; } = true;
        /// <summary>
        /// A healer that has trained its weapon (the healing Friar, 40 Staff) uses it with nobody to heal: on an enemy
        /// pet that is on its group and on an enemy caster or healer, within this many units of where it stands; 0 =
        /// it stands. The owner, 2026-12-04: "The healing friar could help with pet clearing, interrupt when kiting".
        /// It does not walk to the group's kill target: as a healer that went to melee it swung three to ten times a
        /// fight, and its own swings kept it from its heals. And no farther than a few steps: with 600 units, in three
        /// bot fights of that day against two Animists, it walked to their turrets and casters, healed nothing in the
        /// first fight and died three times in it.
        /// </summary>
        public int HealerStaffWorkReach { get; set; } = 350;
        /// <summary>
        /// A caster drops the mez, stun or root it is casting when its target has meanwhile been
        /// put to sleep, stunned or rooted by somebody else, or has become immune, as a player
        /// who sees the immunity go up stops casting. In 24 matches at rank 5, of 78 mezzes begun
        /// on an enemy fighter in the first fifteen seconds 19 were finished on a target that
        /// had become immune during the cast (another mez had landed and been purged): about
        /// two seconds each, for nothing.
        /// </summary>
        public bool DropsAWastedControlCast { get; set; } = true;

        /// <summary>True for a single-target mez, stun or root whose target no longer takes it.</summary>
        public static bool ControlCastIsWasted(bool mez, bool stun, bool root, bool targetAlive, bool mezzedOrImmune, bool stunnedOrImmune, bool rootedOrImmune) =>
            !targetAlive || mez && mezzedOrImmune || stun && stunnedOrImmune || root && rootedOrImmune;

        /// <summary>Damage on an enemy that a spell holds or slows, and that is not the kill target, sets it free.</summary>
        public int DamageBreaksRoot { get; set; } = -60;
        /// <summary>
        /// In place of the above for an instant on a healer or caster that is free to cast: a shout
        /// there is an interrupt, not spread damage. On one already interrupted it stays spread
        /// damage, which is what makes a Skald move on to the next caster.
        /// </summary>
        public int InstantDamageOnFreeCaster { get; set; } = -20;
        public double DamagePerMissingHealth { get; set; } = 0.5;
        public int PetOnCasterOrHealer { get; set; } = 30;
        public int PetOnMelee { get; set; } = -50;
        public int OnAssignedTarget { get; set; } = 25;
        /// <summary>The target is a healer or caster in the middle of a cast that nothing is stopping.</summary>
        public int InterruptsACast { get; set; } = 30;
        /// <summary>For each enemy a mez puts to sleep (one for a single mez).</summary>
        public int MezPerEnemyCaught { get; set; } = 30;
        public int MezOnHealer { get; set; } = 15;
        /// <summary>An area mez that also lands on the kill target: the group's own damage wakes it and it comes out immune.</summary>
        public int MezCatchesKillTarget { get; set; } = -60;
        public int StunOnKillTarget { get; set; } = 40;
        /// <summary>
        /// For a class that both stuns and nukes (the Light base line's stun: Eldritch, Enchanter, Mentalist), on its kill
        /// target: the stun goes before the nuke. The owner, 2026-12-05: "Stun should be cast before, if possible or if
        /// they know their target has no stun immune, before casting their nuke". A nuke on the kill target reaches 140;
        /// the stun with this is at 160. (A stun the bot takes for useless is no option at all: <see cref="PvpActionChoice.Useful"/>.)
        /// </summary>
        public int StunBeforeItsNuke { get; set; } = 100;
        /// <summary>
        /// A mez or stun on one of the enemy's own mezzers: asleep, it mezzes nobody. The owner, 2026-11-17:
        /// a Healer has a hard time against a Sorcerer's mez range, so it goes in and puts its instant mez on the Sorcerer.
        /// </summary>
        public int ControlOnEnemyController { get; set; } = 40;
        /// <summary>
        /// A mez or stun on an enemy that is on the group's trained member, and a nearsight on a
        /// caster or healer that is: the owner, 2026-11-17, on being trained: all heals went to
        /// that member "until a peel, mez or stun" let it get away. Without this nothing told a
        /// mezzer which enemies those were; its control went wherever it caught the most.
        /// </summary>
        public int ControlOnTrainer { get; set; } = 40;
        /// <summary>An instant mez or stun on a target that is casting: it lands before that cast does, a spell with a cast time would not.</summary>
        public int InstantOnCastingTarget { get; set; } = 40;
        /// <summary>An instant mez or stun is gone for ten minutes once used, so the cast-time spell is taken when nothing presses.</summary>
        public int InstantSpent { get; set; } = -10;
        /// <summary>For each enemy inside an amnesia that is casting right now: it loses that spell.</summary>
        public int AmnesiaPerCastStopped { get; set; } = 45;
        /// <summary>For each mezzed enemy inside it: amnesia breaks mez.</summary>
        public int AmnesiaPerSleeperWoken { get; set; } = -80;
        /// <summary>Waking a healer is worth the most: it then heals and, in Midgard, cures the others.</summary>
        public int CureMezOnHealer { get; set; } = 40;
        public int CureMezOnCaster { get; set; } = 20;
        /// <summary>
        /// Waking the group's own mezzer: it comes out immune to mez for a minute and can then do its work.
        /// In 32 recorded Albion matches the Sorcerer, mezzed in the first seconds, was never woken.
        /// </summary>
        public int CureMezOnController { get; set; } = 30;
        /// <summary>The target is a healer or caster that nobody is keeping interrupted.</summary>
        public int TargetIsFree { get; set; } = 15;
        public int RootAlreadyOnTarget { get; set; } = -25;
        public int RootTargetAlreadyInterrupted { get; set; } = -15;
        /// <summary>
        /// A root on an enemy fighter that is on the group's healers and casters and is not slowed
        /// yet: the member it is on can then walk away from it. The owner, 2026-11-18: while
        /// kiting, a caster that is already far away casts its snare, area snare or root on the
        /// pursuers. Without this a root on a fighter never reached the bar.
        /// 60 since 2026-11-20, from two comparisons of 24 matches each against 30. At 100 with a
        /// stun on the pursuer at 70: a fighter that reached the back line was stopped within
        /// three seconds 63% of the time against 33%, but wins 43% and deaths 4.7 against 3.8. At
        /// 60 and no stun: stopped within three seconds 45% of 44 against 38% of 47, within six
        /// 66% against 57%, wins 13 against 11, deaths 4.5 against 5.3. A lean, not a proof.
        /// </summary>
        public int RootOnPursuer { get; set; } = 60;

        /// <summary>
        /// A fighter's instant snare on its own kill target when that one is moving and out of its reach, and is
        /// not slowed yet: the owner, 2026-12-04, of the Valewalker's snare, on an enemy that runs or kites. A
        /// first guess, to be looked at in a fight.
        /// </summary>
        public int RootOnFleeingKillTarget { get; set; } = 40;

        /// <summary>
        /// "Control that one" (M9.3): a mez, stun, root or nearsight on the enemy the player has
        /// called for. Enough to put it ahead of the group's own first choice, not so much that a
        /// cast which would do nothing (the target immune, or a nearsight on a fighter) is made.
        /// </summary>
        public int ControlCalledByPlayer { get; set; } = 80;
        /// <summary>
        /// A stun on an enemy fighter that is on the group's healers and casters and is not held
        /// yet (the Pacification Healer's, for one). The owner, 2026-11-20: "It really comes down
        /// to pac healer 'knowing' enemies are pushing for me and kiting back while our fighter /
        /// caster try to crowd control and train enemies... Group should be aware of what the pac
        /// healer behavior / need". Counted that day over 616 fighters reaching a healer or caster
        /// in bots-only matches: 39% were stunned, mezzed or rooted within three seconds; of the
        /// rest two in three were immune to mez and one in nine to root, and on six in ten nobody
        /// began a control spell at all. A root on such a fighter was among the options with a
        /// median score of 60, and what was picked instead scored 122 (a nearsight, a disease,
        /// damage). 0: a stun is scored as before.
        /// </summary>
        public int StunOnPursuer { get; set; }
        /// <summary>More of the same while the group's order is Extend.</summary>
        public int RootOnPursuerWhileExtending { get; set; } = 30;
        /// <summary>Waking a mezzed enemy that is not the kill target.</summary>
        public int TargetMezzed { get; set; } = -120;
        public int LowPowerPercent { get; set; } = 25;
        public int DamageOnLowPower { get; set; } = -30;       // keep what is left for control
        /// <summary>
        /// What is left of a caster's power is for the kill and for its mezzes: below this much power a resist debuff, a
        /// disease and an amnesia lose <see cref="SupportOnLowPower"/>, and damage on the kill target no longer loses
        /// <see cref="DamageOnLowPower"/> (<see cref="DamageOnKillTargetKeptOnLowPower"/>). The owner's evening of
        /// 2026-12-06, with five casters: "many were just standing idle. I did not pay attention if that was due to out
        /// of mana?" It was. They began each fight with 88 to 100% of their power and were under a tenth of it 24 to 190
        /// seconds in, for 26 to 66% of the fight; the Cabalist had spent 24% of its power on diseases and 8% on resist
        /// debuffs, the two Sorcerers 21 and 45% on amnesia. The pool is the game's and stays as it is. 0: off.
        /// (80 takes a Cabalist's disease on a free kill target from 125 to 45, under the bar of 50, and its resist debuff
        /// from 110 to 30; an amnesia that stops two casts still scores 70.)
        /// </summary>
        public int SupportBelowPowerPercent { get; set; } = 40;
        public int SupportOnLowPower { get; set; } = -80;
        public bool DamageOnKillTargetKeptOnLowPower { get; set; } = true;
        /// <summary>
        /// Power gets dearer as it runs out: an option loses this times its cost (percent of the
        /// pool) times the share of the pool already spent. A cast of 8% at 30% power loses 8 x 0.7 x this.
        /// </summary>
        public double PowerScarcity { get; set; } = 3;
        /// <summary>Lost per 100 units the caster would first have to walk; picking such an option means walking.</summary>
        public double PerHundredUnitsShort { get; set; } = 2;
        /// <summary>
        /// Lost by any option the caster would first have to walk for, on top of the distance: what
        /// can be cast from where it stands comes first. The base of 2026-11-17 showed why: a
        /// Sorcerer whose area mez reaches 1,875 units walked on toward a healer in the enemy's
        /// back row while the enemy's front row was already in range, and was mezzed by an instant
        /// before it had cast anything. Measured overnight, 192 matches with one team at -40 and
        /// the other at 0: the team with it won 123 to 69, and every realm did better with it
        /// (Albion 78% against 54%, Midgard 54% against 18%, Hibernia 59% against 34%).
        /// </summary>
        public int NeedsWalk { get; set; } = -40;
        /// <summary>
        /// Lost by an option the caster would have to walk for, for each enemy fighter that is
        /// free to act within <see cref="WalkDangerWithin"/> of the place it would stop to cast
        /// (up to three). The owner, 2026-11-18: casters and healers stand near the edge of their
        /// range and away from enemy fighters. Recordings of that day: the Sorcerer, the Bard, the
        /// Enchanter and the Pacification Healer walked 1,000 to 1,900 units to cast on the
        /// enemy's back row, ended up halfway into the enemy and were the first to die; the Bard
        /// was dead 58% of the time one of its Druids was asleep and needed waking.
        /// </summary>
        public int WalkEndsNearFighter { get; set; } = -30;
        public int WalkDangerWithin { get; set; } = 600;
        /// <summary>
        /// Lost by an option the caster would have to walk for, for every 100 units by which the
        /// place it would stop lies inside <see cref="PvpPositionWeights.EdgeDistance"/> of the
        /// nearest enemy healer or caster that is awake (a fighter there is the walk's danger,
        /// above). A target deep in the enemy's back row is in range only
        /// from among their front casters: in the twelve check matches of the night of 2026-11-18
        /// a caster walked toward a target 23 times in the first minute, and the two back lines
        /// still closed from 1,180 units at twenty seconds to 875 at forty-five. 0 = as before.
        /// At 8 the lines still closed to 1,010; 16 is part of what kept them apart
        /// (<see cref="PvpPositionWeights.EdgeDistance"/>).
        /// </summary>
        public double WalkInsideEdgePerHundred { get; set; } = 16;
        /// <summary>Enemies farther than this are not considered at all.</summary>
        public int ConsiderRange { get; set; } = 3_500;
        /// <summary>
        /// Off: once the group's fight has begun no buff with a cast time is begun, on a member
        /// or on the caster itself, and a healer does not summon its pet
        /// (BotBrain.IsBuffHeldBackInFight). On: as it was until 2026-11-18.
        /// </summary>
        public bool BuffsInFight { get; set; } = false;

        /// <summary>
        /// A rise of the ground between two characters hides one from the other
        /// (bots/pvp/PvpSight.cs): for what a group spots on the road and knows in a fight. Off:
        /// only where nobody can walk hides anything, as it was until 2026-11-19.
        /// </summary>
        public bool SightOverGround { get; set; } = true;

        /// <summary>
        /// A bot on the move sees its whole range inside this arc in front of it (degrees), and
        /// <see cref="SightBehindPercent"/> of it outside: a group can be come upon from behind.
        /// Standing still it sees all round. 360 or 100: it sees all round always, as until 2026-11-20.
        /// </summary>
        public int SightFrontArc { get; set; } = 200;
        public int SightBehindPercent { get; set; } = 40;
        /// <summary>
        /// An 8v8 Bard in a fight starts its endurance song at most once in this many seconds,
        /// only that song, and not while it is being hit or a groupmate is asleep. 0: no song is
        /// started during a fight. -1: as it was from the morning of 2026-11-18, when the Bard
        /// was told to keep its songs up in combat: every song is a three-second cast, and in the
        /// 150 matches of that evening it began one 20 times a match (endurance and the three
        /// resistance songs in turn), finished 7, and was refused 13 times while being hit: about
        /// 22 of the 46 seconds it lived, from the first second of the fight. It cast cure mez
        /// 0.0 times a match against Albion.
        /// </summary>
        public int SongInFightEverySeconds { get; set; } = 20;


        /// <summary>What a shield fighter weighs when it picks whom to guard and whom to go for.</summary>
        public PvpPeelWeights Peel { get; set; } = new();

        /// <summary>Who has interrupt duty, by what means, and how interrupters are paired with enemy healers and casters.</summary>
        public PvpInterruptWeights Interrupt { get; set; } = new();

        /// <summary>How far apart the group's healers and casters keep.</summary>
        public PvpSpreadWeights Spread { get; set; } = new();

        /// <summary>When Purge and Group Purge are worth using.</summary>
        public PvpPurgeWeights Purge { get; set; } = new();

        /// <summary>How the group's healers share out their patients.</summary>
        public PvpHealWeights Heal { get; set; } = new();

        /// <summary>Where healers and casters stand in a fight (bots/pvp/PvpPositioning.cs).</summary>
        public PvpPositionWeights Position { get; set; } = new();

        /// <summary>Whom the group calls as its kill target (bots/pvp/PvpKillTarget.cs).</summary>
        public PvpKillWeights Kill { get; set; } = new();

        /// <summary>What the group does about enemy pets (bots/pvp/PvpPetClear.cs).</summary>
        public PvpPetWeights Pets { get; set; } = new();

        /// <summary>How the group reads the fight into an order (bots/pvp/PvpReading.cs).</summary>
        public PvpOrderWeights Order { get; set; } = new();

        /// <summary>How a group gives ground as one (bots/pvp/PvpKite.cs).</summary>
        public PvpKiteWeights Kite { get; set; } = new();

        /// <summary>A real session: realm points earned and kept (bots/pvp/PvpRealmPoints.cs).</summary>
        public PvpRealWeights Real { get; set; } = new();

        /// <summary>What a bot does not know as exactly as the server does (bots/pvp/PvpNotice.cs).</summary>
        public PvpHumanWeights Human { get; set; } = new();

        /// <summary>When an active realm ability is used (bots/pvp/PvpRealmAbilities.cs).</summary>
        public PvpRealmAbilityWeights Abilities { get; set; } = new();

        /// <summary>When Quickcast is pressed (bots/pvp/PvpQuickCast.cs).</summary>
        public PvpQuickCastWeights QuickCast { get; set; } = new();

        /// <summary>When a worn piece that gives power at once is discharged (bots/pvp/PvpPowerCharge.cs).</summary>
        public PvpPowerChargeWeights PowerCharge { get; set; } = new();

        /// <summary>When a group finds its fight lost (bots/pvp/PvpLost.cs).</summary>
        public PvpLostWeights Lost { get; set; } = new();

        /// <summary>Where a Necromancer stands and what it asks of its servant (bots/pvp/PvpServant.cs).</summary>
        public PvpServantWeights Servant { get; set; } = new();

        /// <summary>What a group does because of who is in it (bots/pvp/PvpPlan.cs).</summary>
        public PvpPlanWeights Plan { get; set; } = new();

        /// <summary>
        /// The monsters of the zone an 8v8 session or roam is held in are taken out of the world
        /// when it starts, and once a minute while a roam runs (PvpArena.ClearMonsters). The
        /// owner, 2026-11-22: "Could you remove all monsters from Emain Macha? useless for our
        /// tests." Nothing is deleted from the database: a restart brings them back.
        /// </summary>
        public bool ClearMonsters { get; set; } = true;

        /// <summary>
        /// For a set drawn at random for one team of one match (bots/pvp/PvpWeightDraw.cs): which
        /// weights were moved, -1 down and +1 up. Null for any other set.
        /// </summary>
        public Dictionary<string, int> Drawn { get; set; }

        public const string ReferenceFileName = "pvp-weights-old.json";

        public static PvpWeights Current { get; private set; } = new();

        /// <summary>
        /// The set to measure <see cref="Current"/> against, from <c>pvp-weights-old.json</c> beside
        /// the server; null without that file. In a comparison one team of a match fights with
        /// each set, so every match is a direct result of new against old.
        /// </summary>
        public static PvpWeights Reference { get; private set; }

        /// <summary>The weights a bot fights with: its team's set in a comparison, otherwise <see cref="Current"/>.</summary>
        public static PvpWeights Of(GameBot bot) => bot?.PvpWeightsSet ?? Current;

        /// <summary>Reads the weights files beside the server, if there are any. Returns what was loaded, or why not.</summary>
        public static string Reload(string folder)
        {
            (PvpWeights current, string first) = Read(Path.Combine(folder, FileName));
            Current = current ?? new PvpWeights();
            string old = Path.Combine(folder, ReferenceFileName);
            if (!File.Exists(old))
            {
                Reference = null;
                return first;
            }
            (PvpWeights reference, string second) = Read(old);
            Reference = reference;
            return $"{first}; compared against {second}";
        }

        private static (PvpWeights Weights, string Source) Read(string path)
        {
            if (!File.Exists(path))
                return (null, "defaults");
            try
            {
                PvpWeights loaded = JsonSerializer.Deserialize<PvpWeights>(File.ReadAllText(path)) ?? new PvpWeights();
                // A class the file does not mention keeps its built-in leaning.
                foreach ((string name, Dictionary<string, int> kinds) in new PvpWeights().ClassBase)
                    loaded.ClassBase.TryAdd(name, kinds);
                // And a build it does not mention.
                foreach ((string name, Dictionary<string, int> leans) in new PvpWeights().BuildLean)
                    loaded.BuildLean.TryAdd(name, leans);
                foreach ((string name, int below) in new PvpWeights().HealsFirstBelow)
                    loaded.HealsFirstBelow.TryAdd(name, below);
                return (loaded, path);
            }
            catch (Exception exception)
            {
                return (null, $"defaults ({Path.GetFileName(path)} could not be read: {exception.Message})");
            }
        }
    }

    public static class PvpActionChoice
    {
        /// <summary>True when the class picks its casts here; other classes keep the old brain's logic.</summary>
        public static bool Covers(eCharacterClass characterClass, PvpWeights weights) =>
            weights.ClassBase.ContainsKey(characterClass.ToString());

        /// <summary>
        /// True when the class's attacking casts are picked here too, so the old brain's random
        /// pick is not used for it. A class with only cure mez scored (the Minstrel) keeps the
        /// old brain for everything else.
        /// </summary>
        public static bool ScoresOffense(eCharacterClass characterClass, PvpWeights weights) =>
            KindsFor(characterClass, weights).Any(kind => kind != PvpActionKind.CureMez);

        /// <summary>The kinds this class would ever cast, so the brain does not look up spells for the rest.</summary>
        public static IEnumerable<PvpActionKind> KindsFor(eCharacterClass characterClass, PvpWeights weights) =>
            weights.ClassBase.TryGetValue(characterClass.ToString(), out Dictionary<string, int> kinds)
                ? Enum.GetValues<PvpActionKind>().Where(kind => kinds.ContainsKey(kind.ToString()))
                : [];

        /// <summary>The kinds every class is asked for, whatever its own leanings (<see cref="PvpWeights.AnyClass"/>).</summary>
        public static IEnumerable<PvpActionKind> KindsOfAnyClass(PvpWeights weights) =>
            Enum.GetValues<PvpActionKind>().Where(kind => weights.AnyClass.ContainsKey(kind.ToString()));

        /// <summary>A class's leaning to a kind: its own, or any class's where it has none, and what its build adds.</summary>
        public static int LeanOf(eCharacterClass characterClass, PvpActionKind kind, PvpWeights weights, string build = null)
        {
            int lean = weights.ClassBase.TryGetValue(characterClass.ToString(), out Dictionary<string, int> kinds) && kinds.TryGetValue(kind.ToString(), out int own) ? own
                : weights.AnyClass.TryGetValue(kind.ToString(), out int any) ? any : 0;
            return lean + (build != null && weights.BuildLean.TryGetValue(build, out Dictionary<string, int> leans) && leans.TryGetValue(kind.ToString(), out int more) ? more : 0);
        }

        /// <summary>
        /// The sorts of instant debuff, of which an enemy gets one and no second while it lasts, whoever cast it: a caster
        /// with the single one and the double one of a stat (the Light Eldritch has four) does not lay both on the same
        /// enemy. The owner, 2026-12-05: "These should not be spam as they are available". 0 for a spell that is none.
        /// </summary>
        public static int InstantDebuffSort(eSpellType type) => type switch
        {
            eSpellType.StrengthDebuff or eSpellType.ConstitutionDebuff or eSpellType.StrengthConstitutionDebuff or eSpellType.WeaponSkillConstitutionDebuff => 1,
            eSpellType.CombatSpeedDebuff or eSpellType.MeleeDamageDebuff => 2,
            eSpellType.DexterityDebuff or eSpellType.DexterityQuicknessDebuff => 3,
            _ => 0,
        };

        /// <summary>
        /// An instant debuff from a line the build has barely trained is not on its bar: at under half its level it does a
        /// fraction and is resisted about half the time (the Mana Enchanter's of the seventh level, 7% of attack speed: 26 of
        /// 42 resisted in six bot fights, 2026-12-05). The assistant's reading.
        /// </summary>
        public static bool InstantDebuffIsKept(int spellLevel, int casterLevel) => spellLevel * 2 >= casterLevel;

        /// <summary>
        /// Whether a resistance debuff of some kind of damage is worth casting: the caster's own nuke is of it, or two
        /// others of its group nuke with it (a debuff train).
        /// </summary>
        public static bool DebuffServes(bool ownNukeIsOfIt, int othersNukingWithIt) => ownNukeIsOfIt || othersNukingWithIt >= 2;

        /// <summary>
        /// The kinds a build would ever cast: its class's, and those its own leaning adds (<see cref="PvpWeights.BuildLean"/>,
        /// a kind the class has none of, with a leaning above nothing: the Mind Mentalist's mez and cure for mez).
        /// </summary>
        public static IEnumerable<PvpActionKind> KindsFor(eCharacterClass characterClass, PvpWeights weights, string build)
        {
            if (build == null || !weights.BuildLean.TryGetValue(build, out Dictionary<string, int> leans))
                return KindsFor(characterClass, weights);
            weights.ClassBase.TryGetValue(characterClass.ToString(), out Dictionary<string, int> kinds);
            return Enum.GetValues<PvpActionKind>().Where(kind => kinds?.ContainsKey(kind.ToString()) == true ||
                leans.TryGetValue(kind.ToString(), out int lean) && lean > 0);
        }

        /// <summary>
        /// Whether a fighter begins a spell that has a cast time: only while it is held in place and no enemy is
        /// in reach of its weapon. Otherwise the cast costs it a swing (the Valewalker's lifedrain, 2026-12-04).
        /// Waking a groupmate is not meant: the Minstrel's cure mez has a cast time.
        /// </summary>
        public static bool FighterCasts(bool heldInPlace, bool enemyInReach) => heldInPlace && !enemyInReach;

        /// <summary>
        /// Whether a fighter uses its instant haste now (the Valewalker's Kudzu: thirty seconds, every two minutes): in
        /// combat only, the owner, 2026-12-04; so with its target in reach of its weapon, and not while it has it.
        /// </summary>
        public static bool UsesHasteNow(bool fighter, bool targetInReach, bool hasItAlready, bool ready) =>
            fighter && targetInReach && !hasItAlready && ready;

        /// <summary>
        /// Whether a fighter uses its instant area damage around itself now (the Thane's Thunder Roar: 114 damage within
        /// 300, every twenty seconds). The owner, 2026-12-04: it "could help to kill theurgist pets"; in three bot fights
        /// the Thanes never used it. It is worth its power once it strikes two (enemy pets, or enemies that are awake),
        /// and never with a sleeping enemy in it, which it would wake.
        /// </summary>
        public static bool InstantBlastNow(int enemyPetsInIt, int awakeEnemiesInIt, bool sleeperInIt) =>
            !sleeperInIt && enemyPetsInIt + awakeEnemiesInIt >= 2;

        /// <summary>
        /// A point-blank area nuke: direct damage with a cast time, no range and a radius around the caster. It is nobody's
        /// nuke, whatever it does for its cast: its reach is its radius.
        /// </summary>
        public static bool IsPointBlank(bool directDamage, int range, int radius, int castTimeMs) => directDamage && range <= 0 && radius > 0 && castTimeMs > 0;

        /// <summary>How near a sleeping enemy may come to a fighter's aura before it is put out: its radius and this much more.</summary>
        public const int AuraSleeperMargin = 150;

        /// <summary>
        /// Whether a fighter's pulsing aura on the enemies around it is on (the Reaver's Aura of the Inevitable: those within
        /// 350 absorb 15% less, a pulse every ten seconds for 16 power). The owner, 2026-12-04: "you can do the reaver aura.
        /// We can adjust after playing"; in seven bot fights the Reavers had never used any of their three. Put on with an
        /// awake enemy in it and a quarter of its power; kept on while one is within twice its radius (a fighter between two
        /// targets does not pay the eight seconds before it can be cast again) and a tenth of its power is left. Never with
        /// a sleeping enemy near: a pulse that is resisted wakes it.
        /// </summary>
        public static bool AuraOn(bool onAlready, int awakeEnemiesInIt, int awakeEnemiesNearIt, bool sleeperNear, int powerPercent) =>
            !sleeperNear && (onAlready ? awakeEnemiesNearIt > 0 && powerPercent >= 10 : awakeEnemiesInIt > 0 && powerPercent >= 25);

        /// <summary>
        /// How much an enemy near a healer with a trained weapon is work for that weapon, 0 for none: a pet that is
        /// on its group first (one that walks: not a turret, which is where its owner put it, nor a bomber, which is
        /// gone when it arrives), then a caster or healer in the middle of a cast, to interrupt it. Never one that
        /// sleeps (the blow would wake it), a fighter, or anything farther than <paramref name="reach"/>.
        /// </summary>
        public static int StaffWork(bool asleep, int distance, int reach, bool walkingPetOnItsGroup, bool casterOrHealer, bool casting) =>
            asleep || reach <= 0 || distance > reach ? 0 : walkingPetOnItsGroup ? 2 : casterOrHealer && casting ? 1 : 0;

        /// <summary>
        /// What a nuke does for a second of its cast: the measure by which a caster picks among its own. Until 2026-12-05 it
        /// took the one of the highest level, and for the three Hibernian casters of the Light line and the Darkness
        /// Spiritmaster that is the base line's (level 50: 179 in 2.6 seconds, 33 power) and not their specialization's
        /// (level 45: 209 in 2.8 seconds, 29 power; the Spiritmaster's lifedrain, 183 in 2.5): in four bot fights a Light
        /// Mentalist, Enchanter and Eldritch cast Aurora Blast 212 times and their own nuke never.
        /// </summary>
        public static double DamagePerCastSecond(double damage, int castTimeMilliseconds) =>
            castTimeMilliseconds <= 0 ? 0 : Math.Max(0, damage) * 1000 / castTimeMilliseconds;

        /// <summary>
        /// The healers that have a trained weapon and use it with nobody to heal (<see cref="StaffWork"/>): the healing Friar,
        /// and the Warden. The owner, 2026-12-05, of the Warden: "Healer should be consider 2nd healer and use melee to kill
        /// pets on himself or allies when available."
        /// </summary>
        public static bool HealerUsesItsWeapon(eCharacterClass characterClass) => characterClass is eCharacterClass.Friar or eCharacterClass.Warden;

        /// <summary>Whether such a healer also goes at an enemy caster or healer in the middle of a cast: the Friar; the Warden strikes pets only.</summary>
        public static bool HealerInterruptsWithItsWeapon(eCharacterClass characterClass) => characterClass == eCharacterClass.Friar;

        /// <summary>
        /// Whether a fighter's kill target is running from it, for its snare: the target is moving, out of the
        /// fighter's reach and not slowed yet.
        /// </summary>
        public static bool FleesFrom(bool fighter, bool isItsKillTarget, bool targetMoving, int distance, int reach, bool slowed) =>
            fighter && isItsKillTarget && targetMoving && distance > reach && !slowed;

        /// <summary>True for a class that mezzes for its group: one with an area mez among its leanings.</summary>
        public static bool IsController(eCharacterClass characterClass, PvpWeights weights) =>
            weights.ClassBase.TryGetValue(characterClass.ToString(), out Dictionary<string, int> kinds) && kinds.ContainsKey(nameof(PvpActionKind.MezArea));

        /// <summary>Whether a mezzer is able to cast its mez now: not asleep, stunned or silenced, and not being hit.</summary>
        public static bool ControllerCanCast(bool asleep, bool stunned, bool silenced, bool interrupted) => !asleep && !stunned && !silenced && !interrupted;

        /// <summary>False for an option that does nothing: a second nearsight or disease, or nearsight on a fighter.</summary>
        public static bool Useful(PvpOption option) => option.Kind switch
        {
            PvpActionKind.Nearsight => !option.HasEffect && option.Archetype != PvpBuffArchetype.Melee,
            PvpActionKind.Disease => !option.HasEffect,
            // Not on an enemy that is asleep, immune or the one being killed; an area mez must catch somebody.
            PvpActionKind.Mez => !option.HasEffect && !option.IsKill && !option.LeftToTheController,
            PvpActionKind.MezArea => option.Caught > 0 && !option.LeftToTheController,
            PvpActionKind.Stun => !option.HasEffect,
            PvpActionKind.CureMez => option.Mezzed,
            // Worth a turn only while somebody inside it is casting.
            PvpActionKind.Amnesia => option.Caught > 0,
            PvpActionKind.Debuff => option.IsKill && !option.HasEffect,
            PvpActionKind.AreaDamage => option.Caught >= 2,
            // On an enemy healer or caster that is awake and has none; and one the group's mezzer could still put to
            // sleep is left to it, the kill target apart (nobody puts that one to sleep).
            PvpActionKind.DamageOverTime => !option.HasEffect && !option.Mezzed && option.Archetype != PvpBuffArchetype.Melee &&
                                            (option.IsKill || !option.LeftToTheMezzer),
            // An instant debuff is cast from where the caster stands, on an enemy that is awake, with no sleeper in it.
            PvpActionKind.Weaken => !option.HasEffect && !option.Mezzed && option.Short == 0 && option.Wakes == 0 &&
                                    option.Archetype == PvpBuffArchetype.Melee && (option.IsKill || option.Pursuer || option.OnTrained),
            PvpActionKind.Slow => !option.HasEffect && !option.Mezzed && option.Short == 0 && option.Wakes == 0 &&
                                  option.Archetype != PvpBuffArchetype.Melee,
            // On the kill target and nobody else, from where the caster stands.
            PvpActionKind.Sap => option.IsKill && !option.HasEffect && !option.Mezzed && option.Short == 0 && option.Wakes == 0,
            _ => true,
        };

        public static int Score(eCharacterClass characterClass, PvpOption option, PvpWeights weights, string build = null)
        {
            bool soft = option.Archetype != PvpBuffArchetype.Melee;
            weights.ClassBase.TryGetValue(characterClass.ToString(), out Dictionary<string, int> kinds);
            double score = LeanOf(characterClass, option.Kind, weights, build);
            if (option.Kind == PvpActionKind.CureMez)
            {
                // The target is a friend: none of the terms about enemies below apply.
                score += option.Archetype switch { PvpBuffArchetype.Healer => weights.CureMezOnHealer, PvpBuffArchetype.Caster => weights.CureMezOnCaster, _ => 0 };
                score += option.OnController ? weights.CureMezOnController : 0;
                score -= weights.PowerScarcity * option.CostPercent * (100 - option.PowerPercent) / 100.0;
                score -= weights.PerHundredUnitsShort * option.Short / 100.0 - (option.Short > 0 ? weights.NeedsWalk : 0);
                return (int)Math.Round(score);
            }
            switch (option.Kind)
            {
                case PvpActionKind.Nearsight:
                    score += option.Archetype == PvpBuffArchetype.Caster ? weights.NearsightOnCaster : weights.NearsightOnHealer;
                    score += option.OnController ? weights.NearsightOnEnemyController : 0;
                    score += option.OnTrained ? weights.ControlOnTrainer : 0;
                    break;
                case PvpActionKind.Disease:
                    score += option.IsKill ? weights.DiseaseOnKillTarget : 0;
                    score += soft ? 0 : weights.DiseaseOnFighter + (option.Pursuer ? weights.DiseaseOnPursuer : 0);
                    break;
                case PvpActionKind.Debuff:
                    score += option.IsKill ? weights.DebuffOnKillTarget : 0;
                    // (From where it stands only, as every lift of the plan: none of them is a reason to walk after the kill target.)
                    score += option.IsKill && option.ServesTrain && option.Short == 0 ? weights.Plan.DebuffOfTheGroupsOwn : 0;
                    break;
                case PvpActionKind.Damage:
                    score += option.PetOnBackline ? weights.DamageOnPetOnBackline
                        : option.IsKill
                        ? weights.DamageOnKillTarget + weights.DamagePerMissingHealth * (100 - option.HealthPercent)
                        : option.Instant && soft && !option.Interrupted ? weights.InstantDamageOnFreeCaster
                        : option.KillOutOfReach ? weights.DamageOffKillTargetOutOfReach
                        : weights.DamageOffKillTarget;
                    score += option.Rooted && !option.IsKill ? weights.DamageBreaksRoot : 0;
                    // The group's plan (PvpPlanWeights): the kill target under its debuff, and a mezzer that is there for its damage.
                    // Both from where it stands only: with them on a walk too, a Runemaster walked after its kill target in 56 of
                    // 100 turns of an evening of bots (2026-12-11), past a nearsight it could have cast at once.
                    score += option.IsKill && option.UnderItsDebuff && option.Short == 0 ? weights.Plan.DamageUnderItsDebuff : 0;
                    score += option.IsKill && option.CountedOn && option.Short == 0 && option.PowerPercent >= weights.Plan.ControllerKeepsPowerPercent
                        ? weights.Plan.ControllerDamageCountedOn : 0;
                    score += option.Spare ? weights.Plan.SpareControllerDamage : 0;
                    score += option.PowerPercent < weights.LowPowerPercent && !(option.IsKill && weights.DamageOnKillTargetKeptOnLowPower) ? weights.DamageOnLowPower : 0;
                    break;
                case PvpActionKind.Root:
                    score += option.HasEffect ? weights.RootAlreadyOnTarget : 0;
                    // "Already interrupted" is about a root cast to stop a caster. A fighter on the group's
                    // healers is always being hit, and that took a root on it to 46 against a bar of 50.
                    score += option.Interrupted && !option.Pursuer ? weights.RootTargetAlreadyInterrupted : 0;
                    if (option.Pursuer && !option.HasEffect)
                        score += weights.RootOnPursuer + (option.Extending ? weights.RootOnPursuerWhileExtending : 0);
                    if (option.Flees && !option.HasEffect)
                        score += weights.RootOnFleeingKillTarget;
                    break;
                case PvpActionKind.Mez:
                case PvpActionKind.MezArea:
                    score += weights.MezPerEnemyCaught * option.Caught;
                    score += option.Archetype == PvpBuffArchetype.Healer ? weights.MezOnHealer : 0;
                    score += option.CatchesKill ? weights.MezCatchesKillTarget : 0;
                    break;
                case PvpActionKind.Stun:
                    score += option.IsKill ? weights.StunOnKillTarget : 0;
                    score += option.IsKill && kinds != null && kinds.TryGetValue(nameof(PvpActionKind.Damage), out int nukes) && nukes > 0 ? weights.StunBeforeItsNuke : 0;
                    score += option.Pursuer && !option.HasEffect ? weights.StunOnPursuer : 0;
                    break;
                case PvpActionKind.Amnesia:
                    score += weights.AmnesiaPerCastStopped * option.Caught + weights.AmnesiaPerSleeperWoken * option.Wakes;
                    break;
                case PvpActionKind.Pet:
                    score += soft ? weights.PetOnCasterOrHealer : weights.PetOnMelee;
                    break;
                case PvpActionKind.AreaDamage:
                    score += weights.AreaDamagePerPet * option.Caught;
                    break;
                case PvpActionKind.Weaken:
                case PvpActionKind.Slow:
                    score += option.IsKill ? weights.InstantDebuffOnKillTarget : 0;
                    score += option.Pursuer || option.OnTrained ? weights.InstantDebuffOnPursuer : 0;
                    score += option.Kind == PvpActionKind.Slow && soft ? weights.SlowOnCaster : 0;
                    score -= weights.InstantDebuffPerPowerSpent * (100 - option.PowerPercent);
                    break;
                case PvpActionKind.Sap:
                    score += weights.Plan.ConstitutionOnKillTarget;
                    score -= weights.InstantDebuffPerPowerSpent * (100 - option.PowerPercent);
                    break;
            }
            // What is left of its power is for the kill and for its mezzes (PvpWeights.SupportBelowPowerPercent).
            // (Not off a resistance debuff for the group's own kind of damage: PvpPlanWeights.DebuffKeptOnLowPower.)
            if (option.Kind is PvpActionKind.Debuff or PvpActionKind.Disease or PvpActionKind.Amnesia && option.PowerPercent < weights.SupportBelowPowerPercent &&
                !(option.Kind == PvpActionKind.Debuff && option.ServesTrain && weights.Plan.DebuffKeptOnLowPower))
                score += weights.SupportOnLowPower;
            if (option.Kind is PvpActionKind.Mez or PvpActionKind.MezArea or PvpActionKind.Stun)
            {
                score += option.OnController ? weights.ControlOnEnemyController : 0;
                score += option.OnTrained ? weights.ControlOnTrainer : 0;
                if (option.Instant)
                    score += weights.InstantSpent + (option.Casting ? weights.InstantOnCastingTarget : 0);
            }
            if (option.Called && option.Kind is PvpActionKind.Mez or PvpActionKind.MezArea or PvpActionKind.Stun or PvpActionKind.Root or PvpActionKind.Nearsight)
                score += weights.ControlCalledByPlayer;
            score -= weights.PowerScarcity * option.CostPercent * (100 - option.PowerPercent) / 100.0;
            score -= weights.PerHundredUnitsShort * option.Short / 100.0 - (option.Short > 0 ? weights.NeedsWalk : 0);
            if (option.Short > 0)
                score += weights.WalkEndsNearFighter * Math.Min(3, option.WalkDanger) - weights.WalkInsideEdgePerHundred * option.WalkInsideEdge / 100.0;
            if (option.IsAssigned)
                score += weights.OnAssignedTarget;
            // (Not an instant debuff of what a body has: it stops no cast. PvpActionKind.Slow.)
            if (soft && !option.Interrupted && option.Kind is not (PvpActionKind.Weaken or PvpActionKind.Slow or PvpActionKind.Sap))
                score += weights.TargetIsFree + (option.Casting ? weights.InterruptsACast : 0);
            // (Not when every enemy is asleep: then there is nobody else to hit, and the option is not marked. SleepCounts.)
            if (option.Mezzed && !option.IsKill)
                score += weights.TargetMezzed;
            return (int)Math.Round(score);
        }

        /// <summary>
        /// Whether a sleeping target counts against hitting it: not for a spell that puts to
        /// sleep (it is judged by itself), and not when every enemy alive is asleep, where
        /// leaving the sleepers alone is doing nothing (PvpKillTarget.TakesTheNearest).
        /// </summary>
        public static bool SleepCounts(bool targetIsAsleep, bool spellIsAMez, bool everyEnemyIsAsleep) => targetIsAsleep && !spellIsAMez && !everyEnemyIsAsleep;

        /// <summary>
        /// True when an option is worth the turn. What needs a walk is ranked below what does
        /// not (<see cref="PvpWeights.NeedsWalk"/>), but that must not stop a caster walking when
        /// walking is all there is: for the bar, the walk's rank penalty is given back.
        /// </summary>
        public static bool WorthIt(PvpOption option, int score, PvpWeights weights) =>
            score - (option.Short > 0 ? weights.NeedsWalk : 0) >= weights.MinScore;

        /// <summary>The useful options, best first. The caller casts the first one that is <see cref="WorthIt"/>.</summary>
        public static List<(PvpOption Option, int Score)> Rank(eCharacterClass characterClass, IEnumerable<PvpOption> options, PvpWeights weights,
            string build = null) =>
            options.Where(Useful)
                .Select(option => (Option: option, Score: Score(characterClass, option, weights, build)))
                .OrderByDescending(scored => scored.Score)
                .ThenBy(scored => scored.Option.Kind)
                .ThenBy(scored => scored.Option.TargetId)
                .ToList();
    }
}
