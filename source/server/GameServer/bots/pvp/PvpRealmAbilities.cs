using System;
using System.Collections.Generic;
using System.Linq;
using DOL.GS.RealmAbilities;
using Step = DOL.GS.AutonomousBotRealmAbilities.Step;

namespace DOL.GS
{
    /// <summary>
    /// What an 8v8 bot sees when it asks itself whether to press a realm ability. Counted over the
    /// living members of its group within 1,500 units, itself among them.
    /// </summary>
    /// <param name="InFight">An enemy stands within engage range.</param>
    /// <param name="HitInMelee">An enemy fighter that is awake has it as its target, within 500 units.</param>
    /// <param name="Interrupted">It cannot begin a cast because somebody hit it.</param>
    /// <param name="Hurt">Members below <see cref="PvpRealmAbilityWeights.HurtBelow"/>.</param>
    /// <param name="BadlyHurt">Members below <see cref="PvpRealmAbilityWeights.BadlyHurtBelow"/>.</param>
    /// <param name="LowestOther">The health of the lowest member that is not itself; 100 alone.</param>
    /// <param name="MissingHealthOfOthers">Hit points the other members are short of.</param>
    /// <param name="MembersHitInMelee">Members with an enemy fighter on them.</param>
    /// <param name="MembersSlowed">Members rooted or snared that need their legs (PvpRealmAbilities.NeedsItsLegs).</param>
    /// <param name="EnemyCastersOnUs">Enemy casters, awake, whose target is a member.</param>
    /// <param name="Retreating">The group follows a called retreat.</param>
    /// <param name="Order">What the group is doing (push, extend, regroup).</param>
    /// <param name="FightersFromEnemy">How far the group's fighters are from the nearest enemy, the middle one of them; 0 without fighters.</param>
    /// <param name="SoftMembersHitInMelee">Healers and casters of the group with an enemy fighter on them.</param>
    /// <param name="MembersAlive">The living members of the group; 0 when it is not told.</param>
    /// <param name="EnemiesAlive">The living enemies the group reckons with.</param>
    public readonly record struct PvpAbilityView(bool InFight, int Health, bool HitInMelee, bool Interrupted, int Hurt, int BadlyHurt,
        int LowestOther, int MissingHealthOfOthers, int MembersHitInMelee, int MembersSlowed, int EnemyCastersOnUs, bool Retreating,
        PvpBuffArchetype Archetype, PvpOrder Order = PvpOrder.Engage, int FightersFromEnemy = 0, int SoftMembersHitInMelee = 0,
        int MembersAlive = 0, int EnemiesAlive = 0);

    /// <summary>Part of <see cref="PvpWeights"/>: when an active realm ability is worth its fifteen or thirty minutes.</summary>
    public sealed class PvpRealmAbilityWeights
    {
        /// <summary>A member below this is "hurt"; below the second, "badly hurt".</summary>
        public int HurtBelow { get; set; } = 60;
        public int BadlyHurtBelow { get; set; } = 40;

        /// <summary>
        /// An ability for the whole group is used by one member at a time: for this long after
        /// one has used it, no other member of the group uses the same one, and keeps it for
        /// the next time. The owner, 2026-11-24, after a fight in which both Druids of the group
        /// had purged it 2.4 seconds apart: "Only 1 bard should use it, and 2nd should keep it
        /// for another itme. In the same vein, druid should use group purge one at a time".
        /// Group Purge: fifteen seconds (whoever was freed cannot be put to sleep again for a
        /// minute). Speed of Sound: forty (it lasts thirty). The others that are for the whole
        /// group (Battery of Life, Bunker of Faith, Soldier's Barricade, Brilliant Aura,
        /// Ameliorating Melodies): thirty. 0: no turns are taken.
        /// </summary>
        public int GroupPurgeApartSeconds { get; set; } = 15;
        public int SpeedOfSoundApartSeconds { get; set; } = 40;
        public int GroupAbilityApartSeconds { get; set; } = 30;

        /// <summary>Speed of Sound: on a called retreat with the enemy near, or with this many members rooted or snared in a fight.</summary>
        public bool SpeedOfSoundOnRetreat { get; set; } = true;
        /// <summary>On a retreat it needs at least this many of the group alive (0: any), and the enemy within this of its fighters (0: any distance); see <see cref="PvpRealmAbilities.RetreatIsWorthIt"/>.</summary>
        public int SpeedOfSoundRetreatMinAlive { get; set; } = 4;
        public int SpeedOfSoundRetreatEnemyWithin { get; set; } = 1_500;
        public int SpeedOfSoundAtSlowed { get; set; } = 2;
        /// <summary>
        /// A member that is rooted or snared counts for that only when it needs its legs: a fighter
        /// farther than this from the enemy it is on (its target, or else the nearest one), a
        /// healer or caster with an enemy fighter on it. And not on fewer enemies than the group
        /// has members alive, as for getting in. The owner, 2026-11-26, of a fight against one
        /// group won with nobody lost: "Both bard used SoS, at different time, but not sure why".
        /// The first, thirty seconds in, eight against eight: a Druid rooted where it stood and
        /// healed, and one fighter snared 450 units from its target. The second a minute later,
        /// eight against six: two fighters snared on their way to the next target. Each is gone
        /// for thirty minutes. 0: any member that is held counts.
        /// </summary>
        public int SpeedOfSoundHeldFighterBeyond { get; set; } = 350;

        /// <summary>
        /// Speed of Sound to get in: the group pushes and its fighters are still farther than this
        /// from any enemy. And to get away: the group falls back (extend, regroup) with this many of
        /// its healers and casters under an enemy fighter. The owner, 2026-11-19: a group that is
        /// jumped uses it "to reposition or to run through", and a group that is kited uses it to
        /// get in. Until 2026-11-22 a bot used it on a called retreat or with two members held by the
        /// legs, and the owner had "not seen Speed of Sound" from anybody. 0: not for that.
        /// </summary>
        public int SpeedOfSoundToCloseBeyond { get; set; } = 1_200;
        /// <summary>
        /// Not to get in on fewer enemies than the group has members alive: the last of a fight
        /// that is won are walked down. The owner, 2026-11-24, of a fight against one group won
        /// with nobody lost: "There's a bard that used SoS at the end of the that fight. Is there
        /// a reason?" The reason was this rule: the group pushed, its kill target had just died
        /// and its fighters stood 1,200 units from the next of the three enemies left; the
        /// fight before, both Bards had used it one second apart on the last five of forty.
        /// </summary>
        public bool SpeedOfSoundNotToCloseOnFewer { get; set; } = true;
        public int SpeedOfSoundAtSoftMembersJumped { get; set; } = 2;

