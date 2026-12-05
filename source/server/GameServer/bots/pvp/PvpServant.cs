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
    }
}
