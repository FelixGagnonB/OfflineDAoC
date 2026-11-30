using DOL.GS;
using NUnit.Framework;

namespace DOL.UnitTests
{
    [TestFixture]
    public class UT_PvpLegWater
    {
        [Test]
        public void ShareIsTheWetSamplesOfAllSamples()
        {
            Assert.That(PvpLegWater.Share(0, 0), Is.EqualTo(0));
            Assert.That(PvpLegWater.Share(5, 20), Is.EqualTo(0.25));
        }

        [Test]
        public void LongestRunIsTheWidestWaterInUnits()
        {
            Assert.That(PvpLegWater.LongestRun([false, false]), Is.EqualTo(0));
            Assert.That(PvpLegWater.LongestRun([true, false, true, true, true, false]), Is.EqualTo(3 * PvpLegWater.SampleEvery));
        }

        [Test]
        public void TheDryFiltersExcludeWaterAndDisabledPolygons()
        {
            Assert.That(PvpLegWater.DryFilters[1], Is.EqualTo(EDtPolyFlags.Swim));
            Assert.That(PvpLegWater.DryFilters[0].HasFlag(EDtPolyFlags.Swim), Is.True, "included by the first filter, left out by the second");
            Assert.That(PvpLegWater.DryFilters[0].HasFlag(EDtPolyFlags.Disabled), Is.False);
        }
    }
}