        /// <summary>Mastery of Concentration, a healer: interrupted, with a member below this.</summary>
        public int ConcentrationHealerAtMemberBelow { get; set; } = 50;
        /// <summary>Mastery of Concentration, a caster: interrupted by a fighter on it, with at least this health left to cast through.</summary>
        public int ConcentrationCasterAtHealthAbove { get; set; } = 40;

        /// <summary>Battery of Life (1,000 hit points for the others): this many hurt, and this much missing.</summary>
        public int BatteryAtHurt { get; set; } = 2;
        public int BatteryAtMissingHealth { get; set; } = 1_000;

        /// <summary>Bunker of Faith and Soldier's Barricade: this many members with a fighter on them, and this many hurt.</summary>
        public int BunkerAtMembersHitInMelee { get; set; } = 2;
        public int BunkerAtHurt { get; set; } = 2;

        /// <summary>Brilliant Aura of Deflection: this many enemy casters on the group, and somebody hurt.</summary>
        public int AuraAtEnemyCasters { get; set; } = 2;

        /// <summary>Ameliorating Melodies (100 a member every 1.5 seconds for 30): this many hurt.</summary>
        public int MelodiesAtHurt { get; set; } = 2;

        /// <summary>Faith Healing (everybody to full): this many badly hurt.</summary>
        public int FaithHealingAtBadlyHurt { get; set; } = 2;

        /// <summary>Avoid Pain and Armor of Faith: a fighter on it and its health below this.</summary>
        public int AvoidPainBelow { get; set; } = 60;
        public int ArmorOfFaithBelow { get; set; } = 75;

        /// <summary>The Empty Mind (resistances for 30 seconds): below this with nobody on it in melee, so the damage is magic.</summary>
        public int EmptyMindBelow { get; set; } = 60;

        /// <summary>Perfect Recovery: a dead member within this, a healer before anybody else.</summary>
        public int PerfectRecoveryRange { get; set; } = 1_500;

        /// <summary>
        /// A fight that is lost. The owner, 2026-12-06: "when a bit is losing (like 3 vs 8) there's no
        /// reason to use active realm abilities or any instant spells." Counted that day in the twelve
        /// recordings of the play install from 2026-12-02 on: of 5,179 active abilities pressed in a
        /// fight, 188 by a group with four or fewer alive against half again its number (Purge 90,
        /// Avoid Pain 33, The Empty Mind 29, Speed of Sound 16), each gone for the next fights; and
        /// 1,513 of 52,637 instants, of which the heals, mezzes, stuns and speed have timers of ten to
        /// twenty minutes on this server.
        /// <para>
        /// Lost is weighed by who is left on each side (bots/pvp/PvpLost.cs), not by a count: the
        /// owner, the same day, of the first build's "half the group or fewer alive against twice
        /// its number": "It's more subtle than this, based on classes remaining vs which classes and
        /// how many." The group then keeps every active realm ability, but Speed of Sound on a
        /// retreat, which is what gets the rest of it away and has its own rule
        /// (<see cref="SpeedOfSoundRetreatMinAlive"/>).
        /// </para>
        /// </summary>
        public bool KeptInALostFight { get; set; } = true;
        /// <summary>
        /// And its instant spells, those with a timer of this many seconds or more (0: every one, as the
        /// owner said it; 60 would keep the ones with a long timer and let the others go on). A song
        /// or a chant is not one of them.
        /// </summary>
        public bool InstantsKeptInALostFight { get; set; } = true;
        public int InstantsKeptFromRecastSeconds { get; set; } = 0;
    }

    /// <summary>
    /// The realm abilities of an 8v8 bot (docs/PVP-8V8-ROADMAP.md, M1.5): what each class buys with its
    /// points, in which order, and when it uses what it has bought.
    ///
    /// Until 2026-11-22 an 8v8 bot bought by the gamebots' rule (one build for each of four kinds of
    /// class) with Purge and Mystic Crystal Lore put first, and of the active abilities it knew Purge,
    /// Group Purge, Ignore Pain, Second Wind, First Aid, Mystic Crystal Lore and Raging Power. The
    /// owner, the same day: "let's finish realm abilities (passive and active)".
    ///
    /// The orders are the assistant's reading of how the classes were built in 1.65, with what the
    /// owner has said (Tireless among the first, Group Purge a Druid's first, a caster's power back
    /// through Mystic Crystal Lore and Raging Power). They are the owner's to correct, class by class.
    /// A step that cannot be paid for yet is passed over and comes first again when the points are
    /// there: the plan is worked out afresh from all the points each time, as if a respec were free.
    /// After its own order a class goes on with the gamebots' build for its kind.
    ///
    /// Bought by no bot, because no bot knows how to use it: the realm abilities that are an area of
    /// damage or control at a place or around the user (Volcanic Pillar, Negative Maelstrom, Rune of
    /// Decimation, Thornweed Field, Ichor of the Deep, Static Tempest, Wrath of the Champion,
    /// Bladedance, Whirling Dervish, Corporeal Disintegration: each breaks the group's own mez), the
    /// melee ones (Trip, Grapple, Battle Yell, the six styles, Rain of Fire, Ice and Annihilation,
    /// Fury of the Gods, Hail of Blows), the pet ones (Juggernaut, Excited Frenzy, Whip of
    /// Encouragement, Severing the Tether), Majestic Will, and Concentration, which resets the quick
    /// cast a bot does not have.
    /// </summary>
    public static class PvpRealmAbilities
    {
        public const string Tireless = "AtlasOF_Tireless", Determination = "AtlasOF_Determination", DeterminationHybrid = "AtlasOF_DeterminationHybrid",
            SpeedOfSound = "AtlasOF_SpeedOfSound", Concentration = "AtlasOF_MasteryOfConcentration", Battery = "AtlasOF_BatteryOfLife",
            Bunker = "AtlasOF_BunkerOfFaith", Barricade = "AtlasOF_SoldiersBarricade", Aura = "AtlasOF_BrilliantAura",
            Melodies = "AtlasOF_AmelioratingMelodies", FaithHealing = "AtlasOF_FaithHealing", PerfectRecovery = "AtlasOF_PerfectRecovery",
            AvoidPain = "AtlasOF_AvoidPain", ArmorOfFaith = "AtlasOF_ArmorOfFaith", EmptyMind = "AtlasOF_EmptyMind";

