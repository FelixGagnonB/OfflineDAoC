using System.Collections.Generic;

namespace DOL.GS
{
    /// <summary>
    /// Part of <see cref="PvpWeights"/>: when a group finds its fight lost. One measure for the three
    /// things that follow from it: a group of bots breaks off (PvpKite.BreaksOff), a player's group
    /// says so (PvpCalls.Lost), and a bot keeps its timers for the next fight
    /// (PvpRealmAbilityWeights.KeptInALostFight).
    /// <para>
    /// Until 2026-12-06 it was a count: half the group or fewer alive, or none of its healers, against
    /// half again its number. The owner, that day: "I am not sure to like this 'half group dead = we
    /// lost' thing. My companion bots also calls that he second we have 4 death. It's more subtle than
    /// this, based on classes remaining vs which classes and how many."
    /// </para>
    /// <para>
    /// So each side is weighed by who is left on it, a healer for more than anybody else, and a fight
    /// is lost when the enemy weighs this many to a hundred of the group's side; or when nobody is
    /// left on its side who can kill. Four left with both their healers against a whole eight fight on
    /// (6 against 10); four left with one healer, or five with none, have lost (5 against 10); three
    /// against eight have lost whoever they are; and four against five that have no healer left have
    /// not.
    /// </para>
    /// <para>
    /// What the recordings say (twelve evenings of the play install from 2026-12-02, 16,117 samples
    /// of a group with a member dead, by how its fight ended): they do not tell much apart, a group
    /// of bots with losses is wiped two times in three whatever is left. What does show: four left
    /// against seven or eight are wiped nine times in ten with one main healer or none and seven in
    /// ten with both; three or four against as many with no main healer are wiped four times in ten,
    /// six in ten when those have one; healers alone, nine in ten. The weights are from that and from
    /// the owner's words, not fitted.
    /// </para>
    /// </summary>
    public sealed class PvpLostWeights
    {
        /// <summary>False: no fight is ever found lost.</summary>
        public bool Enabled { get; set; } = true;
        /// <summary>What a living Cleric, Druid or Healer weighs, to a hundred for a fighter or a caster.</summary>
        public int MainHealerWeighs { get; set; } = 200;
        /// <summary>And a Shaman, Friar, Warden or Bard: the second healers.</summary>
        public int SecondHealerWeighs { get; set; } = 150;
        /// <summary>Lost when the enemies weigh this many to a hundred of the group's side.</summary>
        public int AgainstPercent { get; set; } = 200;
        /// <summary>And when only healers are left on its side, against more enemies than that.</summary>
        public bool WithNobodyLeftToKill { get; set; } = true;
    }

    /// <summary>The living of one side of a fight, as the measure counts them.</summary>
    /// <param name="Others">The fighters and the casters: those who kill.</param>
    public readonly record struct PvpSideLeft(int MainHealers, int SecondHealers, int Others)
    {
        public int Alive => MainHealers + SecondHealers + Others;

        public int Weight(PvpLostWeights weights) => MainHealers * weights.MainHealerWeighs + SecondHealers * weights.SecondHealerWeighs + Others * 100;

        public static PvpSideLeft Of(IEnumerable<eCharacterClass> living)
        {
            int main = 0, second = 0, others = 0;
            foreach (eCharacterClass characterClass in living)
            {
                switch (characterClass)
                {
                    case eCharacterClass.Cleric or eCharacterClass.Druid or eCharacterClass.Healer: main++; break;
                    case eCharacterClass.Shaman or eCharacterClass.Friar or eCharacterClass.Warden or eCharacterClass.Bard: second++; break;
                    default: others++; break;
                }
            }
            return new PvpSideLeft(main, second, others);
        }

        public static PvpSideLeft Of(IEnumerable<GameLiving> living)
        {
            var classes = new List<eCharacterClass>();
            foreach (GameLiving one in living)
            {
                if (one is { IsAlive: true })
                    classes.Add(PvpMember.ClassOf(one));
            }
            return Of(classes);
        }
    }

    public static class PvpLost
    {
        /// <summary>True when the fight is lost for a group (<see cref="PvpLostWeights"/>).</summary>
        /// <param name="own">The living of its side: its own and those of its realm fighting beside it.</param>
        /// <param name="hasLosses">One of the group is dead. A whole group has not lost yet, whatever comes at it.</param>
        /// <param name="enemies">The living enemies it knows.</param>
        public static bool Is(PvpSideLeft own, bool hasLosses, PvpSideLeft enemies, PvpLostWeights weights) =>
            weights.Enabled && hasLosses && own.Alive > 0 && enemies.Alive > 0 &&
            (enemies.Weight(weights) * 100 >= own.Weight(weights) * weights.AgainstPercent ||
             weights.WithNobodyLeftToKill && own.Others == 0 && enemies.Alive > own.Alive);
    }
}
