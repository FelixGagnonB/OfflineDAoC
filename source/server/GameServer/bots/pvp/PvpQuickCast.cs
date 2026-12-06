using System;
using System.Collections.Generic;
using System.Linq;
using DOL.GS.SkillHandler;

namespace DOL.GS
{
    /// <summary>
    /// Part of <see cref="PvpWeights"/>: when an 8v8 bot presses Quickcast. The owner, 2026-11-19, of the
    /// Eldritch that clears pets with its point-blank spell: "using quick cast if needed"; and on
    /// 2026-12-06: "We need to add quickcast to bots/companion".
    /// </summary>
    public sealed class PvpQuickCastWeights
    {
        /// <summary>False: no 8v8 bot presses it.</summary>
        public bool Enabled { get; set; } = true;
        /// <summary>Pressed with at least this share of its power left: the spell costs twice its power.</summary>
        public int AtPowerAbovePercent { get; set; } = 15;
        /// <summary>
        /// What it is spent on: the kinds of spell (the game's spell types) a bot casts while it is up. The
        /// owner, 2026-12-06: "Quickcast should not be use for instant debuff or castable debuff." In the
        /// first evening of bots with it, of 93 spells begun after a press 34 were direct damage, 13 a
        /// nearsight, 9 a mez, 8 a disease, 7 a lifedrain, and a resistance debuff, a heal over time and
        /// pets of every kind were among the rest: it went on whatever the bot cast next. Now damage, a
        /// mez, stun or root, a nearsight, an amnesia, a cure or a heal for a friend, and the Theurgist's
        /// pet; any other spell with a cast time waits until it has lapsed or been taken back. (An
        /// instant never uses it: the game spends it on a spell with a cast time only.)
        /// </summary>
        public List<string> SpentOn { get; set; } =
        [
            nameof(eSpellType.DirectDamage), nameof(eSpellType.DirectDamageWithDebuff), nameof(eSpellType.DamageSpeedDecrease),
            nameof(eSpellType.Lifedrain), nameof(eSpellType.Bolt), nameof(eSpellType.Mesmerize), nameof(eSpellType.Stun),
            nameof(eSpellType.SpeedDecrease), nameof(eSpellType.Nearsight), nameof(eSpellType.Amnesia), nameof(eSpellType.CureMezz),
            nameof(eSpellType.Heal), nameof(eSpellType.SummonTheurgistPet),
        ];
        /// <summary>
        /// Pressed, and then nothing keeps it from casting any more (it ran clear, or its attacker was
        /// put to sleep): it presses it again to take it back, as a player does, so that its next spell
        /// costs what it costs and the thirty seconds are not spent. The owner, 2026-12-06: "If the bot
        /// press quickcast, then run to gain space, will it press it again to cancel the quickcast?"
        /// </summary>
        public bool TakenBackWhenFree { get; set; } = true;
        /// <summary>Pressed and not used (the bot was moved, or had nothing to cast): not pressed again for this long.</summary>
        public int PressedAgainAfterSeconds { get; set; } = 10;
    }

    /// <summary>What an 8v8 bot sees when it asks itself whether to press Quickcast.</summary>
    /// <param name="HasIt">Its class has the ability.</param>
    /// <param name="Up">It has pressed it and not cast yet.</param>
    /// <param name="KeptFromCasting">Somebody's blow or spell keeps it from beginning a cast.</param>
    /// <param name="InFight">An enemy stands within engage range.</param>
    /// <param name="Busy">It is casting, asleep, stunned, silenced, sitting or on the move: it could not cast now.</param>
    /// <param name="Concentrating">Mastery of Concentration runs: it casts through the blows already.</param>
    /// <param name="SinceItsSpellMilliseconds">Since its last quick cast spell: the game gives it back after thirty seconds.</param>
    /// <param name="SincePressedMilliseconds">Since it last pressed it.</param>
    /// <param name="PowerPercent">Its power.</param>
    public readonly record struct PvpQuickCastView(bool HasIt, bool Up, bool KeptFromCasting, bool InFight, bool Busy, bool Concentrating,
        long SinceItsSpellMilliseconds, long SincePressedMilliseconds, int PowerPercent);

    /// <summary>
    /// Quickcast for an 8v8 bot (docs/PVP-8V8-ROADMAP.md, M4.4 and M13.80). The ability is the game's own
    /// and does for the bot what it does for a player (skillhandler/QuickCastAbilityHandler.cs,
    /// spells/SpellHandler.cs, GameLiving.CalculateCastingTime): the next spell with a cast time takes two
    /// seconds, cannot be interrupted and costs twice its power; it lapses after three seconds unused, is
    /// not pressed in attack mode, and comes back thirty seconds after its spell. Only when it is
    /// pressed, what it is spent on and when it is taken back are the bot's choice, and that is this
    /// file: a caster that a blow keeps from casting presses it, and its next turn finds the cast open
    /// (BotBrain.PvpRotation.cs, the heals in BotBrain.cs). The classes that have it are the game's:
    /// the casters, and none of the healers. No other kind of bot has it.
    /// </summary>
    public static class PvpQuickCast
    {
        private const string PressedTick = "pvp_quick_cast_pressed_tick";
        /// <summary>True when the bot has pressed Quickcast and has not cast with it yet.</summary>
        public static bool Up(GameLiving living) =>
            living != null && EffectListService.GetAbilityEffectOnTarget(living, eEffect.QuickCast) != null;

