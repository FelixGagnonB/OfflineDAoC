using System.Collections.Generic;
using DOL.GS;
using NUnit.Framework;

namespace DOL.UnitTests
{
    [TestFixture]
    public class UT_PvpPeel
    {
        [Test]
        public void AfterTheSlamTheShieldFighterGoesForTheOtherOne()
        {
            // The owner, 2026-11-19: two Blademasters on a Cleric; the Paladin slammed one and stayed on it.
            var weights = new PvpPeelWeights();
            var slammed = new PvpPeelView(0, OnWard: true, OnBackline: false, OnSelf: false, IsKill: false, CanStun: false,
                Mezzed: false, FromWard: 100, IsCurrent: true, Stunned: true);
            var other = new PvpPeelView(1, OnWard: true, OnBackline: false, OnSelf: false, IsKill: false, CanStun: true,
                Mezzed: false, FromWard: 300, IsCurrent: false);
            Assert.That(PvpPeel.ChooseTarget([slammed, other], weights, out _), Is.EqualTo(1));
            // As it was: the one it was on already won.
            Assert.That(PvpPeel.ChooseTarget([slammed, other], new PvpPeelWeights { Stunned = 0 }, out _), Is.EqualTo(0));
            // With nobody else to go for it stays on the stunned one.
            Assert.That(PvpPeel.ChooseTarget([slammed], weights, out _), Is.EqualTo(0));
        }

        private static readonly PvpPeelWeights Weights = new();

        private static PvpWardView Ward(int id, PvpBuffArchetype archetype, int attackers = 0, int health = 100, int distance = 200,
            bool current = false, bool guardedByAnother = false) =>
            new(id, archetype, attackers, health, distance, current, guardedByAnother);

        private static PvpPeelView Enemy(int id, bool onWard = false, bool onBackline = false, bool onSelf = false, bool kill = false,
            bool canStun = true, bool mezzed = false, int fromWard = 150, bool current = false, bool coming = false) =>
            new(id, onWard, onBackline, onSelf, kill, canStun, mezzed, fromWard, current, coming);

        [Test]
        public void AFighterRunningAtTheHealersIsMetOnTheWayIn()
        {
            // A Skald 600 units out and running at a Druid: the Hero goes to meet it. Before, nobody looked at it until it was hitting the Druid.
            Assert.That(PvpPeel.ChooseTarget([Enemy(0, coming: true, fromWard: 600)], Weights, out _), Is.EqualTo(0));
            Assert.That(PvpPeel.Describe(Enemy(0, coming: true)), Is.EqualTo("Intercept"));
            // Still far off, the Hero stays where guard works.
            Assert.That(PvpPeel.ChooseTarget([Enemy(0, coming: true, canStun: false, fromWard: 1_400)], Weights, out _), Is.EqualTo(-1));
            // One already hitting its ward comes first.
            Assert.That(PvpPeel.ChooseTarget([Enemy(0, coming: true, fromWard: 600), Enemy(1, onWard: true)], Weights, out _), Is.EqualTo(1));
            // An enemy that is merely near and on nobody is left alone, as before.
            Assert.That(PvpPeel.ChooseTarget([Enemy(0, fromWard: 300)], Weights, out _), Is.EqualTo(-1));
        }

        [Test]
        public void WithNobodyAttackedAHealerIsGuardedBeforeACaster()
        {
            List<PvpWardView> wards = [Ward(0, PvpBuffArchetype.Caster), Ward(1, PvpBuffArchetype.Healer)];
            Assert.That(PvpPeel.ChooseWard(wards, Weights), Is.EqualTo(1));
        }

        [Test]
        public void TheGroupmateUnderAttackIsGuarded()
        {
            List<PvpWardView> wards = [Ward(0, PvpBuffArchetype.Healer, current: true), Ward(1, PvpBuffArchetype.Caster, attackers: 2)];
            Assert.That(PvpPeel.ChooseWard(wards, Weights), Is.EqualTo(1), "two enemies on the caster outweigh a healer nobody touches");
        }

