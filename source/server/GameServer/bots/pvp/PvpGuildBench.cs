using System;
using System.Collections.Generic;
using System.Linq;

namespace DOL.GS
{
    /// <summary>
    /// What a realm's decent, strong and elite groups always field, and who may have the other seats. The owner, 2026-12-05:
    /// "we need to define a core group required by each realm, to make sure the decent/strong/elite are optimized", and the
    /// cores: Albion "Sorc Mind, Minstrel, Paladin, Enhance cleric (healer duo could be enhance cleric with healing friar)",
    /// Midgard the two Healers, the Shaman and the Skald, Hibernia "Bard, Druid nurture (... healer duo could be nurture druid
    /// with healing warden)".
    /// </summary>
    /// <param name="Always">The builds every such group has.</param>
    /// <param name="SecondHealer">One of these beside them, the usual one first; none for a realm whose healers are all in <paramref name="Always"/>.</param>
    /// <param name="Flex">The classes the other seats are filled from (any build of them that does not heal).</param>
    public sealed record PvpRealmCore(eRealm Realm, IReadOnlyList<string> Always, IReadOnlyList<string> SecondHealer, IReadOnlyList<eCharacterClass> Flex)
    {
        /// <summary>How many seats the core leaves open.</summary>
        public int FlexSeats => PvpGuildBench.GroupSize - Always.Count - (SecondHealer.Count > 0 ? 1 : 0);
    }

    /// <summary>
    /// A guild is more than eight (the owner, 2026-12-05): "A guild could have more than 8 and at the start of evening, or when
    /// it logs in, it could select 8 to form its group. That way, we could fight guild ABC but with different line up." Its
    /// members are kept in order (PvpGuildTeam.Members), the eight of its making first, so that each keeps its name and what it
    /// has earned (PvpRoster, by build and place among the members); who sits out an evening earns nothing that evening.
    /// </summary>
    public static class PvpGuildBench
    {
        public const int GroupSize = 8;

        /// <summary>A group that keeps a core has this many fighters at least, the realm's speed class not counted (Albion's Paladin is one).</summary>
        public const int FightersAtLeast = 2;

        /// <summary>No more of one class in the eight than this, where the members allow it.</summary>
        public const int MostOfAClass = 2;

        /// <summary>
        /// One Warden in a group and one Friar, whatever their builds. The owner, 2026-12-05, of two Wardens in a group: "Should
        /// not happen, same for friar."
        /// </summary>
        public static int MostOf(eCharacterClass characterClass) =>
            characterClass is eCharacterClass.Warden or eCharacterClass.Friar ? 1 : MostOfAClass;

        /// <summary>True when a group of these builds can take one more of this class.</summary>
        public static bool HasRoomFor(IEnumerable<string> builds, eCharacterClass characterClass) =>
            builds.Count(id => PvpBuildCatalog.Find(id)?.Class == characterClass) < MostOf(characterClass);

        /// <summary>
        /// The elite teams and the hunters have two more than their eight ("core plus a small bench of two, so they stay close
        /// to the main group"), every other guild three; a decent or strong guild one in three times a second healer of the
        /// other kind besides.
        /// </summary>
        public static int BenchOf(PvpLineup lineup) => lineup == PvpLineup.Meta ? 2 : 3;

        public const int OtherHealerOneIn = 3;

        /// <summary>
        /// How many evenings in a hundred a guild is out with the eight of its making, whatever its bench. The owner, 2026-12-05,
        /// asked whether the elite guilds should rotate at all: "They could have a smaller bench and rotate less frequently".
        /// Two evenings in three for them and the hunters; the others draw every evening.
        /// </summary>
        public static int FirstEightPercent(PvpLineup lineup) => lineup == PvpLineup.Meta ? 67 : 0;