        private const string Purge = AutonomousBotRealmAbilities.Purge, PurgeReduced = AutonomousBotRealmAbilities.PurgeReduced,
            Mcl = AutonomousBotRealmAbilities.Mcl, RagingPower = AutonomousBotRealmAbilities.RagingPower,
            FirstAid = AutonomousBotRealmAbilities.FirstAid, IgnorePain = AutonomousBotRealmAbilities.IgnorePain,
            IgnorePainTank = AutonomousBotRealmAbilities.IgnorePainTank, AugStr = AutonomousBotRealmAbilities.AugStr,
            AugCon = AutonomousBotRealmAbilities.AugCon, AugDex = AutonomousBotRealmAbilities.AugDex,
            AugAcuity = AutonomousBotRealmAbilities.AugAcuity;

        /// <summary>
        /// The active abilities only an 8v8 bot buys, in the order it looks at them each second: what
        /// frees or saves the group before what helps itself.
        /// </summary>
        public static readonly string[] Actives =
        [
            PvpPurge.GroupPurgeKey, SpeedOfSound, PerfectRecovery, FaithHealing, Battery, Bunker, Barricade, Aura, Melodies,
            Concentration, AvoidPain, ArmorOfFaith, EmptyMind, Mcl, RagingPower,
        ];

        private static Step[] Order(params (string Key, int Level)[] steps) =>
            steps.Select(step => new Step(step.Key.StartsWith("AtlasOF_") ? step.Key : "AtlasOF_" + step.Key, step.Level)).ToArray();

