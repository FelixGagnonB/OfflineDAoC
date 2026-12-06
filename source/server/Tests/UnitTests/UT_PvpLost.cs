using System.Linq;
using DOL.GS;
using NUnit.Framework;

namespace DOL.UnitTests
{
    [TestFixture]
    public class UT_PvpLost
    {
        private static readonly PvpLostWeights Weights = new();

        private static PvpSideLeft Side(int mainHealers, int secondHealers, int others) => new(mainHealers, secondHealers, others);

        // A whole eight with its two healers.
        private static readonly PvpSideLeft Eight = Side(2, 0, 6);

        [Test]
        public void FourDeadIsNotLostByItself()
        {
            // The owner, 2026-12-06: "It's more subtle than this, based on classes remaining vs which classes and how many."
            Assert.That(PvpLost.Is(Side(2, 0, 2), true, Eight, Weights), Is.False, "four left with both their healers fight on");
            Assert.That(PvpLost.Is(Side(1, 0, 3), true, Eight, Weights), Is.True, "four left with one healer");
            Assert.That(PvpLost.Is(Side(0, 0, 4), true, Eight, Weights), Is.True, "four left with none");
            Assert.That(PvpLost.Is(Side(1, 1, 2), true, Eight, Weights), Is.False, "a healer and a second healer hold it a while yet");
        }

        [Test]
        public void ItCanBeLostBeforeTheFourthFallsAndNotAfter()
        {
            Assert.That(PvpLost.Is(Side(0, 0, 5), true, Eight, Weights), Is.True, "five left and no healer");
            Assert.That(PvpLost.Is(Side(1, 0, 4), true, Eight, Weights), Is.False, "five left with a healer");
            Assert.That(PvpLost.Is(Side(0, 0, 6), true, Eight, Weights), Is.False, "six fighters and casters can still kill somebody");
            Assert.That(PvpLost.Is(Side(2, 0, 1), true, Eight, Weights), Is.True, "three against eight, whoever they are");
            Assert.That(PvpLost.Is(Side(1, 0, 2), true, Side(1, 0, 5), Weights), Is.False, "three with a healer against six with one");
        }

        [Test]
        public void WhoIsLeftOfTheEnemyCountsAsMuch()
        {
            Assert.That(PvpLost.Is(Side(1, 0, 3), true, Side(0, 0, 5), Weights), Is.False, "five that have no healer left");
            Assert.That(PvpLost.Is(Side(0, 0, 3), true, Side(0, 0, 5), Weights), Is.False);
            Assert.That(PvpLost.Is(Side(0, 0, 3), true, Side(2, 0, 3), Weights), Is.True, "five with both their healers");
        }

        [Test]
        public void HealersAloneKillNobody()
        {
            Assert.That(PvpLost.Is(Side(2, 0, 0), true, Side(0, 0, 3), Weights), Is.True, "two healers against three fighters");
            Assert.That(PvpLost.Is(Side(2, 1, 0), true, Side(1, 0, 2), Weights), Is.False, "not against as many");
            Assert.That(PvpLost.Is(Side(2, 0, 0), true, Side(0, 0, 3), new PvpLostWeights { WithNobodyLeftToKill = false }), Is.False);
        }

        [Test]
        public void AWholeGroupHasNotLostAndItsRealmBesideItCounts()
        {
            Assert.That(PvpLost.Is(Eight, false, Side(4, 0, 12), Weights), Is.False, "sixteen on a whole eight: too many, not lost yet");
            Assert.That(PvpLost.Is(Side(2, 0, 5), true, Side(4, 0, 12), Weights), Is.True, "and one of it dead");
            Assert.That(PvpLost.Is(Side(1, 0, 3) with { MainHealers = 3, Others = 9 }, true, Eight, Weights), Is.False, "its four with eight of its realm beside them");
            Assert.That(PvpLost.Is(Side(0, 0, 0), true, Eight, Weights), Is.False, "nobody left has nothing to decide");
            Assert.That(PvpLost.Is(Side(0, 0, 3), true, Side(0, 0, 0), Weights), Is.False, "nobody left to lose to");
            Assert.That(PvpLost.Is(Side(0, 0, 3), true, Eight, new PvpLostWeights { Enabled = false }), Is.False, "switched off");
        }

        [Test]
        public void ASideIsCountedByItsClasses()
        {
            eCharacterClass[] hibernia =
            [
                eCharacterClass.Druid, eCharacterClass.Druid, eCharacterClass.Bard, eCharacterClass.Warden,
                eCharacterClass.Hero, eCharacterClass.Blademaster, eCharacterClass.Eldritch, eCharacterClass.Champion,
            ];
            Assert.That(PvpSideLeft.Of(hibernia), Is.EqualTo(Side(2, 2, 4)));
            Assert.That(PvpSideLeft.Of(hibernia).Weight(Weights), Is.EqualTo(1_100));
            Assert.That(PvpSideLeft.Of(new[] { eCharacterClass.Cleric, eCharacterClass.Friar, eCharacterClass.Healer, eCharacterClass.Shaman }), Is.EqualTo(Side(2, 2, 0)));
            Assert.That(PvpSideLeft.Of(Enumerable.Empty<eCharacterClass>()).Alive, Is.Zero);
        }
    }
}
