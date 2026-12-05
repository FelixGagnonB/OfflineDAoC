using System;
using System.IO;
using DOL.GS;
using NUnit.Framework;

namespace DOL.UnitTests
{
    [TestFixture]
    public class UT_PvpCustomGroup
    {
        [Test]
        public void APlayersOwnGroupIsToldFromTheCataloguesByItsId()
        {
            Assert.That(PvpCustomGroup.IsCustom(PvpCustomGroup.Prefix + "a-player"), Is.True);
            Assert.That(PvpCustomGroup.IsCustom("hib-main"), Is.False);
            Assert.That(PvpCustomGroup.IsCustom(null), Is.False);
            Assert.That(PvpCustomGroup.Find(PvpCustomGroup.Prefix + "nobody"), Is.Null);
        }

        [Test]
        public void TheSevenCompanionsAreKeptWithThePlayersSettings()
        {
            string folder = Path.Combine(Path.GetTempPath(), "pvp-custom-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(folder);
            try
            {
                Assert.That(PvpPlayerSettings.Get(folder, "somebody").Custom, Is.Null);
                string[] seven = ["druid-nurture", "druid-regrowth", "bard-battle", "hero-blades", "blademaster-blunt", "animist-creeping", "valewalker-scythe"];
                Assert.That(seven, Has.Length.EqualTo(PvpCustomGroup.Companions));
                PvpPlayerSettings.Set(folder, "somebody", setting => setting with { Custom = seven, Lineup = PvpCustomGroup.Prefix + "somebody" });
                PvpPlayerSetting kept = PvpPlayerSettings.Get(folder, "somebody");
                Assert.That(kept.Custom, Is.EqualTo(seven));
                Assert.That(PvpCustomGroup.IsCustom(kept.Lineup), Is.True);
                Assert.That(PvpPlayerSettings.Get(folder, "another").Custom, Is.Null);
            }
            finally
            {
                Directory.Delete(folder, true);
            }
        }
    }
}
