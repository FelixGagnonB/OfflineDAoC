using System.Collections.Generic;
using System.Linq;
using DOL.GS;
using NUnit.Framework;

namespace DOL.UnitTests
{
    [TestFixture]
    public class UT_PvpActionChoice
    {
        [Test]
        public void AWalkThatEndsAmongEnemyFightersLosesToACastFromWhereItStands()
        {
            var weights = new PvpWeights();
            // An Eldritch: nearsight on a caster in range, or on another it would have to walk 200 units for.
            var here = new PvpOption(PvpActionKind.Nearsight, 0, PvpBuffArchetype.Caster, false, false, 100, false, false, true, false, 100);
            var there = here with { TargetId = 1, Interrupted = false, Casting = true, Short = 200 };
            // The far one is free and casting, which is worth more: with open ground between, it walks.
            Assert.That(PvpActionChoice.Score(eCharacterClass.Eldritch, there, weights), Is.GreaterThan(PvpActionChoice.Score(eCharacterClass.Eldritch, here, weights)));
            // With two free enemy fighters where it would have to stand, it casts from where it is.
            Assert.That(PvpActionChoice.Score(eCharacterClass.Eldritch, there with { WalkDanger = 2 }, weights),
                Is.LessThan(PvpActionChoice.Score(eCharacterClass.Eldritch, here, weights)));
            // Danger at a place it does not have to walk to costs nothing here: standing off is the squad's business.
            Assert.That(PvpActionChoice.Score(eCharacterClass.Eldritch, here with { WalkDanger = 3 }, weights),
                Is.EqualTo(PvpActionChoice.Score(eCharacterClass.Eldritch, here, weights)));
        }

        [Test]
        public void TheCabalistDebuffsTheKillTargetBeforeItNukesIt_AndOnlyTheKillTarget()
        {
            var weights = new PvpWeights();
            var fresh = new PvpOption(PvpActionKind.Debuff, 0, PvpBuffArchetype.Melee, true, false, 100, false, false, false, false, 100);
            Assert.That(PvpActionChoice.Score(eCharacterClass.Cabalist, fresh, weights),
                Is.GreaterThan(PvpActionChoice.Score(eCharacterClass.Cabalist, fresh with { Kind = PvpActionKind.Damage }, weights)));
            var hurt = fresh with { HealthPercent = 50 };
            Assert.That(PvpActionChoice.Score(eCharacterClass.Cabalist, hurt, weights),
                Is.LessThan(PvpActionChoice.Score(eCharacterClass.Cabalist, hurt with { Kind = PvpActionKind.Damage }, weights)), "a hurt target is finished, not debuffed");
            Assert.That(PvpActionChoice.Useful(fresh with { IsKill = false }), Is.False);
            Assert.That(PvpActionChoice.Useful(fresh with { HasEffect = true }), Is.False);
            Assert.That(PvpActionChoice.Useful(fresh), Is.True);
        }

        [Test]
        public void DiseaseIsWorthMoreOnAFighter_AndMostOnOneThatIsOnTheBackline()
        {
            var weights = new PvpWeights();
            var caster = new PvpOption(PvpActionKind.Disease, 0, PvpBuffArchetype.Caster, false, false, 100, false, false, true, false, 100);
            var fighter = caster with { Archetype = PvpBuffArchetype.Melee };
            int onCaster = PvpActionChoice.Score(eCharacterClass.Cabalist, caster, weights);
            int onFighter = PvpActionChoice.Score(eCharacterClass.Cabalist, fighter, weights);
            int onPursuer = PvpActionChoice.Score(eCharacterClass.Cabalist, fighter with { Pursuer = true }, weights);
            Assert.That(onFighter, Is.GreaterThan(onCaster));
            Assert.That(onPursuer, Is.GreaterThan(onFighter));
        }

        [Test]
        public void AWalkThatEndsAmongTheEnemyCostsScore()
        {
            var weights = new PvpWeights();
            // The same nearsight after the same walk: one ends at the edge of range, the other 500 units inside the enemy's reach.
            var atEdge = new PvpOption(PvpActionKind.Nearsight, 0, PvpBuffArchetype.Caster, false, false, 100, false, false, false, false, 100, Short: 300);
            var among = atEdge with { TargetId = 1, WalkInsideEdge = 500 };
            Assert.That(PvpActionChoice.Score(eCharacterClass.Eldritch, atEdge, weights) - PvpActionChoice.Score(eCharacterClass.Eldritch, among, weights),
                Is.EqualTo((int)(weights.WalkInsideEdgePerHundred * 5)));
            // Standing where it is, how near the enemy is costs nothing here: keeping range is the squad's business.
            Assert.That(PvpActionChoice.Score(eCharacterClass.Eldritch, among with { Short = 0 }, weights),
                Is.EqualTo(PvpActionChoice.Score(eCharacterClass.Eldritch, atEdge with { Short = 0 }, weights)));
        }

        [Test]
        public void ControlGoesToTheEnemiesOnTheTrainedMember()
        {
            var weights = new PvpWeights();
            // Two enemy fighters a Healer could stun; one of them is on the group's trained member.
            var other = new PvpOption(PvpActionKind.Stun, 0, PvpBuffArchetype.Melee, false, false, 100, false, false, false, false, 100);
            var trainer = other with { TargetId = 1, OnTrained = true };
            Assert.That(PvpActionChoice.Rank(eCharacterClass.Healer, [other, trainer], weights)[0].Option.TargetId, Is.EqualTo(1));
            // The same for a mez, and for a nearsight on a caster that is nuking the trained member.
            Assert.That(PvpActionChoice.Score(eCharacterClass.Bard, trainer with { Kind = PvpActionKind.Mez }, weights),
                Is.GreaterThan(PvpActionChoice.Score(eCharacterClass.Bard, other with { Kind = PvpActionKind.Mez }, weights)));
            var caster = other with { Kind = PvpActionKind.Nearsight, Archetype = PvpBuffArchetype.Caster };
            Assert.That(PvpActionChoice.Score(eCharacterClass.Eldritch, caster with { OnTrained = true }, weights),
                Is.GreaterThan(PvpActionChoice.Score(eCharacterClass.Eldritch, caster, weights)));
            // Damage is not control: it stays on the kill target.
            Assert.That(PvpActionChoice.Score(eCharacterClass.Eldritch, caster with { Kind = PvpActionKind.Damage, OnTrained = true }, weights),
                Is.EqualTo(PvpActionChoice.Score(eCharacterClass.Eldritch, caster with { Kind = PvpActionKind.Damage }, weights)));
            // Switched off by its weight, for a comparison.
            var off = new PvpWeights { ControlOnTrainer = 0 };
            Assert.That(PvpActionChoice.Score(eCharacterClass.Healer, trainer, off), Is.EqualTo(PvpActionChoice.Score(eCharacterClass.Healer, other, off)));
        }

        private static readonly PvpWeights Weights = new();

        [Test]
        public void WithTheKillTargetOutOfReachACasterWorksOnWhatItReaches()
        {
            // The owner, 2026-11-19: the Enchanter "was standing most of the fight, not doing anything".
            PvpOption fighter = Option(PvpActionKind.Damage, 0, PvpBuffArchetype.Melee);
            PvpOption healer = Option(PvpActionKind.Damage, 1, PvpBuffArchetype.Healer);
            Assert.Multiple(() =>
            {
                // The kill target in reach: damage on anybody else is not worth the turn.
                Assert.That(PvpActionChoice.WorthIt(fighter, PvpActionChoice.Score(eCharacterClass.Enchanter, fighter, Weights), Weights), Is.False);
                Assert.That(PvpActionChoice.WorthIt(healer, PvpActionChoice.Score(eCharacterClass.Enchanter, healer, Weights), Weights), Is.False);
                // Out of reach: it is, and a healer or caster that is free to cast comes before a fighter.
                PvpOption fighterNow = fighter with { KillOutOfReach = true }, healerNow = healer with { KillOutOfReach = true };
                Assert.That(PvpActionChoice.WorthIt(fighterNow, PvpActionChoice.Score(eCharacterClass.Enchanter, fighterNow, Weights), Weights), Is.True);
                Assert.That(PvpActionChoice.Score(eCharacterClass.Enchanter, healerNow, Weights),
                    Is.GreaterThan(PvpActionChoice.Score(eCharacterClass.Enchanter, fighterNow, Weights)));
                // Never on a rooted enemy: the damage would set it free. Nor on a sleeping one.
                PvpOption rooted = fighterNow with { Rooted = true }, asleep = fighterNow with { Mezzed = true };
                Assert.That(PvpActionChoice.WorthIt(rooted, PvpActionChoice.Score(eCharacterClass.Enchanter, rooted, Weights), Weights), Is.False);
                Assert.That(PvpActionChoice.WorthIt(asleep, PvpActionChoice.Score(eCharacterClass.Enchanter, asleep, Weights), Weights), Is.False);
                // The kill target still comes first when it can be reached by walking a little.
                PvpOption kill = Option(PvpActionKind.Damage, 2, PvpBuffArchetype.Healer, kill: true) with { KillOutOfReach = true };
                Assert.That(PvpActionChoice.Score(eCharacterClass.Enchanter, kill, Weights),
                    Is.GreaterThan(PvpActionChoice.Score(eCharacterClass.Enchanter, healerNow, Weights)));
            });
        }

