using DOL.GS;
using NUnit.Framework;

namespace DOL.UnitTests
{
    /// <summary>An 8v8 bot and its worn pieces that give power at once (bots/pvp/PvpPowerCharge.cs).</summary>
    [TestFixture]
    public class UT_PvpPowerCharge
    {
        private static readonly PvpPowerChargeWeights Weights = new();

        // A caster in a fight with a fifth of its power, that has discharged nothing yet.
        private static PvpPowerChargeView View(bool inFight = true, bool helpless = false, int power = 200, int maxPower = 1_000,
            long sinceItsLast = long.MaxValue, long betweenTwo = 0) =>
            new(inFight, helpless, power, maxPower, sinceItsLast, betweenTwo);

        private static PvpPowerPiece Piece(int gives, int charges = 10, bool ready = true, int use = 1) => new(null, use, gives, charges, ready);

        [Test]
        public void ACasterLowOnPowerInAFightDischargesAPiece()
        {
            // The owner, 2026-12-07: "Yes, bot should /use the item to regain power."
            Assert.That(PvpPowerCharge.Discharges(View(), Weights), Is.True);
            Assert.That(PvpPowerCharge.Discharges(View(power: 399), Weights), Is.True, "under two fifths");
            Assert.That(PvpPowerCharge.Discharges(View(power: 400), Weights), Is.False, "two fifths: not yet");
            Assert.That(PvpPowerCharge.Discharges(View(inFight: false), Weights), Is.False, "out of a fight it rests");
            Assert.That(PvpPowerCharge.Discharges(View(maxPower: 0, power: 0), Weights), Is.False, "a fighter with no power");
            Assert.That(PvpPowerCharge.Discharges(View(), new PvpPowerChargeWeights { Enabled = false }), Is.False, "switched off");
        }

        [Test]
        public void AsTheGameHasItForAPlayer()
        {
            // GamePlayer.UseSlot: not asleep or stunned; GamePlayer.UseItemCharge: two minutes between two pieces.
            Assert.That(PvpPowerCharge.Discharges(View(helpless: true), Weights), Is.False);
            Assert.That(PvpPowerCharge.BetweenTwoMilliseconds, Is.EqualTo(120_000));
            Assert.That(PvpPowerCharge.Discharges(View(sinceItsLast: 119_999, betweenTwo: 120_000), Weights), Is.False);
            Assert.That(PvpPowerCharge.Discharges(View(sinceItsLast: 120_000, betweenTwo: 120_000), Weights), Is.True);
        }

        [Test]
        public void AChargeGivesANumberOrAShareOfItsWearersPower()
        {
            // PowerHealSpellHandler: the level 50 stones give 120; the Twinkling Tiara's value is -20, a fifth.
            Assert.That(PvpPowerCharge.Gives(120, 1_000), Is.EqualTo(120));
            Assert.That(PvpPowerCharge.Gives(-20, 1_000), Is.EqualTo(200));
            Assert.That(PvpPowerCharge.Gives(-20, 433), Is.EqualTo(87));
        }

        [Test]
        public void ThePieceThatGivesTheMostOfWhatItLacks()
        {
            PvpPowerPiece stone = Piece(120, charges: 1), tiara = Piece(200);
            Assert.That(PvpPowerCharge.Pick([stone, tiara], 800), Is.EqualTo(tiara));
            Assert.That(PvpPowerCharge.Pick([tiara, stone], 800), Is.EqualTo(tiara));
            // Lacking no more than either gives, the one with more charges: the stone's one is kept.
            Assert.That(PvpPowerCharge.Pick([stone, tiara], 100), Is.EqualTo(tiara));
            Assert.That(PvpPowerCharge.Pick([stone, Piece(100)], 100), Is.EqualTo(Piece(100)));
            // One with no charge left, or not ready, is not picked.
            Assert.That(PvpPowerCharge.Pick([stone, Piece(200, charges: 0)], 800), Is.EqualTo(stone));
            Assert.That(PvpPowerCharge.Pick([stone, Piece(200, ready: false)], 800), Is.EqualTo(stone));
            Assert.That(PvpPowerCharge.Pick([Piece(120, charges: 0)], 800), Is.Null);
            Assert.That(PvpPowerCharge.Pick([], 800), Is.Null);
        }

