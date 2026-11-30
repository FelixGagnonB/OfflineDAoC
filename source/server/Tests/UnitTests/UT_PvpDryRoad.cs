using DOL.GS;
using NUnit.Framework;

namespace DOL.UnitTests
{
    [TestFixture]
    public class UT_PvpDryRoad
    {
        [Test]
        public void ADetourIsTakenWhenItIsNotMuchLonger()
        {
            Assert.That(PvpDryRoad.DetourIsFine(22_000, 21_000), Is.True, "x1.05");
            Assert.That(PvpDryRoad.DetourIsFine(24_100, 21_200), Is.True, "x1.14, the Cruachan leg");
            Assert.That(PvpDryRoad.DetourIsFine(44_000, 26_800), Is.False, "x1.64, the Yggdra leg that was left out");
            Assert.That(PvpDryRoad.DetourIsFine(30_800, 22_700), Is.True, "x1.36, the other Yggdra leg: most of its water is avoided");
            Assert.That(PvpDryRoad.DetourIsFine(1_000, 0), Is.True, "the usual path found none");
            Assert.That(PvpDryRoad.DetourIsFine(800, 300), Is.True, "a short way round a pond: the margin of 500 units");
        }
    }
}