        [Test]
        public void TheRunemasterNukesTheAreaWhenTwoPetsAreInIt()
        {
            // The owner, 2026-11-19: "Runemaster should have an AoE, similar to the Eldritch."
            PvpOption one = Option(PvpActionKind.AreaDamage, 0, PvpBuffArchetype.Melee) with { PetOnBackline = true, Caught = 1 };
            PvpOption two = one with { Caught = 2 }, four = one with { Caught = 4 };
            Assert.Multiple(() =>
            {
                Assert.That(PvpActionChoice.Useful(one), Is.False, "one pet is for a single spell");
                Assert.That(PvpActionChoice.Useful(two), Is.True);
                Assert.That(PvpActionChoice.WorthIt(two, PvpActionChoice.Score(eCharacterClass.Runemaster, two, Weights), Weights), Is.True);
                Assert.That(PvpActionChoice.Score(eCharacterClass.Runemaster, four, Weights), Is.GreaterThan(PvpActionChoice.Score(eCharacterClass.Runemaster, two, Weights)));
                Assert.That(PvpActionChoice.KindsFor(eCharacterClass.Runemaster, Weights), Does.Contain(PvpActionKind.AreaDamage));
                Assert.That(PvpActionChoice.KindsFor(eCharacterClass.Sorcerer, Weights), Does.Not.Contain(PvpActionKind.AreaDamage));
            });
        }

        [Test]
        public void APetOnAHealerOrCasterIsWorthANuke()
        {
            // The owner, 2026-11-19: a Druid's pet on two Albion casters, and nobody did anything about it.
            PvpOption pet = Option(PvpActionKind.Damage, 0, PvpBuffArchetype.Melee) with { PetOnBackline = true };
            PvpOption freshKill = Option(PvpActionKind.Damage, 1, PvpBuffArchetype.Melee, kill: true);
            PvpOption hurtKill = Option(PvpActionKind.Damage, 1, PvpBuffArchetype.Melee, kill: true, health: 30);
            Assert.Multiple(() =>
            {
                foreach (eCharacterClass caster in new[] { eCharacterClass.Cabalist, eCharacterClass.Theurgist, eCharacterClass.Enchanter, eCharacterClass.Eldritch, eCharacterClass.Runemaster })
                    Assert.That(PvpActionChoice.WorthIt(pet, PvpActionChoice.Score(caster, pet, Weights), Weights), Is.True, caster.ToString());
                // The Sorcerer keeps to its crowd control.
                Assert.That(PvpActionChoice.WorthIt(pet, PvpActionChoice.Score(eCharacterClass.Sorcerer, pet, Weights), Weights), Is.False);
                // Before a kill target at full health, after one that is nearly dead.
                Assert.That(PvpActionChoice.Score(eCharacterClass.Enchanter, pet, Weights), Is.GreaterThan(PvpActionChoice.Score(eCharacterClass.Enchanter, freshKill, Weights)));
                Assert.That(PvpActionChoice.Score(eCharacterClass.Enchanter, pet, Weights), Is.LessThan(PvpActionChoice.Score(eCharacterClass.Enchanter, hurtKill, Weights)));
                // A sleeping pet is left asleep.
                PvpOption asleep = pet with { Mezzed = true };
                Assert.That(PvpActionChoice.WorthIt(asleep, PvpActionChoice.Score(eCharacterClass.Enchanter, asleep, Weights), Weights), Is.False);
            });
        }

        [Test]
        public void AMezOnATargetThatHasBecomeImmuneIsDropped()
        {
            // 19 of 78 opening mezzes were finished on a target that had become immune during the cast.
            Assert.Multiple(() =>
            {
                Assert.That(PvpWeights.ControlCastIsWasted(true, false, false, true, true, false, false), Is.True, "mezzed by somebody else, or immune");
                Assert.That(PvpWeights.ControlCastIsWasted(true, false, false, true, false, true, true), Is.False, "a mez on a stunned or rooted target still lands");
                Assert.That(PvpWeights.ControlCastIsWasted(false, false, true, true, false, false, true), Is.True, "rooted already, or immune to roots");
                Assert.That(PvpWeights.ControlCastIsWasted(false, true, false, true, false, true, false), Is.True, "stunned already, or immune to stuns");
                Assert.That(PvpWeights.ControlCastIsWasted(false, false, true, false, false, false, false), Is.True, "the target died");
                Assert.That(PvpWeights.ControlCastIsWasted(true, false, false, true, false, false, false), Is.False);
            });
        }

        private static PvpOption Option(PvpActionKind kind, int id, PvpBuffArchetype archetype = PvpBuffArchetype.Caster, bool kill = false,
            bool assigned = false, int health = 100, bool hasEffect = false, bool casting = false, bool interrupted = false,
            bool mezzed = false, int power = 100, int cost = 0, int walk = 0, int caught = 1, bool catchesKill = false, int wakes = 0,
            bool instant = false, bool controller = false) =>
            new(kind, id, archetype, kill, assigned, health, hasEffect, casting, interrupted, mezzed, power, cost, walk, caught, catchesKill, wakes,
                instant, controller);

        private static (PvpOption Option, int Score) Best(eCharacterClass characterClass, params PvpOption[] options) =>
            PvpActionChoice.Rank(characterClass, options, Weights).First();

        [Test]
        public void AnEldritchNearsightsAFreeCasterThenDiseasesThenNukesTheKillTarget()
        {
            PvpOption[] incoming =
            [
                Option(PvpActionKind.Nearsight, 1),
                Option(PvpActionKind.Disease, 0, PvpBuffArchetype.Healer, kill: true),
                Option(PvpActionKind.Damage, 0, PvpBuffArchetype.Healer, kill: true),
            ];
            Assert.That(Best(eCharacterClass.Eldritch, incoming).Option.Kind, Is.EqualTo(PvpActionKind.Nearsight));

            incoming[0] = incoming[0] with { HasEffect = true };
            Assert.That(Best(eCharacterClass.Eldritch, incoming).Option.Kind, Is.EqualTo(PvpActionKind.Disease));

            incoming[1] = incoming[1] with { HasEffect = true };
            Assert.That(Best(eCharacterClass.Eldritch, incoming).Option.Kind, Is.EqualTo(PvpActionKind.Damage));
        }

        [Test]
        public void TheseAreWeightsNotRules_AKillTargetNearDeathOutweighsANearsight()
        {
            PvpOption[] options =
            [
                Option(PvpActionKind.Nearsight, 1, interrupted: true),
                Option(PvpActionKind.Damage, 0, PvpBuffArchetype.Healer, kill: true, health: 10, hasEffect: true),
            ];
            Assert.That(Best(eCharacterClass.Eldritch, options).Option.Kind, Is.EqualTo(PvpActionKind.Damage));
        }

        [Test]
        public void AShamanDiseasesBeforeItRoots_AndRootsAnImmuneCasterToInterruptIt()
        {
            Assert.That(Best(eCharacterClass.Shaman, Option(PvpActionKind.Root, 1, casting: true), Option(PvpActionKind.Disease, 2, PvpBuffArchetype.Melee)).Option.Kind,
                Is.EqualTo(PvpActionKind.Disease));
            // Everyone is diseased; a healer that already carries the root is casting.
            (PvpOption option, int score) = Best(eCharacterClass.Shaman, Option(PvpActionKind.Root, 1, PvpBuffArchetype.Healer, hasEffect: true, casting: true));
            Assert.That(option.Kind, Is.EqualTo(PvpActionKind.Root));
            Assert.That(score, Is.GreaterThanOrEqualTo(Weights.MinScore));
            // Rooting a fighter is not worth the turn.
            Assert.That(Best(eCharacterClass.Shaman, Option(PvpActionKind.Root, 3, PvpBuffArchetype.Melee)).Score, Is.LessThan(Weights.MinScore));
        }