        // <orders> Written by source/tools/pvp_ra_orders.py from docs/DAoC-1.65-8v8-RA-Progressions-v3.md: the owner's lists. Change them
        // there and run the tool; what is between these two marks is written over.
        private static readonly Dictionary<eCharacterClass, Step[]> Orders = new()
        {
            // Druid -- primary healer / group sustain (Regrowth main, Nurture secondary)
            [eCharacterClass.Druid] = Order(("GroupPurge", 1), ("Purge", 1), ("Tireless", 1), ("MCL", 2), ("AugAcuity", 3),
                ("MasteryOfConcentration", 1), ("BatteryOfLife", 1), ("RagingPower", 1), ("WildHealing", 2), ("MasteryOfHealing", 2),
                ("Serenity", 2), ("Toughness", 2), ("WildHealing", 3), ("MasteryOfHealing", 3), ("Serenity", 3), ("Toughness", 3), ("AugCon", 2),
                ("AugDex", 2), ("AugAcuity", 4), ("WildHealing", 4), ("MasteryOfHealing", 4), ("AugCon", 3)),
            // Bard -- control / speed / group sustain
            [eCharacterClass.Bard] = Order(("Purge", 1), ("SpeedOfSound", 1), ("Tireless", 1), ("AmelioratingMelodies", 1), ("MCL", 2),
                ("RagingPower", 1), ("FirstAid", 2), ("AugCon", 2), ("Toughness", 2), ("IgnorePain", 1), ("AugCon", 3), ("AugDex", 2),
                ("Toughness", 3), ("AugDex", 3), ("Toughness", 4), ("AugCon", 4)),
            // Hero -- peel (default)
            [eCharacterClass.Hero] = Order(("Tireless", 1), ("PurgeReduced", 1), ("Determination", 3), ("Determination", 4), ("AugCon", 3),
                ("AvoidPain", 1), ("AugDex", 2), ("Determination", 5), ("AugStr", 2), ("Toughness", 2), ("MasteryOfPain", 2), ("AvoidPain", 2),
                ("AugStr", 3), ("MasteryOfPain", 3), ("AugDex", 3), ("Toughness", 3), ("FirstAid", 2), ("IgnorePainTank", 1), ("AvoidPain", 3),
                ("AugCon", 4)),
            // Blademaster -- assist (two in the group)
            [eCharacterClass.Blademaster] = Order(("Tireless", 1), ("PurgeReduced", 1), ("Determination", 3), ("AugDex", 2), ("MasteryOfPain", 2),
                ("DualistsReflexes", 2), ("Determination", 4), ("AugStr", 2), ("Determination", 5), ("MasteryOfPain", 3), ("AugCon", 2),
                ("Toughness", 2), ("AugCon", 3), ("AugDex", 3), ("Toughness", 3), ("AugStr", 3), ("MasteryOfPain", 4), ("AugCon", 4),
                ("Toughness", 4)),
            // Champion -- hybrid melee / debuff (not in the current roster)
            [eCharacterClass.Champion] = Order(("Tireless", 1), ("Purge", 1), ("DeterminationHybrid", 3), ("AugStr", 2), ("AugDex", 2),
                ("MasteryOfPain", 2), ("AugCon", 3), ("AvoidPain", 1), ("Toughness", 2), ("FirstAid", 2), ("IgnorePain", 1), ("AvoidPain", 2),
                ("AugStr", 3), ("MasteryOfPain", 3), ("AugDex", 3), ("Toughness", 3), ("AvoidPain", 3), ("AugCon", 4)),
            // Warden -- second healer (Regrowth 42, Nurture 45)
            [eCharacterClass.Warden] = Order(("Purge", 1), ("Tireless", 1), ("MCL", 2), ("AugAcuity", 3), ("RagingPower", 1), ("Serenity", 2),
                ("WildHealing", 2), ("MasteryOfHealing", 2), ("Toughness", 2), ("Serenity", 3), ("WildHealing", 3), ("MasteryOfHealing", 3),
                ("Toughness", 3), ("AugCon", 2), ("AugDex", 2), ("AugAcuity", 4), ("WildHealing", 4), ("MasteryOfHealing", 4), ("AugCon", 3)),
            // Eldritch -- nukes, nearsight, snare nuke
            [eCharacterClass.Eldritch] = Order(("Purge", 1), ("Tireless", 1), ("MCL", 2), ("AugAcuity", 3), ("MasteryOfConcentration", 1),
                ("RagingPower", 1), ("MasteryOfMagery", 2), ("WildPower", 2), ("EmptyMind", 1), ("Serenity", 2), ("Toughness", 2),
                ("MasteryOfMagery", 3), ("EmptyMind", 2), ("AugCon", 2), ("AugDex", 2), ("Toughness", 3), ("Serenity", 3), ("WildPower", 3),
                ("AugAcuity", 4), ("WildPower", 4), ("MasteryOfMagery", 4)),
            // Mentalist -- ranged damage / secondary heal (not in the current roster)
            [eCharacterClass.Mentalist] = Order(("Purge", 1), ("Tireless", 1), ("MCL", 2), ("AugAcuity", 3), ("MasteryOfConcentration", 1),
                ("RagingPower", 1), ("MasteryOfMagery", 2), ("WildPower", 2), ("EmptyMind", 1), ("Serenity", 2), ("Toughness", 2),
                ("MasteryOfMagery", 3), ("EmptyMind", 2), ("AugCon", 2), ("AugDex", 2), ("Toughness", 3), ("Serenity", 3), ("WildPower", 3),
                ("AugAcuity", 4), ("WildPower", 4), ("MasteryOfMagery", 4)),
            // Enchanter -- debuff / damage / Brilliant Aura of Deflection
            [eCharacterClass.Enchanter] = Order(("Purge", 1), ("Tireless", 1), ("MCL", 2), ("BrilliantAura", 1), ("AugAcuity", 3),
                ("MasteryOfConcentration", 1), ("RagingPower", 1), ("MasteryOfMagery", 2), ("WildPower", 2), ("EmptyMind", 1), ("Serenity", 2),
                ("Toughness", 2), ("EmptyMind", 2), ("AugCon", 2), ("AugDex", 2), ("Toughness", 3), ("Serenity", 3), ("WildPower", 3),
                ("AugAcuity", 4), ("WildPower", 4), ("MasteryOfMagery", 4)),
            // Animist -- turrets / lifedrain / root
            [eCharacterClass.Animist] = Order(("Purge", 1), ("Tireless", 1), ("MCL", 2), ("AugAcuity", 3), ("MasteryOfConcentration", 1),
                ("RagingPower", 1), ("Serenity", 2), ("MasteryOfMagery", 2), ("WildPower", 2), ("EmptyMind", 1), ("Toughness", 2), ("Serenity", 3),
                ("MasteryOfMagery", 3), ("EmptyMind", 2), ("AugCon", 2), ("AugDex", 2), ("Toughness", 3), ("WildPower", 3), ("AugAcuity", 4),
                ("WildPower", 4), ("MasteryOfMagery", 4)),
            // Valewalker -- assist (scythe)
            [eCharacterClass.Valewalker] = Order(("Tireless", 1), ("Purge", 1), ("DeterminationHybrid", 3), ("AugStr", 2), ("AugDex", 2),
                ("MasteryOfPain", 2), ("FirstAid", 2), ("IgnorePain", 1), ("AugCon", 2), ("Toughness", 2), ("MasteryOfParrying", 2), ("AugStr", 3),
                ("MasteryOfPain", 3), ("AugDex", 3), ("Toughness", 3), ("MCL", 2), ("AugCon", 3), ("MasteryOfPain", 4), ("AugStr", 4),
                ("Toughness", 4)),
            // Cleric -- primary healer (Rejuvenation) / buffer (Enhancement)
            [eCharacterClass.Cleric] = Order(("Purge", 1), ("Tireless", 1), ("MCL", 2), ("AugAcuity", 3), ("MasteryOfConcentration", 1),
                ("BatteryOfLife", 1), ("BunkerOfFaith", 1), ("RagingPower", 1), ("WildHealing", 2), ("MasteryOfHealing", 2), ("Serenity", 2),
                ("Toughness", 2), ("WildHealing", 3), ("MasteryOfHealing", 3), ("Serenity", 3), ("Toughness", 3), ("AugCon", 2), ("AugDex", 2),
                ("AugAcuity", 4), ("WildHealing", 4), ("MasteryOfHealing", 4), ("AugCon", 3)),
            // Minstrel -- speed / cure mez / area mez / shouts
            [eCharacterClass.Minstrel] = Order(("Tireless", 1), ("Purge", 1), ("SpeedOfSound", 1), ("MCL", 2), ("FirstAid", 2), ("AugCon", 2),
                ("AugDex", 2), ("IgnorePain", 1), ("Toughness", 2), ("MasteryOfPain", 2), ("AugCon", 3), ("Toughness", 3), ("MasteryOfPain", 3),
                ("AugDex", 3), ("Toughness", 4), ("AugCon", 4), ("MasteryOfPain", 4)),
            // Paladin -- peel (shield)
            [eCharacterClass.Paladin] = Order(("Tireless", 1), ("Purge", 1), ("DeterminationHybrid", 3), ("FaithHealing", 1), ("AugCon", 3),
                ("AvoidPain", 1), ("AugStr", 2), ("Toughness", 2), ("FirstAid", 2), ("IgnorePain", 1), ("AvoidPain", 2), ("AugStr", 3),
                ("AugDex", 2), ("Toughness", 3), ("AvoidPain", 3), ("AugCon", 4), ("AugStr", 4), ("Toughness", 4)),
            // Armsman -- assist (polearm on the kill target, shield out only to Slam)
            [eCharacterClass.Armsman] = Order(("Tireless", 1), ("PurgeReduced", 1), ("Determination", 3), ("SoldiersBarricade", 1), ("AugStr", 2),
                ("AugDex", 2), ("MasteryOfPain", 2), ("Determination", 4), ("AugCon", 3), ("AvoidPain", 1), ("Determination", 5), ("Toughness", 2),
                ("FirstAid", 2), ("IgnorePainTank", 1), ("AvoidPain", 2), ("AugStr", 3), ("AugDex", 3), ("Toughness", 3), ("MasteryOfPain", 3),
                ("AvoidPain", 3)),
            // Mercenary -- assist (not in the current roster)
            [eCharacterClass.Mercenary] = Order(("Tireless", 1), ("PurgeReduced", 1), ("Determination", 3), ("AugDex", 2), ("MasteryOfPain", 2),
                ("DualistsReflexes", 2), ("Determination", 4), ("AugStr", 2), ("Determination", 5), ("MasteryOfPain", 3), ("AugCon", 2),
                ("Toughness", 2), ("FirstAid", 2), ("IgnorePainTank", 1), ("AugCon", 3), ("AugDex", 3), ("Toughness", 3), ("AugStr", 3),
                ("MasteryOfPain", 4), ("AugCon", 4), ("Toughness", 4)),
            // Sorcerer -- main crowd control
            [eCharacterClass.Sorcerer] = Order(("Purge", 1), ("Tireless", 1), ("AugAcuity", 3), ("MasteryOfConcentration", 1), ("MCL", 2),
                ("RagingPower", 1), ("EmptyMind", 2), ("Serenity", 2), ("Toughness", 2), ("EmptyMind", 3), ("AugCon", 2), ("AugDex", 2),
                ("Toughness", 3), ("Serenity", 3), ("AugAcuity", 4), ("AugCon", 3), ("AugDex", 3), ("Toughness", 4)),
            // Theurgist -- interrupts / pets
            [eCharacterClass.Theurgist] = Order(("Purge", 1), ("Tireless", 1), ("AugAcuity", 3), ("MasteryOfConcentration", 1), ("MCL", 2),
                ("RagingPower", 1), ("EmptyMind", 2), ("Serenity", 2), ("Toughness", 2), ("EmptyMind", 3), ("AugCon", 2), ("AugDex", 2),
                ("Toughness", 3), ("Serenity", 3), ("AugAcuity", 4), ("AugCon", 3), ("AugDex", 3), ("Toughness", 4)),
            // Cabalist -- debuff / disease / lifedrain
            [eCharacterClass.Cabalist] = Order(("Purge", 1), ("Tireless", 1), ("MCL", 2), ("AugAcuity", 3), ("MasteryOfConcentration", 1),
                ("RagingPower", 1), ("EmptyMind", 1), ("MasteryOfMagery", 2), ("WildPower", 2), ("Serenity", 2), ("Toughness", 2),
                ("MasteryOfMagery", 3), ("EmptyMind", 2), ("AugCon", 2), ("AugDex", 2), ("Toughness", 3), ("Serenity", 3), ("WildPower", 3),
                ("AugAcuity", 4), ("WildPower", 4), ("MasteryOfMagery", 4)),
            // Wizard -- ranged damage (not in the current roster)
            [eCharacterClass.Wizard] = Order(("Purge", 1), ("Tireless", 1), ("MCL", 2), ("AugAcuity", 3), ("MasteryOfConcentration", 1),
                ("RagingPower", 1), ("MasteryOfMagery", 2), ("WildPower", 2), ("EmptyMind", 1), ("Serenity", 2), ("Toughness", 2),
                ("MasteryOfMagery", 3), ("EmptyMind", 2), ("AugCon", 2), ("AugDex", 2), ("Toughness", 3), ("Serenity", 3), ("WildPower", 3),
                ("AugAcuity", 4), ("WildPower", 4), ("MasteryOfMagery", 4)),
            // Friar -- staff fighter / secondary heal
            [eCharacterClass.Friar] = Order(("Purge", 1), ("Tireless", 1), ("MCL", 2), ("FirstAid", 2), ("IgnorePain", 1), ("AugCon", 3),
                ("ArmorOfFaith", 1), ("AugDex", 2), ("MasteryOfPain", 2), ("AugAcuity", 2), ("MasteryOfHealing", 2), ("RagingPower", 1),
                ("Toughness", 2), ("MasteryOfParrying", 2), ("ArmorOfFaith", 2), ("AugDex", 3), ("MasteryOfPain", 3), ("Toughness", 3),
                ("Serenity", 2), ("MasteryOfHealing", 3), ("AugCon", 4)),
            // Necromancer -- servant: lifedrain / power drain / debuffs
            [eCharacterClass.Necromancer] = Order(("Purge", 1), ("Tireless", 1), ("MCL", 2), ("RagingPower", 1), ("AugAcuity", 2), ("Serenity", 2),
                ("WildPower", 2), ("WildMinion", 2), ("MasteryOfMagery", 2), ("AugAcuity", 3), ("Serenity", 3), ("WildPower", 3), ("WildMinion", 3),
                ("Toughness", 2), ("AugCon", 2), ("MasteryOfMagery", 3), ("Toughness", 3), ("AugAcuity", 4), ("WildPower", 4),
                ("MasteryOfMagery", 4)),
            // Reaver -- assist (flexible and shield) / instant drains
            [eCharacterClass.Reaver] = Order(("Tireless", 1), ("Purge", 1), ("DeterminationHybrid", 3), ("AugStr", 2), ("AugDex", 2),
                ("MasteryOfPain", 2), ("AugCon", 3), ("ArmorOfFaith", 1), ("Toughness", 2), ("FirstAid", 2), ("IgnorePain", 1), ("AugAcuity", 2),
                ("Serenity", 2), ("MasteryOfBlocking", 2), ("AugStr", 3), ("MasteryOfPain", 3), ("AugDex", 3), ("Toughness", 3), ("ArmorOfFaith", 2),
                ("AugCon", 4)),
            // Healer -- main healer (Mending) / control-leaning (Pacification)
            [eCharacterClass.Healer] = Order(("Purge", 1), ("Tireless", 1), ("MCL", 2), ("PerfectRecovery", 1), ("AugAcuity", 3),
                ("MasteryOfConcentration", 1), ("BatteryOfLife", 1), ("RagingPower", 1), ("WildHealing", 2), ("MasteryOfHealing", 2),
                ("Serenity", 2), ("Toughness", 2), ("WildHealing", 3), ("MasteryOfHealing", 3), ("Serenity", 3), ("Toughness", 3), ("AugCon", 2),
                ("AugDex", 2), ("AugAcuity", 4), ("WildHealing", 4), ("MasteryOfHealing", 4), ("AugCon", 3)),
            // Shaman -- buffer / disease / secondary heal
            [eCharacterClass.Shaman] = Order(("Purge", 1), ("Tireless", 1), ("MCL", 2), ("AugAcuity", 3), ("MasteryOfConcentration", 1),
                ("RagingPower", 1), ("FirstAid", 2), ("IgnorePain", 1), ("WildHealing", 2), ("MasteryOfHealing", 2), ("Serenity", 2),
                ("Toughness", 2), ("WildHealing", 3), ("MasteryOfHealing", 3), ("Serenity", 3), ("Toughness", 3), ("AugCon", 2), ("AugDex", 2),
                ("AugAcuity", 4), ("WildHealing", 4), ("MasteryOfHealing", 4), ("AugCon", 3)),
            // Skald -- speed / shouts / mez / melee
            [eCharacterClass.Skald] = Order(("Tireless", 1), ("Purge", 1), ("SpeedOfSound", 1), ("AugDex", 2), ("AugStr", 2), ("MasteryOfPain", 2),
                ("AugCon", 2), ("Toughness", 2), ("FirstAid", 2), ("IgnorePain", 1), ("AugStr", 3), ("AugDex", 3), ("AugCon", 3),
                ("MasteryOfPain", 3), ("Toughness", 3), ("Toughness", 4), ("AugCon", 4), ("MasteryOfPain", 4), ("AugStr", 4)),
            // Warrior -- peel (hammer and shield)
            [eCharacterClass.Warrior] = Order(("Tireless", 1), ("PurgeReduced", 1), ("Determination", 3), ("Determination", 4), ("AugCon", 3),
                ("AvoidPain", 1), ("AugDex", 2), ("Determination", 5), ("AugStr", 2), ("MasteryOfPain", 2), ("Toughness", 2), ("FirstAid", 2),
                ("IgnorePainTank", 1), ("AvoidPain", 2), ("AugStr", 3), ("MasteryOfPain", 3), ("AugDex", 3), ("Toughness", 3), ("AvoidPain", 3),
                ("AugCon", 4)),
            // Berserker -- assist
            [eCharacterClass.Berserker] = Order(("Tireless", 1), ("PurgeReduced", 1), ("Determination", 3), ("AugDex", 2), ("MasteryOfPain", 2),
                ("DualistsReflexes", 2), ("Determination", 4), ("AugStr", 2), ("Determination", 5), ("MasteryOfPain", 3), ("AugCon", 2),
                ("Toughness", 2), ("FirstAid", 2), ("IgnorePainTank", 1), ("AugCon", 3), ("AugDex", 3), ("Toughness", 3), ("AugStr", 3),
                ("MasteryOfPain", 4), ("AugCon", 4), ("Toughness", 4)),
            // Savage -- assist
            [eCharacterClass.Savage] = Order(("Tireless", 1), ("PurgeReduced", 1), ("Determination", 3), ("AugDex", 2), ("MasteryOfPain", 2),
                ("DualistsReflexes", 2), ("Determination", 4), ("AugStr", 2), ("Determination", 5), ("MasteryOfPain", 3), ("AugCon", 2),
                ("Toughness", 2), ("FirstAid", 2), ("IgnorePainTank", 1), ("AugCon", 3), ("AugDex", 3), ("Toughness", 3), ("AugStr", 3),
                ("MasteryOfPain", 4), ("AugCon", 4), ("Toughness", 4)),
            // Runemaster -- nukes / nearsight / area damage
            [eCharacterClass.Runemaster] = Order(("Purge", 1), ("Tireless", 1), ("MCL", 2), ("AugAcuity", 3), ("MasteryOfConcentration", 1),
                ("RagingPower", 1), ("EmptyMind", 1), ("MasteryOfMagery", 2), ("WildPower", 2), ("Serenity", 2), ("Toughness", 2),
                ("MasteryOfMagery", 3), ("EmptyMind", 2), ("AugCon", 2), ("AugDex", 2), ("Toughness", 3), ("Serenity", 3), ("WildPower", 3),
                ("AugAcuity", 4), ("WildPower", 4), ("MasteryOfMagery", 4)),
            // Spiritmaster -- utility / debuff / pets (not in the current roster)
            [eCharacterClass.Spiritmaster] = Order(("Purge", 1), ("Tireless", 1), ("MCL", 2), ("AugAcuity", 3), ("MasteryOfConcentration", 1),
                ("RagingPower", 1), ("EmptyMind", 1), ("MasteryOfMagery", 2), ("WildPower", 2), ("Serenity", 2), ("Toughness", 2),
                ("MasteryOfMagery", 3), ("EmptyMind", 2), ("AugCon", 2), ("AugDex", 2), ("Toughness", 3), ("Serenity", 3), ("WildPower", 3),
                ("AugAcuity", 4), ("WildPower", 4), ("MasteryOfMagery", 4)),
            // Thane -- assist (shield) / instant and cast lightning
            [eCharacterClass.Thane] = Order(("Tireless", 1), ("Purge", 1), ("DeterminationHybrid", 3), ("MCL", 2), ("AugStr", 2), ("AugDex", 2),
                ("MasteryOfPain", 2), ("AugAcuity", 2), ("Serenity", 2), ("AugCon", 3), ("ArmorOfFaith", 1), ("Toughness", 2), ("FirstAid", 2),
                ("IgnorePain", 1), ("AugStr", 3), ("MasteryOfPain", 3), ("AugDex", 3), ("Toughness", 3), ("MasteryOfBlocking", 2),
                ("ArmorOfFaith", 2)),
            // Bonedancer -- pets / lifedrain (the Spiritmaster's order)
            [eCharacterClass.Bonedancer] = Order(("Purge", 1), ("Tireless", 1), ("MCL", 2), ("AugAcuity", 3), ("MasteryOfConcentration", 1),
                ("RagingPower", 1), ("EmptyMind", 1), ("MasteryOfMagery", 2), ("WildPower", 2), ("Serenity", 2), ("Toughness", 2),
                ("MasteryOfMagery", 3), ("EmptyMind", 2), ("AugCon", 2), ("AugDex", 2), ("Toughness", 3), ("Serenity", 3), ("WildPower", 3),
                ("AugAcuity", 4), ("WildPower", 4), ("MasteryOfMagery", 4)),
        };
        // </orders>

