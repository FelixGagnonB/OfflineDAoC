using System;
using System.Collections.Generic;
using System.Linq;

namespace DOL.GS
{
    /// <summary>
    /// What a group does because of who is in it (docs/PVP-8V8-ROADMAP.md, M13.85). The owner, 2026-12-11, after an
    /// evening with a group of casters: "Is it possible to have group that are aware of their setup and behave to match
    /// it ? For example, an Albion melee group with a necro that debuff AF on kill target. Caster group that debuff and
    /// nuke the kill taret". Each of these is a leaning added to a score, as every other weight is: none is a rule.
    /// </summary>
    public sealed class PvpPlanWeights
    {
        /// <summary>False: every member chooses as it did before there was a plan.</summary>
        public bool Enabled { get; set; } = true;

        /// <summary>
        /// A kind of damage is the group's own once this many of its living members nuke with it and one of them can lower
        /// the resistance to it (the debuffer counts when it nukes with it too).
        /// </summary>
        public int TrainFrom { get; set; } = 2;

        /// <summary>
        /// A member nukes with a kind of damage when its best nuke of that kind does at least this share of what its best
        /// nuke of any kind does for a second of its cast: the Light casters' base nuke (heat, 179 in 2.6 seconds) beside
        /// the nuke of their specialization (209 in 2.8).
        /// </summary>
        public double NukeCountsWithin { get; set; } = 0.8;

        /// <summary>
        /// A resistance debuff for the group's own kind of damage, on the kill target: two seconds of one caster for
        /// fifteen of every nuker. Without it a Cabalist's debuff (60 to 83 in the first evening of bots with the plan,
        /// 2026-12-11) stood under its nearsight (89 to 170) and its disease (72 to 105) every time: one body debuff in
        /// two fights of two groups. With it, it comes before a nearsight on an enemy that is not casting, and about
        /// where the disease on the kill target is; an enemy in the middle of a cast is still nearsighted first.
        /// For a cast from where it stands only, as <see cref="DamageUnderItsDebuff"/> and
        /// <see cref="ControllerDamageCountedOn"/>: nobody walks after the kill target for the plan's sake.
        /// </summary>
        public int DebuffOfTheGroupsOwn { get; set; } = 35;

        /// <summary>
        /// The group's debuff is cast for its nukers: the lift is there only while this many members that nuke with that
        /// kind of damage, the debuffer counted if it does, could nuke the kill target now (<see cref="PvpPlan.NukerIsReady"/>).
        /// In twelve matches of bots (2026-12-11) a debuff was followed by one or two nukes of its kind, where three
        /// casters have time for six to nine in its eight seconds: at that rate it costs more casting than it gains.
        /// </summary>
        public int DebuffNeedsNukers { get; set; } = 2;

        /// <summary>
        /// And only a debuff that takes this much of the resistance: one of 15 (the Light Enchanter's heat debuff, which
        /// is of a line it has barely trained) makes a nuke a fifth stronger on a target with 26 in that resistance, one
        /// of 30 nearly two fifths. For its eight seconds and two nukers the weaker one gains less than the cast costs.
        /// It is still cast as it was before there was a plan, for its caster's own nukes.
        /// </summary>
        public int DebuffLiftFromValue { get; set; } = 25;

        /// <summary>A nuker counts from this far of the kill target (a nuke reaches 1,500).</summary>
        public int NukerWithin { get; set; } = 1_600;

        /// <summary>And with this much of its power at the least: the cost of a nuke is about four hundredths of a pool.</summary>
        public int NukerPowerPercent { get; set; } = 10;

        /// <summary>
        /// Damage on the kill target while it carries a resistance debuff of that damage, or while a groupmate is casting
        /// one at it (a nuke begun then lands after the debuff): the fifteen seconds the debuff
        /// lasts are for nukes, not for a disease or a nearsight on somebody that is not casting. (A debuff of 30 on a
        /// target with 26 in that resistance is about two fifths more damage; of 50, a half more.)
        /// </summary>
        public int DamageUnderItsDebuff { get; set; } = 40;

        /// <summary>
        /// And of its own nukes a caster takes one of the debuffed kind: for the choice among them (the most for a
        /// second of its cast) such a nuke counts this many times its damage.
        /// </summary>
        public double NukeUnderItsDebuff { get; set; } = 1.3;

        /// <summary>
        /// A resistance debuff for the group's own kind of damage is cast with little power left too
        /// (<see cref="PvpWeights.SupportOnLowPower"/> is not taken off it): it costs half a nuke and serves every nuke
        /// of the group for its length.
        /// </summary>
        public bool DebuffKeptOnLowPower { get; set; } = true;

        /// <summary>
        /// An instant debuff that takes constitution, on the kill target whatever its class (<see cref="PvpActionKind.Sap"/>):
        /// added to the 50 every class has for it. A group of fighters has little else to bring a target down faster with
        /// (the owner, 2026-12-11: "And what about melee groups?").
        /// </summary>
        public int ConstitutionOnKillTarget { get; set; } = 30;

        /// <summary>
        /// A mezzer's nuke on the kill target, in a group that counts on its damage: one of casters behind a shield
        /// fighter (<see cref="PvpLineupStyle.Casters"/>), or one whose own kind of damage is the mezzer's nuke's. Its
        /// mezzes still score far above it; this is for the turns it has nobody to put to sleep. The owner's two Mind
        /// Sorcerers, 2026-12-11, in a fight of twelve minutes: 73 mezzes, 28 amnesias and 4 nukes between them.
        /// </summary>
        public int ControllerDamageCountedOn { get; set; } = 40;