        [Test]
        public void ASorcererJoinsTheKillOnlyWhenItIsClose()
        {
            int healthy = Best(eCharacterClass.Sorcerer, Option(PvpActionKind.Damage, 0, PvpBuffArchetype.Melee, kill: true)).Score;
            int dying = Best(eCharacterClass.Sorcerer, Option(PvpActionKind.Damage, 0, PvpBuffArchetype.Melee, kill: true, health: 20)).Score;
            Assert.That(healthy, Is.LessThan(Weights.MinScore));
            Assert.That(dying, Is.GreaterThanOrEqualTo(Weights.MinScore));
        }

        [Test]
        public void DamageGoesToTheKillTarget_AndAMezzedEnemyIsLeftAsleepUnlessItIsTheKillTarget()
        {
            Assert.That(Best(eCharacterClass.Enchanter, Option(PvpActionKind.Damage, 1)).Score, Is.LessThan(Weights.MinScore));
            Assert.That(Best(eCharacterClass.Enchanter, Option(PvpActionKind.Damage, 0, kill: true, mezzed: true)).Score, Is.GreaterThanOrEqualTo(Weights.MinScore));
            Assert.That(Best(eCharacterClass.Shaman, Option(PvpActionKind.Disease, 1, mezzed: true)).Score, Is.LessThan(Weights.MinScore));
        }

        [Test]
        public void ATheurgistSendsPetsAtItsAssignedCasterNotAtAFighter()
        {
            (PvpOption option, int score) = Best(eCharacterClass.Theurgist,
                Option(PvpActionKind.Pet, 1, PvpBuffArchetype.Melee), Option(PvpActionKind.Pet, 2, PvpBuffArchetype.Healer, assigned: true));
            Assert.That(option.TargetId, Is.EqualTo(2));
            Assert.That(score, Is.GreaterThanOrEqualTo(Weights.MinScore));
            Assert.That(Best(eCharacterClass.Theurgist, Option(PvpActionKind.Pet, 1, PvpBuffArchetype.Melee)).Score, Is.LessThan(Weights.MinScore));
        }

        [Test]
        public void AWalkCosts_SoANearOptionBeatsAnEqualFarOne_ButAGoodFarOneIsStillWorthWalkingTo()
        {
            PvpOption near = Option(PvpActionKind.Damage, 0, kill: true);
            Assert.That(Best(eCharacterClass.Enchanter, Option(PvpActionKind.Damage, 0, kill: true, walk: 600), near).Option.Short, Is.EqualTo(0));
            // Alone, the far one is still worth walking to: the rank penalty for walking does not count against the bar.
            (PvpOption far, int score) = Best(eCharacterClass.Enchanter, Option(PvpActionKind.Damage, 0, kill: true, walk: 1500));
            Assert.That(score, Is.LessThan(Weights.MinScore));
            Assert.That(PvpActionChoice.WorthIt(far, score, Weights), Is.True);
        }

        [Test]
        public void AMainMezzerOpensWithTheAreaMezThatCatchesTheMost()
        {
            (PvpOption option, int score) = Best(eCharacterClass.Bard,
                Option(PvpActionKind.Mez, 1, PvpBuffArchetype.Healer),
                Option(PvpActionKind.MezArea, 2, PvpBuffArchetype.Melee, caught: 2),
                Option(PvpActionKind.MezArea, 3, PvpBuffArchetype.Melee, caught: 5),
                Option(PvpActionKind.Damage, 0, kill: true));
            Assert.That(option.TargetId, Is.EqualTo(3));
            Assert.That(score, Is.GreaterThanOrEqualTo(Weights.MinScore));
        }

        [Test]
        public void MezLeavesTheKillTargetAndTheImmuneAlone()
        {
            Assert.That(PvpActionChoice.Rank(eCharacterClass.Sorcerer,
            [
                Option(PvpActionKind.Mez, 0, kill: true),
                Option(PvpActionKind.Mez, 1, hasEffect: true),      // asleep, immune or claimed by another mezzer
                Option(PvpActionKind.MezArea, 2, caught: 0),
            ], Weights), Is.Empty);
            // An area mez over the kill target is worth less than the same mez clear of it.
            Assert.That(Best(eCharacterClass.Sorcerer, Option(PvpActionKind.MezArea, 1, caught: 3, catchesKill: true)).Score,
                Is.LessThan(Best(eCharacterClass.Sorcerer, Option(PvpActionKind.MezArea, 1, caught: 3)).Score));
        }

        [Test]
        public void AHealerMezzesBeforeItStuns_AndStunsTheKillTargetBeforeAnother()
        {
            Assert.That(Best(eCharacterClass.Healer, Option(PvpActionKind.Stun, 0, kill: true), Option(PvpActionKind.Mez, 1)).Option.Kind,
                Is.EqualTo(PvpActionKind.Mez));
            Assert.That(Best(eCharacterClass.Healer, Option(PvpActionKind.Stun, 1, PvpBuffArchetype.Melee), Option(PvpActionKind.Stun, 0, PvpBuffArchetype.Melee, kill: true)).Option.TargetId,
                Is.EqualTo(0));
        }

        [Test]
        public void AMezzedHealerIsWokenBeforeAFighter_AndCureMezComesBeforeANewMez()
        {
            (PvpOption option, _) = Best(eCharacterClass.Healer,
                Option(PvpActionKind.CureMez, 8, PvpBuffArchetype.Melee, mezzed: true),
                Option(PvpActionKind.CureMez, 9, PvpBuffArchetype.Healer, mezzed: true),
                Option(PvpActionKind.Mez, 1, PvpBuffArchetype.Melee));
            Assert.That(option.Kind, Is.EqualTo(PvpActionKind.CureMez));
            Assert.That(option.TargetId, Is.EqualTo(9));
            // A friend that is awake is not an option.
            Assert.That(PvpActionChoice.Rank(eCharacterClass.Healer, [Option(PvpActionKind.CureMez, 9, PvpBuffArchetype.Healer)], Weights), Is.Empty);
        }

        [Test]
        public void PowerGetsDearerAsItRunsOut()
        {
            int full = Best(eCharacterClass.Shaman, Option(PvpActionKind.Disease, 1, PvpBuffArchetype.Melee, cost: 8)).Score;
            int low = Best(eCharacterClass.Shaman, Option(PvpActionKind.Disease, 1, PvpBuffArchetype.Melee, power: 50, cost: 8)).Score;
            // 90 for the Shaman's disease and 30 because the target is a fighter.
            Assert.That(full, Is.EqualTo(120));
            Assert.That(low, Is.EqualTo(120 - 12));
            // (Under two fifths of its power a disease loses more than that: WhatIsLeftOfItsPowerIsForTheKillAndTheMezzes.)
        }

        [Test]
        public void AmnesiaIsCastOnlyWhileSomebodyInsideItIsCasting()
        {
            Assert.That(PvpActionChoice.Rank(eCharacterClass.Bard, [Option(PvpActionKind.Amnesia, 1, caught: 0)], Weights), Is.Empty);
            // One enemy casting: 60 for the Bard, 45 for the cast it stops, 15 and 30 because that enemy is free and casting.
            Assert.That(Best(eCharacterClass.Bard, Option(PvpActionKind.Amnesia, 1, casting: true)).Score, Is.EqualTo(150));
            Assert.That(Best(eCharacterClass.Bard, Option(PvpActionKind.Amnesia, 1, casting: true, caught: 3)).Score, Is.EqualTo(240));
        }

        [Test]
        public void AmnesiaThatWouldWakeSleepersLosesToOneThatWouldNot()
        {
            (PvpOption option, _) = Best(eCharacterClass.Healer,
                Option(PvpActionKind.Amnesia, 1, casting: true, caught: 2, wakes: 2),
                Option(PvpActionKind.Amnesia, 2, casting: true, caught: 1));
            Assert.That(option.TargetId, Is.EqualTo(2));
        }

