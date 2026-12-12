using System.Collections.Generic;
using DOL.GS;
using NUnit.Framework;

namespace DOL.UnitTests
{
    /// <summary>What a group does because of who is in it (bots/pvp/PvpPlan.cs; docs/PVP-8V8-ROADMAP.md, M13.85).</summary>
    [TestFixture]
    public class UT_PvpPlan
    {
        private static PvpOption Option(PvpActionKind kind, PvpBuffArchetype target, bool isKill, int health = 100, int power = 100) =>
            new(kind, 0, target, isKill, false, health, false, false, false, false, power);

        [Test]
        public void ACasterNukesWithEveryKindThatIsNearItsBest()
        {
            // A Light caster: the nuke of its specialization, and the base line's heat nuke just under it.
            var light = PvpPlan.NukeTypes([(eDamageType.Energy, 209 / 2.8), (eDamageType.Heat, 179 / 2.6), (eDamageType.Heat, 120 / 2.6)], 0.8);
            Assert.That(light, Is.EqualTo(new[] { eDamageType.Energy, eDamageType.Heat }), "best first");
            // A weak nuke of another kind is not what it nukes with.
            Assert.That(PvpPlan.NukeTypes([(eDamageType.Body, 179 / 2.5), (eDamageType.Matter, 60 / 3.0)], 0.8), Is.EqualTo(new[] { eDamageType.Body }));
            Assert.That(PvpPlan.NukeTypes([], 0.8), Is.Empty);
            Assert.That(PvpPlan.NukeTypes([(eDamageType.Body, 0)], 0.8), Is.Empty);
        }

        [Test]
        public void TheGroupsOwnDamageIsWhatTwoNukeWithAndOneCanDebuff()
        {
            // The owner's group of 2026-12-11: a Cabalist and two Sorcerers with the body lifedrain, a Theurgist with cold.
            IReadOnlyList<IReadOnlyList<eDamageType>> albion = [[eDamageType.Body], [eDamageType.Body], [eDamageType.Body], [eDamageType.Cold]];
            Assert.That(PvpPlan.TrainType(albion, [eDamageType.Body], 2), Is.EqualTo(eDamageType.Body));
            // Nobody to lower the resistance: no kind is the group's own.
            Assert.That(PvpPlan.TrainType(albion, [], 2), Is.Null);
            // A debuff for a kind only one of them nukes with is that one's own business, not the group's.
            Assert.That(PvpPlan.TrainType(albion, [eDamageType.Cold], 2), Is.Null);
            // Two debuffs: the kind more of them nuke with.
            IReadOnlyList<IReadOnlyList<eDamageType>> hibernia = [[eDamageType.Energy, eDamageType.Heat], [eDamageType.Energy, eDamageType.Heat], [eDamageType.Heat], [eDamageType.Cold]];
            Assert.That(PvpPlan.TrainType(hibernia, [eDamageType.Energy, eDamageType.Heat], 2), Is.EqualTo(eDamageType.Heat));
            // As many of each: the kind that is the first nuke of more of them.
            IReadOnlyList<IReadOnlyList<eDamageType>> even = [[eDamageType.Energy, eDamageType.Heat], [eDamageType.Energy, eDamageType.Heat]];
            Assert.That(PvpPlan.TrainType(even, [eDamageType.Heat, eDamageType.Energy], 2), Is.EqualTo(eDamageType.Energy));
            Assert.That(PvpPlan.TrainType(albion, [eDamageType.Body], 0), Is.Null, "0: off");
        }