        /// <summary>What a class buys first; a class without an order keeps the one every 8v8 bot had.</summary>
        public static IReadOnlyList<Step> OrderOf(int classId)
        {
            return Orders.TryGetValue((eCharacterClass)classId, out Step[] order) ? order : AutonomousBotRealmAbilities.PvpFirst;
        }

        /// <summary>How long after one member has used an ability for the whole group the others keep theirs (PvpRealmAbilityWeights.GroupPurgeApartSeconds); 0 for an ability of one's own.</summary>
        public static int KeptApartSeconds(string key, PvpRealmAbilityWeights weights) => key switch
        {
            PvpPurge.GroupPurgeKey => weights.GroupPurgeApartSeconds,
            SpeedOfSound => weights.SpeedOfSoundApartSeconds,
            Battery or Bunker or Barricade or Aura or Melodies => weights.GroupAbilityApartSeconds,
            _ => 0,
        };

        /// <summary>Whether somebody else of the group has just used that ability, so that this member keeps its own.</summary>
        public static bool TakenBySomebodyElse(bool usedByThisMember, long now, long lastUsed, int apartSeconds) =>
            apartSeconds > 0 && !usedByThisMember && lastUsed > 0 && now - lastUsed < apartSeconds * 1_000L;

        /// <summary>True for the abilities <see cref="Wanted(PvpAbilityView, string, PvpRealmAbilityWeights)"/> decides.</summary>
        public static bool Decides(string key) => key is SpeedOfSound or Concentration or Battery or Bunker or Barricade or Aura or Melodies or
            FaithHealing or PerfectRecovery or AvoidPain or ArmorOfFaith or EmptyMind;

