using DOL.GS.PropertyCalc;
using NUnit.Framework;

namespace DOL.UnitTests
{
    [TestFixture]
    public class UT_HurtSpeed
    {
        [Test]
        public void AHurtBotLimpsAsAPlayersCharacterDoes()
        {
            // The owner, 2026-12-03: "I can't barely move when I have 5-10% hp left", of a Cleric with 3% of its health
            // that sprinted away from them. A third of its health and more: all of its speed.
            Assert.That(MaxSpeedCalculator.HurtSpeedShare(1.0), Is.EqualTo(1.0));
            Assert.That(MaxSpeedCalculator.HurtSpeedShare(0.5), Is.EqualTo(1.0));
            Assert.That(MaxSpeedCalculator.HurtSpeedShare(MaxSpeedCalculator.LIMPS_BELOW), Is.EqualTo(1.0));
            // Below it, less with every point lost, down to a fifth.
            Assert.That(MaxSpeedCalculator.HurtSpeedShare(0.32), Is.EqualTo(0.976).Within(0.001));
            Assert.That(MaxSpeedCalculator.HurtSpeedShare(0.10), Is.EqualTo(0.442).Within(0.001));
            Assert.That(MaxSpeedCalculator.HurtSpeedShare(0.05), Is.EqualTo(0.321).Within(0.001));
            Assert.That(MaxSpeedCalculator.HurtSpeedShare(0.0), Is.EqualTo(0.2).Within(0.0001));
            for (double share = 0.01; share < MaxSpeedCalculator.LIMPS_BELOW; share += 0.01)
                Assert.That(MaxSpeedCalculator.HurtSpeedShare(share), Is.GreaterThan(MaxSpeedCalculator.HurtSpeedShare(share - 0.01)), $"at {share:0.00}");

            // That Cleric, sprinting (248 units a second) with 54 of 1,729 health: 68 now, and the owner's run of 191 catches it.
            Assert.That(248 * MaxSpeedCalculator.HurtSpeedShare(54 / 1729.0), Is.EqualTo(68).Within(1));
            Assert.That(248 * MaxSpeedCalculator.HurtSpeedShare(54 / 1729.0), Is.LessThan(191));
        }

        [Test]
        public void ALivingWithNoHealthToSpeakOfKeepsItsSpeed()
        {
            // 0 of 0 health is not a number; nothing is taken, as before the rule was a function of its own.
            Assert.That(MaxSpeedCalculator.HurtSpeedShare(0.0 / 0.0), Is.EqualTo(1.0));
            Assert.That(MaxSpeedCalculator.HurtSpeedShare(-0.5), Is.EqualTo(0.2).Within(0.0001), "never under a fifth");
        }
    }
}
