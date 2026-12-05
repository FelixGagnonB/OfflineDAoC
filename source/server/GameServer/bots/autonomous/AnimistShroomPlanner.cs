using System;

namespace DOL.GS
{
    /// <summary>What a temporary (fire-and-forget) shroom does, read from its payload spell.</summary>
    public enum AnimistShroomKind
    {
        Unknown,
        Damage,      // Forest's Advocate ... Forest's Core: single-target nukes.
        ResistVent,  // Vent of Elemental / Physical ...: area resist buffs.
        Ablative,    // Ligneous Sheath ... Seal: ablative armor buff (Verdant).
        MeleeDebuff, // Spore / Sporespawn: area melee damage debuff (Creeping).
        Snare        // Tangler: snare (Arboreal).
    }

    /// <summary>What the permanent (main) shroom does.</summary>
    public enum AnimistMainKind
    {
        None,
        Damage, // Forest's ... (Arboreal) and Grove's ... (Creeping)
        Taunt   // Battle Messenger ... War Herald (Verdant)
    }

    public enum AnimistShroomAction
    {
        None,
        SummonMain,
        HealMain,
        PlantDamage,
        PlantVent,
        PlantAblative,
        TurretBurst,
        PlantSpore
    }

    /// <summary>
    /// The Animist bot's shroom priorities, kept free of world state so every
    /// case is unit tested. Gamebots and /spawn companions use the same rules.
    /// Follows period play: the main shroom and a damage shroom open the fight,
    /// the resist vents are kept up (never counted against damage shrooms),
    /// then damage shrooms are added only while the fight still needs them.
    /// </summary>
    public static class AnimistShroomPlanner
    {
        /// <summary>Power kept back for re-summoning the main shroom or healing it.</summary>
        public const double PowerReserveFraction = 0.20;
        /// <summary>A vent with less time than this left is replaced.</summary>
        public const long BuffRefreshMilliseconds = 15_000;
        /// <summary>Main shroom health below which a heal bomber is sent to it.</summary>
        public const int HealMainBelowPercent = 55;
        /// <summary>Roughly how many hits one damage shroom lands in a typical fight.</summary>
        public const int ExpectedHitsPerShroom = 6;
        /// <summary>Damage shrooms in a crowded camp, where each one can wake nearby monsters.</summary>
        public const int CrowdedCampDamageCap = 2;

        public readonly record struct Situation(
            bool HasMain,
            bool CanSummonMain,
            int MainHealthPercent,
            bool CanHealMain,
            bool TargetDying,
            bool FightWorthBuffing,
            int DamageShroomsNearFight,
            int DesiredDamageShrooms,
            bool CanPlantDamage,
            bool VentNeeded,
            bool AblativeNeeded,
            bool BurstReady,
            bool SporeNeeded);

        public static AnimistShroomAction Next(in Situation s)
        {
            if (!s.HasMain)
                return s.CanSummonMain ? AnimistShroomAction.SummonMain : NextWithoutMain(s);
            if (s.MainHealthPercent < HealMainBelowPercent && s.CanHealMain)
                return AnimistShroomAction.HealMain;
            return NextWithoutMain(s);
        }

        private static AnimistShroomAction NextWithoutMain(in Situation s)
        {
            if (s.TargetDying)
                return AnimistShroomAction.None;
            // One damage shroom first so damage starts at once, then support.
            if (s.DamageShroomsNearFight == 0 && s.CanPlantDamage)
                return AnimistShroomAction.PlantDamage;
            if (s.FightWorthBuffing && s.VentNeeded)
                return AnimistShroomAction.PlantVent;
            if (s.AblativeNeeded)
                return AnimistShroomAction.PlantAblative;
            if (s.BurstReady)
                return AnimistShroomAction.TurretBurst;
            if (s.SporeNeeded)
                return AnimistShroomAction.PlantSpore;
            if (s.DamageShroomsNearFight < s.DesiredDamageShrooms && s.CanPlantDamage)
                return AnimistShroomAction.PlantDamage;
            return AnimistShroomAction.None;
        }

        public static AnimistShroomKind ClassifyPayload(Spell payload)
        {
            if (payload == null)
                return AnimistShroomKind.Unknown;
            return payload.SpellType switch
            {
                eSpellType.DirectDamage or eSpellType.DirectDamageNoVariance or eSpellType.Bolt or
                    eSpellType.Lifedrain when payload.Damage > 0 => AnimistShroomKind.Damage,
                eSpellType.HeatColdMatterBuff or eSpellType.BodySpiritEnergyBuff => AnimistShroomKind.ResistVent,
                eSpellType.AblativeArmor => AnimistShroomKind.Ablative,
                eSpellType.MeleeDamageDebuff => AnimistShroomKind.MeleeDebuff,
                eSpellType.SpeedDecrease => AnimistShroomKind.Snare,
                _ => AnimistShroomKind.Unknown
            };
        }