        [Test]
        public void TheBardStillMezzesBeforeItUsesAmnesia()
        {
            (PvpOption option, _) = Best(eCharacterClass.Bard,
                Option(PvpActionKind.Amnesia, 1, casting: true),
                Option(PvpActionKind.MezArea, 2, caught: 3));
            Assert.That(option.Kind, Is.EqualTo(PvpActionKind.MezArea));
        }

        [Test]
        public void TheHealerPutsItsInstantMezOnTheEnemyMezzerThatIsCasting()
        {
            // The Sorcerer has begun its area mez. The Healer could cast its own area mez on three
            // enemies (too late), its cast-time mez on the Sorcerer (too late), or the instant.
            (PvpOption option, _) = Best(eCharacterClass.Healer,
                Option(PvpActionKind.MezArea, 1, PvpBuffArchetype.Melee, caught: 3),
                Option(PvpActionKind.Mez, 2, casting: true, controller: true),
                Option(PvpActionKind.Mez, 2, casting: true, controller: true, instant: true));
            Assert.That(option.Instant, Is.True);
            Assert.That(option.TargetId, Is.EqualTo(2));
        }

        [Test]
        public void TheInstantIsKeptWhenNothingPresses()
        {
            (PvpOption option, _) = Best(eCharacterClass.Healer,
                Option(PvpActionKind.Mez, 2, controller: true, instant: true),
                Option(PvpActionKind.Mez, 2, controller: true));
            Assert.That(option.Instant, Is.False, "the target is not casting: the ten-minute instant is saved");
            Assert.That(PvpActionChoice.IsController(eCharacterClass.Sorcerer, Weights), Is.True);
            Assert.That(PvpActionChoice.IsController(eCharacterClass.Cleric, Weights), Is.False);
        }

        [Test]
        public void WithTheWeightSetWhatCanBeCastNowBeatsABetterTargetThatNeedsAWalk()
        {
            // Two fighters in range of the area mez; two enemies around a healer 600 units out of range.
            PvpOption[] options =
            [
                Option(PvpActionKind.MezArea, 1, PvpBuffArchetype.Melee, caught: 2),
                Option(PvpActionKind.MezArea, 2, PvpBuffArchetype.Healer, caught: 2, walk: 600),
            ];
            Assert.That(PvpActionChoice.Rank(eCharacterClass.Sorcerer, options, new PvpWeights { NeedsWalk = 0 }).First().Option.TargetId, Is.EqualTo(2),
                "without the weight it walks to catch the healer");
            Assert.That(PvpActionChoice.Rank(eCharacterClass.Sorcerer, options, Weights).First().Option.TargetId, Is.EqualTo(1));
        }

        [Test]
        public void TheMinstrelWakesTheGroupsMezzerFirst_AndKeepsTheOldBrainForTheRest()
        {
            (PvpOption option, int score) = Best(eCharacterClass.Minstrel,
                Option(PvpActionKind.CureMez, 1, PvpBuffArchetype.Healer, mezzed: true),
                Option(PvpActionKind.CureMez, 2, PvpBuffArchetype.Caster, mezzed: true, controller: true));
            Assert.That(option.TargetId, Is.EqualTo(2), "the Sorcerer before a Cleric");
            Assert.That(score, Is.EqualTo(130 + 20 + 30));
            Assert.That(PvpActionChoice.Covers(eCharacterClass.Minstrel, Weights), Is.True);
            Assert.That(PvpActionChoice.ScoresOffense(eCharacterClass.Minstrel, Weights), Is.False);
            Assert.That(PvpActionChoice.ScoresOffense(eCharacterClass.Sorcerer, Weights), Is.True);
        }

        [Test]
        public void ThePacificationHealerLeansToControlAndTheMendingHealerAwayFromIt()
        {
            PvpOption mez = Option(PvpActionKind.Mez, 1);
            int plain = PvpActionChoice.Score(eCharacterClass.Healer, mez, Weights);
            Assert.That(PvpActionChoice.Score(eCharacterClass.Healer, mez, Weights, "healer-pac"), Is.EqualTo(plain + 15));
            Assert.That(PvpActionChoice.Score(eCharacterClass.Healer, mez, Weights, "healer-mend"), Is.EqualTo(plain - 30));
            Assert.That(PvpActionChoice.Score(eCharacterClass.Healer, mez, Weights, "healer-mend"), Is.GreaterThanOrEqualTo(Weights.MinScore),
                "the Mending Healer still mezzes when nobody needs a heal");
        }

        [Test]
        public void TheBodySorcererKillsWithTheCastersAndDoesNotMez()
        {
            // Mind Magic 4: its mez is of the fourth level. In three bot fights it was cast 94 times, 48 of them resisted,
            // and the Sorcerer did 947 damage where the casters beside it did 13,000 to 36,000.
            PvpBuild body = PvpBuildCatalog.Find("sorcerer-body");
            Assert.That(PvpRoles.Of(body), Is.EqualTo(PvpRole.Assist));
            Assert.That(PvpRoles.Of(PvpBuildCatalog.Find("sorcerer-mind")), Is.EqualTo(PvpRole.Control));
            foreach (PvpActionKind kind in new[] { PvpActionKind.Mez, PvpActionKind.MezArea })
            {
                PvpOption mez = Option(kind, 3);
                Assert.That(PvpActionChoice.WorthIt(mez, PvpActionChoice.Score(eCharacterClass.Sorcerer, mez, Weights, body.Id), Weights), Is.False);
                Assert.That(PvpActionChoice.WorthIt(mez, PvpActionChoice.Score(eCharacterClass.Sorcerer, mez, Weights, "sorcerer-mind"), Weights), Is.True);
            }
            PvpOption damage = Option(PvpActionKind.Damage, 1);
            Assert.That(PvpActionChoice.Score(eCharacterClass.Sorcerer, damage, Weights, body.Id),
                Is.EqualTo(PvpActionChoice.Score(eCharacterClass.Cabalist, damage, Weights)));
            // No other build has a part that is not its class's or the staff Friar's.
            Assert.That(PvpBuildCatalog.Builds.Where(build => build.Role != null).Select(build => build.Id), Is.EqualTo(new[] { "sorcerer-body" }));
        }

        [Test]
        public void TheMindMentalistHasItsMezAndItsCureAndHealsWhenSomebodyIsHurt()
        {
            var weights = new PvpWeights();
            // The class nukes; the Mind build also puts one enemy to sleep and wakes its own, the Light build does not.
            PvpActionKind[] ofTheClass = [PvpActionKind.Damage, PvpActionKind.Stun, PvpActionKind.DamageOverTime];
            Assert.That(PvpActionChoice.KindsFor(eCharacterClass.Mentalist, weights), Is.EquivalentTo(ofTheClass));
            Assert.That(PvpActionChoice.KindsFor(eCharacterClass.Mentalist, weights, "mentalist-light"), Is.EquivalentTo(ofTheClass));
            Assert.That(PvpActionChoice.KindsFor(eCharacterClass.Mentalist, weights, "mentalist-mind"),
                Is.EquivalentTo(ofTheClass.Concat([PvpActionKind.Mez, PvpActionKind.CureMez])));
            // A leaning that only takes away adds no kind (the Body Sorcerer keeps the class's kinds).
            Assert.That(PvpActionChoice.KindsFor(eCharacterClass.Sorcerer, weights, "sorcerer-body"), Is.EquivalentTo(PvpActionChoice.KindsFor(eCharacterClass.Sorcerer, weights)));
            // It is not one of the group's healers: its scored choice goes first until somebody is hurt, as the Bard's.
            Assert.That(weights.HealsFirstBelowFor("mentalist-mind", eCharacterClass.Mentalist), Is.EqualTo(weights.HealsFirstBelowFor("bard", eCharacterClass.Bard)));
            // The owner, 2026-12-05: "Mentalist shoul be consider a caster, but with backup heals option." Every build of it
            // heals; the ones that nuke, only somebody at half its health.
            Assert.That(weights.HealsFirstBelowFor("mentalist-light", eCharacterClass.Mentalist), Is.EqualTo(50));
            Assert.That(weights.HealsFirstBelowFor("enchanter-light", eCharacterClass.Enchanter), Is.GreaterThan(100), "a class with no heal is as before");
        }