        public static readonly IReadOnlyList<PvpRealmCore> Cores =
        [
            new(eRealm.Albion, ["cleric-enhance", "sorcerer-mind", "minstrel", "paladin"], ["cleric-rejuv", "friar-rejuv"],
                [eCharacterClass.Armsman, eCharacterClass.Mercenary, eCharacterClass.Reaver, eCharacterClass.Friar, eCharacterClass.Theurgist,
                    eCharacterClass.Cabalist, eCharacterClass.Wizard, eCharacterClass.Necromancer]),
            new(eRealm.Midgard, ["healer-pac", "healer-mend", "shaman-aug", "skald"], [],
                [eCharacterClass.Savage, eCharacterClass.Berserker, eCharacterClass.Warrior, eCharacterClass.Thane, eCharacterClass.Runemaster,
                    eCharacterClass.Spiritmaster, eCharacterClass.Bonedancer]),
            new(eRealm.Hibernia, ["druid-nurture", "bard"], ["druid-regrowth", "warden-regrowth"],
                [eCharacterClass.Hero, eCharacterClass.Blademaster, eCharacterClass.Champion, eCharacterClass.Valewalker, eCharacterClass.Warden,
                    eCharacterClass.Eldritch, eCharacterClass.Enchanter, eCharacterClass.Mentalist, eCharacterClass.Animist]),
        ];

        public static PvpRealmCore CoreOf(eRealm realm) => Cores.FirstOrDefault(core => core.Realm == realm);

        /// <summary>True for a kind of team that keeps its realm's core: the elite teams, the hunters, the strong and the decent.</summary>
        public static bool KeepsCore(PvpLineup lineup) => lineup is PvpLineup.Meta or PvpLineup.MetaVariant;

        private static readonly eCharacterClass[] HealerClasses = [eCharacterClass.Cleric, eCharacterClass.Healer, eCharacterClass.Druid];
        private static readonly eCharacterClass[] SpeedClasses = [eCharacterClass.Minstrel, eCharacterClass.Skald, eCharacterClass.Bard];

        private static bool Same(string one, string other) => string.Equals(one, other, StringComparison.OrdinalIgnoreCase);

        /// <summary>A build that fights with a weapon for its group; the speed class is not counted as one.</summary>
        public static bool IsFighter(string buildId) => PvpBuildCatalog.Find(buildId) is { } build &&
            PvpBuffPlan.ArchetypeOf(build) == PvpBuffArchetype.Melee && PvpRoles.Of(build) != PvpRole.Heal && !SpeedClasses.Contains(build.Class);

        /// <summary>The builds a realm's open seats are filled from: those of its flex classes that do not heal.</summary>
        public static List<PvpBuild> FlexBuilds(eRealm realm) => CoreOf(realm) is { } core
            ? PvpTeamPool.BuildsOf(realm).Where(build => core.Flex.Contains(build.Class) && PvpRoles.Of(build) != PvpRole.Heal).ToList()
            : [];

        /// <summary>True when eight builds have their realm's core: every build of it, a second healer where the realm has one, and the fighters.</summary>
        public static bool HasCore(eRealm realm, IReadOnlyList<string> eight) => CoreOf(realm) is { } core &&
            core.Always.All(id => eight.Any(build => Same(build, id))) &&
            (core.SecondHealer.Count == 0 || core.SecondHealer.Any(id => eight.Any(build => Same(build, id)))) &&
            eight.Count(IsFighter) >= FightersAtLeast;

        /// <summary>
        /// A guild's members: its eight first, in their order (so that those who have been out keep their place), then, for a
        /// guild that keeps a core, whatever of the core it lacks, then its bench. A decent or strong guild's bench is drawn
        /// from the realm's flex builds, a class it does not have yet before one it has; an elite one's from the first build
        /// of each such class; any other guild's from every build of the realm. Nothing is written.
        /// </summary>
        public static List<string> Founded(eRealm realm, PvpLineup lineup, IReadOnlyList<string> eight, Random random)
        {
            List<string> members = eight.ToList();
            PvpRealmCore core = CoreOf(realm);
            List<PvpBuild> choice;
            if (core != null && KeepsCore(lineup))
            {
                members.AddRange(core.Always.Where(id => !members.Any(build => Same(build, id))));
                if (core.SecondHealer.Count > 0 && !core.SecondHealer.Any(id => members.Any(build => Same(build, id))))
                    members.Add(core.SecondHealer[0]);
                if (lineup == PvpLineup.MetaVariant && random.Next(OtherHealerOneIn) == 0 &&
                    core.SecondHealer.FirstOrDefault(id => !members.Any(build => Same(build, id))) is { } other)
                    members.Add(other);
                choice = FlexBuilds(realm);
                if (lineup == PvpLineup.Meta)
                    choice = choice.GroupBy(build => build.Class).Select(builds => builds.First()).ToList();
            }
            else
            {
                choice = PvpTeamPool.BuildsOf(realm);
            }
            for (int added = 0; added < BenchOf(lineup); added++)
            {
                List<PvpBuild> open = choice.Where(build => !members.Any(id => Same(id, build.Id))).ToList();
                if (open.Count == 0)
                    break;
                // A class the guild does not have yet first: the bench is there for another line-up.
                List<PvpBuild> fresh = open.Where(build => !members.Any(id => PvpBuildCatalog.Find(id)?.Class == build.Class)).ToList();
                List<PvpBuild> from = fresh.Count > 0 ? fresh : open;
                members.Add(from[random.Next(from.Count)].Id);
            }
            return members;
        }