        [Test]
        public void ASecondMezzerOfAClassStandsBehindTheFirstWhileItLives()
        {
            // A Cleric, a Mind Sorcerer, a Body Sorcerer (there for its damage), a second Mind Sorcerer, a Minstrel.
            List<(eCharacterClass, bool, bool)> group =
            [
                (eCharacterClass.Cleric, false, true), (eCharacterClass.Sorcerer, true, true), (eCharacterClass.Sorcerer, false, true),
                (eCharacterClass.Sorcerer, true, true), (eCharacterClass.Bard, true, true),
            ];
            Assert.That(PvpPlan.MainControllerOf(1, group), Is.EqualTo(-1), "the first is the group's mezzer");
            Assert.That(PvpPlan.MainControllerOf(3, group), Is.EqualTo(1));
            Assert.That(PvpPlan.MainControllerOf(2, group), Is.EqualTo(-1), "a build that is not there to control");
            Assert.That(PvpPlan.MainControllerOf(4, group), Is.EqualTo(-1), "another class mezzes beside it, not behind it");
            group[1] = (eCharacterClass.Sorcerer, true, false);
            Assert.That(PvpPlan.MainControllerOf(3, group), Is.EqualTo(-1), "the first is dead: the second is the group's mezzer");
            Assert.That(PvpPlan.MainControllerOf(9, group), Is.EqualTo(-1));
        }

        [Test]
        public void AGroupCountsOnItsMezzersDamageWhenItIsCastersOrNukesWithIt()
        {
            Assert.That(PvpPlan.CountsOnItsController(PvpLineupStyle.Casters, false), Is.True);
            Assert.That(PvpPlan.CountsOnItsController(PvpLineupStyle.Mixed, true), Is.True);
            Assert.That(PvpPlan.CountsOnItsController(PvpLineupStyle.Train, false), Is.False);
            Assert.That(PvpPlan.CountsOnItsController(null, false), Is.False);
        }

        [Test]
        public void ANukerCountsForTheDebuffWhileItCouldNukeTheKillTarget()
        {
            var plan = new PvpPlanWeights();
            Assert.That(PvpPlan.NukerIsReady(true, false, false, false, 1_400, 60, plan), Is.True);
            Assert.That(PvpPlan.NukerIsReady(false, false, false, false, 1_400, 60, plan), Is.False, "dead");
            Assert.That(PvpPlan.NukerIsReady(true, true, false, false, 1_400, 60, plan), Is.False, "asleep");
            Assert.That(PvpPlan.NukerIsReady(true, false, true, false, 1_400, 60, plan), Is.False, "stunned");
            Assert.That(PvpPlan.NukerIsReady(true, false, false, true, 1_400, 60, plan), Is.False, "silenced");
            Assert.That(PvpPlan.NukerIsReady(true, false, false, false, 2_400, 60, plan), Is.False, "too far to nuke it");
            Assert.That(PvpPlan.NukerIsReady(true, false, false, false, 1_400, 5, plan), Is.False, "out of power");
        }

        [Test]
        public void AConstitutionDebuffGoesOnTheKillTargetWhateverItsClass()
        {
            var weights = new PvpWeights();
            PvpOption onCaster = Option(PvpActionKind.Sap, PvpBuffArchetype.Caster, true);
            Assert.That(PvpActionChoice.Useful(onCaster), Is.True);
            Assert.That(PvpActionChoice.Useful(onCaster with { Archetype = PvpBuffArchetype.Melee }), Is.True);
            Assert.That(PvpActionChoice.Useful(onCaster with { IsKill = false }), Is.False, "the kill target only");
            Assert.That(PvpActionChoice.Useful(onCaster with { HasEffect = true }), Is.False, "it has one");
            Assert.That(PvpActionChoice.Useful(onCaster with { Short = 200 }), Is.False, "from where it stands");
            Assert.That(PvpActionChoice.Useful(onCaster with { Wakes = 1 }), Is.False, "not through a sleeper");
            Assert.That(PvpActionChoice.KindsOfAnyClass(weights), Does.Contain(PvpActionKind.Sap), "every class that has one");
            Assert.That(PvpActionChoice.Score(eCharacterClass.Champion, onCaster, weights), Is.GreaterThanOrEqualTo(weights.MinScore));
            // What is left of its power counts against it, as for any instant debuff.
            Assert.That(PvpActionChoice.Score(eCharacterClass.Champion, onCaster with { PowerPercent = 20 }, weights),
                Is.LessThan(PvpActionChoice.Score(eCharacterClass.Champion, onCaster, weights)));
        }

