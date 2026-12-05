using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace DOL.GS
{
    /// <summary>
    /// The kinds of team of a prime-time evening (docs/PVP-8V8-ROADMAP.md, M11). The owner,
    /// 2026-11-22, on the evenings of the early 2000s: "Bad group (those groups running with more
    /// than 1 other group, sometime up to 5-6 groups sticking with each others. Most of these
    /// groups would run sub optimal composition). Casual that were roaming but staying close to
    /// other groups. Casual 8v8 that would not hesitate to add and collect rps. Decent 8v8 teams
    /// that would not add. Strong 8v8 teams. Elite 8v8 teams that would be only 8v8 in specific
    /// area to avoid not clean fights." And, 2026-11-23: "There was 8v8 elite team that would run
    /// to these 'zerg' (many teams running together) to kill them. A really famous guild is Free
    /// RPS. They had videos from doing it, even killing a 140 persons zerg": the hunters.
    /// </summary>
    public enum PvpTeamKind
    {
        Bad,
        Clingy,
        Adder,
        Decent,
        Strong,
        Elite,
        Hunter,
    }

    /// <summary>Whom a team walks with: nobody, within sight of a friendly group, or in a pack of its own kind.</summary>
    public enum PvpCompany
    {
        Alone,
        Near,
        Zerg,
    }

    /// <summary>How a team's eight are picked: the realm's main group, that with a member or two changed, two healers and speed and anybody, or anybody.</summary>
    public enum PvpLineup
    {
        Meta,
        /// <summary>The realm's main group two times in three, else one of its other compositions (PvpBuildCatalog.Variants).</summary>
        MetaVariant,
        NearMeta,
        Loose,
        Random,
    }

    /// <summary>
    /// What a kind of team is like. Nothing in it makes a bot stronger or weaker in itself: a
    /// kind differs in who it walks with, whether it adds, whether it counts the enemy before
    /// it starts a fight, who is in it, its rank and its level of play (the three levels that
    /// exist, PvpSkills).
    /// </summary>
    /// <param name="SharePercent">
    /// Its share of the teams. First the owner's "like 5% elite, 15% strong, 20% decent, 30% casual and 30% bad, or
    /// something like that" (the casual 30 the two casual kinds, the hunters' five taken from the decent). Since
    /// 2026-11-25 (M13.16) 20% bad, 20% casual, 25% decent, 20% strong, 10% elite and 5% hunters: the owner, after an
    /// evening on the play install, "I feel like the population is low and, from what I've seen, mostly bad groups
    /// running 2fg or more. I have yet to find a clean fight in any of the frontier zone". In that evening's
    /// recording its five fights in 35 minutes were against four groups, three, three, one (with a group of its realm
    /// in it) and two.
    /// </param>
    /// <param name="AddChancePercent">How often it joins a fight it comes on.</param>
    /// <param name="CountsHeads">It does not start on more enemy groups than it has friends beside it.</param>
    /// <param name="MinRealmLevel">The realm level its members begin with is drawn between the two (10 is rank 2, 70 is rank 8).</param>
    /// <param name="KeepsToQuietGround">It leans to the quiet points of a map, away from the road.</param>
    /// <param name="HuntsPacks">
    /// It goes where groups of one realm walk together and starts on them, however many they
    /// are. It does not add: a pack somebody else is on already is theirs (the owner,
    /// 2026-11-23: "If my group gets to the zerg 1st, the bot elite team won't add if they get
    /// there 2nd and 3rd right ?").
    /// </param>
    public sealed record PvpTeamProfile(PvpTeamKind Kind, string Name, int SharePercent, PvpCompany Company, int AddChancePercent, bool CountsHeads,
        int MinRealmLevel, int MaxRealmLevel, PvpSkill Skill, PvpLineup Lineup, bool KeepsToQuietGround, bool HuntsPacks = false)
    {
        public static readonly IReadOnlyList<PvpTeamProfile> All =
        [
            new(PvpTeamKind.Bad, "bad", 20, PvpCompany.Zerg, 100, false, 1, 29, PvpSkill.Bad, PvpLineup.Random, false),
            new(PvpTeamKind.Clingy, "casual, stays near others", 10, PvpCompany.Near, 90, true, 10, 39, PvpSkill.Casual, PvpLineup.Loose, false),
            // (Casual since 2026-11-24: at the level of a decent team it differed from one only in adding, which the owner found "a bit funky".)
            new(PvpTeamKind.Adder, "casual 8v8, adds", 10, PvpCompany.Alone, 80, true, 20, 49, PvpSkill.Casual, PvpLineup.NearMeta, false),
            new(PvpTeamKind.Decent, "decent 8v8", 25, PvpCompany.Alone, 0, true, 30, 59, PvpSkill.Seasoned, PvpLineup.MetaVariant, false),
            new(PvpTeamKind.Strong, "strong 8v8", 20, PvpCompany.Alone, 0, true, 50, 79, PvpSkill.Sharp, PvpLineup.MetaVariant, false),
            new(PvpTeamKind.Elite, "elite 8v8", 10, PvpCompany.Alone, 0, true, 70, 95, PvpSkill.Elite, PvpLineup.Meta, true),
            new(PvpTeamKind.Hunter, "elite, hunts the zerg", 5, PvpCompany.Alone, 0, false, 70, 95, PvpSkill.Elite, PvpLineup.Meta, false, true),
        ];

        public static PvpTeamProfile Of(PvpTeamKind kind) => All.First(profile => profile.Kind == kind);

        /// <summary>
        /// Whether its eight fall back as one when they have more on them than they can stand
        /// against (bots/pvp/PvpKite.cs). A bad group does not: it has no caller, and a pack
        /// that gave ground would no longer be the crowd it is.
        /// </summary>
        public bool KitesAsOne => Kind != PvpTeamKind.Bad;

        /// <summary>
        /// It leaves a fight a second enemy group has come into, whatever its chances: the elite
        /// teams, which "would be only 8v8 in specific area to avoid not clean fights" (the
        /// owner, 2026-11-22). Not the hunters, who go looking for the crowd.
        /// </summary>
        public bool LeavesDirtyFights => Kind == PvpTeamKind.Elite;

        /// <summary>The profile a stored word stands for; a word that names none is a decent team.</summary>
        public static PvpTeamProfile Of(string kind) => Enum.TryParse(kind, true, out PvpTeamKind parsed) ? Of(parsed) : Of(PvpTeamKind.Decent);
    }

    /// <summary>
    /// One team of the world: a guild, the same from evening to evening. Its members'
    /// names and realm points are kept under its id in the roster file (PvpRoster); this is who
    /// it is and what it has done.
    /// </summary>
    /// <param name="Builds">The eight of its making; for a guild that is out (PvpGuildBench.Tonight), the eight it fields this evening.</param>
    /// <param name="SeedLevel">The realm level its members had on their first evening; what they earn comes on top.</param>
    /// <param name="WipedByPlayer">How often the player's group has wiped it, over all evenings; and how often it was in the fight that wiped the player's.</param>
    /// <param name="Composed">The rules its members were drawn by (PvpTeamPool.CompositionVersion); 0 for a team kept from before there were any.</param>
    /// <param name="Members">
    /// Everybody in the guild, the eight of its making first: more than eight, of whom eight are out on an evening
    /// (PvpGuildBench). Null for a guild kept from before guilds had a bench.
    /// </param>
    public sealed record PvpGuildTeam(string Id, string Guild, string Realm, string Kind, List<string> Builds, int SeedLevel,
        int Evenings = 0, int Fights = 0, int Kills = 0, int Deaths = 0, int Wipes = 0, int WipedByPlayer = 0, int WipedPlayer = 0, int Composed = 0,
        List<string> Members = null)
    {
        public eRealm ToRealm() => Enum.TryParse(Realm, true, out eRealm realm) ? realm : eRealm.None;
        public PvpTeamProfile ToProfile() => PvpTeamProfile.Of(Kind);
        public PvpGroupTemplate ToTemplate() => new(Id, ToRealm(), Builds);
    }

    /// <summary>What a guild did in one evening, for its record.</summary>
    public readonly record struct PvpEvening(int Fights, int Kills, int Deaths, int Wipes, int WipedByPlayer = 0, int WipedPlayer = 0);

    /// <summary>
    /// The teams of the world (M11): made once, with a guild name and a kind each in the owner's
    /// ratio, and kept beside the server in <see cref="FileName"/> by pool ("world" for play; a
    /// test names its own, so that it does not touch the world's). It is the player's own data
    /// and is not part of any release.
    /// </summary>
    public static class PvpTeamPool
    {
        public const string FileName = "pvp-teams.json";
        public const string World = "world";
        private static readonly object Gate = new();
        private static readonly eRealm[] Realms = [eRealm.Albion, eRealm.Midgard, eRealm.Hibernia];

        // Invented, in the manner of the time. The owner may put guilds they remember in the file.
        private static readonly Dictionary<eRealm, string[]> Names = new()
        {
            [eRealm.Albion] =
            [
                "Gilded Thorn", "Camelot Nightwatch", "Lions of the Marsh", "The Pendragon Levy", "Sauvage Irregulars", "Salisbury Road Wardens",
                "The Last Cohort", "Lyonesse Company", "Black Rose Vanguard", "Order of the Broken Lance", "Benowyc Reserves", "The Cornwall Dogs",
                "Avalon Free Lances", "Humberton Militia", "Knights of the Grey Tower", "The Ludlow Nine", "Sons of the Round Table", "Snowdonia Rangers",
                "Crimson Chapter", "Pennine Watch", "The Lost Legion", "Caer Ulfwych Guard", "Dawn Crusade", "Prydwen Sellswords", "The Cotswold Mob",
                "Albion Vigil",
                // (Twenty-two more a realm, 2026-11-25: the owner, "We could stress test and add more guilds and have a bigger pool".)
                "Swords of Caerwent", "The Yarley Yeomen", "Barrow Kings of Salisbury", "Campacorentin Rangers", "The Avalon Marsh Rats", "Llyn Barfog Company",
                "Order of the White Hart", "The Camelot Hill Mob", "Excalibur's Shadow", "Sons of Uther", "The Tintagel Guard", "Dartmoor Reavers",
                "Black Mountain Irregulars", "The Lethantis Circle", "Vetusta Abbey Wardens", "Knights of the Long Road", "The Benowyc Few",
                "Merlin's Apprentices", "The Sursbrooke Levy", "Hadrian's Last Watch", "Lions of Lyonesse", "The Boldiam Banner",
            ],
            [eRealm.Midgard] =
            [
                "Ravens of Jordheim", "The Iron Longship", "Sons of Svealand", "Fenrir's Leash", "Vindsaul Raiders", "The Frozen Oath",
                "Wolves of Uppland", "Bledmeer Berserks", "Hammer of Mularn", "The Odin's Gate Toll", "Skaldic Thunder", "Yggdra Wardens",
                "Nine Worlds Warband", "The Galplen Drunks", "Jamtland Reavers", "Blood of Ymir", "Nalliten Shieldwall", "The Black Fjord",
                "Glacier Kin", "Valkyrie's Chosen", "Huginn and Muninn", "The Mead Hall Brawlers", "Trollheim Irregulars", "Gna Faste Pack",
                "Winter's Teeth", "Midgard Vigil",
                "Hounds of Vasudheim", "The Haggerfel Hunters", "Sons of the Long Winter", "Bifrost Breakers", "The Nottmoor Wall", "Shields of Audliten",
                "Mjolnir's Echo", "The Skona Ravens", "Gotar Wolfpack", "Blodfelag Brothers", "The Huginfel Oath", "Children of the Frost Giant",
                "Raumarik Runners", "The Dvalin Forge", "Storm of Svasud", "Myrkwood Stalkers", "The Vanern Swamp Rats", "Sleipnir's Riders",
                "Thunder of Fensalir", "The Arvakr Guard", "Helheim Bound", "Iron of Glenlock",
            ],
            [eRealm.Hibernia] =
            [
                "Children of Lugh", "The Emerald Host", "Wardens of Tir na Nog", "Druim Ligen Regulars", "The Silver Hand", "Crauchon Watch",
                "Lurikeen Mafia", "The Hollow Hill", "Sidhe Courtiers", "Stags of Connla", "The Sheeroe Riders", "Cruachan Wolfhounds",
                "Mag Mell Wanderers", "Thorn and Thistle", "The Green Tide", "Sons of Nuada", "Breifine Hunters", "The Veiled Path",
                "Ardagh Irregulars", "Moonlit Grove", "The Shrouded Isles Nine", "Collory Highlanders", "Briar Kin", "Daingean Rovers",
                "The Wild Hunt", "Hibernia Vigil",
                "Hounds of Culann", "The Ardee Arrows", "Sons of the Shannon", "Lough Derg Company", "The Connla Greens", "Bog of Cullen Lurkers",
                "Silvermine Rangers", "The Valley of Bri Leith", "Cursed Forest Stalkers", "Children of Danu", "The Howth Harpers", "Innis Carthaig Guard",
                "Mardagh's Own", "The Tir na mBeo Few", "Shee of the Parthanan", "The Alainn Bin Chorus", "Ligen Gatekeepers", "Dun Bolg Wardens",
                "The Scathaig Spears", "Ailinne Watch", "Red Branch Irregulars", "The Faerie Ring",
            ],
        };

        /// <summary>
        /// The most groups of a realm an evening has (16 until 2026-11-25). Tried on the scrim copy that day, eight minutes
        /// each: with 16 a realm (48 teams) the server's game loop ran at 91% of its rate, with 20 (60 teams) at 90%, with
        /// 24 (72 teams) at 84% and once at 8% for ten seconds.
        /// </summary>
        public const int MostGroups = 20;

        /// <summary>
        /// How many guilds of each realm a pool holds for evenings of so many groups a realm:
        /// three evenings' worth (two until 2026-11-25, when an evening of twelve had used its
        /// 24 up in fifty minutes), sixteen at the least, and no more than there are names.
        /// </summary>
        public static int PoolFor(int groupsPerRealm) => Math.Min(MostPerRealm, Math.Max(16, groupsPerRealm * 3));

        /// <summary>How many guild names a realm has: a pool holds no more teams of a realm than this.</summary>
        public static int MostPerRealm => Names.Values.Min(names => names.Length);

        private static readonly eCharacterClass[] Healers = [eCharacterClass.Cleric, eCharacterClass.Healer, eCharacterClass.Druid];
        private static readonly eCharacterClass[] Speed = [eCharacterClass.Minstrel, eCharacterClass.Skald, eCharacterClass.Bard];

        /// <summary>
        /// How many teams of each kind make up <paramref name="count"/> teams in the owner's ratio.
        /// Each kind has its whole share; the places left over go to the largest remainders (the
        /// larger share first), or, with <paramref name="random"/>, are drawn by the remainders, so
        /// that among eight teams there is an elite one some evenings and not never.
        /// </summary>
        public static Dictionary<PvpTeamKind, int> Quotas(int count, Random random = null)
        {
            var quotas = PvpTeamProfile.All.ToDictionary(profile => profile.Kind, profile => count * profile.SharePercent / 100);
            List<PvpTeamProfile> open = PvpTeamProfile.All
                .OrderByDescending(profile => count * profile.SharePercent % 100).ThenByDescending(profile => profile.SharePercent).ToList();
            for (int left = Math.Max(0, count - quotas.Values.Sum()); left > 0 && open.Count > 0; left--)
            {
                PvpTeamProfile next = open[0];
                int total = open.Sum(profile => count * profile.SharePercent % 100);
                if (random != null && total > 0)
                {
                    int roll = random.Next(total);
                    next = open.First(profile => (roll -= count * profile.SharePercent % 100) < 0);
                }
                open.Remove(next);
                quotas[next.Kind]++;
            }
            return quotas;
        }

        /// <summary>The builds of a realm a team may be made of: every 8v8 build but the buffbots.</summary>
        public static List<PvpBuild> BuildsOf(eRealm realm) =>
            PvpBuildCatalog.Builds.Where(build => PvpBuildCatalog.RealmOf(build.Class) == realm && !build.Id.StartsWith("buffbot-", StringComparison.Ordinal)).ToList();

        /// <summary>
        /// Eight builds for a team of a realm. Meta: the realm's main group. NearMeta: that with
        /// one or two of its fighters and casters changed. Loose: two healers, the speed class
        /// and five of anything. Random: one healer or two, the speed class six times in ten, and
        /// anything ("most of these groups would run sub optimal composition").
        /// </summary>
        public static List<string> Compose(eRealm realm, PvpLineup lineup, Random random)
        {
            List<string> main = PvpBuildCatalog.Groups.First(group => group.Realm == realm).BuildIds.ToList();
            if (lineup == PvpLineup.Meta)
                return main;
            if (lineup == PvpLineup.MetaVariant)
            {
                // The main group two times in three, else another composition of the realm (the same to every team of the kind that draws it).
                List<PvpGroupTemplate> variants = PvpBuildCatalog.Variants.Concat(PvpBuildCatalog.PoolVariants).Where(group => group.Realm == realm).ToList();
                return variants.Count == 0 || random.Next(3) < 2 ? main : variants[random.Next(variants.Count)].BuildIds.ToList();
            }
            List<PvpBuild> all = BuildsOf(realm);
            List<PvpBuild> healers = all.Where(build => Healers.Contains(build.Class)).ToList();
            List<PvpBuild> speed = all.Where(build => Speed.Contains(build.Class)).ToList();
            List<PvpBuild> others = all.Where(build => !Healers.Contains(build.Class) && !Speed.Contains(build.Class)).ToList();
            if (lineup == PvpLineup.NearMeta)
            {
                List<int> changeable = Enumerable.Range(0, main.Count)
                    .Where(index => others.Any(build => build.Id == main[index])).OrderBy(_ => random.Next()).Take(1 + random.Next(2)).ToList();
                foreach (int index in changeable)
                {
                    List<PvpBuild> choice = others.Where(build => build.Id != main[index] && main.Count(id => id == build.Id) < 2 &&
                                                                  PvpGuildBench.HasRoomFor(main.Where((_, at) => at != index), build.Class)).ToList();
                    if (choice.Count > 0)
                        main[index] = choice[random.Next(choice.Count)].Id;
                }
                return main;
            }
            var builds = new List<string>();
            const int most = 2;
            void Add(List<PvpBuild> from)
            {
                // (And one Warden, one Friar: PvpGuildBench.MostOf.)
                List<PvpBuild> choice = from.Where(build => builds.Count(id => id == build.Id) < most && PvpGuildBench.HasRoomFor(builds, build.Class)).ToList();
                if (choice.Count > 0)
                    builds.Add(choice[random.Next(choice.Count)].Id);
            }
            if (lineup == PvpLineup.Loose)
            {
                foreach (PvpBuild healer in healers.OrderBy(_ => random.Next()).Take(2))
                    builds.Add(healer.Id);
                Add(speed);
            }
            else
            {
                // One healer, a second four times in ten, the speed class six times in ten.
                Add(healers);
                if (random.Next(10) < 4)
                    Add(healers);
                if (random.Next(10) < 6)
                    Add(speed);
            }
            // Anybody for the rest, two of a build at most: no third healer by chance and no second speed class. (The first
            // bad group of Midgard that was drawn, 2026-11-22, had three Healers and three Shamans.)
            for (int guard = 0; builds.Count < 8 && guard < 100; guard++)
                Add(others);
            return builds;
        }

        /// <summary>
        /// The rules a guild's members were drawn by. A guild is kept from evening to evening, so one made before a class had
        /// a build never fields it: the owner's world of 108 guilds, on 2026-12-04, had the 29 builds of its making and none
        /// of the 37 added since ("make sure the bot team can use these classes"; and of 2026-11-30, composition variety).
        /// When this number is raised, every kept guild of an older one gets its members by the new rules
        /// (<see cref="WithBench"/>), once: the eight it has stay its first eight, in their places, so nobody's name or realm
        /// points move. 1: the second specs and six new classes, for which kept teams drew their eight again (2026-12-04, on
        /// the scrim copy only). 2: a guild has a bench and picks its eight each evening, and the decent, strong and elite
        /// ones keep their realm's core (PvpGuildBench; the owner, 2026-12-05).
        /// </summary>
        public const int CompositionVersion = 2;

        /// <summary>The teams with those of older rules given their members: the eight they have, what they lack of their realm's core, and a bench. Nothing is written.</summary>
        public static List<PvpGuildTeam> WithBench(IEnumerable<PvpGuildTeam> teams, Random random) =>
            teams.Select(team => team.Composed >= CompositionVersion && team.Members is { Count: > 0 } || !Realms.Contains(team.ToRealm()) ? team : team with
            {
                Composed = CompositionVersion,
                Members = PvpGuildBench.Founded(team.ToRealm(), team.ToProfile().Lineup, team.Builds, random),
            }).ToList();

        /// <summary>True when a guild's lists name a build that is no more (PvpBuildCatalog.Retired).</summary>
        public static bool NamesARetiredBuild(PvpGuildTeam team) =>
            team.Builds.Concat(team.Members ?? []).Any(id => PvpBuildCatalog.Current(id) != id);

        /// <summary>The teams with every build that is no more named as its successor. Nothing is written.</summary>
        public static List<PvpGuildTeam> WithCurrentBuilds(IEnumerable<PvpGuildTeam> teams) =>
            teams.Select(team => !NamesARetiredBuild(team) ? team : team with
            {
                Builds = team.Builds.Select(PvpBuildCatalog.Current).ToList(),
                Members = team.Members?.Select(PvpBuildCatalog.Current).ToList(),
            }).ToList();

        /// <summary>A short id for a guild's team: the realm and the letters of its name ("hib-thewildhunt").</summary>
        public static string IdOf(eRealm realm, string guild) =>
            (realm switch { eRealm.Albion => "alb-", eRealm.Midgard => "mid-", _ => "hib-" }) +
            new string((guild ?? string.Empty).ToLowerInvariant().Where(char.IsLetterOrDigit).Take(20).ToArray());

        /// <summary>
        /// Teams for a pool: <paramref name="perRealm"/> of each realm, the kinds in the owner's
        /// ratio within each realm, each with a guild name no team in <paramref name="existing"/> has.
        /// </summary>
        /// <param name="fromTheBottom">Every guild begins at realm rank 1 level 1 (PvpRealWeights.GuildsBeginAtTheBottom), not at the rank of its kind.</param>
        public static List<PvpGuildTeam> Generate(int perRealm, Random random, IReadOnlyCollection<PvpGuildTeam> existing = null, bool fromTheBottom = false)
        {
            var teams = new List<PvpGuildTeam>();
            foreach (eRealm realm in Realms)
            {
                var taken = new HashSet<string>((existing ?? []).Where(team => team.ToRealm() == realm).Select(team => team.Guild), StringComparer.OrdinalIgnoreCase);
                List<string> names = Names[realm].Where(name => !taken.Contains(name)).OrderBy(_ => random.Next()).ToList();
                List<PvpTeamKind> kinds = Quotas(perRealm).SelectMany(quota => Enumerable.Repeat(quota.Key, quota.Value)).ToList();
                for (int index = 0; index < kinds.Count && index < names.Count; index++)
                {
                    PvpTeamProfile profile = PvpTeamProfile.Of(kinds[index]);
                    List<string> eight = Compose(realm, profile.Lineup, random);
                    teams.Add(new PvpGuildTeam(IdOf(realm, names[index]), names[index], PvpRoam.NameOf(realm), profile.Kind.ToString(),
                        eight, fromTheBottom ? 1 : random.Next(profile.MinRealmLevel, profile.MaxRealmLevel + 1),
                        Composed: CompositionVersion, Members: PvpGuildBench.Founded(realm, profile.Lineup, eight, random)));
                }
            }
            return teams;
        }

        /// <summary>
        /// Who is out this evening: <paramref name="perRealm"/> teams of each realm drawn from the
        /// pool, the kinds in the owner's ratio as far as the pool has them.
        /// </summary>
        /// <param name="fewer">A realm that gets one team less: the player's own group is its first.</param>
        public static List<PvpGuildTeam> Tonight(IReadOnlyCollection<PvpGuildTeam> pool, int perRealm, Random random, eRealm fewer = eRealm.None)
        {
            var out_ = new List<PvpGuildTeam>();
            foreach (eRealm realm in Realms)
            {
                int count = Math.Max(0, perRealm - (realm == fewer ? 1 : 0));
                List<PvpGuildTeam> ofRealm = pool.Where(team => team.ToRealm() == realm).OrderBy(_ => random.Next()).ToList();
                var picked = new List<PvpGuildTeam>();
                foreach (KeyValuePair<PvpTeamKind, int> quota in Quotas(count, random))
                    picked.AddRange(ofRealm.Where(team => team.ToProfile().Kind == quota.Key).Take(quota.Value));
                // A kind the pool is short of is made up with any other team of the realm.
                picked.AddRange(ofRealm.Except(picked).Take(count - picked.Count));
                out_.AddRange(picked.Take(count));
            }
            return out_;
        }

        /// <summary>
        /// For a test: this evening <paramref name="perRealm"/> teams of each realm hunt packs
        /// (roam-start Hunters=2). The realm's hunters first, then teams that walk alone with the
        /// realm's main group or near it, taken for hunters for the evening.
        /// </summary>
        public static List<PvpGuildTeam> WithHunters(IReadOnlyList<PvpGuildTeam> tonight, int perRealm) => With(tonight, PvpTeamKind.Hunter, perRealm);

        /// <summary>
        /// For a test: this evening <paramref name="perRealm"/> teams of each realm are of that
        /// kind (roam-start Hunters=2, Elites=2): the realm's own first, then teams that walk
        /// alone, the highest in rank first, taken for it for the evening.
        /// </summary>
        public static List<PvpGuildTeam> With(IReadOnlyList<PvpGuildTeam> tonight, PvpTeamKind kind, int perRealm)
        {
            var taken = new HashSet<string>();
            foreach (eRealm realm in Realms)
            {
                List<PvpGuildTeam> ofRealm = tonight.Where(team => team.ToRealm() == realm).ToList();
                int have = ofRealm.Count(team => team.ToProfile().Kind == kind);
                // (An elite team or a hunter only when there is nobody else: asking for both does not take the one for the other.)
                foreach (PvpGuildTeam team in ofRealm.Where(team => team.ToProfile() is { Company: PvpCompany.Alone } profile && profile.Kind != kind)
                             .OrderBy(team => team.ToProfile().Kind is PvpTeamKind.Elite or PvpTeamKind.Hunter ? 1 : 0)
                             .ThenByDescending(team => team.SeedLevel).Take(Math.Max(0, perRealm - have)))
                    taken.Add(team.Id);
            }
            return tonight.Select(team => taken.Contains(team.Id) ? team with { Kind = kind.ToString() } : team).ToList();
        }

        /// <summary>
        /// Who comes out when a team has logged off: a team of its realm that has not been out
        /// this evening, of the same kind when there is one, so that the evening keeps its
        /// ratio; null when the realm has nobody left.
        /// </summary>
        /// <param name="backLater">
        /// The teams that logged off long enough ago to come out again (<see cref="ComesBack"/>),
        /// the longest gone first: one of them comes when nobody is left that has not been out.
        /// </param>
        public static PvpGuildTeam NextOut(IReadOnlyCollection<PvpGuildTeam> pool, eRealm realm, PvpTeamKind kind, IReadOnlySet<string> outOrGone, Random random,
            IReadOnlyList<string> backLater = null)
        {
            // Of the kind asked for, else the nearest in strength (a realm with no elite team left gets a strong one before a bad one).
            List<PvpGuildTeam> free = pool.Where(team => team.ToRealm() == realm && !outOrGone.Contains(team.Id)).OrderBy(_ => random.Next()).ToList();
            if ((free.FirstOrDefault(team => team.ToProfile().Kind == kind) ??
                 free.OrderBy(team => Math.Abs(StrengthOf(team.ToProfile().Kind) - StrengthOf(kind))).FirstOrDefault()) is { } fresh)
                return fresh;
            List<PvpGuildTeam> back = (backLater ?? []).Select(id => pool.FirstOrDefault(team => team.Id == id && team.ToRealm() == realm)).Where(team => team != null).ToList();
            return back.FirstOrDefault(team => team.ToProfile().Kind == kind) ?? back.FirstOrDefault();
        }

        /// <summary>How strong a kind of team is, for balancing the realms of a zone: 0 (bad) to 4 (elite, and the hunters).</summary>
        public static int StrengthOf(PvpTeamKind kind) => kind switch
        {
            PvpTeamKind.Bad => 0,
            PvpTeamKind.Clingy or PvpTeamKind.Adder => 1,
            PvpTeamKind.Decent => 2,
            PvpTeamKind.Strong => 3,
            _ => 4,
        };

        /// <summary>
        /// The kind of team that comes out in the place of one that logged off, so that no realm of the zone is left far behind. The
        /// owner, 2026-11-30: "if an elite team are dominating, when one of the realm log off, another elite team would join to try
        /// to balance". <paramref name="ownWithout"/> is the strength of the realm's teams in the zone with the leaving one gone,
        /// <paramref name="strongestOther"/> that of the strongest other realm there. The leaving team's own kind, unless the realm
        /// is behind by <paramref name="gap"/> or more, then the kind the deficit asks for (never a weaker one). A hunter is
        /// replaced by a hunter.
        /// </summary>
        public static PvpTeamKind ReplacementKind(PvpTeamKind leaving, int ownWithout, int strongestOther, int gap = 3)
        {
            int deficit = strongestOther - ownWithout;
            if (leaving == PvpTeamKind.Hunter || deficit < gap || deficit <= StrengthOf(leaving))
                return leaving;
            return Math.Min(4, deficit) switch { 4 => PvpTeamKind.Elite, 3 => PvpTeamKind.Strong, _ => leaving };
        }

        /// <summary>
        /// A guild that has logged off comes out again when it has been gone this long and
        /// nobody is left that has not been out. An evening was an hour; since it is its
        /// player's session (M13.11) it outlasts the pool. The owner, 2026-11-25, an hour and a
        /// half into one of twelve groups a realm: "/8v8 who shows: Emain : 4 albion, 1 midgard,
        /// Odin's : 0, Pennine : 0, Thid: 1 albion". Sixty-seven guilds had logged off (38 at the
        /// end of their evening, 29 after three wipes) and 37 had come out; from the fiftieth
        /// minute nobody was left to come.
        /// </summary>
        public const int ComesBackAfterSeconds = 600;

        /// <summary>See <see cref="ComesBackAfterSeconds"/>.</summary>
        public static bool ComesBack(double secondsSinceItLoggedOff) => secondsSinceItLoggedOff >= ComesBackAfterSeconds;

        /// <summary>
        /// How many groups walk in a pack at most. Five until 2026-11-24 ("sometime up to 5-6
        /// groups sticking with each others"), when three or four of a realm's bad groups were in
        /// most of a bad group's fights and the owner, shown that and asked, picked "Two to three".
        /// </summary>
        public const int PackMost = 3;

        /// <summary>
        /// The packs of an evening: the teams of a realm that walk in a pack (the bad ones) are
        /// put together by two to <paramref name="most"/>, each pack behind its first team. Returns, for each team that
        /// follows, the team it follows. One such team alone joins the pack before it, or walks alone.
        /// </summary>
        public static Dictionary<T, T> Packs<T>(IReadOnlyList<T> packTeams, Random random, int most = PackMost) where T : class
        {
            var follows = new Dictionary<T, T>();
            int index = 0;
            while (index < packTeams.Count)
            {
                int left = packTeams.Count - index;
                // Never one team left over: a pack of two to five, and what is left is two at least or nothing.
                int size = left <= most ? left : Math.Min(most, 2 + random.Next(most - 1));
                if (left - size == 1)
                    size = size < most ? size + 1 : size - 1;
                for (int member = 1; member < size; member++)
                    follows[packTeams[index + member]] = packTeams[index];
                index += size;
            }
            return follows;
        }

        /// <summary>The teams of a pool; empty when it has none or the file cannot be read.</summary>
        public static List<PvpGuildTeam> Load(string folder, string pool)
        {
            lock (Gate)
                return ReadAll(folder).TryGetValue(pool ?? World, out List<PvpGuildTeam> teams) ? teams : [];
        }

        /// <summary>A pool with at least <paramref name="perRealm"/> teams of each realm: what is kept, and new teams made for what is missing (and kept).</summary>
        public static List<PvpGuildTeam> LoadOrCreate(string folder, string pool, int perRealm, Random random, bool fromTheBottom = false)
        {
            lock (Gate)
            {
                List<PvpGuildTeam> teams = Load(folder, pool);
                // A build that is no more: the guild's lists name its successor, and whoever had it keeps its name and what it earned.
                if (teams.Any(NamesARetiredBuild))
                {
                    foreach (PvpGuildTeam team in teams.Where(NamesARetiredBuild))
                    {
                        List<string> before = team.Members is { Count: > 0 } all ? all : team.Builds;
                        string roster = PvpRealmPoints.EnemyRoster(pool ?? World, team.Id);
                        List<PvpRosterEntry> members = PvpRoster.Load(folder, roster);
                        if (members.Count > 0)
                            PvpRoster.Save(folder, roster, PvpRoster.Renamed(members, before, before.Select(PvpBuildCatalog.Current).ToList()));
                    }
                    teams = WithCurrentBuilds(teams);
                    Save(folder, pool, teams);
                }
                // Guilds kept from before they had a bench get one. Their rosters are not touched: the eight keep their places.
                if (teams.Any(team => team.Composed < CompositionVersion || team.Members is not { Count: > 0 }))
                {
                    teams = WithBench(teams, random);
                    Save(folder, pool, teams);
                }
                int missing = Realms.Max(realm => Math.Min(perRealm, MostPerRealm) - teams.Count(team => team.ToRealm() == realm));
                if (missing <= 0)
                    return teams;
                // The same number more for every realm, so that each realm keeps the ratio of kinds.
                teams.AddRange(Generate(missing, random, teams, fromTheBottom));
                Save(folder, pool, teams);
                return teams;
            }
        }

        /// <summary>Adds an evening to the record of the teams that were out. Never throws.</summary>
        public static void Record(string folder, string pool, IReadOnlyDictionary<string, PvpEvening> evening)
        {
            if (evening == null || evening.Count == 0)
                return;
            lock (Gate)
            {
                List<PvpGuildTeam> teams = Load(folder, pool);
                if (teams.Count == 0)
                    return;
                Save(folder, pool, Recorded(teams, evening));
            }
        }

        /// <summary>A pool with an evening added to the records of the teams that were out. Nothing is written.</summary>
        public static List<PvpGuildTeam> Recorded(IEnumerable<PvpGuildTeam> teams, IReadOnlyDictionary<string, PvpEvening> evening) =>
            teams.Select(team => evening.TryGetValue(team.Id, out PvpEvening did)
                ? team with
                {
                    Evenings = team.Evenings + 1, Fights = team.Fights + did.Fights, Kills = team.Kills + did.Kills,
                    Deaths = team.Deaths + did.Deaths, Wipes = team.Wipes + did.Wipes,
                    WipedByPlayer = team.WipedByPlayer + did.WipedByPlayer, WipedPlayer = team.WipedPlayer + did.WipedPlayer,
                }
                : team).ToList();

        private static void Save(string folder, string pool, List<PvpGuildTeam> teams)
        {
            try
            {
                Dictionary<string, List<PvpGuildTeam>> all = ReadAll(folder);
                all[pool ?? World] = teams;
                File.WriteAllText(Path.Combine(folder, FileName), JsonSerializer.Serialize(all, new JsonSerializerOptions { WriteIndented = true }));
            }
            catch (Exception)
            {
                // A pool that cannot be written is only not kept.
            }
        }

        private static Dictionary<string, List<PvpGuildTeam>> ReadAll(string folder)
        {
            try
            {
                string path = Path.Combine(folder, FileName);
                return File.Exists(path)
                    ? JsonSerializer.Deserialize<Dictionary<string, List<PvpGuildTeam>>>(File.ReadAllText(path)) ?? new()
                    : new();
            }
            catch (Exception)
            {
                return new();
            }
        }
    }
}