        /// <summary>
        /// Which of a guild's members are out this evening: eight of them, by their place in the member list, in its order. A
        /// guild that keeps a core fields the core, one of its second healers, and fills the other seats from the rest with
        /// <see cref="FightersAtLeast"/> fighters; a casual one fields two healers and its speed class when it has them, a bad
        /// one a healer; the rest by chance, with no more than <see cref="MostOfAClass"/> of a class where there is a choice.
        /// A guild of eight or fewer fields them all.
        /// </summary>
        public static List<int> Fielded(eRealm realm, PvpLineup lineup, IReadOnlyList<string> members, Random random)
        {
            if (members.Count <= GroupSize)
                return Enumerable.Range(0, members.Count).ToList();
            if (random.Next(100) < FirstEightPercent(lineup) && HasCore(realm, members.Take(GroupSize).ToList()))
                return Enumerable.Range(0, GroupSize).ToList();
            var picked = new List<int>();
            List<int> Shuffled(Func<int, bool> which) =>
                Enumerable.Range(0, members.Count).Where(index => !picked.Contains(index) && which(index)).OrderBy(_ => random.Next()).ToList();
            eCharacterClass ClassOf(int index) => PvpBuildCatalog.Find(members[index])?.Class ?? eCharacterClass.Unknown;
            bool Fits(int index) => picked.Count(other => ClassOf(other) == ClassOf(index)) < MostOf(ClassOf(index));
            void Take(Func<int, bool> which, int count, bool whoever = false)
            {
                foreach (int index in Shuffled(which))
                {
                    if (count <= 0 || picked.Count >= GroupSize)
                        break;
                    if (!whoever && !Fits(index))
                        continue;
                    picked.Add(index);
                    count--;
                }
            }

            PvpRealmCore core = CoreOf(realm);
            if (core != null && KeepsCore(lineup))
            {
                foreach (string id in core.Always)
                    Take(index => Same(members[index], id), 1, whoever: true);
                Take(index => core.SecondHealer.Any(id => Same(members[index], id)), core.SecondHealer.Count > 0 ? 1 : 0);
                Take(index => IsFighter(members[index]), FightersAtLeast - picked.Count(index => IsFighter(members[index])));
                // The other seats: nobody who heals for the group (the core has its healers), unless there is nobody else.
                Take(index => !HealerClasses.Contains(ClassOf(index)) && !core.SecondHealer.Any(id => Same(members[index], id)), GroupSize);
            }
            else
            {
                Take(index => HealerClasses.Contains(ClassOf(index)), lineup == PvpLineup.Random ? 1 : 2);
                if (lineup != PvpLineup.Random)
                    Take(index => SpeedClasses.Contains(ClassOf(index)), 1);
                Take(index => !HealerClasses.Contains(ClassOf(index)) || lineup == PvpLineup.Random, GroupSize);
            }
            // Short of eight (a guild with too many of one class): whoever fits, then anybody who is left.
            Take(_ => true, GroupSize);
            Take(_ => true, GroupSize, whoever: true);
            picked.Sort();
            return picked;
        }

        /// <summary>
        /// A guild's group for an evening: the eight it fields and each one's place in the guild's roster. The guild as it is
        /// read after this has those eight for its builds.
        /// </summary>
        public static (PvpGuildTeam Guild, PvpGroupTemplate Template) Tonight(PvpGuildTeam guild, Random random)
        {
            IReadOnlyList<string> members = guild.Members is { Count: > 0 } kept ? kept : guild.Builds;
            List<int> out_ = Fielded(guild.ToRealm(), guild.ToProfile().Lineup, members, random);
            List<string> builds = out_.Select(index => members[index]).ToList();
            return (guild with { Builds = builds },
                new PvpGroupTemplate(guild.Id, guild.ToRealm(), builds, out_.Select(index => PvpRoster.PlaceOf(members, index)).ToList()));
        }
    }
}
