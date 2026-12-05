using System.Collections.Generic;
using System.Linq;
using DOL.GS;

namespace DOL.AI.Brain
{
    public class TurretBrain : ControlledMobBrain
    {
        protected readonly List<GameLiving> _defensiveSpellTargets;

        protected virtual bool CheckLosBeforeCastingDefensiveSpells => false;
        protected virtual bool CheckLosBeforeCastingOffensiveSpells => true;

        public TurretBrain(GameLiving owner) : base(owner)
        {
            _defensiveSpellTargets = new();
        }

        public override int AggroRange
        {
            get
            {
                TurretPet body = Body as TurretPet;
                return body.TurretSpell.CalculateEffectiveRange(body);
            }
        }

        public override bool CheckSpells(eCheckSpellType type)
        {
            if (Body == null || AggressionState is eAggressionState.Passive)
                return false;

            Spell spell = (Body as TurretPet).TurretSpell;

            if (AnimistSingleTargetPolicy.AppliesTo(Owner))
            {
                if (!AnimistSingleTargetPolicy.IsSingleTargetPayload(spell)) return false;
                if (Body.IsCasting) return true;
            }

            if (spell == null || Body.GetSkillDisabledDuration(spell) != 0)
                return false;

            switch (type)
            {
                case eCheckSpellType.Defensive:
                {
                    if (spell.IsHarmful)
                        return false;

                    GameLiving target = FindTargetForDefensiveSpell(spell);

                    if (target != null)
                        return TrustCast(spell, eCheckSpellType.Defensive, target, CheckLosBeforeCastingDefensiveSpells);

                    break;
                }
                case eCheckSpellType.Offensive:
                {
                    if (!spell.IsHarmful)
                        return false;

                    GameLiving target = CalculateNextAttackTarget();

                    if (target != null)
                        return TrustCast(spell, eCheckSpellType.Offensive, target, CheckLosBeforeCastingOffensiveSpells);

                    break;
                }
            }

            return false;
        }

        protected override GameLiving CalculateNextAttackTarget() =>
            PvpTurret.AppliesTo(Owner) ? PvpAttackTarget() :
            AnimistSingleTargetPolicy.AppliesTo(Owner)
                ? AnimistSingleTargetPolicy.AssistTarget(Owner)
                : base.CalculateNextAttackTarget();

        /// <summary>8v8: an enemy in this turret's reach that is awake (bots/pvp/PvpTurret.cs); null when there is none.</summary>
        protected GameLiving PvpAttackTarget()
        {
            if (Owner is not GameBot { Brain: BotBrain owner } || owner.PvpEnemies is not { } enemies || Body is not TurretPet { TurretSpell: { } spell })
                return null;
            int reach = spell.CalculateEffectiveRange(Body);
            List<GameLiving> seen = GameLoop.GetListForTick<GameLiving>();
            foreach (GameLiving enemy in enemies)
            {
                if (enemy.IsAlive && enemy.ObjectState == GameObject.eObjectState.Active && enemy.CurrentRegion == Body.CurrentRegion)
                    seen.Add(enemy);
            }
            int members = seen.Count;
            foreach (GameNPC npc in Body.GetNPCsInRadius((ushort) reach))
            {
                if (npc.IsAlive && npc.Brain is not BomberBrain && npc.Brain is IControlledBrain theirs &&
                    theirs.GetLivingOwner() is { } master && enemies.Contains(master) && !seen.Contains(npc))
                    seen.Add(npc);
            }
            var views = new List<PvpTurretView>(seen.Count);
            for (int index = 0; index < seen.Count; index++)
            {
                GameLiving enemy = seen[index];
                views.Add(new PvpTurretView((int) Body.GetDistanceTo(enemy), enemy.IsMezzed, enemy == owner.PvpKillTarget, index >= members,
                    LivingHasEffect(enemy, spell)));
            }
            int chosen = PvpTurret.Choose(views, reach, IsMainPet, count => Util.Random(count - 1));
            return chosen >= 0 ? seen[chosen] : null;
        }

        protected override GameLiving FindTargetForDefensiveSpell(Spell spell)
        {
            int spellRange = spell.CalculateEffectiveRange(Body);

            // Clear the current list of invalid or already buffed targets before checking nearby players and NPCs.
            for (int i = _defensiveSpellTargets.Count - 1; i >= 0; i--)
            {
                GameLiving living = _defensiveSpellTargets[i];

                if (GameServer.ServerRules.IsAllowedToAttack(Body, living, true) ||
                    !living.IsAlive ||
                    LivingHasEffect(living, spell) ||
                    !Body.IsWithinRadius(living, (ushort) spellRange))
                {
                    _defensiveSpellTargets.SwapRemoveAt(i);
                }
            }

            foreach (GamePlayer player in Body.GetPlayersInRadius((ushort) spellRange))
            {
                if (GameServer.ServerRules.IsAllowedToAttack(Body, player, true) || !player.IsAlive || LivingHasEffect(player, spell))
                    continue;

                if (player == GetPlayerOwner())
                    return player;

                if (!_defensiveSpellTargets.Contains(player))
                    _defensiveSpellTargets.Add(player);
            }

            foreach (GameNPC npc in Body.GetNPCsInRadius((ushort) spellRange))
            {
                if (GameServer.ServerRules.IsAllowedToAttack(Body, npc, true) || !npc.IsAlive || LivingHasEffect(npc, spell))
                    continue;

                if (npc == Body || npc == GetLivingOwner())
                    return npc;

                if (!_defensiveSpellTargets.Contains(npc))
                    _defensiveSpellTargets.Add(npc);
            }

            return _defensiveSpellTargets.Count != 0 ? _defensiveSpellTargets[Util.Random(_defensiveSpellTargets.Count - 1)] : null;
        }

        protected virtual bool TrustCast(Spell spell, eCheckSpellType type, GameLiving target, bool checkLos)
        {
            if (AnimistSingleTargetPolicy.AppliesTo(Owner) &&
                (!AnimistSingleTargetPolicy.IsSingleTargetPayload(spell) ||
                 spell.IsHarmful && target != AnimistSingleTargetPolicy.AssistTarget(Owner)))
                return false;

            if (spell.IsPBAoE)
                return Body.CastSpell(spell, m_mobSpellLine);

            if (target != null)
            {
                Body.TargetObject = target;
                Body.StopAttack();
                return Body.CastSpell(spell, m_mobSpellLine, checkLos);
            }

            return false;
        }

        public override bool Stop()
        {
            if (!base.Stop())
                return false;

            _defensiveSpellTargets.Clear();
            return true;
        }

        #region AI

        public override void FollowOwner() { }

        public override void Follow(GameObject target) { }

        public override void Goto(GameObject target) { }

        public override void ComeHere() { }

        public override void Stay() { }

        #endregion
    }
}