        [Test]
        public void ALightCasterStunsItsTargetBeforeItNukesIt()
        {
            // The owner, 2026-12-05: "Stun should be cast before, if possible or if they know their target has no stun
            // immune, before casting their nuke".
            var weights = new PvpWeights();
            PvpOption Nuke(int health) => new(PvpActionKind.Damage, 0, PvpBuffArchetype.Healer, true, false, health, false, true, false, false, 100);
            PvpOption Stun(bool kill, bool stunnedOrImmune = false) =>
                new(PvpActionKind.Stun, kill ? 0 : 1, PvpBuffArchetype.Healer, kill, false, 100, stunnedOrImmune, true, false, false, 100);
            foreach (eCharacterClass caster in new[] { eCharacterClass.Mentalist, eCharacterClass.Enchanter, eCharacterClass.Eldritch })
            {
                // Whatever the target's health: the nuke is worth the most on one that is nearly dead.
                foreach (int health in new[] { 100, 50, 1 })
                    Assert.That(PvpActionChoice.Rank(caster, [Nuke(health), Stun(kill: true)], weights)[0].Option.Kind, Is.EqualTo(PvpActionKind.Stun), $"{caster} at {health}");
                // A target it takes for stunned or immune is nuked.
                Assert.That(PvpActionChoice.Rank(caster, [Nuke(100), Stun(kill: true, stunnedOrImmune: true)], weights)[0].Option.Kind, Is.EqualTo(PvpActionKind.Damage));
                // And it does not leave its target to stun somebody else.
                Assert.That(PvpActionChoice.Rank(caster, [Nuke(100), Stun(kill: false)], weights)[0].Option.Kind, Is.EqualTo(PvpActionKind.Damage));
            }
            // The Healer has no nuke: its stun is weighed as it was.
            var healers = new PvpOption(PvpActionKind.Stun, 0, PvpBuffArchetype.Melee, true, false, 100, false, false, false, false, 100);
            Assert.That(PvpActionChoice.Score(eCharacterClass.Healer, healers, weights), Is.EqualTo(70 + weights.StunOnKillTarget));
        }

        [Test]
        public void APointBlankSpellIsNobodysNuke()
        {
            // The Mana Enchanter's point-blank spell does 265 in 2.5 seconds and its nuke 179 in 2.6: taken for the nuke
            // (2026-12-05, for half a day) it walked the Enchanter at its kill target and the nuke was cast no more.
            Assert.That(PvpActionChoice.DamagePerCastSecond(265, 2_500), Is.GreaterThan(PvpActionChoice.DamagePerCastSecond(179, 2_600)));
            Assert.That(PvpActionChoice.IsPointBlank(directDamage: true, range: 0, radius: 300, castTimeMs: 2_500), Is.True);
            Assert.That(PvpActionChoice.IsPointBlank(true, 1_500, 0, 2_600), Is.False, "a nuke");
            Assert.That(PvpActionChoice.IsPointBlank(true, 1_500, 350, 3_000), Is.False, "an area nuke aimed at an enemy");
            Assert.That(PvpActionChoice.IsPointBlank(true, 0, 300, 0), Is.False, "the Thane's shout, which has its own rule");
            Assert.That(PvpActionChoice.IsPointBlank(false, 0, 300, 2_500), Is.False);
        }

        [Test]
        public void EveryClassThatHasAnInstantDebuffUsesIt()
        {
            // The owner, 2026-12-05: "every classes that have instant stats decrease should use them. I don't remember seeing any".
            var weights = new PvpWeights();
            PvpOption Weaken(PvpBuffArchetype who, bool kill = false, bool pursuer = false, bool trained = false, bool has = false,
                bool asleep = false, int walk = 0, int wakes = 0, int power = 100) =>
                new(PvpActionKind.Weaken, 0, who, kill, false, 100, has, false, false, asleep, power, 3, walk, Wakes: wakes, Instant: true,
                    Pursuer: pursuer, OnTrained: trained);
            PvpOption Slow(PvpBuffArchetype who, bool kill = false, bool assigned = false, bool casting = false, int power = 100) =>
                new(PvpActionKind.Slow, 0, who, kill, assigned, 100, false, casting, false, false, power, 3, Instant: true);
            // Strength, constitution, attack speed: on an enemy fighter that is the kill target or is on the group.
            Assert.That(PvpActionChoice.Useful(Weaken(PvpBuffArchetype.Melee, kill: true)), Is.True);
            Assert.That(PvpActionChoice.Useful(Weaken(PvpBuffArchetype.Melee, pursuer: true)), Is.True);
            Assert.That(PvpActionChoice.Useful(Weaken(PvpBuffArchetype.Melee, trained: true)), Is.True);
            Assert.That(PvpActionChoice.Useful(Weaken(PvpBuffArchetype.Melee)), Is.False, "a fighter that is on nobody");
            Assert.That(PvpActionChoice.Useful(Weaken(PvpBuffArchetype.Caster, kill: true)), Is.False, "a caster's strength is nothing to it");
            Assert.That(PvpActionChoice.Useful(Weaken(PvpBuffArchetype.Melee, kill: true, has: true)), Is.False);
            Assert.That(PvpActionChoice.Useful(Weaken(PvpBuffArchetype.Melee, pursuer: true, asleep: true)), Is.False);
            Assert.That(PvpActionChoice.Useful(Weaken(PvpBuffArchetype.Melee, kill: true, walk: 200)), Is.False, "nobody walks for it");
            Assert.That(PvpActionChoice.Useful(Weaken(PvpBuffArchetype.Melee, kill: true, wakes: 1)), Is.False, "one that bursts on a sleeper");
            // Dexterity: on an enemy healer or caster, to slow its casts, and on no fighter (the owner: "These should not be
            // spam as they are available but to slow down casters when possible").
            Assert.That(PvpActionChoice.Useful(Slow(PvpBuffArchetype.Healer)), Is.True);
            Assert.That(PvpActionChoice.Useful(Slow(PvpBuffArchetype.Caster, casting: true)), Is.True);
            Assert.That(PvpActionChoice.Useful(Slow(PvpBuffArchetype.Melee, kill: true)), Is.False);
            Assert.That(PvpActionChoice.Useful(Slow(PvpBuffArchetype.Melee, casting: true)), Is.False);
            // One of a sort on an enemy: not the single one and the double one of the same stat.
            Assert.That(PvpActionChoice.InstantDebuffSort(eSpellType.DexterityDebuff), Is.EqualTo(PvpActionChoice.InstantDebuffSort(eSpellType.DexterityQuicknessDebuff)));
            Assert.That(PvpActionChoice.InstantDebuffSort(eSpellType.StrengthDebuff), Is.EqualTo(PvpActionChoice.InstantDebuffSort(eSpellType.StrengthConstitutionDebuff)));
            Assert.That(PvpActionChoice.InstantDebuffSort(eSpellType.CombatSpeedDebuff), Is.Not.EqualTo(PvpActionChoice.InstantDebuffSort(eSpellType.StrengthDebuff)));
            Assert.That(PvpActionChoice.InstantDebuffSort(eSpellType.DirectDamage), Is.EqualTo(0));
            // Whatever the class: none has a leaning of its own for them, and each is worth the instant.
            bool Cast(eCharacterClass caster, PvpOption option) => PvpActionChoice.WorthIt(option, PvpActionChoice.Score(caster, option, weights), weights);
            foreach (eCharacterClass caster in new[] { eCharacterClass.Sorcerer, eCharacterClass.Wizard, eCharacterClass.Healer, eCharacterClass.Spiritmaster, eCharacterClass.Eldritch })
            {
                Assert.That(Cast(caster, Weaken(PvpBuffArchetype.Melee, kill: true)), Is.True, caster.ToString());
                Assert.That(Cast(caster, Weaken(PvpBuffArchetype.Melee, pursuer: true)), Is.True, caster.ToString());
                Assert.That(Cast(caster, Weaken(PvpBuffArchetype.Melee, trained: true)), Is.True, caster.ToString());
                Assert.That(Cast(caster, Slow(PvpBuffArchetype.Healer, casting: true)), Is.True, caster.ToString());
                // Power is for its nukes, mezzes and heals first.
                Assert.That(Cast(caster, Weaken(PvpBuffArchetype.Melee, kill: true, power: 30)), Is.False, caster.ToString());
                Assert.That(Cast(caster, Slow(PvpBuffArchetype.Caster, kill: true, power: 30)), Is.False, caster.ToString());
            }
            Assert.That(PvpActionChoice.LeanOf(eCharacterClass.Wizard, PvpActionKind.Weaken, weights), Is.EqualTo(50));
            Assert.That(Cast(eCharacterClass.Wizard, Weaken(PvpBuffArchetype.Melee, kill: true, power: 70)), Is.True);
            Assert.That(Cast(eCharacterClass.Sorcerer, Weaken(PvpBuffArchetype.Melee, kill: true, power: 70)), Is.False, "its power is its group's mezzes");
            // It stops no cast (the owner: "I am not sure it interrupt anyway"; it does not), so a healer that is casting adds
            // nothing to it and it is not worth the last of a caster's power.
            Assert.That(PvpActionChoice.Score(eCharacterClass.Wizard, Slow(PvpBuffArchetype.Healer, casting: true), weights),
                Is.EqualTo(PvpActionChoice.Score(eCharacterClass.Wizard, Slow(PvpBuffArchetype.Healer, assigned: false), weights)));
            Assert.That(Cast(eCharacterClass.Wizard, Slow(PvpBuffArchetype.Healer, casting: true, power: 80)), Is.True);
            Assert.That(Cast(eCharacterClass.Wizard, Slow(PvpBuffArchetype.Healer, casting: true, power: 30)), Is.False);
            // One from a line it has barely trained is not on its bar.
            Assert.That(PvpActionChoice.InstantDebuffIsKept(spellLevel: 7, casterLevel: 50), Is.False);
            Assert.That(PvpActionChoice.InstantDebuffIsKept(28, 50), Is.True);
            Assert.That(PvpActionChoice.KindsOfAnyClass(weights), Is.EquivalentTo(new[] { PvpActionKind.Debuff, PvpActionKind.Weaken, PvpActionKind.Slow, PvpActionKind.Sap }));
            // The nuke on the kill target still goes first: the instant is cast during it.
            var nuke = new PvpOption(PvpActionKind.Damage, 0, PvpBuffArchetype.Melee, true, false, 100, false, false, false, false, 100);
            Assert.That(PvpActionChoice.Rank(eCharacterClass.Wizard, [Weaken(PvpBuffArchetype.Melee, kill: true), nuke], weights)[0].Option.Kind, Is.EqualTo(PvpActionKind.Damage));
        }

