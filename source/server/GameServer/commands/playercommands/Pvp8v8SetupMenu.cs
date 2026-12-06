using System;
using System.Collections.Generic;
using System.Linq;
using DOL.GS.PacketHandler;

namespace DOL.GS.Commands
{
    /// <summary>What a player has picked in the 8v8 setup window.</summary>
    /// <param name="Own">The player's group by its name when it is not the realm's main one (PvpBuildCatalog.Variants).</param>
    /// <param name="Real">A real fight (PvpRealmPoints): ranks as earned, realm points kept, no timer reset. Off: practice, as it was.</param>
    /// <param name="Group">How sharp the player's own group plays (PvpSkills); null: as it is set.</param>
    /// <param name="Others">How sharp the other groups play; null: as it is set.</param>
    /// <param name="Slot">The place (1 to 7) of the player's own companions that is being changed, 0 when none (PvpCustomGroup).</param>
    public sealed record Pvp8v8Setup(eRealm Enemy, string Start, int Rank, bool BotDrives = false, string Own = null, bool Real = false,
        PvpSkill? Group = null, PvpSkill? Others = null, int Slot = 0)
    {
        public static readonly int[] Ranks = [1, 3, 5, 7, 10];

        /// <summary>The first pick: an enemy realm that is not the player's, face to face, rank 1.</summary>
        public static Pvp8v8Setup DefaultFor(eRealm own) =>
            new(own == eRealm.Midgard ? eRealm.Hibernia : eRealm.Midgard, "lane", 5);

        /// <summary>
        /// The setup after a click on one of the window's words; unchanged for a word that is not
        /// a choice (or is the player's own realm).
        /// </summary>
        public Pvp8v8Setup After(string word, eRealm own)
        {
            switch ((word ?? string.Empty).Trim().ToLowerInvariant())
            {
                case "albion": return own == eRealm.Albion ? this : this with { Enemy = eRealm.Albion };
                case "midgard": return own == eRealm.Midgard ? this : this with { Enemy = eRealm.Midgard };
                case "hibernia": return own == eRealm.Hibernia ? this : this with { Enemy = eRealm.Hibernia };
                case "lead": return this with { BotDrives = false };
                case "follow": return this with { BotDrives = true };
                case "lane": return this with { Start = "lane" };
                case "basin": return this with { Start = "basin" };
                case "roam": return this with { Start = "roam" };
                case "thidranki": return this with { Start = "thid" };
                case "g-casual": return this with { Group = PvpSkill.Casual };
                case "g-seasoned": return this with { Group = PvpSkill.Seasoned };
                case "g-sharp": return this with { Group = PvpSkill.Sharp };
                case "o-casual": return this with { Others = PvpSkill.Casual };
                case "o-seasoned": return this with { Others = PvpSkill.Seasoned };
                case "o-sharp": return this with { Others = PvpSkill.Sharp };
                case "practice": return this with { Real = false };
                case "real": return this with { Real = true };
                case string id when PvpBuildCatalog.FindGroup(id) is { } group && group.Realm == own:
                    return this with { Own = PvpBuildCatalog.Groups.Contains(group) ? null : group.Id };
                case string rank when rank.StartsWith("rank") && int.TryParse(rank[4..], out int asked) && Ranks.Contains(asked):
                    return this with { Rank = asked };
                default: return this;
            }
        }

        public const string ChangeWord = "Change group";

        /// <param name="realRank">For the Real rules: the rank the character has earned in real fights and the one it stands at, when they differ.</param>
        /// <param name="seven">The player's seven companions by their classes, for the line that opens their window (PvpLineupWindow); null: no such line.</param>
        public string Text(eRealm own, string realRank = null, IReadOnlyList<string> seven = null)
        {
            string Pick(string word, bool chosen) => chosen ? $"<{word}>" : $"[{word}]";
            string realms = string.Join("   ", new[] { eRealm.Albion, eRealm.Midgard, eRealm.Hibernia }.Where(realm => realm != own)
                .Select(realm => Pick(GlobalConstants.RealmToName(realm), realm == Enemy)));
            // The seven have a window of their own since 2026-12-05 (the owner, of picking them here: "I do not find it easy to use nor clear").
            string ownLine = seven == null ? string.Empty : $"Your seven:   {string.Join(", ", seven)}   [{ChangeWord}]\n\n";
            // The window is one packet and the server discards one over 2048 bytes ("Oversized packet detected and discarded (code: 0xAF)
            // (size: 2062)", 2026-12-02, after thane-axe made the Midgard list of builds longer). The explanations go first when it is too long.
            string Window(bool help) =>
                   "8v8: you and seven companions against a group of eight, in Emain Macha.\n\n" +
                   ownLine +
                   $"Enemy:   {realms}\n\n" +
                   $"Start:   {Pick("Lane", Start == "lane")}   {Pick("Basin", Start == "basin")}   {Pick("Roam", Start == "roam")}   {Pick("Thidranki", Start == "thid")}\n" +
                   $"On the road:   {Pick("Lead", !BotDrives)}   {Pick("Follow", BotDrives)}\n" +
                   (!help ? string.Empty :
                   "Lead: your group follows you. Follow: your Bard, Skald or Minstrel drives and you stick to it.\n" +
                   "Lane: face to face, 6,000 units apart. Basin: opposite ends, out of sight; the enemy roams and you find it.\n" +
                   "Roam: six groups in Emain Macha, two of each realm, yours one of them, each from its realm's start; it goes on from " +
                   "fight to fight until /8v8 stop. Thidranki: the same in the battleground, where the three realms start round a middle and meet sooner. " +
                   "Both always by the Real rules and with you leading: the enemy, the rules and the rank below are not asked.\n") + "\n" +
                   $"Rules:   {Pick("Practice", !Real)}   {Pick("Real", Real)}\n" +
                   (!help ? string.Empty :
                   "Practice: everybody at the rank picked below, your timers reset, nothing earned. " +
                   "Real: everybody at the rank it has earned, from rank 1, kills earn realm points that are kept (/8v8 ranks), no timer is reset.\n") +
                   (Real && realRank != null ? realRank + "\n" : string.Empty) + "\n" +
                   $"Realm rank of every bot (practice):   {string.Join("   ", Ranks.Select(rank => Pick("Rank" + rank, rank == Rank)))}\n\n" +
                   $"Your seven play:   {Pick("G-Casual", (Group ?? PvpSkills.Group) == PvpSkill.Casual)}   {Pick("G-Seasoned", (Group ?? PvpSkills.Group) == PvpSkill.Seasoned)}   {Pick("G-Sharp", (Group ?? PvpSkills.Group) == PvpSkill.Sharp)}\n" +
                   $"The others play:   {Pick("O-Casual", (Others ?? PvpSkills.Others) == PvpSkill.Casual)}   {Pick("O-Seasoned", (Others ?? PvpSkills.Others) == PvpSkill.Seasoned)}   {Pick("O-Sharp", (Others ?? PvpSkills.Others) == PvpSkill.Sharp)}\n" +
                   (!help ? string.Empty :
                   "Casual: slow to answer, often looking elsewhere, takes lesser choices. Seasoned: the usual. Sharp: answers at once and takes its best choice every time.\n") + "\n" +
                   "What is in <> is chosen. Click another to change it, then:\n\n[Start]\n\n" +
                   (!help ? string.Empty :
                   "Picking a rank above your own gives you that rank and its realm ability points (/train to spend them). " +
                   "/8v8 ready makes your character level 50 with a build's spec and gear.");
            string full = Window(true);
            return System.Text.Encoding.UTF8.GetByteCount(full) <= MaxWindowBytes ? full : Window(false);
        }

        /// <summary>The most a window may hold: the packet's 2048 bytes less its header, with room to spare.</summary>
        public const int MaxWindowBytes = 1900;
    }

