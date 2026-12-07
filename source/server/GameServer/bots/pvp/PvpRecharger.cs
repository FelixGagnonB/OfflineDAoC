using System.Collections.Generic;
using System.Linq;
using DOL.Database;
using DOL.GS.PacketHandler;

namespace DOL.GS
{
    /// <summary>
    /// A recharger beside the buffbot and the alchemist of the player's group (docs/PVP-8V8-ROADMAP.md, M13.82).
    /// The owner, 2026-12-07, of the template pieces that keep their charges: "How are charge recharge? If I
    /// remember correctly we had to talk to a recharger NPC", and told that the game's stand in the towns and
    /// take ten gold a charge: "I was going to suggest to add a free recharger npc beside the alchemist npc. you
    /// can go ahead."
    ///
    /// It does what the game's recharger does (gameobjects/CustomNPC/Recharger.cs), for nothing and without
    /// asking: spoken to, it fills every piece the player wears or carries; handed one piece, that one. What can
    /// be filled is the game's rule: a piece with a charge that is not full, not a potion and not a poison. It
    /// comes and goes with the buffbot, as the alchemist does (PvpArena.SpawnCompanions, PvpArena.Remove), and
    /// nothing of it is saved. Only the player's group has one.
    ///
    /// The bots of its realm use it too (<see cref="TryRefill"/>). The owner, 2026-12-07: "Bot should also
    /// recharge their rechargable items when they release and are near the recharger npc". A group that is wiped
    /// stands up at its start as newly made bots (PvpRoam.StandUp), whose charges are full; this is for the
    /// companion that comes back to the start alive, to its player who has released, or that stands there
    /// before the group sets off again. A group of bots has no recharger: its charges are full when it is made
    /// and when it stands up again.
    /// </summary>
    public sealed class PvpRecharger : GameNPC
    {
        public override bool CanTradeAnyItem => true;

        /// <summary>How it looks: as a recharger of that realm (Treena, Arvakl Gerske, Tegau).</summary>
        public static (ushort Model, string Equipment) LooksFor(eRealm realm) => realm switch
        {
            eRealm.Midgard => (215, "MidRecharger"),
            eRealm.Hibernia => (387, "HibRecharger"),
            _ => (91, "AlbRecharger"),
        };

        /// <summary>True for a piece it fills: as the game's recharger has it (Recharger.CanBeRecharged).</summary>
        public static bool Fills(DbInventoryItem item) =>
            item != null && item.Count == 1 && (item.SpellID != 0 || item.SpellID1 != 0) &&
            item.Object_Type != (int)eObjectType.Poison &&
            !(item.Object_Type == (int)eObjectType.Magical && item.Item_Type is 40 or 41) &&
            (item.Charges < item.MaxCharges || item.Charges1 < item.MaxCharges1);

        /// <summary>Fills the pieces that can be, and says which.</summary>
        public static List<DbInventoryItem> Fill(IEnumerable<DbInventoryItem> items)
        {
            List<DbInventoryItem> filled = (items ?? []).Where(Fills).ToList();
            foreach (DbInventoryItem item in filled)
            {
                item.Charges = item.MaxCharges;
                item.Charges1 = item.MaxCharges1;
            }
            return filled;
        }

        /// <summary>How near a bot of its realm stands to have its pieces filled: about where the group stands around its buffbot.</summary>
        public const int FillsBotsWithin = 600;
        /// <summary>How often a bot near it looks at its pieces.</summary>
        public const int BotsLookEveryMilliseconds = 2_000;

        /// <summary>Whether it fills a bot's pieces: one of its realm that stands by it and is not in a fight.</summary>
        public static bool Serves(bool ofItsRealm, bool inItsRegion, double distance, bool inCombat) =>
            ofItsRealm && inItsRegion && distance <= FillsBotsWithin && !inCombat;

        // How many stand in the world: with none, a bot's turn costs one comparison.
        private static volatile int _standing;
        private const string BotLookedAt = "PvpRechargerLookedAt";

