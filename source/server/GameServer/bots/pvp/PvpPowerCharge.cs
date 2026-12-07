using System;
using System.Collections.Generic;
using System.Linq;
using DOL.Database;
using DOL.GS.PacketHandler;
using DOL.GS.Spells;

namespace DOL.GS
{
    /// <summary>
    /// Part of <see cref="PvpWeights"/>: when an 8v8 bot discharges a worn piece that gives power or endurance.
    /// The owner, 2026-12-07, asked whether a bot is to do it: "Yes, bot should /use the item to regain power";
    /// and of the fighters: "You can add the fighter endurence charge items. Elixir could also help".
    /// </summary>
    public sealed class PvpPowerChargeWeights
    {
        /// <summary>False: no 8v8 bot discharges a piece or drinks an elixir.</summary>
        public bool Enabled { get; set; } = true;
        /// <summary>A caster or healer discharges with less than this share of its power left, in a fight.</summary>
        public int BelowPowerPercent { get; set; } = 40;
        /// <summary>A fighter discharges, or drinks, with less than this share of its endurance left, in a fight.</summary>
        public int BelowEndurancePercent { get; set; } = 30;
        /// <summary>False: a fighter drinks no elixir of endurance; its worn pieces are all it has.</summary>
        public bool DrinksElixir { get; set; } = true;
    }

    /// <summary>What a piece gives its wearer.</summary>
    public enum PvpChargeGives { Power, Endurance }

    /// <summary>What an 8v8 bot sees when it asks itself whether to discharge a piece.</summary>
    /// <param name="InFight">An enemy stands within engage range.</param>
    /// <param name="Helpless">It is dead, asleep or stunned: the game lets it discharge nothing.</param>
    /// <param name="Power">Its power; for a fighter, its endurance.</param>
    /// <param name="MaxPower">That when full.</param>
    /// <param name="SinceItsLastMilliseconds">Since it last discharged a piece.</param>
    /// <param name="BetweenTwoMilliseconds">What the game makes it wait between two pieces.</param>
    public readonly record struct PvpPowerChargeView(bool InFight, bool Helpless, int Power, int MaxPower,
        long SinceItsLastMilliseconds, long BetweenTwoMilliseconds);

    /// <summary>A worn piece with a charge that gives power or endurance, or an elixir in the pack that does.</summary>
    /// <param name="Use">Which of the piece's two charges: 1 or 2.</param>
    /// <param name="Gives">The power, or the endurance, one charge gives its wearer.</param>
    /// <param name="Charges">The charges it has left.</param>
    /// <param name="Ready">The piece's own time between two uses is over, and its wearer is of its level.</param>
    /// <param name="Elixir">It is drunk from the pack, not worn: it has its own time and does not wait on the worn pieces.</param>
    public readonly record struct PvpPowerPiece(DbInventoryItem Item, int Use, int Gives, int Charges, bool Ready, bool Elixir = false);

    /// <summary>
    /// A worn piece that gives power or endurance, for an 8v8 bot (docs/PVP-8V8-ROADMAP.md, M13.82). The pieces
    /// are the game's and do for the bot what they do for a player (GamePlayer.UseSlot and UseItemCharge): a
    /// worn piece is discharged, not while asleep or stunned, a charge is spent, and after one no other piece is
    /// discharged for two minutes, nor this one before its own time. The charge of a worn piece lands at once,
    /// whatever cast its spell is listed with: UseItemCharge starts the spell and runs no cast (the Darkspire
    /// cloaks and belts and the endurance stones are listed with three seconds). An elixir is drunk from the
    /// pack as a player drinks one (GamePlayer.UseSlot): it has its own time, and the worn pieces' two minutes
    /// do not hold it back.
    ///
    /// Only when is the bot's choice, and that is this file: in a fight, a caster or healer low on power, or a
    /// fighter low on endurance, discharges or drinks what gives it the most of what it lacks. Each for what
    /// its kind runs on (PvpTemplateOutfitter.WearsPowerPieces): a fighter with some power does not spend its
    /// two minutes on that. No other kind of bot does it.
    /// </summary>
    public static class PvpPowerCharge
    {
        /// <summary>What the game makes a player wait between two discharged pieces (GamePlayer.UseItemCharge).</summary>
        public const long BetweenTwoMilliseconds = 2 * 60_000;

        /// <summary>The power a charge of this value gives: a number, or below nothing a share in hundredths of its wearer's power.</summary>
        public static int Gives(double value, int maxPower) =>
            (int)Math.Round(value < 0 ? value * -0.01 * maxPower : value);

        /// <summary>
        /// The endurance a charge of this value gives. A number; below nothing the game means a share in
        /// hundredths, and rounds the share itself to none or all (EnduranceHealSpellHandler: -60 and -80 fill
        /// the bar, -40 gives nothing). Counted as the game does it.
        /// </summary>
        public static int GivesEndurance(double value, int maxEndurance) =>
            value < 0 ? (int)Math.Round(value * -0.01) * maxEndurance : (int)Math.Round(value);

