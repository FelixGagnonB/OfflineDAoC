namespace DOL.GS
{
    /// <summary>
    /// What a member of an 8v8 group is, whether a bot or a player (docs/PVP-8V8-ROADMAP.md, M9).
    /// The squad brain was written for eight bots and read each one's build; the owner's group
    /// has a player in it, and the enemy has to see that player as a healer, a caster or a
    /// fighter like anybody else. A bot answers from its build, a player from its own class.
    /// </summary>
    public static class PvpMember
    {
        public static eCharacterClass ClassOf(GameLiving living) => living switch
        {
            // A Necromancer's servant is the Necromancer to whoever fights it (PvpShade).
            NecromancerPet servant when PvpShade.MemberOf(servant) is { } master && master != servant => ClassOf(master),
            GameBot { PvpBuild: { } build } => build.Class,
            // A real player is a GamePlayer, which is not an IGamePlayer (that is the bots' interface).
            GamePlayer { CharacterClass: { } played } => (eCharacterClass)played.ID,
            IGamePlayer { CharacterClass: { } own } => (eCharacterClass)own.ID,
            _ => eCharacterClass.Unknown,
        };

        /// <summary>A bot's build, or the build a player was made ready as; null for a player that was not.</summary>
        private static PvpBuild KnownBuildOf(GameLiving living) => living switch
        {
            NecromancerPet servant when PvpShade.MemberOf(servant) is { } master && master != servant => KnownBuildOf(master),
            GameBot { PvpBuild: { } build } => build,
            GamePlayer player => PvpBuildCatalog.Find(player.TempProperties?.GetProperty<string>(PvpPlayerReady.BuildProperty)),
            _ => null,
        };

        // By the build where there is one: a class can have a build that heals and one that fights (the Friar).
        public static PvpBuffArchetype ArchetypeOf(GameLiving living) =>
            KnownBuildOf(living) is { } build ? PvpBuffPlan.ArchetypeOf(build) : PvpBuffPlan.ArchetypeOf(ClassOf(living));

        public static PvpRole RoleOf(GameLiving living) =>
            KnownBuildOf(living) is { } build ? PvpRoles.Of(build) : PvpRoles.Of(ClassOf(living));

        public static bool IsFighter(GameLiving living) => ArchetypeOf(living) == PvpBuffArchetype.Melee;

        /// <summary>The build's name for the recordings: a bot's build, "player-" and the class for a player.</summary>
        public static string BuildOf(GameLiving living) =>
            living is GameBot { PvpBuild: { } build } ? build.Id : "player-" + ClassOf(living).ToString().ToLowerInvariant();
    }
}