    /// <summary>
    /// The 8v8 setup window. The 1.65 client only makes bracketed words clickable when an NPC owns
    /// the conversation, so this is an invisible NPC that exists for one player for a few minutes
    /// (the same way as the companion class menu of /spawn).
    /// </summary>
    public sealed class Pvp8v8SetupMenu : GameNPC
    {
        private const string ActiveMenuProperty = "OfflineDAoC.Active8v8SetupMenu";
        private const int MenuLifetimeMilliseconds = 600_000;
        private const ushort InvisibleModel = 150;

        private readonly GamePlayer _owner;
        private Pvp8v8Setup _setup;
        private string[] _custom;
        private ECSGameTimer _expirationTimer;
        private bool _closed;
        private readonly bool _lineupOnly;
        /// <summary>The window shows the player's seven (PvpLineupWindow), not the setup.</summary>
        private bool _lineupPage;
        /// <summary>The build of the bench that was clicked there and waits for a place.</summary>
        private string _picked;

        private Pvp8v8SetupMenu(GamePlayer owner, bool lineupOnly)
        {
            _owner = owner;
            _lineupOnly = lineupOnly;
            _setup = Pvp8v8Setup.DefaultFor(owner.Realm);
            // (Its own seven, when it has picked them; chosen again when its last evening was played with them.)
            _custom = PvpCustomGroup.SavedFor(owner);
            _lineupPage = lineupOnly;
            string lineup = PvpPlayerSettings.Get(AppContext.BaseDirectory, owner.InternalID).Lineup;
            if (_custom != null && PvpCustomGroup.IsCustom(lineup))
                _setup = _setup with { Own = PvpCustomGroup.IdFor(owner) };
            else if (lineupOnly && lineup != null && PvpBuildCatalog.FindGroup(lineup) is { } kept && kept.Realm == owner.Realm)
                _setup = _setup with { Own = PvpBuildCatalog.Groups.Contains(kept) ? null : kept.Id };
            Name = "8v8 Setup";
            Realm = owner.Realm;
            Level = 1;
            Model = InvisibleModel;
            Size = 1;
            Flags = eFlags.PEACE | eFlags.DONTSHOWNAME;
            X = owner.X;
            Y = owner.Y;
            Z = owner.Z;
            Heading = owner.Heading;
            CurrentRegionID = owner.CurrentRegionID;
        }