        /// <summary>True when the bot is to discharge a piece now: a caster or healer, for its power.</summary>
        public static bool Discharges(PvpPowerChargeView view, PvpPowerChargeWeights weights) =>
            Discharges(view, weights, PvpChargeGives.Power);

        /// <summary>True when the bot is to discharge a piece now, for what its kind runs on.</summary>
        public static bool Discharges(PvpPowerChargeView view, PvpPowerChargeWeights weights, PvpChargeGives gives) =>
            weights.Enabled && view.InFight && !view.Helpless && view.MaxPower > 0 &&
            view.Power * 100L < (long)(gives == PvpChargeGives.Power ? weights.BelowPowerPercent : weights.BelowEndurancePercent) * view.MaxPower &&
            view.SinceItsLastMilliseconds >= view.BetweenTwoMilliseconds;

        /// <summary>True when the bot is to drink an elixir now: as for a piece, but the worn pieces' two minutes do not count.</summary>
        public static bool Drinks(PvpPowerChargeView view, PvpPowerChargeWeights weights, PvpChargeGives gives) =>
            weights.DrinksElixir && Discharges(view with { SinceItsLastMilliseconds = long.MaxValue, BetweenTwoMilliseconds = 0 }, weights, gives);

        /// <summary>
        /// The piece to discharge: of those with a charge left and ready, the one that gives the most of what the
        /// bot lacks; of two that give as much, the one with more charges. Null when there is none.
        /// </summary>
        public static PvpPowerPiece? Pick(IEnumerable<PvpPowerPiece> pieces, int lacks)
        {
            PvpPowerPiece? best = null;
            foreach (PvpPowerPiece piece in pieces)
            {
                if (!piece.Ready || piece.Charges < 1 || piece.Gives < 1)
                    continue;
                int gives = Math.Min(piece.Gives, lacks), most = best is { } held ? Math.Min(held.Gives, lacks) : -1;
                if (gives > most || gives == most && piece.Charges > best.Value.Charges)
                    best = piece;
            }
            return best;
        }

        /// <summary>True for a charge that gives its wearer that. (Its listed cast does not count: see the class.)</summary>
        public static bool GivesItsWearer(Spell spell, PvpChargeGives gives) =>
            spell is { Target: eSpellTarget.SELF } &&
            spell.SpellType == (gives == PvpChargeGives.Power ? eSpellType.PowerHeal : eSpellType.EnduranceHeal);

        /// <summary>True for an elixir a bot drinks in a fight: a potion of the pack (GamePlayer.UseSlot), with no cast.</summary>
        public static bool IsElixir(int objectType, int itemType, double castTime) =>
            objectType == (int)eObjectType.Magical && itemType == (int)eInventorySlot.FirstBackpack && castTime <= 0;

        private static string ElixirTime(Spell spell) => $"{GamePlayer.NEXT_POTION_AVAIL_TIME}_Type{spell.SharedTimerGroup}";

        /// <summary>The worn pieces of the bot with such a charge, and the elixirs in its pack.</summary>
        public static List<PvpPowerPiece> PiecesOf(GameBot bot, PvpChargeGives gives = PvpChargeGives.Power, bool worn = true, bool elixirs = false)
        {
            var pieces = new List<PvpPowerPiece>();
            long now = bot.CurrentRegion.Time;
            int most = gives == PvpChargeGives.Power ? bot.MaxMana : bot.MaxEndurance;
            int Gives(Spell spell) => gives == PvpChargeGives.Power ? PvpPowerCharge.Gives(spell.Value, most) : GivesEndurance(spell.Value, most);
            static int LevelFor(DbInventoryItem item) => item.Template.LevelRequirement > 0 ? item.Template.LevelRequirement : Math.Min(50, item.Level);
            if (worn)
            {
                SpellLine line = SkillBase.GetSpellLine(GlobalSpellsLines.Item_Effects);
                foreach (DbInventoryItem item in bot.Inventory?.EquippedItems ?? [])
                {
                    if (item.SpellID == 0 && item.SpellID1 == 0)
                        continue;
                    long itsOwn = bot.TempProperties.GetProperty<long>("ITEMREUSEDELAY" + item.Id_nb);
                    bool ready = LevelFor(item) <= bot.Level && (itsOwn == 0 || now - itsOwn >= item.CanUseEvery * 1000L);
                    foreach ((int use, int id, int charges) in new[] { (1, item.SpellID, item.Charges), (2, item.SpellID1, item.Charges1) })
                    {
                        if (id != 0 && SkillBase.FindSpell(id, line) is { } spell && GivesItsWearer(spell, gives))
                            pieces.Add(new(item, use, Gives(spell), charges, ready));
                    }
                }
            }
            if (elixirs)
            {
                SpellLine line = SkillBase.GetSpellLine(GlobalSpellsLines.Potions_Effects);
                foreach (DbInventoryItem item in bot.Inventory?.GetItemRange(eInventorySlot.FirstBackpack, eInventorySlot.LastBackpack) ?? [])
                {
                    if (item.SpellID != 0 && SkillBase.FindSpell(item.SpellID, line) is { } spell && GivesItsWearer(spell, gives) &&
                        IsElixir(item.Object_Type, item.Item_Type, spell.CastTime))
                        pieces.Add(new(item, 1, Gives(spell), item.Charges,
                            LevelFor(item) <= bot.Level && bot.TempProperties.GetProperty<long>(ElixirTime(spell)) <= now, true));
                }
            }
            return pieces;
        }