        [Test]
        public void GuardDoesNotHopBetweenTwoGroupmatesInTheSameTrouble()
        {
            List<PvpWardView> wards = [Ward(0, PvpBuffArchetype.Healer, attackers: 1), Ward(1, PvpBuffArchetype.Healer, attackers: 1, current: true)];
            Assert.That(PvpPeel.ChooseWard(wards, Weights), Is.EqualTo(1));
        }

        [Test]
        public void TwoShieldFightersDoNotGuardTheSameGroupmate()
        {
            List<PvpWardView> wards = [Ward(0, PvpBuffArchetype.Healer, guardedByAnother: true), Ward(1, PvpBuffArchetype.Healer)];
            Assert.That(PvpPeel.ChooseWard(wards, Weights), Is.EqualTo(1));
            Assert.That(PvpPeel.ChooseWard([], Weights), Is.EqualTo(-1));
        }

        [Test]
        public void AnEnemyOnTheWardComesBeforeTheKillTarget()
        {
            List<PvpPeelView> enemies = [Enemy(0, kill: true, fromWard: 200), Enemy(1, onWard: true)];
            Assert.That(PvpPeel.ChooseTarget(enemies, Weights, out double score), Is.EqualTo(1));
            Assert.That(score, Is.GreaterThan(100));
        }

        [Test]
        public void TheShieldFighterDoesNotLeaveForTheKillWhileAHealerIsBeingHit()
        {
            // Seen in the pictures, 2026-11-19: the Warrior on the enemy's Druid while a Blademaster killed a Healer it did not guard.
            PvpPeelView kill = Enemy(0, kill: true, fromWard: 1_400, current: true);
            PvpPeelView onAnother = Enemy(1, onBackline: true, fromWard: 900);
            Assert.That(PvpPeel.ChooseTarget([kill, onAnother], Weights, out _), Is.EqualTo(1));
            // That enemy stunned or asleep: nothing to stop, the kill it is.
            Assert.That(PvpPeel.ChooseTarget([kill, onAnother with { Stunned = true, CanStun = false }], Weights, out _), Is.EqualTo(0));
        }

        [Test]
        public void WithNobodyToPeelTheShieldFighterHelpsWithTheKill()
        {
            // The owner, 2026-11-19: with the enemies on its Cleric stunned and mezzed the Paladin "could have went on another duty".
            Assert.That(PvpPeel.ChooseTarget([Enemy(0, kill: true, fromWard: 400)], Weights, out _), Is.EqualTo(0));
            Assert.That(PvpPeel.ChooseTarget([Enemy(0, kill: true, fromWard: 1_600)], Weights, out _), Is.EqualTo(0));
            // It comes back for an enemy fighter that runs at a healer or caster, and for one that is on them.
            Assert.That(PvpPeel.ChooseTarget([Enemy(0, kill: true, fromWard: 1_600), Enemy(1, coming: true, fromWard: 900)], Weights, out _), Is.EqualTo(1));
            Assert.That(PvpPeel.ChooseTarget([Enemy(0, kill: true, fromWard: 1_600), Enemy(1, onBackline: true, fromWard: 400)], Weights, out _), Is.EqualTo(1));
            // As it was: helped with only while it is near the ward.
            Assert.That(PvpPeel.ChooseTarget([Enemy(0, kill: true, fromWard: 1_200)], new PvpPeelWeights { KillPerHundredUnitsFromWard = -4 }, out _), Is.EqualTo(-1),
                "guard stops working that far from the ward, so the shield fighter stays");
        }

        [Test]
        public void AnEnemyOnNobodyIsNoTarget()
        {
            Assert.That(PvpPeel.ChooseTarget([Enemy(0)], Weights, out _), Is.EqualTo(-1));
            Assert.That(PvpPeel.ChooseTarget([], Weights, out _), Is.EqualTo(-1));
        }

        [Test]
        public void AMezzedEnemyIsLeftAsleepUnlessItIsTheKillTarget()
        {
            Assert.That(PvpPeel.ChooseTarget([Enemy(0, onBackline: true, mezzed: true)], Weights, out _), Is.EqualTo(-1));
            Assert.That(PvpPeel.ChooseTarget([Enemy(0, kill: true, mezzed: true)], Weights, out _), Is.EqualTo(0));
        }