        /// <summary>True when Quickcast is worth pressing now.</summary>
        public static bool Presses(PvpQuickCastView view, PvpQuickCastWeights weights) =>
            weights.Enabled && view.HasIt && !view.Up && view.KeptFromCasting && view.InFight && !view.Busy && !view.Concentrating &&
            view.SinceItsSpellMilliseconds >= QuickCastAbilityHandler.DISABLE_DURATION &&
            view.SincePressedMilliseconds >= weights.PressedAgainAfterSeconds * 1_000L &&
            view.PowerPercent >= weights.AtPowerAbovePercent;

        /// <summary>True for a spell that is cast while Quickcast is up (<see cref="PvpQuickCastWeights.SpentOn"/>); an instant always is, it does not use it.</summary>
        public static bool SpentOn(eSpellType type, int castTime, PvpQuickCastWeights weights) =>
            castTime <= 0 || weights.SpentOn.Contains(type.ToString(), StringComparer.OrdinalIgnoreCase);

        /// <summary>True when an 8v8 bot that has Quickcast up leaves this spell for later.</summary>
        public static bool Withholds(GameBot bot, Spell spell) =>
            bot is { IsPvpBot: true } && spell is { CastTime: > 0 } && Up(bot) && !SpentOn(spell.SpellType, spell.CastTime, PvpWeights.Of(bot).QuickCast);

        /// <summary>True when a Quickcast that is up is taken back (<see cref="PvpQuickCastWeights.TakenBackWhenFree"/>).</summary>
        public static bool TakesBack(bool up, bool keptFromCasting, bool casting, PvpQuickCastWeights weights) =>
            weights.TakenBackWhenFree && up && !keptFromCasting && !casting;

        /// <summary>Presses Quickcast when the bot's situation calls for it. True when it was pressed.</summary>
        public static bool TryPress(GameBot bot)
        {
            // (Asked on every turn of every bot: the cheap answers first.)
            if (bot is not { IsPvpBot: true, IsAlive: true })
                return false;
            if (!bot.IsBeingInterruptedByOther)
            {
                // Pressed a moment ago and free now: it takes it back.
                long pressed = bot.TempProperties.GetProperty<long>(PressedTick);
                if (pressed > 0 && GameLoop.GameLoopTime - pressed <= 2 * QuickCastECSGameEffect.DURATION &&
                    EffectListService.GetAbilityEffectOnTarget(bot, eEffect.QuickCast) is QuickCastECSGameEffect up &&
                    TakesBack(true, false, bot.IsCasting, PvpWeights.Of(bot).QuickCast))
                {
                    up.Cancel(true);
                    PvpRecorder.Decision(bot, new { kind = "QuickCastOff", score = (int)(GameLoop.GameLoopTime - pressed) }, [], null);
                }
                return false;
            }
            PvpBuffArchetype archetype = PvpMember.ArchetypeOf(bot);
            if (archetype == PvpBuffArchetype.Melee || bot.CurrentRegion == null)
                return false;
            PvpQuickCastWeights weights = PvpWeights.Of(bot).QuickCast;
            if (!weights.Enabled || !bot.HasAbility(Abilities.Quickcast))
                return false;
            var enemies = (bot.Brain as AI.Brain.BotBrain)?.PvpEnemies;
            long now = GameLoop.GameLoopTime;
            var view = new PvpQuickCastView(true, Up(bot), true,
                enemies != null && enemies.Any(enemy => enemy.IsAlive && bot.IsWithinRadius(enemy, PvpScrim.EngageRange)),
                bot.IsCasting || bot.IsMezzed || bot.IsStunned || bot.IsSilenced || bot.IsSitting || bot.IsMoving,
                bot.effectListComponent.ContainsEffectForEffectType(eEffect.MasteryOfConcentration),
                bot.CurrentRegion.Time - bot.TempProperties.GetProperty<long>(GamePlayer.QUICK_CAST_CHANGE_TICK),
                now - bot.TempProperties.GetProperty<long>(PressedTick),
                bot.ManaPercent);
            if (!Presses(view, weights))
                return false;
            // The game does not let it be pressed in attack mode: a caster that was swinging its staff lowers it first.
            if (bot.attackComponent.AttackState)
                bot.StopAttack();
            bot.TempProperties.SetProperty(PressedTick, now);
            ECSGameEffectFactory.Create(new(bot, QuickCastECSGameEffect.DURATION, 1), static (in i) => new QuickCastECSGameEffect(i));
            PvpRecorder.Decision(bot, new { kind = "QuickCast", score = view.PowerPercent }, [], null);
            return true;
        }
    }
}