        /// <summary>
        /// True when the ability is worth pressing now. Nothing is pressed outside a fight: each of
        /// these is gone for fifteen or thirty minutes, and outside a fight heals, songs and time do
        /// the same. Perfect Recovery is not decided here: it needs somebody dead (<see cref="Recovers"/>).
        /// </summary>
        public static bool Wanted(PvpAbilityView view, string key, PvpRealmAbilityWeights weights)
        {
            if (!view.InFight)
                return false;
            return key switch
            {
                SpeedOfSound => weights.SpeedOfSoundOnRetreat && view.Retreating && RetreatIsWorthIt(view, weights) ||
                                weights.SpeedOfSoundAtSlowed > 0 && view.MembersSlowed >= weights.SpeedOfSoundAtSlowed && !OnFewer(view, weights) ||
                                weights.SpeedOfSoundToCloseBeyond > 0 && view.Order == PvpOrder.Push &&
                                view.FightersFromEnemy > weights.SpeedOfSoundToCloseBeyond && !OnFewer(view, weights) ||
                                weights.SpeedOfSoundAtSoftMembersJumped > 0 && view.Order is PvpOrder.Extend or PvpOrder.Regroup &&
                                view.SoftMembersHitInMelee >= weights.SpeedOfSoundAtSoftMembersJumped,
                Concentration => view.Interrupted && (view.Archetype == PvpBuffArchetype.Healer
                    ? view.LowestOther < weights.ConcentrationHealerAtMemberBelow
                    : view.Archetype == PvpBuffArchetype.Caster && view.HitInMelee && view.Health > weights.ConcentrationCasterAtHealthAbove),
                Battery => view.Hurt >= weights.BatteryAtHurt && view.MissingHealthOfOthers >= weights.BatteryAtMissingHealth,
                Bunker or Barricade => view.MembersHitInMelee >= weights.BunkerAtMembersHitInMelee && view.Hurt >= weights.BunkerAtHurt,
                Aura => view.EnemyCastersOnUs >= weights.AuraAtEnemyCasters && view.Hurt >= 1,
                Melodies => view.Hurt >= weights.MelodiesAtHurt,
                FaithHealing => view.BadlyHurt >= weights.FaithHealingAtBadlyHurt,
                AvoidPain => view.HitInMelee && view.Health < weights.AvoidPainBelow,
                ArmorOfFaith => view.HitInMelee && view.Health < weights.ArmorOfFaithBelow,
                EmptyMind => !view.HitInMelee && view.Health < weights.EmptyMindBelow,
                _ => false,
            };
        }