        /// <summary>Discharges a piece, or drinks an elixir, when the bot's situation calls for it. True when it did.</summary>
        public static bool TryDischarge(GameBot bot)
        {
            // (Asked on every turn of every bot: the cheap answers first.)
            if (bot is not { IsPvpBot: true, IsAlive: true } || bot.CurrentRegion == null || bot.PvpBuild == null)
                return false;
            PvpPowerChargeWeights weights = PvpWeights.Of(bot).PowerCharge;
            PvpChargeGives gives = PvpTemplateOutfitter.WearsPowerPieces(bot.PvpBuild) ? PvpChargeGives.Power : PvpChargeGives.Endurance;
            (int has, int most, int below) = gives == PvpChargeGives.Power
                ? (bot.Mana, bot.MaxMana, weights.BelowPowerPercent)
                : (bot.Endurance, bot.MaxEndurance, weights.BelowEndurancePercent);
            if (!weights.Enabled || most <= 0 || has * 100L >= (long)below * most)
                return false;
            long now = bot.CurrentRegion.Time;
            long last = bot.TempProperties.GetProperty<long>(GamePlayer.LAST_CHARGED_ITEM_USE_TICK);
            var enemies = (bot.Brain as AI.Brain.BotBrain)?.PvpEnemies;
            var view = new PvpPowerChargeView(
                enemies != null && enemies.Any(enemy => enemy.IsAlive && bot.IsWithinRadius(enemy, PvpScrim.EngageRange)),
                bot.IsMezzed || bot.IsStunned, has, most,
                last == 0 ? long.MaxValue : now - last, bot.TempProperties.GetProperty<long>(GamePlayer.ITEM_USE_DELAY));
            bool worn = Discharges(view, weights, gives), drinks = gives == PvpChargeGives.Endurance && Drinks(view, weights, gives);
            if (!worn && !drinks || Pick(PiecesOf(bot, gives, worn, drinks), most - has) is not { } piece)
                return false;

            // As GamePlayer.UseItemCharge does it for a player's worn piece, and GamePlayer.UseSlot for a potion.
            SpellLine line = SkillBase.GetSpellLine(piece.Elixir ? GlobalSpellsLines.Potions_Effects : GlobalSpellsLines.Item_Effects);
            Spell spell = SkillBase.FindSpell(piece.Use == 1 ? piece.Item.SpellID : piece.Item.SpellID1, line);
            ISpellHandler handler = spell == null ? null : ScriptMgr.CreateSpellHandler(bot, spell, line);
            if (handler == null || !piece.Elixir && !handler.CheckBeginCast(bot))
                return false;
            if (piece.Elixir)
                bot.Emote(eEmote.Drink);
            if (!handler.StartSpell(bot, piece.Item))
                return false;
            if (piece.Elixir)
            {
                if (--piece.Item.Charges < 1)
                    bot.Inventory.RemoveItem(piece.Item);
                bot.TempProperties.SetProperty(ElixirTime(spell), piece.Item.CanUseEvery * 1000L + now);
            }
            else
            {
                if (piece.Use == 1 && piece.Item.MaxCharges > 0)
                    piece.Item.Charges--;
                else if (piece.Use == 2 && piece.Item.MaxCharges1 > 0)
                    piece.Item.Charges1--;
                bot.TempProperties.SetProperty(GamePlayer.LAST_CHARGED_ITEM_USE_TICK, now);
                bot.TempProperties.SetProperty(GamePlayer.ITEM_USE_DELAY, BetweenTwoMilliseconds);
                bot.TempProperties.SetProperty("ITEMREUSEDELAY" + piece.Item.Id_nb, now);
            }
            int gained = (gives == PvpChargeGives.Power ? bot.Mana : bot.Endurance) - has;
            PvpRecorder.Decision(bot, new
            {
                kind = gives == PvpChargeGives.Power ? "PowerCharge" : piece.Elixir ? "EnduranceElixir" : "EnduranceCharge",
                score = gained, piece = piece.Item.Name, left = piece.Charges - 1,
            }, [], null);
            return true;
        }
    }
}