        /// <param name="lineupOnly">The window of <c>/8v8 guild lineup</c>: the player's group for its evening, kept at each click, with no Start.</param>
        internal static bool Open(GamePlayer player, bool lineupOnly = false)
        {
            if (player?.CurrentRegion == null)
                return false;
            player.TempProperties.GetProperty<Pvp8v8SetupMenu>(ActiveMenuProperty)?.Close();
            var menu = new Pvp8v8SetupMenu(player, lineupOnly);
            if (!menu.AddToWorld())
                return false;
            player.TempProperties.SetProperty(ActiveMenuProperty, menu);
            menu._expirationTimer = new ECSGameTimer(menu, _ =>
            {
                menu.Close();
                return 0;
            }, MenuLifetimeMilliseconds);
            menu.Show();
            return true;
        }

        private PvpGroupTemplate Main => PvpBuildCatalog.Groups.First(group => group.Realm == _owner.Realm);

        /// <summary>The seven the window shows: the player's own picks when they are chosen, else those of the group that is.</summary>
        private IReadOnlyList<string> Seven() =>
            PvpCustomGroup.IsCustom(_setup.Own) && _custom != null ? _custom
            : PvpCustomGroup.SevenOf(_owner, _setup.Own != null && PvpBuildCatalog.FindGroup(_setup.Own) is { } group && group.Realm == _owner.Realm ? group : Main);

        /// <summary>The seven the player's evening is out with; null when it leads none.</summary>
        private IReadOnlyList<string> OutWith() =>
            PvpRoam.GroupOf(_owner) is not { } template ? null
            : PvpCustomGroup.IsCustom(template.Id) ? template.BuildIds.Take(PvpCustomGroup.Companions).ToList()
            : PvpCustomGroup.SevenOf(_owner, template);