        /// <summary>
        /// Whether a retreat (called, or a group that breaks off) is worth Speed of Sound's thirty minutes: there is a group to
        /// save (<see cref="PvpRealmAbilityWeights.SpeedOfSoundRetreatMinAlive"/>) and the enemy is on it, not already out of reach
        /// (<see cref="PvpRealmAbilityWeights.SpeedOfSoundRetreatEnemyWithin"/>, by the fighters' distance to the nearest enemy).
        /// The owner, 2026-11-30, of a won fight: the last two of the enemy, a healer and a Skald, and the Skald used it for the healer.
        /// Not told (0 alive): as before.
        /// </summary>
        public static bool RetreatIsWorthIt(PvpAbilityView view, PvpRealmAbilityWeights weights) =>
            view.MembersAlive == 0 || view.MembersAlive >= weights.SpeedOfSoundRetreatMinAlive &&
            (weights.SpeedOfSoundRetreatEnemyWithin <= 0 || view.FightersFromEnemy <= weights.SpeedOfSoundRetreatEnemyWithin);

        /// <summary>The group fights fewer enemies than it has members alive: Speed of Sound is not for that (PvpRealmAbilityWeights.SpeedOfSoundNotToCloseOnFewer).</summary>
        private static bool OnFewer(PvpAbilityView view, PvpRealmAbilityWeights weights) =>
            weights.SpeedOfSoundNotToCloseOnFewer && view.MembersAlive > 0 && view.EnemiesAlive < view.MembersAlive;

        /// <summary>
        /// Whether a member that is rooted or snared needs its legs (PvpRealmAbilityWeights.SpeedOfSoundHeldFighterBeyond):
        /// a fighter that is not on its enemy, a healer or caster with an enemy fighter on it.
        /// </summary>
        public static bool NeedsItsLegs(bool held, bool isFighter, int fromItsEnemy, bool fighterOnIt, PvpRealmAbilityWeights weights) =>
            held && (weights.SpeedOfSoundHeldFighterBeyond <= 0 || (isFighter ? fromItsEnemy > weights.SpeedOfSoundHeldFighterBeyond : fighterOnIt));

        /// <summary>Whom Perfect Recovery raises: the nearest dead healer in reach, or else the nearest dead member; nobody outside a fight.</summary>
        public static T Recovers<T>(bool inFight, IEnumerable<(T Member, bool IsHealer, int Distance)> dead, int range) where T : class =>
            !inFight ? null : dead.Where(one => one.Distance <= range).OrderBy(one => one.IsHealer ? 0 : 1).ThenBy(one => one.Distance)
                .Select(one => one.Member).FirstOrDefault();

        /// <summary>Whether an active ability is kept for the next fight (<see cref="PvpRealmAbilityWeights.KeptInALostFight"/>).</summary>
        public static bool KeptForTheNextFight(string key, bool lost, bool retreating, PvpRealmAbilityWeights weights) =>
            weights.KeptInALostFight && lost && !(key == SpeedOfSound && retreating);

        /// <summary>Whether an instant spell is kept for the next fight (<see cref="PvpRealmAbilityWeights.InstantsKeptInALostFight"/>).</summary>
        public static bool InstantKept(bool lost, int recastMilliseconds, PvpRealmAbilityWeights weights) =>
            weights.InstantsKeptInALostFight && lost && recastMilliseconds >= weights.InstantsKeptFromRecastSeconds * 1_000;

        /// <summary>The fight of this bot's group is lost, as its squad weighed it this second (PvpSquad.Lost, bots/pvp/PvpLost.cs).</summary>
        public static bool FightIsLost(GameBot bot) => (bot?.Brain as AI.Brain.BotBrain)?.PvpSquad?.Lost == true;

        /// <summary>True when this 8v8 bot keeps the ability for the next fight: its group has lost this one.</summary>
        public static bool KeptForTheNextFight(GameBot bot, string key)
        {
            PvpRealmAbilityWeights weights = PvpWeights.Of(bot).Abilities;
            if (!weights.KeptInALostFight)
                return false;
            bool retreating = (bot.Brain as AI.Brain.BotBrain)?.PvpSquad is { } runs && (runs.RetreatsTo != null || runs.Leaving);
            return KeptForTheNextFight(key, FightIsLost(bot), retreating, weights);
        }

