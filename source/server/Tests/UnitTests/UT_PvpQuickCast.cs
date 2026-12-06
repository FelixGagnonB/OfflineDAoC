using System.Linq;
using DOL.GS;
using DOL.GS.SkillHandler;
using NUnit.Framework;

namespace DOL.UnitTests
{
    [TestFixture]
    public class UT_PvpQuickCast
    {
        private static readonly PvpQuickCastWeights Weights = new();

        // A caster in a fight that a blow keeps from casting, with the ability ready and power to pay for it.
        private static PvpQuickCastView View(bool hasIt = true, bool up = false, bool keptFromCasting = true, bool inFight = true, bool busy = false,
            bool concentrating = false, long sinceItsSpell = 600_000, long sincePressed = 600_000, int power = 80) =>
            new(hasIt, up, keptFromCasting, inFight, busy, concentrating, sinceItsSpell, sincePressed, power);

        [Test]
        public void ACasterKeptFromCastingPressesIt()
        {
            Assert.That(PvpQuickCast.Presses(View(), Weights), Is.True);
            Assert.That(PvpQuickCast.Presses(View(keptFromCasting: false), Weights), Is.False, "nothing keeps it from casting");
            Assert.That(PvpQuickCast.Presses(View(inFight: false), Weights), Is.False, "out of a fight");
            Assert.That(PvpQuickCast.Presses(View(hasIt: false), Weights), Is.False, "its class does not have it");
            Assert.That(PvpQuickCast.Presses(View(), new PvpQuickCastWeights { Enabled = false }), Is.False, "switched off");
        }

        [Test]
        public void NotWhileItIsUpOrCannotBeUsed()
        {
            Assert.That(PvpQuickCast.Presses(View(up: true), Weights), Is.False, "pressed already");
            Assert.That(PvpQuickCast.Presses(View(busy: true), Weights), Is.False, "casting, asleep, stunned, silenced or on the move");
            Assert.That(PvpQuickCast.Presses(View(concentrating: true), Weights), Is.False, "Mastery of Concentration does it already");
        }

        [Test]
        public void TheGameGivesItBackAfterThirtySeconds()
        {
            Assert.That(PvpQuickCast.Presses(View(sinceItsSpell: QuickCastAbilityHandler.DISABLE_DURATION - 1), Weights), Is.False);
            Assert.That(PvpQuickCast.Presses(View(sinceItsSpell: QuickCastAbilityHandler.DISABLE_DURATION), Weights), Is.True);
        }

        [Test]
        public void PressedAndNotUsedItWaitsBeforeTheNext()
        {
            Assert.That(PvpQuickCast.Presses(View(sincePressed: 4_000), Weights), Is.False);
            Assert.That(PvpQuickCast.Presses(View(sincePressed: Weights.PressedAgainAfterSeconds * 1_000L), Weights), Is.True);
        }

        [Test]
        public void ItNeedsPowerForASpellThatCostsDouble()
        {
            Assert.That(PvpQuickCast.Presses(View(power: Weights.AtPowerAbovePercent - 1), Weights), Is.False);
            Assert.That(PvpQuickCast.Presses(View(power: Weights.AtPowerAbovePercent), Weights), Is.True);
        }

        [Test]
        public void ItIsNotSpentOnADebuff()
        {
            // The owner, 2026-12-06: "Quickcast should not be use for instant debuff or castable debuff."
            foreach (eSpellType debuff in new[] { eSpellType.StrengthDebuff, eSpellType.DexterityQuicknessDebuff, eSpellType.BodyResistDebuff,
                         eSpellType.Disease, eSpellType.DamageOverTime, eSpellType.CombatSpeedDebuff, eSpellType.ArmorFactorDebuff })
                Assert.That(PvpQuickCast.SpentOn(debuff, 2_500, Weights), Is.False, debuff.ToString());
            foreach (eSpellType wanted in new[] { eSpellType.DirectDamage, eSpellType.Lifedrain, eSpellType.Bolt, eSpellType.Mesmerize, eSpellType.Stun,
                         eSpellType.SpeedDecrease, eSpellType.Nearsight, eSpellType.Heal, eSpellType.CureMezz })
                Assert.That(PvpQuickCast.SpentOn(wanted, 2_500, Weights), Is.True, wanted.ToString());
            Assert.That(PvpQuickCast.SpentOn(eSpellType.SummonAnimistPet, 3_000, Weights), Is.False, "nor on a pet, but the Theurgist's");
            Assert.That(PvpQuickCast.SpentOn(eSpellType.SummonTheurgistPet, 3_000, Weights), Is.True);
            Assert.That(PvpQuickCast.SpentOn(eSpellType.StrengthDebuff, 0, Weights), Is.True, "an instant does not use it, and goes on");
            Assert.That(Weights.SpentOn.All(name => System.Enum.TryParse<eSpellType>(name, out _)), Is.True, "every name is one of the game's spell types");
        }

        [Test]
        public void FreeAgainItTakesItBack()
        {
            // The owner, 2026-12-06: "If the bot press quickcast, then run to gain space, will it press it again to cancel the quickcast?"
            Assert.That(PvpQuickCast.TakesBack(true, false, false, Weights), Is.True);
            Assert.That(PvpQuickCast.TakesBack(true, true, false, Weights), Is.False, "still kept from casting: it is what it pressed it for");
            Assert.That(PvpQuickCast.TakesBack(true, false, true, Weights), Is.False, "the game does not let it be changed during a cast");
            Assert.That(PvpQuickCast.TakesBack(false, false, false, Weights), Is.False, "nothing to take back");
            Assert.That(PvpQuickCast.TakesBack(true, false, false, new PvpQuickCastWeights { TakenBackWhenFree = false }), Is.False);
        }
    }
}
