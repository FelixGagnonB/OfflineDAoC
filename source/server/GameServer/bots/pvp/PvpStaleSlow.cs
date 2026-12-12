using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace DOL.GS
{
    /// <summary>
    /// A slow that nothing holds any more is taken off. The owner, 2026-12-12, an hour into an evening: "Is my eldritch
    /// overburden? He's only walking and we are always waiting for him". Bots carry nothing. Its Eldritch had moved at
    /// 68 where its group moved at 390 for seven minutes, since a Sorcerer's root on it ended 32 seconds in; in the
    /// same recording an Armsman and a Savage went the same way after a root of the owner's Animist, the Armsman until
    /// it died. No root, snare or disease was on any of the three: the share of its speed a root leaves is kept under
    /// the root's spell (MultiplicativePropertiesHybrid), and it had stayed there after the root was gone.
    /// <para>One way there is closed where it was found (EffectService: a snare was ticked once more after its end).
    /// This is for the others, found or not: once a second, a share of its speed under one that a spell holds on a
    /// living, with no effect of that spell on it, is taken off the second time it is seen, and written to the
    /// recording ("stale"). Shares over one, a speed song's, are left: nothing sets those again.</para>
    /// </summary>
    public static class PvpStaleSlow
    {
        /// <summary>
        /// Of the shares held, the spells whose share is a slow and that have no effect on the living; those of them
        /// seen the last time too are <paramref name="remove"/>d: an effect sets its share as it starts, a moment
        /// before it counts as being on its owner.
        /// </summary>
        public static List<int> Unheld(IEnumerable<(int SpellId, double Value)> held, ICollection<int> spellsOn,
            ICollection<int> seenBefore, out List<int> remove)
        {
            List<int> unheld = held.Where(entry => entry.Value < 1.0 && !spellsOn.Contains(entry.SpellId))
                .Select(entry => entry.SpellId).Distinct().ToList();
            remove = unheld.Where(seenBefore.Contains).ToList();
            return unheld;
        }

        private static readonly ConditionalWeakTable<GameLiving, List<int>> Seen = new();

        /// <summary>Looks at one living; returns the slows it took off, each with the share of its speed it had left.</summary>
        public static List<(int SpellId, double Share)> Sweep(GameLiving living)
        {
            if (living?.effectListComponent == null)
                return [];
            List<(int SpellId, double Value)> held = living.BuffBonusMultCategory1.SpellValues((int) eProperty.MaxSpeed);
            if (!held.Any(entry => entry.Value < 1.0))
            {
                Seen.Remove(living);
                return [];
            }
            // (An effect that was set aside for a stronger one, IsDisabled, holds nothing: its share was taken off then.)
            HashSet<int> spellsOn = living.effectListComponent.GetEffects()
                .Where(effect => effect.SpellHandler?.Spell != null && !effect.IsEnded && !effect.IsDisabled)
                .Select(effect => effect.SpellHandler.Spell.ID).ToHashSet();
            Seen.TryGetValue(living, out List<int> before);
            List<int> unheld = Unheld(held, spellsOn, before ?? [], out List<int> remove);
            List<(int, double)> removed = [];
            foreach (int spellId in remove)
            {
                double share = held.First(entry => entry.SpellId == spellId).Value;
                if (living.BuffBonusMultCategory1.RemoveSpell((int) eProperty.MaxSpeed, spellId))
                    removed.Add((spellId, share));
            }
            if (removed.Count > 0)
                living.OnMaxSpeedChange();
            Seen.Remove(living);
            List<int> still = unheld.Except(remove).ToList();
            if (still.Count > 0)
                Seen.Add(living, still);
            return removed;
        }
    }
}