        /// <summary>True when this 8v8 bot keeps the instant spell for the next fight.</summary>
        public static bool InstantKept(GameBot bot, Spell spell)
        {
            PvpRealmAbilityWeights weights = PvpWeights.Of(bot).Abilities;
            return weights.InstantsKeptInALostFight && spell.RecastDelay >= weights.InstantsKeptFromRecastSeconds * 1_000 &&
                   InstantKept(FightIsLost(bot), spell.RecastDelay, weights);
        }

        private const int Reach = 1_500;

        private static bool Awake(GameLiving living) => living.IsAlive && !living.IsMezzed && !living.IsStunned;

        private static bool FighterOn(IReadOnlyList<GameLiving> enemies, GameLiving member) => enemies.Any(enemy =>
            Awake(enemy) && enemy.TargetObject == member && PvpMember.ArchetypeOf(enemy) == PvpBuffArchetype.Melee && enemy.IsWithinRadius(member, 500));

        private static bool Held(GameLiving member) =>
            member.effectListComponent.ContainsEffectForEffectType(eEffect.MovementSpeedDebuff) ||
            member.effectListComponent.ContainsEffectForEffectType(eEffect.Snare);

        // How far a member is from the enemy it is on: its target when that is a living enemy, or else the nearest one; 0 without any.
        private static int FromItsEnemy(IReadOnlyList<GameLiving> enemies, GameLiving member) =>
            member.TargetObject is GameLiving { IsAlive: true } aim && enemies.Contains(aim)
                ? (int)member.GetDistanceTo(aim)
                : enemies.Where(enemy => enemy.IsAlive).Select(enemy => (int)member.GetDistanceTo(enemy)).DefaultIfEmpty(0).Min();

        private static IReadOnlyList<GameLiving> EnemiesOf(GameBot bot) => (bot.Brain as AI.Brain.BotBrain)?.PvpEnemies;

        private static bool InFight(GameBot bot, IReadOnlyList<GameLiving> enemies) =>
            enemies != null && enemies.Any(enemy => enemy.IsAlive && bot.IsWithinRadius(enemy, PvpScrim.EngageRange));

        public static PvpAbilityView View(GameBot bot)
        {
            IReadOnlyList<GameLiving> enemies = EnemiesOf(bot);
            PvpRealmAbilityWeights weights = PvpWeights.Of(bot).Abilities;
            List<GameLiving> members = AtlasRAHelpers.GroupInReach(bot, Reach);
            List<GameLiving> others = members.Where(member => member != bot).ToList();
            bool inFight = InFight(bot, enemies);
            enemies ??= [];
            return new PvpAbilityView(inFight, bot.HealthPercent, FighterOn(enemies, bot), bot.IsBeingInterruptedByOther,
                members.Count(member => member.HealthPercent < weights.HurtBelow),
                members.Count(member => member.HealthPercent < weights.BadlyHurtBelow),
                others.Select(member => (int)member.HealthPercent).DefaultIfEmpty(100).Min(),
                others.Sum(member => member.MaxHealth - member.Health),
                members.Count(member => FighterOn(enemies, member)),
                members.Count(member => NeedsItsLegs(Held(member), PvpMember.IsFighter(member), FromItsEnemy(enemies, member),
                    FighterOn(enemies, member), weights)),
                enemies.Count(enemy => Awake(enemy) && PvpMember.ArchetypeOf(enemy) == PvpBuffArchetype.Caster &&
                                       enemy.TargetObject is GameLiving aim && members.Contains(aim)),
                (bot.Brain as AI.Brain.BotBrain)?.PvpSquad is { } runs && (runs.RetreatsTo != null || runs.Leaving),
                PvpMember.ArchetypeOf(bot),
                (bot.Brain as AI.Brain.BotBrain)?.PvpSquad?.Order ?? PvpOrder.Engage,
                Middle(members.Where(PvpMember.IsFighter).Select(fighter => enemies.Where(enemy => enemy.IsAlive)
                    .Select(enemy => (int)fighter.GetDistanceTo(enemy)).DefaultIfEmpty(0).Min()).ToList()),
                members.Count(member => !PvpMember.IsFighter(member) && FighterOn(enemies, member)),
                bot.Group?.GetMembersInTheGroup().Count(member => member.IsAlive) ?? 1,
                enemies.Count(enemy => enemy.IsAlive));
        }

        private static int Middle(List<int> values)
        {
            if (values.Count == 0)
                return 0;
            values.Sort();
            return values[values.Count / 2];
        }

        /// <summary>The dead member this bot's Perfect Recovery would raise now; null when there is none.</summary>
        public static GameLiving Recovers(GameBot bot)
        {
            if (bot.Group == null || bot.IsCasting)
                return null;
            return Recovers(InFight(bot, EnemiesOf(bot)),
                bot.Group.GetMembersInTheGroup()
                    .Where(member => member != bot && !member.IsAlive && member.ObjectState == GameObject.eObjectState.Active &&
                                     member.CurrentRegionID == bot.CurrentRegionID &&
                                     member.TempProperties.GetProperty<GameLiving>("RESURRECT_CASTER") == null)
                    .Select(member => (member, PvpMember.RoleOf(member) == PvpRole.Heal, (int)bot.GetDistanceTo(member))),
                // Its reach as it is now: in six matches of 2026-11-22 a nearsighted Healer tried a body at 1,058 units
                // every second for twelve seconds, and the game refused each one.
                Math.Min(PvpWeights.Of(bot).Abilities.PerfectRecoveryRange, (int)(1_500 * bot.GetModified(eProperty.SpellRange) * 0.01)));
        }

        /// <summary>True when this 8v8 bot should press the ability now.</summary>
        public static bool Wanted(GameBot bot, string key)
        {
            // Asleep or stunned it can press none of them, and its Purge must have the turn.
            if (bot.IsMezzed || bot.IsStunned)
                return false;
            bool wanted = key == PerfectRecovery ? Recovers(bot) != null : Wanted(View(bot), key, PvpWeights.Of(bot).Abilities);
            if (wanted)
                PvpRecorder.Decision(bot, new { kind = "RealmAbility", spell = key.Replace("AtlasOF_", string.Empty) }, [], null);
            return wanted;
        }

        /// <summary>
        /// Presses the ability. Perfect Recovery is a spell on a target: the bot takes the dead member
        /// as its target for the cast and has its own back afterwards.
        /// </summary>
        public static void Use(GameBot bot, TimedRealmAbility ability)
        {
            if (ability.KeyName != PerfectRecovery)
            {
                ability.Execute(bot);
                return;
            }
            if (Recovers(bot) is not { } dead)
                return;
            GameObject before = bot.TargetObject;
            bot.TargetObject = dead;
            ability.Execute(bot);
            bot.TargetObject = before;
        }
    }
}
