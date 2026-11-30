using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using DOL.GS;
using NUnit.Framework;

namespace DOL.UnitTests
{
    [TestFixture]
    public class UT_PvpOpening
    {
        private static readonly PvpPositionWeights Weights = new();
        private static readonly Vector2 Own = new(0, 0);
        private static readonly Vector2 Enemy = new(3_000, 0);

        [Test]
        public void TheSameMemberAndSightingGiveTheSameNumbers_AndAnotherSightingAnother()
        {
            Assert.That(PvpOpening.Mix("Elaisora", 5_000), Is.EqualTo(PvpOpening.Mix("Elaisora", 5_000)));
            Assert.That(PvpOpening.Mix("Elaisora", 5_000), Is.Not.EqualTo(PvpOpening.Mix("Elaisora", 99_000)));
            Assert.That(PvpOpening.Mix("Elaisora", 5_000), Is.Not.EqualTo(PvpOpening.Mix("Linaenith", 5_000)));
            for (uint salt = 0; salt < 20; salt++)
                Assert.That(PvpOpening.Spread(PvpOpening.Mix("x", 1), salt), Is.InRange(-1f, 1f));
        }

        [Test]
        public void RolesFollowTheShares()
        {
            // "Some casters and healing class would run in the opposite direction and then come back."
            var counts = new Dictionary<PvpOpeningRole, int>();
            for (int sighting = 0; sighting < 2_000; sighting++)
            {
                PvpOpeningRole role = PvpOpening.RoleOf(PvpOpening.Mix("Healer", sighting * 7_919L), Weights);
                counts[role] = counts.GetValueOrDefault(role) + 1;
            }
            Assert.That(counts[PvpOpeningRole.Away] / 2_000.0, Is.EqualTo(Weights.OpeningAwayShare / 100.0).Within(0.05));
            Assert.That(counts[PvpOpeningRole.Flank] / 2_000.0, Is.EqualTo(Weights.OpeningFlankShare / 100.0).Within(0.05));
            Assert.That(counts[PvpOpeningRole.Behind], Is.GreaterThan(0));
        }

        [Test]
        public void ARunAwayGoesTheOtherWayAndThenComesBackInAtAFlank()
        {
            uint mix = PvpOpening.Mix("Cleric", 1);
            Vector2 away = PvpOpening.BackPlace(Enemy, Own, 450, PvpOpeningRole.Away, mix, 1.0, Weights);
            Assert.That(away.X, Is.LessThan(Own.X - 500), "away from the enemy");
            Assert.That(PvpOpening.AwayIsOver(PvpOpeningRole.Away, 1.0, Weights), Is.False);
            Assert.That(PvpOpening.AwayIsOver(PvpOpeningRole.Away, Weights.OpeningAwaySeconds, Weights), Is.True);
            Assert.That(PvpOpening.AwayIsOver(PvpOpeningRole.Behind, 99, Weights), Is.False);
            Vector2 back = PvpOpening.BackPlace(Enemy, Own, 450, PvpOpeningRole.Away, mix, 6.0, Weights);
            Assert.That(Vector2.Distance(back, Enemy), Is.EqualTo(Weights.OpeningStandoff).Within(Weights.OpeningStandoffJitter + 1), "a standoff from the enemy");
            Assert.That(System.Math.Abs(back.Y), Is.GreaterThan(500), "off the line of approach");
        }

        [Test]
        public void ABackRowStandsAStandoffFromTheEnemyAndNoOneStaysAHeartbeatApart()
        {
            // Eight slots of the row, 450 apart; no two of the places may fall inside one area mez (350).
            var places = new List<Vector2>();
            for (int slot = 0; slot < 6; slot++)
            {
                uint mix = PvpOpening.Mix("Back" + slot, 12_345);
                float lateral = (slot - 2.5f) * PvpScrim.SpreadSpacing;
                PvpOpeningRole role = slot % 3 == 0 ? PvpOpeningRole.Behind : slot % 3 == 1 ? PvpOpeningRole.Flank : PvpOpeningRole.Behind;
                places.Add(PvpOpening.BackPlace(Enemy, Own, lateral, role, mix, 10, Weights));
            }
            foreach (Vector2 place in places)
                Assert.That(Vector2.Distance(place, Enemy), Is.GreaterThan(Weights.OpeningStandoff - Weights.OpeningStandoffJitter - 1), "nobody is run in on");
            for (int first = 0; first < places.Count; first++)
                for (int second = first + 1; second < places.Count; second++)
                    Assert.That(Vector2.Distance(places[first], places[second]), Is.GreaterThan(350), $"{first} and {second} in one area mez");
        }

        [Test]
        public void FightersStopShortOfTheirSlotByTheirOwnAmounts_NotInALine()
        {
            var slot = new Vector2(2_800, 0);
            var depths = Enumerable.Range(0, 6).Select(index =>
                PvpOpening.FighterPlace(slot + new Vector2(0, (index - 2.5f) * 450), Enemy, Own, PvpOpening.Mix("Fighter" + index, 777), Weights).X).ToList();
            Assert.That(depths.Max(), Is.LessThanOrEqualTo(2_800.5f));
            Assert.That(depths.Min(), Is.GreaterThanOrEqualTo(2_800f - Weights.OpeningFighterStagger - 1));
            Assert.That(depths.Max() - depths.Min(), Is.GreaterThan(100), "the front is not a wall");
        }

        [Test]
        public void TurnedOff_NothingChangesInTheOldStops()
        {
            var off = new PvpPositionWeights { OpeningMoves = false };
            Assert.That(off.BackRowStops(false, 3_000, false), Is.True, "the old stop is still there for the old behaviour");
            Assert.That(Weights.OpeningMoves, Is.True, "nobody stops by default");
        }
    }
}
