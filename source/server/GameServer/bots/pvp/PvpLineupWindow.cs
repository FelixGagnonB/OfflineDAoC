using System;
using System.Collections.Generic;
using System.Linq;

namespace DOL.GS
{
    /// <summary>One of a player's seven companions as the window shows it.</summary>
    /// <param name="Build">Its build (PvpBuildCatalog).</param>
    /// <param name="Name">The companion the roster keeps for that build and place; null when nobody has played it yet.</param>
    /// <param name="Rank">That companion's realm rank ("3L2"); null with no name.</param>
    public sealed record PvpLineupPlace(string Build, string Name = null, string Rank = null);

    /// <summary>What the window has to show.</summary>
    /// <param name="Own">The build the player itself plays; null when its class has none.</param>
    /// <param name="OwnClass">The player's class, shown when it has no build.</param>
    /// <param name="Seven">The seven companions, in their places.</param>
    /// <param name="Slot">The place (1 to 7) that was clicked and waits for a build of the bench; 0 when none does.</param>
    /// <param name="Groups">The ready-made groups of the realm and the player's own picks: the word to click and whether it is the one shown.</param>
    /// <param name="Bench">For the builds the roster keeps somebody of who is not among the seven: who would come, by name and rank.</param>
    /// <param name="Picked">The build of the bench that was clicked and waits for a place; null when none does.</param>
    /// <param name="Note">What is said under the list: when the picks take effect, or how to bring them in.</param>
    /// <param name="Leave">The word that leaves the window for the one it was opened from; null when it was opened by itself.</param>
    public sealed record PvpLineupView(eRealm Realm, string Own, string OwnClass, IReadOnlyList<PvpLineupPlace> Seven, int Slot = 0,
        IReadOnlyList<(string Word, bool Chosen)> Groups = null, IReadOnlyList<PvpLineupPlace> Bench = null, string Note = null, string Leave = null,
        string Picked = null);

    /// <summary>What a click in the window leaves picked, and what it gives: <c>Build</c> takes <c>Place</c> when it is not null.</summary>
    public sealed record PvpLineupClick(int Slot = 0, string Picked = null, int Place = 0, string Build = null);

    /// <summary>
    /// The window in which a player picks its seven companions (<c>/8v8 lineup</c>, and "Change group" in <c>/8v8 setup</c>).
    /// The owner, 2026-12-05, of the first one (a line of groups by their ids, "Mine", a row of places and a flat row of
    /// every build's id): "I want to rework that /8v8 guild lineup, I do not find it easy to use nor clear". Here the
    /// seven are a list, one companion a line with its name and rank; a click on one opens the builds it can be given,
    /// by what they do in a group and under names a player reads (a class and what it trained). Only text and the
    /// reading of a click are here, so all of it is unit-tested; the window itself is Pvp8v8SetupMenu.
    /// The owner the same day, having tried that one (the builds on a page of their own, opened by the click): "It works
    /// fine, but I am not sure if I like it", and asked for the group and the bench in one window, a click on either
    /// doing the same. The client's window is one column of text, so the two are one above the other: a click picks a
    /// companion or a build of the bench, and a click in the other part makes the change.
    /// </summary>
    public static class PvpLineupWindow
    {
        public const string MainWord = "Main";
        public const string MineWord = "My own";
        public const string BringWord = "Bring them in";

        /// <summary>The names the rule below would give two builds of a class alike in their first two lines.</summary>
        private static readonly Dictionary<string, string> Named = new(StringComparer.OrdinalIgnoreCase)
        {
            // Stormcalling 50, Shields 42, Axe 39: "Thane Stormcalling Shields" would say less than the weapon does.
            ["thane-axe"] = "Thane Stormcalling Axe",
        };

        /// <summary>A specialization line as a label has it: letters and spaces, without the "Magic" and "Path" every line of its class ends in.</summary>
        public static string LineName(string spec)
        {
            string name = new string((spec ?? string.Empty).Select(letter => char.IsLetterOrDigit(letter) ? letter : ' ').ToArray());
            foreach (string ending in new[] { " Magic", " Path" })
            {
                if (name.EndsWith(ending, StringComparison.Ordinal))
                    name = name[..^ending.Length];
            }
            return string.Join(' ', name.Split(' ', StringSplitOptions.RemoveEmptyEntries));
        }