        private PvpLineupView View()
        {
            IReadOnlyList<string> seven = Seven();
            static string Rank(PvpRosterEntry entry) => PvpRealmPoints.RankName(PvpRealmPoints.LevelFor(entry.RealmPoints));
            // (The roster keeps everybody who has been one of the seven, by build and by which of that build it is.)
            List<PvpRosterEntry> roster = PvpRoster.Load(AppContext.BaseDirectory, PvpRoster.OwnerOf(_owner))
                .Where(entry => entry.Build != PvpRealmPoints.PlayerBuild).ToList();
            var places = new List<PvpLineupPlace>();
            for (int index = 0; index < seven.Count; index++)
            {
                PvpRosterEntry kept = PvpRoster.Find(roster, seven[index], PvpRoster.PlaceOf(seven, index));
                roster.Remove(kept);
                places.Add(new PvpLineupPlace(seven[index], kept?.Name, kept == null ? null : Rank(kept)));
            }
            // On the bench, of each build: the companion that comes when one more of it is taken (the next place of that build).
            List<PvpLineupPlace> bench = PvpPlayerReady.BuildsFor(_owner.Realm)
                .Select(build => PvpRoster.Find(roster, build.Id, seven.Count(id => string.Equals(id, build.Id, StringComparison.OrdinalIgnoreCase))))
                .Where(entry => entry != null).Select(entry => new PvpLineupPlace(entry.Build, entry.Name, Rank(entry))).ToList();
            var groups = new List<(string Word, bool Chosen)> { (PvpLineupWindow.MainWord, _setup.Own == null) };
            groups.AddRange(PvpBuildCatalog.Variants.Where(group => group.Realm == _owner.Realm).Select(group => (group.Id, group.Id == _setup.Own)));
            if (_custom != null)
                groups.Add((PvpLineupWindow.MineWord, PvpCustomGroup.IsCustom(_setup.Own)));
            IReadOnlyList<string> outWith = OutWith();
            string note = outWith != null
                ? outWith.SequenceEqual(seven, StringComparer.OrdinalIgnoreCase) ? "This is the group that is out with you."
                    : $"Your evening is out with another group. [{PvpLineupWindow.BringWord}] changes it now, out of a fight; " +
                      "otherwise your next evening begins with this one."
                : PvpScrim.IsPlaying(_owner) ? "Your fight is running with the group it began with: the next one begins with this one."
                : _lineupOnly ? "Kept at each click: your next evening begins with this group."
                : "Start begins with this group.";
            return new PvpLineupView(_owner.Realm, PvpCustomGroup.PlayerBuildOf(_owner), ((eCharacterClass)_owner.CharacterClass.ID).ToString(), places, _setup.Slot,
                groups, bench, note, _lineupOnly ? null : DoneWord, _picked);
        }

        private const string DoneWord = "Done";

        private void Show()
        {
            _owner.TargetObject = this;
            _owner.Out.SendChangeTarget(this);
            if (_lineupPage)
            {
                _owner.Out.SendMessage(PvpLineupWindow.Text(View()), eChatType.CT_Say, eChatLoc.CL_PopupWindow);
                return;
            }
            int earned = PvpRealmPoints.LevelFor(PvpPlayerReady.RealPointsOf(_owner));
            _owner.Out.SendMessage(_setup.Text(_owner.Realm, earned == _owner.RealmLevel ? null
                    : $"Start puts your character at rank {PvpRealmPoints.RankName(earned)}, what it has earned in real fights (it stands at " +
                      $"{PvpRealmPoints.RankName(_owner.RealmLevel)} now){(earned < _owner.RealmLevel ? ", and hands its realm abilities back to be bought again" : string.Empty)}.",
                    Seven().Select(id => PvpBuildCatalog.Find(id)?.Class.ToString() ?? id).ToList()),
                eChatType.CT_Say, eChatLoc.CL_PopupWindow);
        }

        /// <summary>A click in the window of the seven: a companion, a build of the bench, a whole group, or a word of the window.</summary>
        private void LineupClick(string word)
        {
            word = word.Trim();
            bool Is(string other) => string.Equals(word, other, StringComparison.OrdinalIgnoreCase);
            // A companion and a build of the bench, in either order: the build takes the place (PvpLineupWindow.Click).
            PvpLineupClick click = PvpLineupWindow.Click(_owner.Realm, _setup.Slot, _picked, word);
            (_setup, _picked) = (_setup with { Slot = click.Slot }, click.Picked);
            string[] seven = Seven().ToArray();
            if (click.Build != null && click.Place <= seven.Length && !string.Equals(seven[click.Place - 1], click.Build, StringComparison.OrdinalIgnoreCase))
            {
                seven[click.Place - 1] = click.Build;
                if (PvpCustomGroup.Save(_owner, seven) != null)
                    (_custom, _setup) = (seven, _setup with { Own = PvpCustomGroup.IdFor(_owner) });
            }
            else if (Is(PvpLineupWindow.MainWord))
                _setup = _setup with { Own = null };
            else if (Is(PvpLineupWindow.MineWord) && _custom != null)
                _setup = _setup with { Own = PvpCustomGroup.IdFor(_owner) };
            else if (PvpBuildCatalog.FindGroup(word) is { } group && group.Realm == _owner.Realm)
                _setup = _setup with { Own = PvpBuildCatalog.Groups.Contains(group) ? null : group.Id };
            else if (Is(DoneWord) && !_lineupOnly)
                _lineupPage = false;
            // (The evening's window keeps each click: the evening reads it when it begins, and "Bring them in" takes what is kept.)
            if (_lineupOnly)
            {
                string kept = _setup.Own;
                PvpPlayerSettings.Set(AppContext.BaseDirectory, _owner.InternalID, setting => setting with { Lineup = kept });
            }
            // The owner, 2026-12-04, picked a Hibernian group while its evening ran and found the old one still out.
            if (Is(PvpLineupWindow.BringWord) &&
                PvpRoam.ChangeGroup(_owner, PvpCustomGroup.Resolve(_owner, _setup.Own) ?? Main) is { } why)
                _owner.Out.SendMessage("[8v8] " + why, eChatType.CT_Important, eChatLoc.CL_SystemWindow);
        }

