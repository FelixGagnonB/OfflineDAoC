using System;
using System.Collections.Generic;
using System.Linq;

namespace DOL.GS
{
    /// <summary>An enemy as an 8v8 bot's turret sees it.</summary>
    /// <param name="Asleep">Mesmerized: a shot would wake it.</param>
    /// <param name="Pet">An enemy's pet, not a member of its group.</param>
    /// <param name="HasItsEffect">It has what the turret's spell leaves on its target already, or is immune to it.</param>
    public readonly record struct PvpTurretView(int Distance, bool Asleep, bool KillTarget, bool Pet, bool HasItsEffect);

    /// <summary>
    /// Whom the turrets of an 8v8 bot shoot at (the Animist's main turret and its damage turrets). Until 2026-12-05 they took
    /// their target as a monster's pet does, from a list of whoever had been near, and a turret cannot walk: in four bot
    /// fights 253 of a damage turret's 331 shots and 415 of the main turret's 460 never began, their target out of the
    /// turret's reach (1,000), most often by less than 500. Here a turret shoots only at an enemy that is in its reach.
    /// The main turret, which its owner commands, takes the group's kill target when that is in its reach, and otherwise
    /// the nearest enemy that is awake, a member of the enemy group before a pet. A damage turret, which nobody commands,
    /// takes one of those in its reach by chance, as the game has it (TurretFNFBrain): members and pets alike, asleep or
    /// not, one that does not have its effect yet first. For a day it left a sleeping enemy alone; the owner, 2026-12-05:
    /// "What's the default behavior? I prefer to stay true to daoc behavior than modifying it." So an Animist's damage
    /// turrets wake whom its group has put to sleep in their reach, as a player's do.
    /// </summary>
    public static class PvpTurret
    {
        /// <summary>True for a turret whose owner is a bot of an 8v8 fight that knows its enemies.</summary>
        public static bool AppliesTo(GameLiving owner) => owner is GameBot { IsPvpBot: true, Brain: AI.Brain.BotBrain { PvpEnemies: not null } };

        /// <summary>The place in <paramref name="views"/> of the enemy the turret shoots at; -1 when it has nobody to shoot at.</summary>
        /// <param name="commanded">The main turret: it goes where its owner sends it.</param>
        /// <param name="oneOf">Picks one of so many by chance (0 to count - 1).</param>
        public static int Choose(IReadOnlyList<PvpTurretView> views, int reach, bool commanded, Func<int, int> oneOf)
        {
            List<int> from = Enumerable.Range(0, views.Count).Where(index => views[index].Distance <= reach).ToList();
            if (commanded)
            {
                List<int> open = from.Where(index => !views[index].Asleep).ToList();
                if (open.Count == 0)
                    return -1;
                int called = open.FindIndex(index => views[index].KillTarget);
                return called >= 0 ? open[called] : open.OrderBy(index => views[index].Pet).ThenBy(index => views[index].Distance).First();
            }
            if (from.Count == 0)
                return -1;
            List<int> fresh = from.Where(index => !views[index].HasItsEffect).ToList();
            if (fresh.Count > 0)
                from = fresh;
            return from[Math.Clamp(oneOf(from.Count), 0, from.Count - 1)];
        }
    }
}
