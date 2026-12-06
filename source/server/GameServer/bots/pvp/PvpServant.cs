using System;
using System.Collections.Generic;

namespace DOL.GS
{
    public enum PvpServantCommandKind
    {
        Lifedrain,
        /// <summary>Damage that comes back to the Necromancer as power.</summary>
        PowerDrain,
        /// <summary>A debuff or snare the target does not have yet.</summary>
        Debuff,
        Other,
    }

    /// <summary>A command a Necromancer could give its servant now. <paramref name="Instant"/>: the servant needs no cast for it.</summary>
    public readonly record struct PvpServantCommand(PvpServantCommandKind Kind, bool Instant);

    /// <summary>
    /// Where an 8v8 Necromancer stands, and what it asks of its servant from there. Part of <see cref="PvpWeights"/>.
    ///
    /// The servant casts from where it stands: the game checks its own range to the target, and that the target is in
    /// front of it, when its spell begins (SpellHandler.CheckBeginCast), and a player's shade is cut loose 1,500 to
    /// 2,000 units from its servant (NecromancerPetBrain.CheckTether, which a bot is spared). Nothing can strike the
    /// shade. An 8v8 Necromancer kept its distance from enemy fighters all the same, as a caster does, while its servant
    /// went into melee. The owner's evening of 2026-12-06, a group of fighters with a Necromancer: its servant was a
    /// median of 1,366 units from it and beyond 1,500 for 42% of the fight; it stepped away from fighters 41 times in
    /// 4.6 minutes, and all five of its servant's damage spells were refused (the other five Necromancers of that
    /// evening: a median of 99 to 1,058 units, 18 to 96 damage spells finished). Over three evenings a servant's spell
    /// with a cast time was refused 9 times in 21 from beyond 1,500 units and 58 in 369 from within.
    /// </summary>
    public sealed class PvpServantWeights
    {
        /// <summary>False: the Necromancer stands where any caster would.</summary>
        public bool ShadeStaysByItsServant { get; set; } = true;
        /// <summary>Farther than this from its servant, the Necromancer walks to it.</summary>
        public int ShadeStaysWithin { get; set; } = 1_000;
        /// <summary>And comes this near, so that it does not walk again at once.</summary>
        public int ShadeComesTo { get; set; } = 500;
        /// <summary>A command is given only for a target within the reach of the servant itself.</summary>
        public bool CommandsWithinTheServantsReach { get; set; } = true;
    }

    /// <summary>
    /// Which command an 8v8 Necromancer gives its servant. In the three bot fights of 2026-12-04 the servant stood
    /// in melee and was hit, and the game refuses it a spell with a cast time while that lasts: each Necromancer
    /// began its lifedrain 13 times and finished 3 or 4, its armor debuff 43 and 44 times and finished 11 and 9, and
    /// about seven tenths of its damage was the servant's plain melee. Facilitate Painworking, which lets the
    /// servant cast through that for six seconds every thirty, was never used.
    /// </summary>
    public static class PvpServant
    {
        public const int Nothing = -1;
        public const int Facilitate = -2;

        /// <summary>Below this much power the power drain is the servant's attack.</summary>
        public const int PowerDrainBelowPercent = 40;

        /// <summary>A debuff with a cast time is for a target that will live to feel it.</summary>
        public const int CastDebuffAbovePercent = 50;

        /// <summary>
        /// The index of the command to give, <see cref="Facilitate"/> for Facilitate Painworking, or
        /// <see cref="Nothing"/>. While the servant is being hit: Facilitate Painworking when it is ready and there is
        /// an attack to cast under it, else only what needs no cast (no command is given for the game to refuse).
        /// Under Facilitate Painworking: the attack, and nothing else, for as long as it lasts. Otherwise: a debuff
        /// that needs no cast, a debuff with a cast on a target above half its health, then the attack.
        /// </summary>
        public static int Choose(IReadOnlyList<PvpServantCommand> commands, bool servantIsBeingHit, bool facilitated,
            bool facilitateReady, int ownPowerPercent, int targetHealthPercent)
        {
            int First(Func<PvpServantCommand, bool> wanted)
            {
                for (int index = 0; index < commands.Count; index++)
                {
                    if (wanted(commands[index]))
                        return index;
                }
                return Nothing;
            }

            int lifedrain = First(command => command.Kind == PvpServantCommandKind.Lifedrain);
            int powerDrain = First(command => command.Kind == PvpServantCommandKind.PowerDrain);
            int attack = powerDrain >= 0 && (ownPowerPercent < PowerDrainBelowPercent || lifedrain < 0) ? powerDrain : lifedrain;
            if (attack < 0)
                attack = First(command => command.Kind == PvpServantCommandKind.Other);

            if (servantIsBeingHit && !facilitated)
                return facilitateReady && attack >= 0 && !commands[attack].Instant ? Facilitate : First(command => command.Instant);
            if (facilitated && attack >= 0)
                return attack;
            int debuff = First(command => command.Kind == PvpServantCommandKind.Debuff && command.Instant);
            if (debuff < 0 && targetHealthPercent > CastDebuffAbovePercent)
                debuff = First(command => command.Kind == PvpServantCommandKind.Debuff);
            return debuff >= 0 ? debuff : attack;
        }

        /// <summary>
        /// A pet with a long call (the Necromancer's servant, twenty seconds) is not called again while its owner is
        /// being hit: the game refuses the cast. One Necromancer began it 134 times in a fight and was refused or
        /// stopped 52 times; it got through once nothing was on it.
        /// </summary>
        public static bool CallWaits(bool mainPetSummon, bool ownerIsBeingHit) => mainPetSummon && ownerIsBeingHit;

        /// <summary>
        /// Whether the Necromancer walks to its servant now: from beyond <see cref="PvpServantWeights.ShadeStaysWithin"/>,
        /// and, once on its way, until it is within <see cref="PvpServantWeights.ShadeComesTo"/>.
        /// </summary>
        public static bool ShadeComes(double fromItsServant, bool onItsWay, PvpServantWeights weights) =>
            weights.ShadeStaysByItsServant && fromItsServant > (onItsWay ? weights.ShadeComesTo : weights.ShadeStaysWithin);

        /// <summary>
        /// Whether a command can be given for a target: one whose spell has a range is for a target within that range of
        /// the servant (<see cref="PvpServantWeights.CommandsWithinTheServantsReach"/>).
        /// </summary>
        public static bool ServantReaches(int spellRange, double servantToTarget, PvpServantWeights weights) =>
            !weights.CommandsWithinTheServantsReach || spellRange <= 0 || servantToTarget <= spellRange;
    }
}
