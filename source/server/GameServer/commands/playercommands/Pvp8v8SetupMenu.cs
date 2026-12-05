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

        /// <summary>The window's part where the player picks its seven companions: a place, then a build for it.</summary>
        private string CompanionPicker(Func<string, bool, string> pick, bool saved, IReadOnlyList<string> places, IReadOnlyList<string> builds, bool noHealer)
        {
            if (builds == null || places == null)
                return string.Empty;
            string text = "Your companions (click a place, then a build; Mine keeps them for /8v8 play, roam and the evening):\n" +
                          string.Join("   ", places.Select((id, index) => pick($"#{index + 1} {id}", Slot == index + 1))) + "\n";
            if (Slot > 0)
                text += $"Place {Slot}:   {string.Join("   ", builds.Select(id => pick(id, places.Count >= Slot && places[Slot - 1] == id)))}\n";
            if (noHealer)
                text += "Nobody in your seven heals: a Cleric, Druid, Healer or Shaman would.\n";
            if (saved)
                text += $"{pick("Reset", false)}: go back to the realm's own group.\n";
            return text + "\n";
        }

        /// <param name="realRank">For the Real rules: the rank the character has earned in real fights and the one it stands at, when they differ.</param>
        /// <param name="custom">The seven builds the player picked for its companions; null when it has not.</param>
        /// <param name="places">The seven shown in the picker: the picked ones, or the realm's main group's.</param>
        /// <param name="lineupOnly">Only the group and the companions, for the evening (<c>/8v8 guild lineup</c>): nothing to start.</param>
        /// <param name="builds">The builds the player's realm offers for a place.</param>
        /// <param name="noHealer">The player's class and its seven heal nobody: said in the window.</param>
        public string Text(eRealm own, string realRank = null, IReadOnlyList<string> custom = null, IReadOnlyList<string> builds = null, bool noHealer = false,
            IReadOnlyList<string> places = null, bool lineupOnly = false)
        {
            string Pick(string word, bool chosen) => chosen ? $"<{word}>" : $"[{word}]";
            string realms = string.Join("   ", new[] { eRealm.Albion, eRealm.Midgard, eRealm.Hibernia }.Where(realm => realm != own)
                .Select(realm => Pick(GlobalConstants.RealmToName(realm), realm == Enemy)));
            // The owner, 2026-11-20, having asked for Hibernia with two Bards and started from this window:
            // "Group setup is hero druid druid bard bm bm eld enchanter". Only a realm with a second group has the line.
            PvpGroupTemplate main = PvpBuildCatalog.Groups.First(group => group.Realm == own);
            string groups = string.Concat(PvpBuildCatalog.Variants.Where(group => group.Realm == own).Prepend(main)
                .Select(group => $"{Pick(group.Id, group.Id == (Own ?? main.Id))}: {string.Join(", ", group.BuildIds)}\n"));
            string mine = custom == null ? string.Empty : $"{Pick("Mine", PvpCustomGroup.IsCustom(Own))}: {string.Join(", ", custom)}\n";
            // (The list of groups only when there is another to pick: a realm with one group, and no picks of its own, has no such line.)
            bool another = lineupOnly || custom != null || PvpBuildCatalog.Variants.Any(group => group.Realm == own);
            string ownLine = (another ? $"Your group (your class takes its own place):\n{groups}{mine}\n" : string.Empty) + CompanionPicker(Pick, custom != null, places ?? custom, builds, noHealer);
            if (lineupOnly)
                return "Your group for the evening. A click is kept at once; your evening takes it up when it next begins " +
                       "(at login, or /8v8 stop and then /8v8 evening).\n\n" + ownLine + "What is in <> is chosen.";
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

        private Pvp8v8SetupMenu(GamePlayer owner, bool lineupOnly)
        {
            _owner = owner;
            _lineupOnly = lineupOnly;
            _setup = Pvp8v8Setup.DefaultFor(owner.Realm);
            // (Its own seven, when it has picked them; chosen again when its last evening was played with them.)
            _custom = PvpCustomGroup.SavedFor(owner);
            string lineup = PvpPlayerSettings.Get(AppContext.BaseDirectory, owner.InternalID).Lineup;
            if (_custom != null && PvpCustomGroup.IsCustom(lineup))
                _setup = _setup with { Own = PvpCustomGroup.IdFor(owner) };
            else if (lineupOnly && lineup != null && PvpBuildCatalog.FindGroup(lineup) is { } kept && kept.Realm == owner.Realm)
                _setup = _setup with { Own = kept.Id };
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

        private void Show()
        {
            _owner.TargetObject = this;
            _owner.Out.SendChangeTarget(this);
            int earned = PvpRealmPoints.LevelFor(PvpPlayerReady.RealPointsOf(_owner));
            IReadOnlyList<string> seven = _custom ?? PvpCustomGroup.Default(_owner);
            bool Heals(string id) => PvpBuildCatalog.Find(id)?.Class is eCharacterClass.Cleric or eCharacterClass.Druid or eCharacterClass.Healer or eCharacterClass.Shaman;
            bool noHealer = _custom != null && !_custom.Any(Heals) &&
                            (eCharacterClass)_owner.CharacterClass.ID is not (eCharacterClass.Cleric or eCharacterClass.Druid or eCharacterClass.Healer or eCharacterClass.Shaman);
            _owner.Out.SendMessage(_setup.Text(_owner.Realm, earned == _owner.RealmLevel ? null
                    : $"Start puts your character at rank {PvpRealmPoints.RankName(earned)}, what it has earned in real fights (it stands at " +
                      $"{PvpRealmPoints.RankName(_owner.RealmLevel)} now){(earned < _owner.RealmLevel ? ", and hands its realm abilities back to be bought again" : string.Empty)}.",
                    _custom, PvpPlayerReady.BuildsFor(_owner.Realm).Select(build => build.Id).ToList(), noHealer, _custom ?? PvpCustomGroup.Default(_owner), _lineupOnly),
                eChatType.CT_Say, eChatLoc.CL_PopupWindow);
        }

        /// <summary>A click on one of the companion words: a place, a build for the place picked, Mine or Reset. False for any other word.</summary>
        private bool PickCompanion(string word)
        {
            word = word.Trim();
            string own = PvpCustomGroup.IdFor(_owner);
            if (string.Equals(word, "mine", StringComparison.OrdinalIgnoreCase))
            {
                if (_custom != null)
                    _setup = _setup with { Own = own, Slot = 0 };
                return true;
            }
            if (string.Equals(word, "reset", StringComparison.OrdinalIgnoreCase))
            {
                if (_custom == null)
                    return false;
                PvpCustomGroup.Clear(_owner);
                _custom = null;
                _setup = _setup with { Own = null, Slot = 0 };
                return true;
            }
            if (word.StartsWith('#'))
            {
                string number = word[1..].Split(' ')[0];
                if (!int.TryParse(number, out int place) || place < 1 || place > PvpCustomGroup.Companions)
                    return false;
                _setup = _setup with { Slot = _setup.Slot == place ? 0 : place };
                return true;
            }
            PvpBuild build = _setup.Slot > 0 ? PvpPlayerReady.Find(_owner.Realm, word) : null;
            if (build == null || !string.Equals(build.Id, word, StringComparison.OrdinalIgnoreCase))
                return false;
            string[] seven = (_custom ?? PvpCustomGroup.Default(_owner)).ToArray();
            seven[_setup.Slot - 1] = build.Id;
            if (PvpCustomGroup.Save(_owner, seven) == null)
                return false;
            _custom = seven;
            _setup = _setup with { Own = own, Slot = 0 };
            return true;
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
            if (!PickCompanion(text) && (!_lineupOnly || PvpBuildCatalog.FindGroup(text.Trim()) != null))
                _setup = _setup.After(text, _owner.Realm);
            // (The evening's window keeps each click: the evening reads it when it begins.)
            if (_lineupOnly)
            {
                string kept = _setup.Own;
                PvpPlayerSettings.Set(AppContext.BaseDirectory, _owner.InternalID, setting => setting with { Lineup = kept });
                // The owner, 2026-12-04, picked a Hibernian group while its evening ran and found the old one still out: the picks are kept,
                // and the evening that is running has its group already.
                if (PvpScrim.IsPlaying(_owner) || PvpRoam.Leads(_owner))
                    _owner.Out.SendMessage("[8v8] Kept. Your evening is running with the group it began with: /8v8 stop, then /8v8 evening, " +
                                           "starts it again with this one.", eChatType.CT_Important, eChatLoc.CL_SystemWindow);
            }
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
