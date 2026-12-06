using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

namespace DOL.GS
{
    /// <summary>
    /// The companions a player picked for itself in <c>/8v8 setup</c>: seven builds of its realm,
    /// kept in its settings (<see cref="PvpPlayerSetting.Custom"/>). The player's own class takes
    /// the eighth place, as in every other group, so the group is a normal
    /// <see cref="PvpGroupTemplate"/> (the seven and then the player's own build) that setup,
    /// <c>/8v8 play</c>, roam and the evening all take as the player's group.
    /// </summary>
    public static class PvpCustomGroup
    {
        public const string Prefix = "custom:";
        public const int Companions = 7;
        private static readonly ConcurrentDictionary<string, PvpGroupTemplate> Known = new();

        public static bool IsCustom(string id) => id != null && id.StartsWith(Prefix, StringComparison.Ordinal);

        public static string IdFor(GamePlayer player) => Prefix + player.InternalID;

        /// <summary>The seven builds saved for the player, or null when there are none (or they no longer fit its realm).</summary>
        public static string[] SavedFor(GamePlayer player)
        {
            string[] saved = PvpPlayerSettings.Get(AppContext.BaseDirectory, player.InternalID).Custom;
            return saved != null && saved.Length == Companions && saved.All(id => PvpPlayerReady.Find(player.Realm, id)?.Id == id) ? saved : null;
        }

        /// <summary>The build the player takes in a group: the one it was made ready as, else the build of its class nearest to its training, else null.</summary>
        public static string PlayerBuildOf(GamePlayer player)
        {
            var itsClass = (eCharacterClass)player.CharacterClass.ID;
            return player.TempProperties.GetProperty<string>(PvpPlayerReady.BuildProperty) ??
                   PvpPlayerReady.BuildOf(PvpBuildCatalog.ForClass(itsClass), player.GetBaseSpecLevel);
        }

        /// <summary>
        /// The seven that a player starts from when it first changes its group: its realm's main
        /// group without the player's own place.
        /// </summary>
        public static string[] Default(GamePlayer player) =>
            SevenOf(player, PvpBuildCatalog.Groups.First(group => group.Realm == player.Realm)).ToArray();

        /// <summary>
        /// The seven companions a group gives this player: the group without the place the player takes itself (the build
        /// it was made ready as; once it has left the game since, the build of the group its own training is nearest to).
        /// </summary>
        public static List<string> SevenOf(GamePlayer player, PvpGroupTemplate template)
        {
            List<string> builds = template.BuildIds.ToList();
            var itsClass = (eCharacterClass)player.CharacterClass.ID;
            builds.RemoveAt(PvpPlayerReady.SlotOf(builds, itsClass,
                player.TempProperties.GetProperty<string>(PvpPlayerReady.BuildProperty) ??
                PvpPlayerReady.BuildOf(builds.Select(PvpBuildCatalog.Find).Where(build => build?.Class == itsClass), player.GetBaseSpecLevel)));
            return builds;
        }

        /// <summary>The player's own group as a template, or null when it has not saved one. Registers it, so <see cref="PvpBuildCatalog.FindGroup"/> finds it.</summary>
        public static PvpGroupTemplate For(GamePlayer player)
        {
            string[] seven = SavedFor(player);
            if (seven == null)
                return null;
            // The player's place is the last one: when its build is none of the seven's, SlotOf leaves out that place.
            string own = PlayerBuildOf(player) ?? PvpBuildCatalog.Groups.First(group => group.Realm == player.Realm).BuildIds[^1];
            var template = new PvpGroupTemplate(IdFor(player), player.Realm, seven.Append(own).ToList());
            Known[template.Id] = template;
            return template;
        }

        public static PvpGroupTemplate Find(string id) => id != null && Known.TryGetValue(id, out PvpGroupTemplate template) ? template : null;

        /// <summary>Keeps the seven and returns the group, or null when they do not fit (seven builds of the player's realm).</summary>
        public static PvpGroupTemplate Save(GamePlayer player, IEnumerable<string> builds)
        {
            string[] seven = builds?.ToArray();
            if (seven == null || seven.Length != Companions || seven.Any(id => PvpPlayerReady.Find(player.Realm, id)?.Id != id))
                return null;
            PvpPlayerSettings.Set(AppContext.BaseDirectory, player.InternalID, setting => setting with { Custom = seven });
            return For(player);
        }

        /// <summary>Goes back to the realm's main group.</summary>
        public static void Clear(GamePlayer player)
        {
            Known.TryRemove(IdFor(player), out _);
            PvpPlayerSettings.Set(AppContext.BaseDirectory, player.InternalID,
                setting => setting with { Custom = null, Lineup = IsCustom(setting.Lineup) ? null : setting.Lineup });
        }

        /// <summary>
        /// A group by its id for this player: a custom one is made fresh (the player's own
        /// place may have changed since it was saved), the others by <see cref="PvpBuildCatalog.FindGroup"/>.
        /// </summary>
        public static PvpGroupTemplate Resolve(GamePlayer player, string id) =>
            IsCustom(id) ? For(player) : id == null ? null : PvpBuildCatalog.FindGroup(id);
    }
}