        [Test]
        public void AnEnemySlamWouldLandOnIsPreferred()
        {
            List<PvpPeelView> enemies = [Enemy(0, onWard: true, canStun: false), Enemy(1, onWard: true)];
            Assert.That(PvpPeel.ChooseTarget(enemies, Weights, out _), Is.EqualTo(1));
        }

        [Test]
        public void TheShieldFighterDefendsItselfWhenNothingElseCalls()
        {
            Assert.That(PvpPeel.ChooseTarget([Enemy(0, onSelf: true)], Weights, out _), Is.EqualTo(0));
            Assert.That(PvpPeel.Describe(Enemy(0, onSelf: true)), Is.EqualTo("Defend"));
            Assert.That(PvpPeel.Describe(Enemy(0, onWard: true, kill: true)), Is.EqualTo("Peel"));
            Assert.That(PvpPeel.Describe(Enemy(0, kill: true)), Is.EqualTo("Assist"));
        }

        [Test]
        public void WeightsDecideNotRules()
        {
            // An owner who wants the shield fighter on the kill no matter what only changes numbers.
            var aggressive = new PvpPeelWeights { KillTarget = 150, PerHundredUnitsFromWard = 0 };
            List<PvpPeelView> enemies = [Enemy(0, kill: true, fromWard: 1_200), Enemy(1, onWard: true)];
            Assert.That(PvpPeel.ChooseTarget(enemies, aggressive, out _), Is.EqualTo(0));
        }

        [Test]
        public void TheShieldFighterDoesNotStandIdleWhileSomebodyIsOnTheBackLine()
        {
            // The owner's evening of 2026-12-06: a Savage that Slam would not stop, on the Cabalist 1,500 units from the Cleric
            // the Paladin guarded, and the kill target too. It scored 0 on the back line and -5 as the kill target.
            PvpPeelView savage = Enemy(0, onBackline: true, kill: true, canStun: false, fromWard: 1_500);
            Assert.That(PvpPeel.ChooseTarget([savage], Weights, out _), Is.EqualTo(0));
            Assert.That(PvpPeel.ChooseTarget([savage], new PvpPeelWeights { NeverIdleUnderThreat = false }, out _), Is.EqualTo(-1));
            // The one in melee on a caster before a kill target that is elsewhere.
            Assert.That(PvpPeel.ChooseTarget([Enemy(0, kill: true, fromWard: 1_800), Enemy(1, onBackline: true, canStun: false, fromWard: 1_400)], Weights, out _), Is.EqualTo(1));
            // One that is only running at them, still far: the kill target, as with nobody near them.
            Assert.That(PvpPeel.ChooseTarget([Enemy(0, kill: true, fromWard: 1_800), Enemy(1, coming: true, canStun: false, fromWard: 1_400)], Weights, out double score), Is.EqualTo(0));
            Assert.That(score, Is.EqualTo(37));
            // A kill target beyond its reach is still left, and so is a sleeper or a stunned enemy on the back line.
            Assert.That(PvpPeel.ChooseTarget([Enemy(0, kill: true, fromWard: 2_600), Enemy(1, coming: true, canStun: false, fromWard: 1_400)], Weights, out _), Is.EqualTo(-1));
            Assert.That(PvpPeel.ChooseTarget([Enemy(0, onBackline: true, mezzed: true, fromWard: 1_400)], Weights, out _), Is.EqualTo(-1));
            // Nearer, nothing changes: the choice by score stands.
            Assert.That(PvpPeel.ChooseTarget([Enemy(0, kill: true, fromWard: 300), Enemy(1, onWard: true)], Weights, out _), Is.EqualTo(1));
        }