        [Test]
        public void AFighterLowOnEnduranceInAFightDischargesAPieceOrDrinks()
        {
            // The owner, 2026-12-07: "You can add the fighter endurence charge items. Elixir could also help".
            static PvpPowerChargeView Fighter(int endurance, long sinceItsLast = long.MaxValue, bool inFight = true, bool helpless = false) =>
                new(inFight, helpless, endurance, 100, sinceItsLast, 120_000);
            Assert.That(PvpPowerCharge.Discharges(Fighter(29), Weights, PvpChargeGives.Endurance), Is.True);
            Assert.That(PvpPowerCharge.Discharges(Fighter(30), Weights, PvpChargeGives.Endurance), Is.False, "three tenths: not yet");
            Assert.That(PvpPowerCharge.Discharges(Fighter(35), Weights, PvpChargeGives.Power), Is.True, "a caster's mark is higher");
            Assert.That(PvpPowerCharge.Discharges(Fighter(10, inFight: false), Weights, PvpChargeGives.Endurance), Is.False);
            // The elixir has its own time (GamePlayer.UseSlot): the worn pieces' two minutes do not hold it back.
            Assert.That(PvpPowerCharge.Discharges(Fighter(10, sinceItsLast: 5_000), Weights, PvpChargeGives.Endurance), Is.False);
            Assert.That(PvpPowerCharge.Drinks(Fighter(10, sinceItsLast: 5_000), Weights, PvpChargeGives.Endurance), Is.True);
            Assert.That(PvpPowerCharge.Drinks(Fighter(30, sinceItsLast: 5_000), Weights, PvpChargeGives.Endurance), Is.False);
            Assert.That(PvpPowerCharge.Drinks(Fighter(10, helpless: true), Weights, PvpChargeGives.Endurance), Is.False);
            Assert.That(PvpPowerCharge.Drinks(Fighter(10), new PvpPowerChargeWeights { DrinksElixir = false }, PvpChargeGives.Endurance), Is.False);
            Assert.That(PvpPowerCharge.Drinks(Fighter(10), new PvpPowerChargeWeights { Enabled = false }, PvpChargeGives.Endurance), Is.False);

            // At a quarter of its endurance: the stone (all of it), then the elixir (40), then the belt (20).
            PvpPowerPiece stone = Piece(100, charges: 1), belt = Piece(20), elixir = new(null, 1, 40, 10, true, true);
            Assert.That(PvpPowerCharge.Pick([belt, elixir, stone], 75), Is.EqualTo(stone));
            Assert.That(PvpPowerCharge.Pick([belt, elixir, stone with { Charges = 0 }], 75), Is.EqualTo(elixir));
            Assert.That(PvpPowerCharge.Pick([belt, elixir with { Ready = false }], 75), Is.EqualTo(belt));
        }

        [Test]
        public void EnduranceAsTheGameCountsIt()
        {
            // EnduranceHealSpellHandler: a number is that many; a share is rounded to none or all before it is taken.
            Assert.That(PvpPowerCharge.GivesEndurance(100, 100), Is.EqualTo(100), "the level 50 stones");
            Assert.That(PvpPowerCharge.GivesEndurance(40, 100), Is.EqualTo(40), "the Elixir of Instant Endurance");
            Assert.That(PvpPowerCharge.GivesEndurance(20, 100), Is.EqualTo(20), "the Darkspire belts");
            Assert.That(PvpPowerCharge.GivesEndurance(-60, 100), Is.EqualTo(100));
            Assert.That(PvpPowerCharge.GivesEndurance(-40, 100), Is.EqualTo(0));
            // An elixir is a potion of the pack with no cast (GamePlayer.UseSlot lets no potion with a cast be drunk in attack).
            Assert.That(PvpPowerCharge.IsElixir((int)eObjectType.Magical, (int)eInventorySlot.FirstBackpack, 0), Is.True);
            Assert.That(PvpPowerCharge.IsElixir((int)eObjectType.Magical, (int)eInventorySlot.FirstBackpack, 3), Is.False);
            Assert.That(PvpPowerCharge.IsElixir((int)eObjectType.Magical, (int)eInventorySlot.Jewelry, 0), Is.False);
        }
    }
}