        public override bool WhisperReceive(GameLiving source, string text)
        {
            if (!ReferenceEquals(source, _owner) || string.IsNullOrWhiteSpace(text) || _closed)
                return false;
            if (text.Trim().ToLowerInvariant() == "start" && !_lineupOnly)
            {
                PvpGroupTemplate enemy = PvpBuildCatalog.Groups.First(group => group.Realm == _setup.Enemy);
                Pvp8v8Setup setup = _setup;
                // The levels picked here hold from this start on (PvpSkills).
                PvpSkills.Group = setup.Group ?? PvpSkills.Group;
                PvpSkills.Others = setup.Others ?? PvpSkills.Others;
                GamePlayer owner = _owner;
                Close();
                if (PvpScrim.Running)
                {
                    owner.Out.SendMessage("A fight or a scrim is already running. /8v8 stop ends it.", eChatType.CT_System, eChatLoc.CL_SystemWindow);
                    return true;
                }
                // The owner, 2026-11-21, having picked Real here and found two groups: "There should be 6 teams total?"
                if (setup.Start is "roam" or "thid")
                {
                    void Said(string said) => owner.Out.SendMessage(said, eChatType.CT_System, eChatLoc.CL_SystemWindow);
                    try
                    {
                        PvpRoam.StartFor(owner, Said, PvpCustomGroup.Resolve(owner, setup.Own), setup.Start == "thid" ? PvpRoam.Thidranki : PvpRoam.Emain);
                    }
                    catch (System.Exception exception)
                    {
                        Said(exception.Message);
                    }
                    return true;
                }
                PvpScrim.TravelAndStartPlay(owner, enemy, (setup.Rank - 1) * 10, setup.Start,
                    said => owner.Out.SendMessage(said, eChatType.CT_System, eChatLoc.CL_SystemWindow), setup.BotDrives,
                    PvpCustomGroup.Resolve(owner, setup.Own), setup.Real);
                return true;
            }
            int rankBefore = _setup.Rank;
            if (_lineupPage)
                LineupClick(text);
            else if (string.Equals(text.Trim(), Pvp8v8Setup.ChangeWord, StringComparison.OrdinalIgnoreCase))
                (_lineupPage, _picked, _setup) = (true, null, _setup with { Slot = 0 });
            else
                _setup = _setup.After(text, _owner.Realm);
            // A higher rank picked: the player has its points at once, to train before clicking Start.
            if (!_setup.Real && _setup.Rank != rankBefore && PvpPlayerReady.RaiseRealmRank(_owner, (_setup.Rank - 1) * 10) is { } raised)
                _owner.Out.SendMessage(raised, eChatType.CT_Important, eChatLoc.CL_SystemWindow);
            // The client closes an NPC's choices after a click: show the window again with the new pick.
            if (_owner.ObjectState is eObjectState.Active && _owner.CurrentRegion == CurrentRegion)
                Show();
            return true;
        }

        private void Close()
        {
            if (_closed)
                return;
            _closed = true;
            _expirationTimer?.Stop();
            _expirationTimer = null;
            if (ReferenceEquals(_owner?.TempProperties.GetProperty<Pvp8v8SetupMenu>(ActiveMenuProperty), this))
                _owner.TempProperties.RemoveProperty(ActiveMenuProperty);
            if (_owner?.ObjectState is eObjectState.Active && ReferenceEquals(_owner.TargetObject, this))
            {
                _owner.TargetObject = null;
                _owner.Out.SendChangeTarget(null);
            }
            Delete();
        }
    }
}
