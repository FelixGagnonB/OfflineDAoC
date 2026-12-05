using DOL.GS;
using NUnit.Framework;

namespace DOL.UnitTests
{
    [TestFixture]
    public class UT_PvpStylePolicy
    {
        // taunt, detaunt, stuns, target stunned or immune -> allowed
        [TestCase(false, false, false, false, true)]
        [TestCase(true, false, false, false, false)]
        [TestCase(false, true, false, false, false)]
        [TestCase(false, false, true, false, true)]
        [TestCase(false, false, true, true, false)]
        [TestCase(false, false, false, true, true)]
        public void TauntsNeverAndStunsOnlyWhereTheyLand(bool taunt, bool detaunt, bool stuns, bool blocked, bool expected)
        {
            Assert.That(PvpStylePolicy.Allows(taunt, detaunt, stuns, blocked), Is.EqualTo(expected));
        }

        [Test]
        public void TheScythesTauntIsItsStyleWithoutAnOpening()
        {
            // The owner's fight of 2026-12-04: twelve of a Valewalker's fourteen hits were Reaper, 117 a swing against 230 for its chain.
            Assert.That(PvpStylePolicy.TauntIsItsAnytime(Specs.Scythe), Is.True);
            // The Savage's and the Reaver's, the same: the recordings of that evening had Kelgor's Bane at 127 a swing, 123 without a style.
            Assert.That(PvpStylePolicy.TauntIsItsAnytime(Specs.HandToHand), Is.True);
            Assert.That(PvpStylePolicy.TauntIsItsAnytime(Specs.Flexible), Is.True);
            // The Friar's Holy Staff starts no chain either, and Friar's Boon does more for less endurance.
            Assert.That(PvpStylePolicy.TauntIsItsAnytime(Specs.Staff), Is.True);
            // A line whose style without an opening starts a chain keeps it.
            Assert.That(PvpStylePolicy.TauntIsItsAnytime(Specs.Hammer), Is.False);
            Assert.That(PvpStylePolicy.TauntIsItsAnytime(Specs.Celtic_Dual), Is.False);
            Assert.That(PvpStylePolicy.TauntIsItsAnytime(Specs.Slash), Is.False);
            Assert.That(PvpStylePolicy.TauntIsItsAnytime(Specs.Large_Weapons), Is.False);
            Assert.That(PvpStylePolicy.TauntIsItsAnytime(null), Is.False);
        }

        [Test]
        public void AStylesOwnDamageEffectCountsTowardItsWorth()
        {
            // The Reaver from behind: Leviathan (0.805 and a 153 damage effect) before Asp (0.847 and none).
            Assert.That(PvpStylePolicy.Worth(0.805, 153), Is.GreaterThan(PvpStylePolicy.Worth(0.847, 0)));
            // A small effect does not outweigh a clearly better style.
            Assert.That(PvpStylePolicy.Worth(0.61, 58), Is.LessThan(PvpStylePolicy.Worth(1.16, 0)));
            Assert.That(PvpStylePolicy.Worth(0.9, 0), Is.EqualTo(0.9));
        }

        [Test]
        public void AWeaponsStunStylesAreSwungForTheirDamageOnAStunnedTarget()
        {
            // The owner, 2026-12-04: the Valewalker uses its best style, whether the target is already stunned or not.
            Assert.That(PvpStylePolicy.StunStyleIsSwungForItsDamage(shieldStyle: false), Is.True);
            Assert.That(PvpStylePolicy.Allows(taunt: false, detaunt: false, stuns: true, targetStunnedOrImmune: true, swungForItsDamage: true), Is.True);
            // Slam and the shield's other stuns stay as they were: thrown only where they land.
            Assert.That(PvpStylePolicy.StunStyleIsSwungForItsDamage(shieldStyle: true), Is.False);
            Assert.That(PvpStylePolicy.Allows(taunt: false, detaunt: false, stuns: true, targetStunnedOrImmune: true), Is.False);
            // It is still no taunt for another line, and a stun that cannot land stops nobody.
            Assert.That(PvpStylePolicy.Allows(taunt: true, detaunt: false, stuns: true, targetStunnedOrImmune: true, swungForItsDamage: true), Is.False);
            Assert.That(PvpStylePolicy.ControlRank(stuns: false, snares: false, targetSlowed: false), Is.EqualTo(0));
        }
    }
}