        [Test]
        public void ACasterDebuffsForItsOwnNukeOrForTwoOthers()
        {
            // The owner, 2026-12-05: "Caster should use their debuff for their own nuke type or when running a caster debuf
            // train. That goes for all 3 realms".
            var weights = new PvpWeights();
            Assert.That(PvpActionChoice.DebuffServes(ownNukeIsOfIt: true, othersNukingWithIt: 0), Is.True);
            Assert.That(PvpActionChoice.DebuffServes(false, 2), Is.True, "a debuff train");
            Assert.That(PvpActionChoice.DebuffServes(false, 1), Is.False);
            // A class that had no leaning for it has any class's; the Cabalist keeps its own.
            Assert.That(PvpActionChoice.LeanOf(eCharacterClass.Enchanter, PvpActionKind.Debuff, weights), Is.EqualTo(45));
            Assert.That(PvpActionChoice.LeanOf(eCharacterClass.Cabalist, PvpActionKind.Debuff, weights), Is.EqualTo(45));
            Assert.That(PvpActionChoice.LeanOf(eCharacterClass.Enchanter, PvpActionKind.Damage, weights), Is.EqualTo(60));
            Assert.That(PvpActionChoice.LeanOf(eCharacterClass.Enchanter, PvpActionKind.Mez, weights), Is.EqualTo(0));
            // On a fresh kill target the debuff goes before the nuke, on a hurt one the nuke.
            PvpOption Debuff(int health) => new(PvpActionKind.Debuff, 0, PvpBuffArchetype.Melee, true, false, health, false, false, false, false, 100);
            PvpOption Nuke(int health) => new(PvpActionKind.Damage, 0, PvpBuffArchetype.Melee, true, false, health, false, false, false, false, 100);
            Assert.That(PvpActionChoice.Rank(eCharacterClass.Enchanter, [Nuke(100), Debuff(100)], weights)[0].Option.Kind, Is.EqualTo(PvpActionKind.Debuff));
            Assert.That(PvpActionChoice.Rank(eCharacterClass.Enchanter, [Nuke(50), Debuff(50)], weights)[0].Option.Kind, Is.EqualTo(PvpActionKind.Damage));
        }

        [Test]
        public void TheLightEldritchMezzesWhenItsGroupsMezzerCannot()
        {
            // The owner, 2026-12-05: "Light eld should cast it's area mez if needed, ie bards are busy and can't interupt.
            // Probably should not value it over stun nuke, but still value it".
            var weights = new PvpWeights();
            Assert.That(PvpActionChoice.KindsFor(eCharacterClass.Eldritch, weights, "eldritch-light"), Does.Contain(PvpActionKind.MezArea));
            Assert.That(PvpActionChoice.KindsFor(eCharacterClass.Eldritch, weights, "eldritch-void"), Does.Not.Contain(PvpActionKind.MezArea));
            Assert.That(PvpActionChoice.IsController(eCharacterClass.Eldritch, weights), Is.False, "the enemy does not take it for a mezzer");
            PvpOption Mez(int caught, bool bardCanCast) =>
                new(PvpActionKind.MezArea, 1, PvpBuffArchetype.Melee, false, false, 100, false, false, false, false, 100, Caught: caught, LeftToTheController: bardCanCast);
            Assert.That(PvpActionChoice.Useful(Mez(3, bardCanCast: true)), Is.False);
            Assert.That(PvpActionChoice.Useful(Mez(3, bardCanCast: false)), Is.True);
            // A mezzer that is asleep, stunned, silenced or being hit cannot.
            Assert.That(PvpActionChoice.ControllerCanCast(false, false, false, false), Is.True);
            Assert.That(PvpActionChoice.ControllerCanCast(true, false, false, false) || PvpActionChoice.ControllerCanCast(false, true, false, false) ||
                        PvpActionChoice.ControllerCanCast(false, false, true, false) || PvpActionChoice.ControllerCanCast(false, false, false, true), Is.False);
            // Valued: two caught are worth the turn. Not over the stun and the nuke on its kill target.
            int two = PvpActionChoice.Score(eCharacterClass.Eldritch, Mez(2, false), weights, "eldritch-light");
            Assert.That(PvpActionChoice.WorthIt(Mez(2, false), two, weights), Is.True);
            var nuke = new PvpOption(PvpActionKind.Damage, 0, PvpBuffArchetype.Healer, true, false, 100, false, false, true, false, 100);
            var stun = new PvpOption(PvpActionKind.Stun, 0, PvpBuffArchetype.Healer, true, false, 100, false, false, true, false, 100);
            Assert.That(two, Is.LessThan(PvpActionChoice.Score(eCharacterClass.Eldritch, nuke, weights, "eldritch-light")));
            Assert.That(two, Is.LessThan(PvpActionChoice.Score(eCharacterClass.Eldritch, stun, weights, "eldritch-light")));
            // The Bard's own area mez is not left to anybody.
            Assert.That(PvpActionChoice.Useful(new PvpOption(PvpActionKind.MezArea, 1, PvpBuffArchetype.Melee, false, false, 100, false, false, false, false, 100, Caught: 3)), Is.True);
        }