        [Test]
        public void UnderExtendTheShieldFighterKeepsToTheReachOfTheOtherFighters()
        {
            // The owner, 2026-12-06: "under extend, neither fighter or shield fighter will run to 2500 units away right?"
            Assert.That(PvpPeel.KillCounts(true, 900, false, 1_000), Is.True);
            Assert.That(PvpPeel.KillCounts(true, 1_100, false, 1_000), Is.False);
            // A quarter more for the one it is on already, as for the other fighters.
            Assert.That(PvpPeel.KillCounts(true, 1_100, true, 1_000), Is.True);
            Assert.That(PvpPeel.KillCounts(true, 1_300, true, 1_000), Is.False);
            // Under any other order, and for the target the player has called: as far as its score takes it.
            Assert.That(PvpPeel.KillCounts(true, 2_400, false, 0), Is.True);
            Assert.That(PvpPeel.KillCounts(false, 100, false, 0), Is.False);
            // Out of that reach the kill target is nobody to go for; an enemy in melee on a caster still is.
            Assert.That(PvpPeel.ChooseTarget([Enemy(0, kill: PvpPeel.KillCounts(true, 1_800, false, 1_000), fromWard: 1_800)], Weights, out _), Is.EqualTo(-1));
            Assert.That(PvpPeel.ChooseTarget([Enemy(0, kill: PvpPeel.KillCounts(true, 1_400, false, 1_000), onBackline: true, canStun: false, fromWard: 1_400)], Weights, out _), Is.EqualTo(0));
        }

        [Test]
        public void ThePlayersAssistCallTakesTheShieldFighterToo()
        {
            // The owner, 2026-12-06: "My /8v8 call assist should override their extend and make then go for my target".
            Assert.That(PvpCalls.CalledOnto(PvpRole.Assist, true, false), Is.True);
            Assert.That(PvpCalls.CalledOnto(PvpRole.Assist, false, true), Is.True);
            // The shield fighter is not sent off with them: "If I call for an assist and something goes for our backline,
            // tht target should get CC, slam (stun) being 1 type of cc."
            Assert.That(PvpCalls.CalledOnto(PvpRole.Peel, true, true), Is.False);
            PvpPeelView called = Enemy(0, kill: true, fromWard: 2_800) with { Called = true };
            // With nobody on the back line it goes for the called target however far it is; uncalled, that one is left.
            Assert.That(PvpPeel.ChooseTarget([called], Weights, out double score), Is.EqualTo(0));
            Assert.That(score, Is.EqualTo(55));
            Assert.That(PvpPeel.ChooseTarget([called with { Called = false }], Weights, out _), Is.EqualTo(-1));
            // An enemy on its ward, or on another healer or caster, that Slam would stop comes first.
            Assert.That(PvpPeel.ChooseTarget([called, Enemy(1, onWard: true)], Weights, out _), Is.EqualTo(1));
            Assert.That(PvpPeel.ChooseTarget([called, Enemy(1, onBackline: true, fromWard: 400)], Weights, out _), Is.EqualTo(1));
            Assert.That(PvpPeel.ChooseTarget([called, Enemy(1, coming: true, fromWard: 600)], Weights, out _), Is.EqualTo(1));
            // Once that one is stunned, or if Slam would not stop it and it is not on the ward itself: the called target.
            Assert.That(PvpPeel.ChooseTarget([called, Enemy(1, onBackline: true, canStun: false, fromWard: 400) with { Stunned = true }], Weights, out _), Is.EqualTo(0));
            Assert.That(PvpPeel.ChooseTarget([called, Enemy(1, onBackline: true, canStun: false, fromWard: 400)], Weights, out _), Is.EqualTo(0));
            // As it was: with an enemy on the back line the called target counted only near the ward.
            var before = new PvpPeelWeights { CalledTargetAtAnyDistance = false, NeverIdleUnderThreat = false };
            Assert.That(PvpPeel.ChooseTarget([called with { FromWard = 900 }, Enemy(1, coming: true, canStun: false, fromWard: 1_400)], before, out _), Is.EqualTo(-1));
            // Healers heal, and the controller and the interrupter keep their work, as before.
            Assert.That(PvpCalls.CalledOnto(PvpRole.Heal, true, true), Is.False);
            Assert.That(PvpCalls.CalledOnto(PvpRole.Control, true, true), Is.False);
            Assert.That(PvpCalls.CalledOnto(PvpRole.Interrupt, true, true), Is.False);
        }
    }
}
