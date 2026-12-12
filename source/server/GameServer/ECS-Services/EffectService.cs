using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading;
using DOL.AI.Brain;
using DOL.GS.PacketHandler;
using DOL.GS.Spells;
using DOL.Logging;
using DOL.Timing;
using ECS.Debug;

namespace DOL.GS
{
    public sealed class EffectService : GameServiceBase
    {
        private static readonly Logger log = LoggerManager.Create(MethodBase.GetCurrentMethod().DeclaringType);

        private List<ECSGameEffect> _list;
        private int _lastValidIndex;

        public static EffectService Instance { get; }

        static EffectService()
        {
            Instance = new();
        }

        public override void Tick()
        {
            ProcessPostedActionsParallel();

            try
            {
                _list = ServiceObjectStore.UpdateAndGetAll<ECSGameEffect>(ServiceObjectType.Effect, out _lastValidIndex);
            }
            catch (Exception e)
            {
                if (log.IsErrorEnabled)
                    log.Error($"{nameof(ServiceObjectStore.UpdateAndGetAll)} failed. Skipping this tick.", e);

                _lastValidIndex = -1;
                return;
            }

            GameLoop.ExecuteForEach(_list, _lastValidIndex + 1, TickInternal);

            if (Diagnostics.CheckServiceObjectCount)
                Diagnostics.PrintServiceObjectCount(ServiceName, ref EntityCount, _list.Count);
        }

        private static void TickInternal(ECSGameEffect effect)
        {
            try
            {
                if (Diagnostics.CheckServiceObjectCount)
                    Interlocked.Increment(ref Instance.EntityCount);

                long startTick = MonotonicTime.NowMs;
                TickEffect(effect);
                long stopTick = MonotonicTime.NowMs;

                if (stopTick - startTick > Diagnostics.LongTickThreshold)
                    log.Warn($"Long {Instance.ServiceName}.{nameof(TickInternal)} for {effect.Owner.Name}({effect.Owner.ObjectID}) Effect: {effect.EffectType} Time: {stopTick - startTick}ms");
            }
            catch (Exception e)
            {
                GameServiceUtils.HandleServiceException(e, Instance.ServiceName, effect, effect.Owner);
            }
        }

        private static void TickEffect(ECSGameEffect effect)
        {
            if (effect is ECSGameAbilityEffect abilityEffect)
                TickAbilityEffect(abilityEffect);
            else if (effect is ECSGameSpellEffect spellEffect)
                TickSpellEffect(spellEffect);
        }

        static void TickAbilityEffect(ECSGameAbilityEffect abilityEffect)
        {
            if (abilityEffect.NextTick != 0 && GameServiceUtils.ShouldTick(abilityEffect.NextTick))
            {
                abilityEffect.OnEffectPulse();
                abilityEffect.NextTick += abilityEffect.PulseFreq;
            }

            if (abilityEffect.Duration > 0 && GameServiceUtils.ShouldTick(abilityEffect.ExpireTick))
                abilityEffect.End();
        }

        static void TickSpellEffect(ECSGameSpellEffect spellEffect)
        {
            ISpellHandler spellHandler = spellEffect.SpellHandler;
            Spell spell = spellHandler.Spell;
            GameLiving caster = spellHandler.Caster;
            bool isConcentrationEffect = spellEffect.IsConcentrationEffect() && !spell.IsFocus;

            if (isConcentrationEffect && spellEffect.IsAllowedToPulse)
            {
                TickConcentrationEffect(spellEffect);
                return;
            }

            if (GameServiceUtils.ShouldTick(spellEffect.ExpireTick))
            {
                // A pulse effect cancels its own child effects to prevent them from being cancelled and immediately reapplied.
                // So only cancel them if their source is no longer active.
                if (spellHandler.PulseEffect?.IsActive != true)
                {
                    spellEffect.End();
                    return;
                }
            }

            // Make sure the effect actually has a next tick scheduled since some spells are marked as pulsing but actually don't.
            if (spellEffect.IsAllowedToPulse)
                TickPulsingEffect(spellEffect, spell, spellHandler, caster);
        }

        static void TickConcentrationEffect(ECSGameSpellEffect spellEffect)
        {
            if (!GameServiceUtils.ShouldTick(spellEffect.NextTick))
                return;

            ISpellHandler spellHandler = spellEffect.SpellHandler;
            GameLiving caster = spellHandler.Caster;

            // Only discard concentration from dormant ambient NPCs. GameBots
            // (persistent or temporary) are player-like casters, not scenery:
            // ending their buffs off-screen makes upkeep repeatedly preempt
            // travel until a human arrives. Their owned pets also remain live.
            // Reuse the cached gameplay-vicinity flag for ordinary NPCs; never
            // fabricate client visibility or scan for players on effect pulses.
            if (caster is GameNPC npcCaster &&
                (!npcCaster.IsAlive || npcCaster.ObjectState != GameObject.eObjectState.Active ||
                 (npcCaster is not GameBot && !npcCaster.IsVisibleToPlayersOrBots &&
                  !(npcCaster.Brain is IControlledBrain controlled &&
                    controlled.GetLivingOwner() is GameBot { IsAlive: true, ObjectState: GameObject.eObjectState.Active }))))
            {
                spellEffect.End();
                return;
            }

            spellEffect.Owner.effectListComponent.HandleConcentrationEffectRangeCheck(spellEffect);
            spellEffect.NextTick += spellEffect.PulseFreq;
        }