        /// <summary>
        /// An 8v8 bot that stands by a recharger of its realm, out of a fight, has its worn pieces filled, as the
        /// recharger fills a player's. The game's times between two discharges are not touched. True when a piece was filled.
        /// </summary>
        public static bool TryRefill(GameBot bot)
        {
            // (Asked on every turn of every bot: the cheap answers first.)
            if (_standing == 0 || bot is not { IsPvpBot: true, IsAlive: true } || bot.Inventory == null || bot.CurrentRegion == null)
                return false;
            long now = bot.CurrentRegion.Time;
            if (now - bot.TempProperties.GetProperty<long>(BotLookedAt) < BotsLookEveryMilliseconds)
                return false;
            bot.TempProperties.SetProperty(BotLookedAt, now);
            bool served;
            lock (Rechargers)
                served = Rechargers.Values.Any(recharger => Serves(recharger.Realm == bot.Realm, recharger.CurrentRegionID == bot.CurrentRegionID,
                    bot.GetDistanceTo(recharger), bot.InCombat));
            if (!served)
                return false;
            List<DbInventoryItem> filled = Fill(bot.Inventory.EquippedItems);
            if (filled.Count == 0)
                return false;
            PvpRecorder.Decision(bot, new { kind = "Recharge", score = filled.Count, piece = string.Join(", ", filled.Select(item => item.Name)) }, [], null);
            return true;
        }

        public override bool Interact(GamePlayer player)
        {
            if (!base.Interact(player))
                return false;
            TurnTo(player, 5000);
            Tell(player, Fill(player.Inventory.AllItems));
            return true;
        }

        public override bool ReceiveItem(GameLiving source, DbInventoryItem item)
        {
            if (source is not GamePlayer player || item == null)
                return false;
            Tell(player, Fill([item]));
            return true;
        }

        private void Tell(GamePlayer player, List<DbInventoryItem> filled)
        {
            if (filled.Count == 0)
            {
                SayTo(player, eChatLoc.CL_PopupWindow, "Nothing of yours needs charging. Come back when a piece has run low: it costs you nothing.");
                return;
            }
            player.Out.SendInventoryItemsUpdate(filled);
            SayTo(player, eChatLoc.CL_PopupWindow, $"Fully charged again, for nothing: {string.Join(", ", filled.Select(item => item.Name))}.");
        }

        private static readonly Dictionary<GameBot, PvpRecharger> Rechargers = [];

        /// <summary>Puts one beside a buffbot, not where its alchemist stands. Null when it could not be: the group plays without it.</summary>
        public static PvpRecharger SpawnBeside(GameBot buffbot, eRealm realm)
        {
            if (buffbot?.CurrentRegion == null)
                return null;
            // One whose buffbot left the world by another way than PvpArena.Remove does not stay behind.
            List<GameBot> left;
            lock (Rechargers)
                left = Rechargers.Keys.Where(other => other.ObjectState != eObjectState.Active).ToList();
            foreach (GameBot gone in left)
                RemoveWith(gone);
            RemoveWith(buffbot);

            (ushort model, string equipment) = LooksFor(realm);
            // Where no ground around the buffbot is level, the alchemist stands to its east and this one to its west.
            (int x, int y, int z, _) = PvpPotionSeller.SpotBeside(buffbot, PvpPotionSeller.PlaceOf(buffbot), -PvpPotionSeller.OnItsSpot);
            var recharger = new PvpRecharger
            {
                Name = "Recharger",
                GuildName = "Recharger",
                Realm = realm,
                Model = model,
                Size = 50,
                Level = 50,
                X = x,
                Y = y,
                Z = z,
                Heading = buffbot.Heading,
                CurrentRegionID = buffbot.CurrentRegionID,
                LoadedFromScript = true,
            };
            recharger.Flags |= eFlags.PEACE;
            recharger.LoadEquipmentTemplateFromDatabase(equipment);
            if (!recharger.AddToWorld())
            {
                recharger.Delete();
                return null;
            }
            lock (Rechargers)
            {
                Rechargers[buffbot] = recharger;
                _standing = Rechargers.Count;
            }
            return recharger;
        }

        /// <summary>Takes every one out of the world (PvpArena.Clear).</summary>
        public static void RemoveAll()
        {
            List<GameBot> all;
            lock (Rechargers)
                all = Rechargers.Keys.ToList();
            foreach (GameBot buffbot in all)
                RemoveWith(buffbot);
        }

        /// <summary>Takes the one of a buffbot out of the world with it.</summary>
        public static void RemoveWith(GameBot buffbot)
        {
            PvpRecharger recharger;
            lock (Rechargers)
            {
                if (buffbot == null || !Rechargers.Remove(buffbot, out recharger))
                    return;
                _standing = Rechargers.Count;
            }
            if (recharger.ObjectState != eObjectState.Deleted)
            {
                recharger.RemoveFromWorld();
                recharger.Delete();
            }
        }
    }
}