        public static AnimistMainKind ClassifyMainPayload(Spell payload)
        {
            if (payload == null)
                return AnimistMainKind.None;
            if (payload.SpellType == eSpellType.Taunt)
                return AnimistMainKind.Taunt;
            return payload.IsHarmful && payload.Damage > 0 ? AnimistMainKind.Damage : AnimistMainKind.None;
        }

        /// <summary>
        /// Verdant play: a taunting main shroom holds the monsters while its
        /// burst (Briar) hits everything on it. Chosen only when the bot knows
        /// the burst and its taunt shroom clearly outranks its damage shroom.
        /// </summary>
        public static bool PrefersTauntMain(int? tauntLevel, int? damageLevel, bool knowsTurretBurst, bool againstPlayers = false) =>
            tauntLevel.HasValue && knowsTurretBurst && !(againstPlayers && damageLevel.HasValue) &&
            (!damageLevel.HasValue || tauntLevel.Value >= damageLevel.Value + 10);

        /// <summary>
        /// 8v8: how far from the Animist, toward its target, a turret is planted. Against monsters it is planted at
        /// the Animist's feet, behind it, and the monsters come; players fight where they choose, and in the three bot
        /// fights of 2026-12-04 a damage turret at its owner's feet began 434 casts and finished 39. Here it is put
        /// six tenths of its reach from the target, as far as the summon can be cast, so the target can move four
        /// tenths of that reach away and still be struck.
        /// </summary>
        public static int PlantTowardPlayers(int distanceToTarget, int turretReach, int castRange) =>
            Math.Clamp(distanceToTarget - turretReach * 6 / 10, 0, Math.Max(0, castRange));

        /// <summary>
        /// 8v8: how many damage turrets an Animist keeps in reach of its target. Against a camp of monsters it is two,
        /// so as not to wake the camp. In the three bot fights of 2026-12-04 a damage turret did about 1,000 damage for
        /// its five-second cast and 65 power, its lifedrain about 255 for 2.5 seconds and 29, and both Animists ran
        /// out of power in a five-minute fight: the turret is the better use of both.
        /// </summary>
        public const int DamageShroomsAgainstPlayers = 3;

        /// <summary>
        /// 8v8: a main turret or a melee-debuff mushroom is planted only from a line the build is trained in. The
        /// Verdant build's damage turret (level 24, from thirty Arboreal) was called 15 times in three bot fights,
        /// five seconds each, for 450 damage in all; its mushroom (level 4) takes seven percent off one enemy.
        /// </summary>
        public const int TurretLevelAgainstPlayers = 30;

        /// <summary>
        /// Whether the main turret is given up and called again where the fight is. Against monsters: whenever its
        /// target is out of its reach. In 8v8 players move and the target changes: a Creeping Animist called its
        /// turret 25 times in three bot fights (2026-12-04), then 18 times with thirty seconds between calls, and those
        /// 18 calls (60 power each, a third of all it spent) did 2,396 damage, where a damage turret does about 1,000
        /// for 65. There it stays where it was planted for the fight, and is called again only once it has been left
        /// far behind.
        /// </summary>
        public const int MainLeftBehindAgainstPlayers = 2500;

        /// <summary>
        /// 8v8: a resistance vent is planted only where this many of the group stand in its reach (350). Against monsters a
        /// group stands at its camp and the vent is kept up; a group of eight against players moves. In four bot fights of
        /// 2026-12-05 the eight vents an Animist planted (three seconds and about sixty power each) had 0.2 of its group in
        /// their reach on average, and nobody for 85% of the two minutes they stand.
        /// </summary>
        public const int VentMembersAgainstPlayers = 3;

        public static bool VentWorthPlanting(bool againstPlayers, int membersInItsReach) =>
            !againstPlayers || membersInItsReach >= VentMembersAgainstPlayers;

        public static bool MovesMain(bool againstPlayers, bool targetInItsReach, double distanceToOwner) =>
            againstPlayers ? distanceToOwner > MainLeftBehindAgainstPlayers : !targetInItsReach;

        public static bool WorthPlanting(int? turretSpellLevel, bool againstPlayers) =>
            turretSpellLevel.HasValue && (!againstPlayers || turretSpellLevel.Value >= TurretLevelAgainstPlayers);

        /// <summary>
        /// Enough damage shrooms to finish the engaged monsters' remaining
        /// health, at least one, at most <paramref name="cap"/>.
        /// </summary>
        public static int DesiredDamageShrooms(long engagedHealth, double shroomDamage, int cap)
        {
            if (cap <= 0)
                return 0;
            double perShroom = Math.Max(1, shroomDamage) * ExpectedHitsPerShroom;
            long wanted = (long)Math.Ceiling(Math.Max(0, engagedHealth) / perShroom);
            return (int)Math.Clamp(wanted, 1, cap);
        }

        /// <summary>A shroom is worth keeping only while it has real time left.</summary>
        public static bool StillCovers(long expiresAt, long now) => expiresAt - now > BuffRefreshMilliseconds;

        public static bool KeepsReserve(int mana, int maxMana, int cost) =>
            maxMana > 0 && mana - cost >= maxMana * PowerReserveFraction;
    }
}
