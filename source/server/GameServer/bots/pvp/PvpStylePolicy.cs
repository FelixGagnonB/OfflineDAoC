using System;
using System.Linq;
using DOL.GS.Styles;

namespace DOL.GS
{
    /// <summary>
    /// Which melee styles an 8v8 bot may use. The shared bot policy was written for monsters; the
    /// first recorded scrims (2026-11-16) showed what that does against players: most styled
    /// swings were taunts, which do nothing to a player, and shield users threw Slam fourteen
    /// times a fight, mostly into stun immunity.
    /// </summary>
    public static class PvpStylePolicy
    {
        /// <summary>
        /// Taunts and detaunts never; a stun style only on a target it can actually stun.
        /// Positional styles are allowed: the game itself refuses them from the wrong side.
        /// </summary>
        public static bool Allows(bool taunt, bool detaunt, bool stuns, bool targetStunnedOrImmune, bool swungForItsDamage = false) =>
            !taunt && !detaunt && !(stuns && targetStunnedOrImmune && !swungForItsDamage);

        /// <summary>
        /// A weapon line's stun styles are also among its best swings, so they are used on a target they cannot
        /// stun; a shield's (Slam) are thrown for the stun and stay for where it lands. The owner, 2026-12-04:
        /// "I would be expecting Valewalker to use its best style, regardless if the target is already stunned or
        /// not", and the same day for the other classes. In four bot fights the Valewalker never walked behind a
        /// stunned target, because its only style from behind (Damaging Grasp, 1.02 growth against 0.59) was
        /// refused there; in that evening's recordings a Savage's finisher Kelgor's Wrath (1.45) followed its side
        /// style once in 85 on a stunned or immune target, and Kelgor's Bane (0.04) was swung in its place.
        /// </summary>
        public static bool StunStyleIsSwungForItsDamage(bool shieldStyle) => !shieldStyle;

        public static bool StunStyleIsSwungForItsDamage(Style style) =>
            style != null && StunStyleIsSwungForItsDamage(style.WeaponTypeRequirement == (int)eObjectType.Shield);

        /// <summary>
        /// A weapon line whose taunt is the style to swing when no opening is there: its other styles without an
        /// opening start no chain and add next to nothing. The Scythe's Reaper has a tenth of Taunting Scythe's
        /// growth (in the owner's fight of 2026-12-04 it did 117 a swing where the chain did 230); Hand to Hand's
        /// Kelgor's Bane has 0.04 against Wild Call's 0.87 (a third of a Savage's swings that evening, 127 a swing
        /// against 123 for none at all); the Flexible's Blacksnake and Python have 0.05 and 0.23 against
        /// Diamondback's 0.57. The Friar's Staff the same in small: Holy Staff starts no chain and has 0.59 for 15
        /// endurance, Friar's Boon 0.68 for 10. In the other lines the style without an opening starts a chain,
        /// and they keep it.
        /// </summary>
        public static bool TauntIsItsAnytime(string spec) => spec is Specs.Scythe or Specs.HandToHand or Specs.Flexible or Specs.Staff;

        /// <summary>
        /// What a style is worth against another: its growth rate, and the damage it does besides (a direct damage or
        /// a lifedrain that comes with the hit). The owner, 2026-12-04, of the Reaver: "Don't they have Leviathan,
        /// level 50 flexible weapon, that hit for huge damage, from behind target?" It has 0.805 growth and a 153
        /// damage effect, Asp from behind 0.847 and none, and by growth alone the Reaver swung Asp 46 times and
        /// Leviathan 8 in four bot fights; a landed Leviathan did about 240 with its effect, a landed Asp 176. In
        /// those fights 0.847 growth was about 105 damage on top of the bare swing, and a 153 effect about 75 once
        /// resists and misses are taken off: two hundred of an effect's listed damage for one of growth.
        /// </summary>
        public const double EffectDamagePerGrowth = 200;

        public static double Worth(double growthRate, double effectDamage) => growthRate + Math.Max(0, effectDamage) / EffectDamagePerGrowth;

        public static double Worth(Style style, int classId) => Worth(style.GrowthRate, style.Procs
            .Where(proc => (proc.ClassId == 0 || proc.ClassId == classId) && proc.Spell is { SpellType: eSpellType.DirectDamage or eSpellType.Lifedrain, Damage: > 0 })
            .Sum(proc => proc.Spell.Damage * proc.Chance / 100.0));

        public static bool Stuns(Style style) => style.Procs.Any(proc => proc.Spell?.SpellType == eSpellType.StyleStun);

        public static bool Snares(Style style) => style.Procs.Any(proc => proc.Spell?.SpellType == eSpellType.StyleSpeedDecrease);

        /// <summary>
        /// How much a style does to stop an enemy: a stun first, then a snare on a target that is
        /// not slowed yet; 0 for a style that only hurts. (A stun that would not land is refused
        /// by <see cref="Allows(bool, bool, bool, bool)"/> before this is asked.)
        /// </summary>
        public static int ControlRank(bool stuns, bool snares, bool targetSlowed) => stuns ? 2 : snares && !targetSlowed ? 1 : 0;

        /// <summary>
        /// The style for a fighter whose target should be stopped, among those it can use right
        /// now; null when none of them stuns or snares. The owner, 2026-11-18: when kiting, the
        /// fighters snare or slam whoever follows.
        /// </summary>
        public static Style ControlStyle(GameBot bot, System.Collections.Generic.IEnumerable<Style> usable)
        {
            bool slowed = TargetSlowed(bot);
            bool noStun = StunWouldNotLand(bot);
            return usable.Select(style => (Style: style, Rank: ControlRank(Stuns(style) && !noStun, Snares(style), slowed)))
                .Where(entry => entry.Rank > 0)
                .OrderByDescending(entry => entry.Rank).ThenByDescending(entry => entry.Style.GrowthRate)
                .Select(entry => entry.Style).FirstOrDefault();
        }

        private static bool TargetSlowed(GameBot bot) => bot.TargetObject is GameLiving target &&
            (target.effectListComponent.ContainsEffectForEffectType(eEffect.MovementSpeedDebuff) ||
             target.effectListComponent.ContainsEffectForEffectType(eEffect.Snare));

        /// <summary>True for a style that would stop the fighter's target: a stun, or a snare on one that is not slowed yet.</summary>
        public static bool Stops(GameBot bot, Style style) =>
            style != null && ControlRank(Stuns(style) && !StunWouldNotLand(bot), Snares(style), TargetSlowed(bot)) > 0;

        /// <summary>The bot's target is stunned, or the bot has seen that a stun does not take on it.</summary>
        public static bool StunWouldNotLand(GameBot bot) => bot.TargetObject is GameLiving target &&
            (target.IsStunned || PvpNotice.ThinksImmune(bot, target, eEffect.StunImmunity) ||
             target.effectListComponent.ContainsEffectForEffectType(eEffect.NPCStunImmunity));

        public static bool Allows(GameBot bot, Style style)
        {
            bool stuns = Stuns(style);
            return Allows(bot.StylesTaunt?.Contains(style) == true && !TauntIsItsAnytime(style.Spec), bot.StylesDetaunt?.Contains(style) == true,
                stuns, stuns && StunWouldNotLand(bot), StunStyleIsSwungForItsDamage(style));
        }
    }
}