        /// <summary>Not under this much of its power: what is left is for its mezzes.</summary>
        public int ControllerKeepsPowerPercent { get; set; } = 30;

        /// <summary>
        /// A second mezzer of the same class in a group is there for its damage while the first is alive: its nuke
        /// leans as a Cabalist's does (with a Sorcerer's -10: 55), and it mezzes only while the first cannot cast.
        /// </summary>
        public int SpareControllerDamage { get; set; } = 65;
    }

    public static class PvpPlan
    {
        /// <summary>
        /// The kinds of damage a caster nukes with: of each kind its best nuke, kept when it does at least
        /// <paramref name="within"/> of what the best of all does for a second of its cast. Best first.
        /// </summary>
        public static IReadOnlyList<eDamageType> NukeTypes(IEnumerable<(eDamageType Type, double PerCastSecond)> nukes, double within)
        {
            List<(eDamageType Type, double Best)> byType = nukes.Where(nuke => nuke.PerCastSecond > 0)
                .GroupBy(nuke => nuke.Type).Select(group => (group.Key, group.Max(nuke => nuke.PerCastSecond)))
                .OrderByDescending(entry => entry.Item2).ThenBy(entry => entry.Key).ToList();
            if (byType.Count == 0)
                return [];
            double bar = byType[0].Best * Math.Clamp(within, 0, 1);
            return byType.Where(entry => entry.Best >= bar).Select(entry => entry.Type).ToList();
        }

        /// <summary>
        /// The group's own kind of damage: one that a member can lower the resistance to and that the most of its
        /// members nuke with, <paramref name="from"/> at least; null when there is none. Of two with as many nukers,
        /// the one more of them have as their first nuke, then the first by its number: the same one every time.
        /// </summary>
        /// <param name="nukers">For each living member that nukes, the kinds it nukes with, best first.</param>
        /// <param name="debuffs">The kinds some living member has a resistance debuff for.</param>
        public static eDamageType? TrainType(IReadOnlyList<IReadOnlyList<eDamageType>> nukers, IEnumerable<eDamageType> debuffs, int from)
        {
            if (from <= 0)
                return null;
            return debuffs.Distinct()
                .Select(type => (Type: type, Count: nukers.Count(types => types.Contains(type)),
                    First: nukers.Count(types => types.Count > 0 && types[0] == type)))
                .Where(entry => entry.Count >= from)
                .OrderByDescending(entry => entry.Count).ThenByDescending(entry => entry.First).ThenBy(entry => entry.Type)
                .Select(entry => (eDamageType?)entry.Type).FirstOrDefault();
        }

        /// <summary>
        /// The place in the group of the mezzer that a member stands behind: the first living one before it that is of
        /// its class and is there to control; -1 for a member that is not there to control, or is the first.
        /// </summary>
        /// <param name="members">The group in its order: class, whether it is there to control, whether it is alive.</param>
        public static int MainControllerOf(int place, IReadOnlyList<(eCharacterClass Class, bool Controls, bool Alive)> members)
        {
            if (place < 0 || place >= members.Count || !members[place].Controls)
                return -1;
            for (int before = 0; before < place; before++)
            {
                if (members[before].Alive && members[before].Controls && members[before].Class == members[place].Class)
                    return before;
            }
            return -1;
        }

        /// <summary>Whether a resistance debuff is strong enough for the group to wait on it (<see cref="PvpPlanWeights.DebuffLiftFromValue"/>).</summary>
        public static bool DebuffIsWorthTheGroup(double value, PvpPlanWeights plan) => Math.Abs(value) >= plan.DebuffLiftFromValue;

        /// <summary>Whether a member that nukes could nuke an enemy now: alive, free to cast, near enough and not out of power.</summary>
        public static bool NukerIsReady(bool alive, bool asleep, bool stunned, bool silenced, int distance, int powerPercent, PvpPlanWeights plan) =>
            alive && !asleep && !stunned && !silenced && distance <= plan.NukerWithin && powerPercent >= plan.NukerPowerPercent;

        /// <summary>
        /// Whether a group counts on its mezzer's damage: it is casters behind one shield fighter, or its own kind of
        /// damage is the kind the mezzer nukes with.
        /// </summary>
        public static bool CountsOnItsController(PvpLineupStyle? style, bool nukesWithTheGroupsOwn) =>
            style == PvpLineupStyle.Casters || nukesWithTheGroupsOwn;

        /// <summary>The effect a resistance debuff of a kind of damage leaves on its target; null for a kind that has none.</summary>
        public static eEffect? DebuffEffectOf(eDamageType type) => type switch
        {
            eDamageType.Body => eEffect.BodyResistDebuff,
            eDamageType.Spirit => eEffect.SpiritResistDebuff,
            eDamageType.Energy => eEffect.EnergyResistDebuff,
            eDamageType.Heat => eEffect.HeatResistDebuff,
            eDamageType.Cold => eEffect.ColdResistDebuff,
            eDamageType.Matter => eEffect.MatterResistDebuff,
            _ => null,
        };
    }
}
