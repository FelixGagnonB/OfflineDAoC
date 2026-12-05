using DOL.GS;
using NUnit.Framework;

namespace DOL.UnitTests
{
    [TestFixture]
    public class UT_PvpServant
    {
        private static readonly PvpServantCommand Lifedrain = new(PvpServantCommandKind.Lifedrain, false);
        private static readonly PvpServantCommand PowerDrain = new(PvpServantCommandKind.PowerDrain, false);
        private static readonly PvpServantCommand InstantDebuff = new(PvpServantCommandKind.Debuff, true);
        private static readonly PvpServantCommand CastDebuff = new(PvpServantCommandKind.Debuff, false);

        [Test]
        public void AServantThatIsBeingHitIsFacilitatedAndThenDrains()
        {
            PvpServantCommand[] commands = [CastDebuff, PowerDrain, Lifedrain];
            // Hit, and Facilitate Painworking is ready: that first, in place of a cast the game would refuse.
            Assert.That(PvpServant.Choose(commands, servantIsBeingHit: true, facilitated: false, facilitateReady: true, 80, 100), Is.EqualTo(PvpServant.Facilitate));
            // Under it: the lifedrain, not the debuff, for as long as it lasts.
            Assert.That(PvpServant.Choose(commands, true, facilitated: true, false, 80, 100), Is.EqualTo(2));
            // Hit, and it is not ready: nothing with a cast is sent (43 armor debuffs begun and 11 finished, 2026-12-04).
            Assert.That(PvpServant.Choose(commands, true, false, facilitateReady: false, 80, 100), Is.EqualTo(PvpServant.Nothing));
        }

        [Test]
        public void WhatNeedsNoCastIsStillSentWhileTheServantIsHit()
        {
            PvpServantCommand[] commands = [CastDebuff, InstantDebuff, Lifedrain];
            Assert.That(PvpServant.Choose(commands, true, false, false, 80, 100), Is.EqualTo(1));
            // Nothing to cast under it: Facilitate Painworking is kept.
            Assert.That(PvpServant.Choose([InstantDebuff], true, false, true, 80, 100), Is.EqualTo(0));
        }

        [Test]
        public void AFreeServantDebuffsAFreshTargetAndDrainsAHurtOne()
        {
            PvpServantCommand[] commands = [Lifedrain, CastDebuff, InstantDebuff];
            Assert.That(PvpServant.Choose(commands, false, false, true, 80, 100), Is.EqualTo(2));
            Assert.That(PvpServant.Choose([Lifedrain, CastDebuff], false, false, true, 80, 100), Is.EqualTo(1));
            Assert.That(PvpServant.Choose([Lifedrain, CastDebuff], false, false, true, 80, PvpServant.CastDebuffAbovePercent), Is.EqualTo(0));
            Assert.That(PvpServant.Choose([], false, false, true, 80, 100), Is.EqualTo(PvpServant.Nothing));
        }

        [Test]
        public void ThePowerDrainIsTheAttackOfANecromancerLowOnPower()
        {
            PvpServantCommand[] commands = [Lifedrain, PowerDrain];
            Assert.That(PvpServant.Choose(commands, false, false, false, PvpServant.PowerDrainBelowPercent, 30), Is.EqualTo(0));
            Assert.That(PvpServant.Choose(commands, false, false, false, PvpServant.PowerDrainBelowPercent - 1, 30), Is.EqualTo(1));
            Assert.That(PvpServant.Choose([PowerDrain], false, false, false, 90, 30), Is.EqualTo(0));
        }

        [Test]
        public void AServantIsNotCalledAgainWhileItsOwnerIsBeingHit()
        {
            Assert.That(PvpServant.CallWaits(mainPetSummon: true, ownerIsBeingHit: true), Is.True);
            Assert.That(PvpServant.CallWaits(true, false), Is.False);
            Assert.That(PvpServant.CallWaits(false, true), Is.False);
        }
    }
}
