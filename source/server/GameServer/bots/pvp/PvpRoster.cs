using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace DOL.GS
{
    /// <summary>
    /// One companion of a player's 8v8 group, or one member of an enemy group of that player: its
    /// build, which of that build it is, its name and sex, and the realm points it has earned in
    /// real sessions (bots/pvp/PvpRealmPoints.cs; 0 for one that has been in none).
    /// </summary>
    public sealed record PvpRosterEntry(string Build, int Place, string Name, int Gender, long RealmPoints = 0);

    /// <summary>
    /// A player's lasting companions (docs/PVP-8V8-ROADMAP.md, M9.1, the first half): the same
    /// seven by name from one session to the next, so that the Cleric who was out of place
    /// yesterday is the same Cleric today. Kept beside the server in <see cref="FileName"/>, by
    /// character; it is the player's own data and is not part of any release. Realm points
    /// earned by the companions are not in it yet.
    /// </summary>
    public static class PvpRoster
    {
        public const string FileName = "pvp-rosters.json";
        private static readonly object Gate = new();

        /// <summary>Which of its build a member of a group is: 0 for the first Blademaster, 1 for the second.</summary>
        public static int PlaceOf(IReadOnlyList<string> builds, int index) =>
            builds.Take(index).Count(build => string.Equals(build, builds[index], StringComparison.OrdinalIgnoreCase));

        public static PvpRosterEntry Find(IEnumerable<PvpRosterEntry> roster, string build, int place) =>
            roster.FirstOrDefault(entry => entry.Place == place && string.Equals(entry.Build, build, StringComparison.OrdinalIgnoreCase));

        /// <summary>
        /// A group's roster after builds on its list were given other names (PvpBuildCatalog.Retired): the member at each place
        /// of the list is who it was, under the build and the place it has there now. Whoever is on no place of the list is
        /// left as it is. Nothing is written.
        /// </summary>
        public static List<PvpRosterEntry> Renamed(IReadOnlyList<PvpRosterEntry> roster, IReadOnlyList<string> before, IReadOnlyList<string> after)
        {
            List<PvpRosterEntry> left = roster.ToList();
            var renamed = new List<PvpRosterEntry>();
            for (int index = 0; index < before.Count && index < after.Count; index++)
            {
                if (Find(left, before[index], PlaceOf(before, index)) is not { } entry)
                    continue;
                left.Remove(entry);
                renamed.Add(entry with { Build = after[index], Place = PlaceOf(after, index) });
            }
            renamed.AddRange(left);
            return renamed;
        }

        public const string GuildPrefix = "guild:";

        /// <summary>
        /// Whose roster a player's companions are kept under: the guild's when it has one (so a second
        /// character of the same guild plays with the same seven), otherwise the character's own.
        /// </summary>
        public static string OwnerKey(string characterId, string guildName) =>
            string.IsNullOrWhiteSpace(guildName) ? characterId : GuildPrefix + guildName.Trim().ToLowerInvariant();

        /// <summary>
        /// <see cref="OwnerKey"/> for a player. A guild with no roster yet takes over the one the character
        /// has kept until now, so forming or joining a guild keeps its companions, names and realm points.
        /// </summary>
        public static string OwnerOf(GamePlayer player)
        {
            string key = OwnerKey(player.InternalID, player.GuildName);
            if (key != player.InternalID && !Adopt(AppContext.BaseDirectory, player.InternalID, key))
                AdoptFromMembers(AppContext.BaseDirectory, key, MembersOf(player.GuildName));
            return key;
        }

        /// <summary>The ids of the characters in a guild, online or not; empty when it cannot be read.</summary>
        public static List<string> MembersOf(string guildName)
        {
            try
            {
                Guild guild = GuildMgr.GetGuildByName(guildName);
                return guild == null ? [] : DOLDB<DOL.Database.DbCoreCharacter>
                    .SelectObjects(DOL.Database.DB.Column("GuildID").IsEqualTo(guild.GuildID)).Select(character => character.ObjectId).ToList();
            }
            catch (Exception)
            {
                return [];
            }
        }

        /// <summary>
        /// A guild that has no roster yet takes the first one a member of it has kept (a character that formed it and
        /// has not played since the guild began to keep one). Returns true when it did.
        /// </summary>
        public static bool AdoptFromMembers(string folder, string key, IEnumerable<string> memberIds) =>
            memberIds.Any(id => Adopt(folder, id, key));

        /// <summary>The guild's roster becomes the character's when the guild has none yet. Returns true when it did.</summary>
        public static bool Adopt(string folder, string characterId, string key)
        {
            if (string.IsNullOrEmpty(characterId) || key == characterId)
                return false;
            lock (Gate)
            {
                Dictionary<string, List<PvpRosterEntry>> all = ReadAll(folder);
                if (all.TryGetValue(key, out List<PvpRosterEntry> held) && held.Count > 0)
                    return false;
                if (!all.TryGetValue(characterId, out List<PvpRosterEntry> own) || own.All(entry => entry.Build == PvpRealmPoints.PlayerBuild))
                    return false;
                // (The character's own earned points stay its own: a guild keeps the companions only.)
                Save(folder, key, own.Where(entry => entry.Build != PvpRealmPoints.PlayerBuild).ToList());
                return true;
            }
        }

        /// <summary>The companions kept for a character; empty when there are none, or the file cannot be read.</summary>
        public static List<PvpRosterEntry> Load(string folder, string owner)
        {
            lock (Gate)
                return ReadAll(folder).TryGetValue(owner ?? string.Empty, out List<PvpRosterEntry> roster) ? roster : [];
        }

        /// <summary>Keeps a character's companions. Never throws: a roster that cannot be written is only not kept.</summary>
        public static void Save(string folder, string owner, List<PvpRosterEntry> roster)
        {
            if (string.IsNullOrEmpty(owner))
                return;
            lock (Gate)
            {
                try
                {
                    Dictionary<string, List<PvpRosterEntry>> all = ReadAll(folder);
                    all[owner] = roster;
                    File.WriteAllText(Path.Combine(folder, FileName), JsonSerializer.Serialize(all, new JsonSerializerOptions { WriteIndented = true }));
                }
                catch (Exception)
                {
                }
            }
        }

        /// <summary>A roster with realm points added to some of its members (those it has; the others are left out). Nothing is written.</summary>
        public static List<PvpRosterEntry> Credited(IEnumerable<PvpRosterEntry> roster, IReadOnlyDictionary<(string Build, int Place), long> earned) =>
            roster.Select(entry => earned.TryGetValue((entry.Build.ToLowerInvariant(), entry.Place), out long points) && points > 0
                ? entry with { RealmPoints = entry.RealmPoints + points } : entry).ToList();

        /// <summary>Adds realm points to members of a kept roster. Never throws.</summary>
        public static void Credit(string folder, string owner, IReadOnlyDictionary<(string Build, int Place), long> earned)
        {
            if (string.IsNullOrEmpty(owner) || earned.Count == 0)
                return;
            lock (Gate)
                Save(folder, owner, Credited(Load(folder, owner), earned));
        }

        private static Dictionary<string, List<PvpRosterEntry>> ReadAll(string folder)
        {
            try
            {
                string path = Path.Combine(folder, FileName);
                return File.Exists(path)
                    ? JsonSerializer.Deserialize<Dictionary<string, List<PvpRosterEntry>>>(File.ReadAllText(path)) ?? new()
                    : new();
            }
            catch (Exception)
            {
                return new();
            }
        }
    }
}