        [Test]
        public void ADamageOverTimeGoesOnAnEnemyCasterNoMezWouldHoldOn()
        {
            // The owner, 2026-12-05, of the Mentalist's damage over time on enemy healers and casters: "Yes good idea".
            var weights = new PvpWeights();
            PvpOption On(PvpBuffArchetype who, bool kill = false, bool has = false, bool asleep = false, bool mezzers = false) =>
                new(PvpActionKind.DamageOverTime, 0, who, kill, false, 100, has, false, false, asleep, 100, LeftToTheMezzer: mezzers);
            Assert.That(PvpActionChoice.Useful(On(PvpBuffArchetype.Healer)), Is.True);
            Assert.That(PvpActionChoice.Useful(On(PvpBuffArchetype.Caster)), Is.True);
            Assert.That(PvpActionChoice.Useful(On(PvpBuffArchetype.Melee)), Is.False, "a fighter casts nothing to interrupt");
            Assert.That(PvpActionChoice.Useful(On(PvpBuffArchetype.Healer, has: true)), Is.False);
            Assert.That(PvpActionChoice.Useful(On(PvpBuffArchetype.Healer, asleep: true)), Is.False, "it would wake it");
            // One the group's mezzer could still put to sleep is left to it; the kill target is nobody's to put to sleep.
            Assert.That(PvpActionChoice.Useful(On(PvpBuffArchetype.Healer, mezzers: true)), Is.False);
            Assert.That(PvpActionChoice.Useful(On(PvpBuffArchetype.Healer, kill: true, mezzers: true)), Is.True);
            // On a free healer it is worth the turn; on a hurt kill target the nuke goes first.
            Assert.That(PvpActionChoice.WorthIt(On(PvpBuffArchetype.Healer), PvpActionChoice.Score(eCharacterClass.Mentalist, On(PvpBuffArchetype.Healer), weights), weights), Is.True);
            var nuke = new PvpOption(PvpActionKind.Damage, 1, PvpBuffArchetype.Caster, true, false, 40, false, false, false, false, 100);
            Assert.That(PvpActionChoice.Rank(eCharacterClass.Mentalist, [On(PvpBuffArchetype.Healer), nuke], weights)[0].Option.Kind, Is.EqualTo(PvpActionKind.Damage));
        }

        [Test]
        public void ACasterPicksTheNukeThatDoesTheMostForItsCast()
        {
            // The Light line's base nuke at level 50 against the specialization's at 45 (Aurora Blast, Coruscating Visions).
            Assert.That(PvpActionChoice.DamagePerCastSecond(209, 2_800), Is.GreaterThan(PvpActionChoice.DamagePerCastSecond(179, 2_600)));
            // The Spiritmaster's lifedrain against its base nuke.
            Assert.That(PvpActionChoice.DamagePerCastSecond(183, 2_500), Is.GreaterThan(PvpActionChoice.DamagePerCastSecond(179, 2_600)));
            Assert.That(PvpActionChoice.DamagePerCastSecond(100, 0), Is.Zero, "an instant is picked apart from the spells with a cast");
        }

        [Test]
        public void TheWardenStrikesPetsOnItsGroupAndTheFriarAlsoInterrupts()
        {
            // The owner, 2026-12-05: the Warden is a second healer and uses melee "to kill pets on himself or allies when available".
            Assert.That(PvpActionChoice.HealerUsesItsWeapon(eCharacterClass.Warden), Is.True);
            Assert.That(PvpActionChoice.HealerUsesItsWeapon(eCharacterClass.Friar), Is.True);
            Assert.That(PvpActionChoice.HealerUsesItsWeapon(eCharacterClass.Druid), Is.False);
            Assert.That(PvpActionChoice.HealerInterruptsWithItsWeapon(eCharacterClass.Warden), Is.False);
            Assert.That(PvpActionChoice.HealerInterruptsWithItsWeapon(eCharacterClass.Friar), Is.True);
            // A pet on its group within reach is work; one that sleeps or is too far is not.
            Assert.That(PvpActionChoice.StaffWork(false, 200, 350, true, false, false), Is.GreaterThan(0));
            Assert.That(PvpActionChoice.StaffWork(true, 200, 350, true, false, false), Is.Zero);
            Assert.That(PvpActionChoice.StaffWork(false, 400, 350, true, false, false), Is.Zero);
        }

        [Test]
        public void WhoHealsFirstIsSetByBuildThenByClass()
        {
            Assert.That(Weights.HealsFirstBelowFor("healer-pac", eCharacterClass.Healer), Is.EqualTo(75));
            Assert.That(Weights.HealsFirstBelowFor("healer-mend", eCharacterClass.Healer), Is.GreaterThan(100), "heals always first");
            Assert.That(Weights.HealsFirstBelowFor("shaman-aug", eCharacterClass.Shaman), Is.EqualTo(75));
            Assert.That(Weights.HealsFirstBelowFor("cleric-rejuv", eCharacterClass.Cleric), Is.GreaterThan(100));
        }

        [Test]
        public void UselessOptionsAreNotOffered_AndFightersKeepTheOldLogic()
        {
            List<(PvpOption Option, int Score)> ranked = PvpActionChoice.Rank(eCharacterClass.Eldritch,
            [
                Option(PvpActionKind.Nearsight, 1, PvpBuffArchetype.Melee),
                Option(PvpActionKind.Nearsight, 2, hasEffect: true),
                Option(PvpActionKind.Disease, 3, hasEffect: true),
            ], Weights);
            Assert.That(ranked, Is.Empty);
            Assert.That(PvpActionChoice.Covers(eCharacterClass.Armsman, Weights), Is.False);
            Assert.That(PvpActionChoice.KindsFor(eCharacterClass.Shaman, Weights), Is.EquivalentTo(new[] { PvpActionKind.Disease, PvpActionKind.Root }));
        }

        // The owner, 2026-12-04, of the Valewalker with a scythe: "it's a melee spec, it should prioritize melee but still have
        // instant damage and root", and its instant haste in combat only. In its fight of that day it began its lifedrain 21 times
        // and swung 15 times in 190 seconds, and used neither its snare nor its haste.
        [Test]
        public void TheValewalkerSwingsAndUsesItsInstants()
        {
            var weights = new PvpWeights();
            Assert.That(PvpActionChoice.Covers(eCharacterClass.Valewalker, weights), Is.True);
            Assert.That(PvpActionChoice.ScoresOffense(eCharacterClass.Valewalker, weights), Is.True, "the old brain no longer picks its casts");
            Assert.That(PvpActionChoice.KindsFor(eCharacterClass.Valewalker, weights), Is.EquivalentTo(new[] { PvpActionKind.Damage, PvpActionKind.Root }));
            // A spell with a cast time only while it is held and nobody is in reach of its scythe.
            Assert.That(PvpActionChoice.FighterCasts(heldInPlace: false, enemyInReach: false), Is.False);
            Assert.That(PvpActionChoice.FighterCasts(true, true), Is.False);
            Assert.That(PvpActionChoice.FighterCasts(true, false), Is.True);
            // Its instant damage on the kill target is worth the turn.
            var kill = new PvpOption(PvpActionKind.Damage, 0, PvpBuffArchetype.Melee, true, false, 100, false, false, true, false, 100) { Instant = true };
            Assert.That(PvpActionChoice.WorthIt(kill, PvpActionChoice.Score(eCharacterClass.Valewalker, kill, weights), weights), Is.True);
        }

        [Test]
        public void TheValewalkersSnareIsForARunnerAPursuerAndACast()
        {
            var weights = new PvpWeights();
            bool Casts(PvpOption option) => PvpActionChoice.WorthIt(option, PvpActionChoice.Score(eCharacterClass.Valewalker, option, weights), weights);
            // Its kill target, a fighter that stands and fights: no snare.
            var fighter = new PvpOption(PvpActionKind.Root, 0, PvpBuffArchetype.Melee, true, false, 100, false, false, true, false, 100) { Instant = true };
            Assert.That(Casts(fighter), Is.False);
            // The same one running from it: snared, unless it is slowed already.
            Assert.That(Casts(fighter with { Flees = true }), Is.True);
            Assert.That(Casts(fighter with { Flees = true, HasEffect = true }), Is.False);
            // A fighter on the group's healers and casters.
            Assert.That(Casts(fighter with { IsKill = false, Pursuer = true }), Is.True);
            // A free caster that only stands there is left alone; one in the middle of a cast loses it.
            var caster = fighter with { IsKill = false, Archetype = PvpBuffArchetype.Caster, Interrupted = false };
            Assert.That(Casts(caster), Is.False);
            Assert.That(Casts(caster with { Casting = true }), Is.True);
            // What "runs from it" is: its own kill target, moving, out of reach and not slowed.
            Assert.That(PvpActionChoice.FleesFrom(true, true, true, 600, 250, false), Is.True);
            Assert.That(PvpActionChoice.FleesFrom(false, true, true, 600, 250, false), Is.False, "a caster's root on the kill target would only be broken");
            Assert.That(PvpActionChoice.FleesFrom(true, false, true, 600, 250, false), Is.False);
            Assert.That(PvpActionChoice.FleesFrom(true, true, false, 600, 250, false), Is.False);
            Assert.That(PvpActionChoice.FleesFrom(true, true, true, 200, 250, false), Is.False);
            Assert.That(PvpActionChoice.FleesFrom(true, true, true, 600, 250, true), Is.False);
        }