        static void TickPulsingEffect(ECSGameSpellEffect spellEffect, Spell spell, ISpellHandler spellHandler, GameLiving caster)
        {
            if (!GameServiceUtils.ShouldTick(spellEffect.NextTick))
                return;

            // Not every pulsing effect is a `ECSPulseEffect`. Snares and roots decreasing effect are also handled as pulsing spells for example.
            if (spellEffect is ECSPulseEffect pulseEffect)
            {
                // A song does not outlive its singer. Dying ends every effect on a living but the pulse itself
                // (EffectListComponent.CancelAll goes over GetEffects, which leaves pulse effects out), so a dead
                // singer's song went on pulsing on its group. The owner, 2026-11-22, the last of a group alive in a
                // roam: "I still had endurance up and running"; in that recording the group's Bard had died seven
                // minutes before, and its endurance song was on the player until the group stood up again.
                // (Dead and in the world: a singer between two regions is not alive either, and its song is not this one's to end.)
                if (caster.ObjectState is GameObject.eObjectState.Active && !caster.IsAlive)
                {
                    pulseEffect.End();
                    return;
                }

                // This should be unreachable.
                if (!caster.ActivePulseSpells.ContainsKey(spell.SpellType))
                {
                    pulseEffect.End();
                    return;
                }

                // Pulsing effects still tick normally but don't cast any spell if the caster is crowd controlled.
                // They also don't buffer, meaning the CC expiring doesn't necessarily make the pulsing effect tick immediately.
                // Accurate 1.65 behavior.
                if (!caster.IsCrowdControlled)
                {
                    if (spell.PulsePower > 0)
                    {
                        int pulsePower = BotSpellPower.PulseCost(caster, spell);
                        if (caster.Mana >= pulsePower)
                        {
                            caster.Mana -= pulsePower;
                            spellHandler.StartSpell(null);
                        }
                        else
                        {
                            if (caster is not GameBot)
                                (spellHandler as SpellHandler).MessageToCaster("You do not have enough power and your spell was canceled.", eChatType.CT_SpellExpires);
                            pulseEffect.End();
                            return;
                        }
                    }
                    else
                        spellHandler.StartSpell(null);

                    if (spell.IsHarmful && spell.SpellType is not eSpellType.SpeedDecrease)
                    {
                        if (!pulseEffect.Owner.IsCrowdControlled)
                            (spellHandler as SpellHandler).SendCastAnimation();
                    }
                }

                foreach (var pair in pulseEffect.ChildEffects)
                {
                    ECSGameSpellEffect childEffect = pair.Value;

                    if (GameServiceUtils.ShouldTick(childEffect.ExpireTick))
                    {
                        // Don't stop effects that were replaced.
                        // `ChildEffects` isn't updated when this happens and still keeps a reference.
                        // Primarily affects speed songs.
                        if (childEffect.IsBeingReplaced)
                        {
                            pulseEffect.RemoveChildIfCurrent(pair.Key, childEffect);
                            continue;
                        }

                        childEffect.End();
                        pulseEffect.RemoveChildIfCurrent(pair.Key, childEffect);
                    }
                }
            }
            else if (spellEffect is not ECSImmunityEffect && spellEffect.EffectType is not eEffect.Pulse && spell.IsSnare)
            {
                double factor = 2.0 - (spellEffect.Duration - spellEffect.GetRemainingTimeForClient()) / (spellEffect.Duration * 0.5);

                if (factor < 0)
                    factor = 0;
                else if (factor > 1)
                    factor = 1;

                factor *= spellEffect.Effectiveness; // Includes critical hit.
                // Only a snare that is on its owner slows it. An effect ends at once (ECSGameEffect.End, under its owner's
                // effect lock), but it stays in this tick's list: a root broken by damage while the effects were being
                // ticked was ticked once more after its end, and the slow it set then was nobody's to take off. The owner,
                // 2026-12-12: "Is my eldritch overburden? He's only walking and we are always waiting for him"; it had
                // moved at 17% of its speed for seven minutes, since a Sorcerer's root on it was broken 32 seconds in.
                // Looked at again after the slow is set, because the end may come between the two: an effect is marked as
                // ending or being disabled before its slow is taken off (ECSGameEffect.End, Disable).
                if (!spellEffect.IsActive || !spellEffect.CanChangeState)
                    return;

                spellEffect.Owner.BuffBonusMultCategory1.Set((int) eProperty.MaxSpeed, spellEffect, 1.0 - spellEffect.SpellHandler.Spell.Value * factor * 0.01);

                if (!spellEffect.IsActive || !spellEffect.CanChangeState)
                {
                    spellEffect.Owner.BuffBonusMultCategory1.Remove((int) eProperty.MaxSpeed, spellEffect);
                    spellEffect.Owner.OnMaxSpeedChange();
                    return;
                }

                spellEffect.Owner.OnMaxSpeedChange();

                if (factor <= 0)
                {
                    spellEffect.End();
                    return;
                }
            }

            spellEffect.OnEffectPulse();
            spellEffect.NextTick += spellEffect.PulseFreq;
        }
    }
}