        [Test]
        public void AWeakDebuffIsNotWhatTheGroupWaitsOn()
        {
            var plan = new PvpPlanWeights();
            Assert.That(PvpPlan.DebuffIsWorthTheGroup(30, plan), Is.True, "the Cabalist's and the Runemaster's");
            Assert.That(PvpPlan.DebuffIsWorthTheGroup(-50, plan), Is.True, "whichever way its value is written");
            Assert.That(PvpPlan.DebuffIsWorthTheGroup(15, plan), Is.False, "the Light Enchanter's");
        }

        [Test]
        public void EveryMagicResistanceHasItsDebuffEffect()
        {
            Assert.That(PvpPlan.DebuffEffectOf(eDamageType.Body), Is.EqualTo(eEffect.BodyResistDebuff));
            Assert.That(PvpPlan.DebuffEffectOf(eDamageType.Heat), Is.EqualTo(eEffect.HeatResistDebuff));
            Assert.That(PvpPlan.DebuffEffectOf(eDamageType.Slash), Is.Null);
        }

        [Test]
        public void TheGroupsDebuffIsCastWithLittlePowerLeft()
        {
            var weights = new PvpWeights();
            PvpOption debuff = Option(PvpActionKind.Debuff, PvpBuffArchetype.Melee, true, power: 30);
            Assert.That(PvpActionChoice.Score(eCharacterClass.Cabalist, debuff, weights), Is.LessThan(weights.MinScore), "its own only: kept for the kill");
            int kept = PvpActionChoice.Score(eCharacterClass.Cabalist, debuff with { ServesTrain = true }, weights);
            Assert.That(kept, Is.EqualTo(PvpActionChoice.Score(eCharacterClass.Cabalist, debuff with { ServesTrain = true, PowerPercent = 100 }, weights)),
                "as with all its power");
            weights.Plan.DebuffKeptOnLowPower = false;
            Assert.That(PvpActionChoice.Score(eCharacterClass.Cabalist, debuff with { ServesTrain = true }, weights), Is.EqualTo(kept + weights.SupportOnLowPower));
        }

        [Test]
        public void TheGroupsDebuffComesBeforeANearsightOnAnEnemyThatIsNotCasting()
        {
            var weights = new PvpWeights();
            PvpOption debuff = Option(PvpActionKind.Debuff, PvpBuffArchetype.Melee, true);
            PvpOption nearsight = Option(PvpActionKind.Nearsight, PvpBuffArchetype.Caster, false);
            int own = PvpActionChoice.Score(eCharacterClass.Cabalist, debuff, weights);
            int groups = PvpActionChoice.Score(eCharacterClass.Cabalist, debuff with { ServesTrain = true }, weights);
            Assert.That(groups - own, Is.EqualTo(weights.Plan.DebuffOfTheGroupsOwn));
            Assert.That(groups, Is.GreaterThan(PvpActionChoice.Score(eCharacterClass.Cabalist, nearsight, weights)));
            Assert.That(groups, Is.LessThan(PvpActionChoice.Score(eCharacterClass.Cabalist, nearsight with { Casting = true }, weights)), "a cast is still stopped first");
            // Not on anybody but the kill target.
            Assert.That(PvpActionChoice.Score(eCharacterClass.Cabalist, debuff with { IsKill = false, ServesTrain = true }, weights),
                Is.EqualTo(PvpActionChoice.Score(eCharacterClass.Cabalist, debuff with { IsKill = false }, weights)));
        }

        [Test]
        public void NobodyWalksAfterTheKillTargetForThePlan()
        {
            var weights = new PvpWeights();
            // Out of reach by 300 units: each option scores what it did before there was a plan.
            PvpOption debuff = Option(PvpActionKind.Debuff, PvpBuffArchetype.Melee, true) with { Short = 300 };
            Assert.That(PvpActionChoice.Score(eCharacterClass.Cabalist, debuff with { ServesTrain = true }, weights),
                Is.EqualTo(PvpActionChoice.Score(eCharacterClass.Cabalist, debuff, weights)));
            PvpOption nuke = Option(PvpActionKind.Damage, PvpBuffArchetype.Melee, true) with { Short = 300 };
            Assert.That(PvpActionChoice.Score(eCharacterClass.Cabalist, nuke with { UnderItsDebuff = true }, weights),
                Is.EqualTo(PvpActionChoice.Score(eCharacterClass.Cabalist, nuke, weights)));
            Assert.That(PvpActionChoice.Score(eCharacterClass.Sorcerer, nuke with { CountedOn = true }, weights),
                Is.EqualTo(PvpActionChoice.Score(eCharacterClass.Sorcerer, nuke, weights)), "a mezzer least of all");
        }