        [Test]
        public void AFightersInstantBlastIsForTwoAndNeverOnASleeper()
        {
            Assert.That(PvpActionChoice.InstantBlastNow(enemyPetsInIt: 2, awakeEnemiesInIt: 0, sleeperInIt: false), Is.True);
            Assert.That(PvpActionChoice.InstantBlastNow(1, 1, false), Is.True);
            Assert.That(PvpActionChoice.InstantBlastNow(0, 1, false), Is.False);
            Assert.That(PvpActionChoice.InstantBlastNow(3, 2, sleeperInIt: true), Is.False);
        }

        [Test]
        public void AFightersAuraIsOnAmongAwakeEnemiesAndOutBesideASleeper()
        {
            // Put on with an awake enemy in it and power for it.
            Assert.That(PvpActionChoice.AuraOn(onAlready: false, awakeEnemiesInIt: 1, awakeEnemiesNearIt: 1, sleeperNear: false, powerPercent: 60), Is.True);
            Assert.That(PvpActionChoice.AuraOn(false, 0, 2, false, 60), Is.False);
            Assert.That(PvpActionChoice.AuraOn(false, 2, 2, false, 20), Is.False);
            // Kept on between two targets, and until its power is nearly gone.
            Assert.That(PvpActionChoice.AuraOn(true, 0, 1, false, 15), Is.True);
            Assert.That(PvpActionChoice.AuraOn(true, 0, 0, false, 60), Is.False);
            Assert.That(PvpActionChoice.AuraOn(true, 2, 2, false, 5), Is.False);
            // Never with a sleeper near.
            Assert.That(PvpActionChoice.AuraOn(true, 3, 3, sleeperNear: true, 80), Is.False);
            Assert.That(PvpActionChoice.AuraOn(false, 3, 3, true, 80), Is.False);
        }

        [Test]
        public void AnEightVEightTanksChantGoesOnWhenItFights()
        {
            Assert.That(BotSongTwistPolicy.KeepsChantWithWeaponOut(pvpBot: true, eCharacterClass.Warden), Is.True);
            Assert.That(BotSongTwistPolicy.KeepsChantWithWeaponOut(true, eCharacterClass.Paladin), Is.True);
            // A song needs its instrument, and the other bots are as they were.
            Assert.That(BotSongTwistPolicy.KeepsChantWithWeaponOut(true, eCharacterClass.Minstrel), Is.False);
            Assert.That(BotSongTwistPolicy.KeepsChantWithWeaponOut(false, eCharacterClass.Warden), Is.False);
        }

        [Test]
        public void AFightersHasteIsForCombatOnly()
        {
            // fighter, target in reach, has it already, ready
            Assert.That(PvpActionChoice.UsesHasteNow(true, true, false, true), Is.True);
            Assert.That(PvpActionChoice.UsesHasteNow(true, false, false, true), Is.False, "not on the road, nor on the way in");
            Assert.That(PvpActionChoice.UsesHasteNow(true, true, true, true), Is.False);
            Assert.That(PvpActionChoice.UsesHasteNow(true, true, false, false), Is.False, "two minutes between two");
            Assert.That(PvpActionChoice.UsesHasteNow(false, true, false, true), Is.False);
        }

        [Test]
        public void AHealingFriarsStaffIsForPetsOnItsGroupAndCastersNearIt()
        {
            // The owner, 2026-12-04: "The healing friar could help with pet clearing, interrupt when kiting".
            int reach = new PvpWeights().HealerStaffWorkReach;
            int pet = PvpActionChoice.StaffWork(asleep: false, 300, reach, walkingPetOnItsGroup: true, casterOrHealer: false, casting: false);
            int casting = PvpActionChoice.StaffWork(false, 300, reach, false, casterOrHealer: true, casting: true);
            Assert.That(pet, Is.GreaterThan(casting));
            Assert.That(casting, Is.GreaterThan(0));
            // Not a caster that is not casting, not a fighter, not one that sleeps, and nothing more than a few steps away:
            // with 600 units it walked to the enemy's turrets and casters, healed nothing in a fight and died three times in it.
            Assert.That(PvpActionChoice.StaffWork(false, 300, reach, false, true, false), Is.EqualTo(0));
            Assert.That(PvpActionChoice.StaffWork(false, 300, reach, false, false, false), Is.EqualTo(0));
            Assert.That(PvpActionChoice.StaffWork(asleep: true, 300, reach, true, false, false), Is.EqualTo(0));
            Assert.That(PvpActionChoice.StaffWork(false, reach + 1, reach, true, false, false), Is.EqualTo(0));
            Assert.That(PvpActionChoice.StaffWork(false, 100, 0, true, false, false), Is.EqualTo(0));
            Assert.That(reach, Is.LessThanOrEqualTo(400));
        }

        [Test]
        public void TheAnimistCastsItsDrainItsRootAndItsWisp()
        {
            var weights = new PvpWeights();
            Assert.That(PvpActionChoice.KindsFor(eCharacterClass.Animist, weights),
                Is.EquivalentTo(new[] { PvpActionKind.Damage, PvpActionKind.Root, PvpActionKind.Debuff }));
            Assert.That(PvpActionChoice.ScoresOffense(eCharacterClass.Animist, weights), Is.True);
        }

        [Test]
        public void WhatIsLeftOfItsPowerIsForTheKillAndTheMezzes()
        {
            // The owner's evening of 2026-12-06: five casters under a tenth of their power for a quarter to two thirds of a fight.
            int Score(eCharacterClass characterClass, PvpActionKind kind, int power, bool kill = true, int caught = 1) =>
                PvpActionChoice.Score(characterClass, Option(kind, 0, kill: kill, power: power, caught: caught), Weights);
            foreach ((eCharacterClass characterClass, PvpActionKind kind) in new[] { (eCharacterClass.Cabalist, PvpActionKind.Disease),
                         (eCharacterClass.Cabalist, PvpActionKind.Debuff), (eCharacterClass.Sorcerer, PvpActionKind.Amnesia) })
            {
                Assert.That(Score(characterClass, kind, 39), Is.EqualTo(Score(characterClass, kind, 40) + Weights.SupportOnLowPower), kind.ToString());
            }
            // A disease or a resist debuff on the kill target is cast with power to spare and not with a third of it left.
            Assert.That(Score(eCharacterClass.Cabalist, PvpActionKind.Disease, 100), Is.GreaterThanOrEqualTo(Weights.MinScore));
            Assert.That(Score(eCharacterClass.Cabalist, PvpActionKind.Debuff, 30), Is.LessThan(Weights.MinScore));
            // Damage on the kill target and a mez lose nothing; damage elsewhere still does.
            Assert.That(Score(eCharacterClass.Cabalist, PvpActionKind.Damage, 10), Is.EqualTo(Score(eCharacterClass.Cabalist, PvpActionKind.Damage, 100)));
            Assert.That(Score(eCharacterClass.Sorcerer, PvpActionKind.Mez, 10), Is.EqualTo(Score(eCharacterClass.Sorcerer, PvpActionKind.Mez, 100)));
            Assert.That(Score(eCharacterClass.Cabalist, PvpActionKind.Damage, 10, kill: false),
                Is.EqualTo(Score(eCharacterClass.Cabalist, PvpActionKind.Damage, 100, kill: false) + Weights.DamageOnLowPower));
            // As it was.
            var before = new PvpWeights { SupportBelowPowerPercent = 0, DamageOnKillTargetKeptOnLowPower = false };
            Assert.That(PvpActionChoice.Score(eCharacterClass.Cabalist, Option(PvpActionKind.Disease, 0, kill: true, power: 10), before),
                Is.EqualTo(PvpActionChoice.Score(eCharacterClass.Cabalist, Option(PvpActionKind.Disease, 0, kill: true, power: 100), before)));
            Assert.That(PvpActionChoice.Score(eCharacterClass.Cabalist, Option(PvpActionKind.Damage, 0, kill: true, power: 10), before),
                Is.EqualTo(PvpActionChoice.Score(eCharacterClass.Cabalist, Option(PvpActionKind.Damage, 0, kill: true, power: 100), before) + before.DamageOnLowPower));
        }
    }
}
