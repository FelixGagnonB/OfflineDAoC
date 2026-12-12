using System.Collections.Generic;
using DOL.GS;
using NUnit.Framework;

namespace DOL.UnitTests
{
    [TestFixture]
    public class UT_PvpStaleSlow
    {
        private static readonly (int, double)[] RootLeftBehind = [(101, 0.17)];

        [Test]
        public void ASlowWithNoEffectIsTakenOffTheSecondTimeItIsSeen()
        {
            List<int> unheld = PvpStaleSlow.Unheld(RootLeftBehind, new HashSet<int>(), new List<int>(), out List<int> remove);
            Assert.That(unheld, Is.EqualTo(new[] { 101 }));
            Assert.That(remove, Is.Empty, "an effect sets its slow a moment before it is on its owner");

            PvpStaleSlow.Unheld(RootLeftBehind, new HashSet<int>(), unheld, out remove);
            Assert.That(remove, Is.EqualTo(new[] { 101 }));
        }

        [Test]
        public void ASlowWhoseSpellIsOnItsOwnerStays()
        {
            List<int> unheld = PvpStaleSlow.Unheld(RootLeftBehind, new HashSet<int> { 101 }, new List<int> { 101 }, out List<int> remove);
            Assert.That(unheld, Is.Empty);
            Assert.That(remove, Is.Empty);
        }

        [Test]
        public void ASpeedSongIsLeftAlone()
        {
            // Nothing sets a song's share again until its next pulse, and a pulse that renews it does not.
            (int, double)[] song = [(202, 2.04)];
            List<int> unheld = PvpStaleSlow.Unheld(song, new HashSet<int>(), new List<int> { 202 }, out List<int> remove);
            Assert.That(unheld, Is.Empty);
            Assert.That(remove, Is.Empty);
        }

        [Test]
        public void OnlyTheSlowThatIsLeftBehindGoes()
        {
            (int, double)[] held = [(101, 0.17), (303, 0.85), (202, 2.04)];
            PvpStaleSlow.Unheld(held, new HashSet<int> { 303 }, new List<int> { 101, 303 }, out List<int> remove);
            Assert.That(remove, Is.EqualTo(new[] { 101 }), "the disease is on it, the root is not");
        }
    }
}