        /// <summary>
        /// What a build is called in the window: its class and the line it trained highest ("Cleric Enhancement"), with
        /// the next line too where another build of the class begins the same ("Bard Music Nurture", "Bard Music Blades").
        /// </summary>
        public static string Label(PvpBuild build)
        {
            if (build == null)
                return null;
            if (Named.TryGetValue(build.Id, out string named))
                return named;
            List<PvpBuild> others = PvpBuildCatalog.ForClass(build.Class).Where(other => other != build && !other.Id.StartsWith("buffbot")).ToList();
            int lines = Math.Min(1, build.Lines.Count);
            while (lines < build.Lines.Count &&
                   others.Any(other => other.Lines.Take(lines).Select(line => line.Spec).SequenceEqual(build.Lines.Take(lines).Select(line => line.Spec))))
                lines++;
            return string.Join(' ', build.Lines.Take(lines).Select(line => LineName(line.Spec)).Prepend(build.Class.ToString()));
        }

        public static string Label(string buildId) => Label(PvpBuildCatalog.Find(buildId)) ?? buildId;

        /// <summary>The build a clicked or typed word names for a realm: by its label, else by its id; null for anything else.</summary>
        public static PvpBuild Find(eRealm realm, string word)
        {
            word = (word ?? string.Empty).Trim();
            return PvpPlayerReady.BuildsFor(realm).FirstOrDefault(build => string.Equals(Label(build), word, StringComparison.OrdinalIgnoreCase)) ??
                   PvpPlayerReady.BuildsFor(realm).FirstOrDefault(build => string.Equals(build.Id, word, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>The place a clicked word names ("3 Bard Music Nurture"); 0 when it names none.</summary>
        public static int PlaceOf(string word)
        {
            string first = (word ?? string.Empty).Trim().TrimStart('#').Split(' ')[0];
            return int.TryParse(first, out int place) && place >= 1 && place <= PvpCustomGroup.Companions ? place : 0;
        }

        private static readonly eCharacterClass[] SpeedClasses = [eCharacterClass.Minstrel, eCharacterClass.Skald, eCharacterClass.Bard];

        /// <summary>What a build is in a group, for the window's four rows: 0 a healer, 1 the class with the speed song, 2 a fighter, 3 a caster.</summary>
        public static int PartOf(PvpBuild build) =>
            PvpRoles.Of(build) == PvpRole.Heal ? 0
            : SpeedClasses.Contains(build.Class) ? 1
            : PvpBuffPlan.ArchetypeOf(build) == PvpBuffArchetype.Caster ? 3 : 2;

        private static readonly string[] PartNames = ["Healers", "Speed", "Fighters", "Casters"];

        private static string Classes(eRealm realm, int part) =>
            string.Join(", ", PvpPlayerReady.BuildsFor(realm).Where(build => PartOf(build) == part).Select(build => build.Class.ToString()).Distinct());

        /// <summary>
        /// What the eight are, in a line, and under it what a group cannot do without and this one lacks: somebody who
        /// heals, and the class with the speed song.
        /// </summary>
        public static string Summary(eRealm realm, IEnumerable<string> eight)
        {
            List<PvpBuild> builds = eight.Select(PvpBuildCatalog.Find).Where(build => build != null).ToList();
            int Count(int part) => builds.Count(build => PartOf(build) == part);
            static string Many(int count, string one) => $"{count} {one}{(count == 1 ? string.Empty : "s")}";
            string text = $"With you: {Many(Count(0), "healer")}, {Many(Count(2), "fighter")}, {Many(Count(3), "caster")}" +
                          (Count(1) > 0 ? $", speed from your {builds.First(build => PartOf(build) == 1).Class}" : string.Empty) + ".\n";
            if (Count(0) == 0)
                text += $"Nobody heals: a {Classes(realm, 0).Replace(", ", ", a ")} would.\n";
            if (Count(1) == 0)
                text += $"Nobody has the speed song: a {Classes(realm, 1)} would.\n";
            return text;
        }

        private static string Pick(string word, bool chosen) => chosen ? $"<{word}>" : $"[{word}]";

        private static string Who(PvpLineupPlace place) =>
            place.Name == null ? "new" : $"{place.Name}, {place.Rank}";

        /// <summary>
        /// What a click does to what is picked. A companion and a build of the bench, clicked in either order, make a
        /// change: the build takes the companion's place. A second click on the same part moves the pick there, one on
        /// what is picked lets it go, and any other word of the window lets it go too.
        /// </summary>
        public static PvpLineupClick Click(eRealm realm, int slot, string picked, string word)
        {
            if (PlaceOf(word) is > 0 and int place)
                return picked != null ? new PvpLineupClick(Place: place, Build: picked) : new PvpLineupClick(Slot: place == slot ? 0 : place);
            if (Find(realm, word) is { } build)
            {
                return slot > 0 ? new PvpLineupClick(Place: slot, Build: build.Id)
                    : new PvpLineupClick(Picked: string.Equals(build.Id, picked, StringComparison.OrdinalIgnoreCase) ? null : build.Id);
            }
            return new PvpLineupClick();
        }

        /// <summary>How much the bench says of the companions the roster keeps: name and rank, the rank, nothing.</summary>
        private enum Kept { NameAndRank, Rank, Nothing }

        /// <summary>
        /// The window: the group, then the bench (every build of the realm, by what it does in a group). It is one packet
        /// (Pvp8v8Setup.MaxWindowBytes), so the bench says less of its companions when their names would make it too long.
        /// </summary>
        public static string Text(PvpLineupView view)
        {
            foreach (Kept kept in new[] { Kept.NameAndRank, Kept.Rank })
            {
                string text = Text(view, kept);
                if (System.Text.Encoding.UTF8.GetByteCount(text) <= Commands.Pvp8v8Setup.MaxWindowBytes)
                    return text;
            }
            return Text(view, Kept.Nothing);
        }

        private static string Text(PvpLineupView view, Kept kept)
        {
            bool Same(string build, string other) => string.Equals(build, other, StringComparison.OrdinalIgnoreCase);
            int slot = view.Slot >= 1 && view.Slot <= view.Seven.Count ? view.Slot : 0;
            string text = "YOUR GROUP\n" +
                          $"You: {(view.Own != null ? Label(view.Own) : view.OwnClass)}\n" +
                          string.Concat(view.Seven.Select((place, index) => $"{Pick($"{index + 1} {Label(place.Build)}", index + 1 == slot)}   {Who(place)}\n")) +
                          Summary(view.Realm, view.Seven.Select(place => place.Build).Append(view.Own)) + "\n" +
                          "THE BENCH\n";
            string OnTheBench(PvpBuild build)
            {
                PvpLineupPlace who = kept == Kept.Nothing ? null : view.Bench?.FirstOrDefault(place => Same(place.Build, build.Id));
                return Pick(Label(build), Same(build.Id, view.Picked)) +
                       (who == null ? string.Empty : kept == Kept.Rank ? $" ({who.Rank})" : $" ({who.Name} {who.Rank})");
            }
            List<PvpBuild> builds = PvpPlayerReady.BuildsFor(view.Realm).ToList();
            for (int part = 0; part < PartNames.Length; part++)
            {
                // (A class's builds side by side, the classes in the order the realm's builds have them.)
                List<PvpBuild> ofIt = builds.Where(build => PartOf(build) == part).GroupBy(build => build.Class).SelectMany(ofAClass => ofAClass).ToList();
                if (ofIt.Count > 0)
                    text += $"{PartNames[part]}:   " + string.Join("   ", ofIt.Select(OnTheBench)) + "\n";
            }
            text += "\n" + (slot > 0 ? $"Place {slot} is picked: click who takes it on the bench."
                        : view.Picked != null ? $"{Label(view.Picked)} is picked: click the place it takes in your group."
                        : "Click one in your group and one on the bench, in either order: the one from the bench takes the place.") + "\n\n";
            if (view.Groups is { Count: > 1 })
                text += "Whole groups:   " + string.Join("   ", view.Groups.Select(group => Pick(group.Word, group.Chosen))) + "\n\n";
            return text + view.Note + (view.Leave == null ? string.Empty : $"\n\n[{view.Leave}]");
        }
    }
}