        [Test]
        public void UnderItsDebuffTheKillTargetIsNukedBeforeAnEnemyCasterIsNearsighted()
        {
            var weights = new PvpWeights();
            PvpOption nuke = Option(PvpActionKind.Damage, PvpBuffArchetype.Melee, true);
            PvpOption nearsight = Option(PvpActionKind.Nearsight, PvpBuffArchetype.Caster, false);
            Assert.That(PvpActionChoice.Score(eCharacterClass.Cabalist, nuke, weights),
                Is.LessThan(PvpActionChoice.Score(eCharacterClass.Cabalist, nearsight, weights)), "as before");
            Assert.That(PvpActionChoice.Score(eCharacterClass.Cabalist, nuke with { UnderItsDebuff = true }, weights),
                Is.GreaterThan(PvpActionChoice.Score(eCharacterClass.Cabalist, nearsight, weights)));
            // A caster in the middle of a cast is still stopped first: a leaning, not a rule.
            Assert.That(PvpActionChoice.Score(eCharacterClass.Cabalist, nuke with { UnderItsDebuff = true }, weights),
                Is.LessThan(PvpActionChoice.Score(eCharacterClass.Cabalist, nearsight with { Casting = true }, weights)));
            // Not for another enemy that happens to carry one.
            Assert.That(PvpActionChoice.Score(eCharacterClass.Cabalist, nuke with { IsKill = false, UnderItsDebuff = true }, weights),
                Is.EqualTo(PvpActionChoice.Score(eCharacterClass.Cabalist, nuke with { IsKill = false }, weights)));
        }

        [Test]
        public void AMezzerItsGroupCountsOnNukesAFreshKillTarget_AndKeepsAReserve()
        {
            var weights = new PvpWeights();
            PvpOption nuke = Option(PvpActionKind.Damage, PvpBuffArchetype.Melee, true);
            Assert.That(PvpActionChoice.Score(eCharacterClass.Sorcerer, nuke, weights), Is.LessThan(weights.MinScore), "as before: it joins when the kill is close");
            Assert.That(PvpActionChoice.Score(eCharacterClass.Sorcerer, nuke with { CountedOn = true }, weights), Is.GreaterThanOrEqualTo(weights.MinScore));
            Assert.That(PvpActionChoice.Score(eCharacterClass.Sorcerer, nuke with { CountedOn = true, PowerPercent = 25 }, weights),
                Is.LessThan(weights.MinScore), "under its reserve the power is for its mezzes");
            // A mez on a free enemy still comes first.
            PvpOption mez = Option(PvpActionKind.Mez, PvpBuffArchetype.Melee, false);
            Assert.That(PvpActionChoice.Score(eCharacterClass.Sorcerer, mez, weights),
                Is.GreaterThan(PvpActionChoice.Score(eCharacterClass.Sorcerer, nuke with { CountedOn = true, UnderItsDebuff = true }, weights)));
        }

        [Test]
        public void ASecondSorcererNukesAsACabalistDoes_AndLeavesTheMezToTheFirst()
        {
            var weights = new PvpWeights();
            PvpOption nuke = Option(PvpActionKind.Damage, PvpBuffArchetype.Melee, true);
            Assert.That(PvpActionChoice.Score(eCharacterClass.Sorcerer, nuke with { Spare = true }, weights),
                Is.EqualTo(PvpActionChoice.Score(eCharacterClass.Cabalist, nuke, weights)));
            PvpOption mez = Option(PvpActionKind.Mez, PvpBuffArchetype.Melee, false);
            Assert.That(PvpActionChoice.Useful(mez), Is.True);
            Assert.That(PvpActionChoice.Useful(mez with { LeftToTheController = true }), Is.False, "while the first can cast");
        }
    }
}
