using System.Collections.Generic;
using System.IO;
using System.Linq;
using DOL.GS;
using NUnit.Framework;

namespace DOL.UnitTests
{
    /// <summary>A player's lasting companions (bots/pvp/PvpRoster.cs).</summary>
    [TestFixture]
    public class UT_PvpRoster
    {
        private string _folder;

        [SetUp]
        public void SetUp()
        {
            _folder = Path.Combine(Path.GetTempPath(), "pvp-roster-" + Path.GetRandomFileName());
            Directory.CreateDirectory(_folder);
        }

        [TearDown]
        public void TearDown() => Directory.Delete(_folder, true);

        [Test]
        public void TheSecondOfABuildIsToldFromTheFirst()
        {
            string[] builds = ["druid-nurture", "bard", "hero", "blademaster", "blademaster", "eldritch-light"];
            Assert.That(PvpRoster.PlaceOf(builds, 3), Is.EqualTo(0));
            Assert.That(PvpRoster.PlaceOf(builds, 4), Is.EqualTo(1));
            Assert.That(PvpRoster.PlaceOf(builds, 0), Is.EqualTo(0));
        }

        [Test]
        public void ACompanionIsFoundByItsBuildAndPlace()
        {
            List<PvpRosterEntry> roster = [new("blademaster", 0, "Aedan", 1), new("blademaster", 1, "Brigh", 2), new("bard", 0, "Cian", 1)];
            Assert.That(PvpRoster.Find(roster, "Blademaster", 1)?.Name, Is.EqualTo("Brigh"));
            Assert.That(PvpRoster.Find(roster, "bard", 0)?.Name, Is.EqualTo("Cian"));
            Assert.That(PvpRoster.Find(roster, "bard", 1), Is.Null);
            Assert.That(PvpRoster.Find(roster, "hero", 0), Is.Null);
        }

        [Test]
        public void ARosterIsKeptByCharacterAndReadBack()
        {
            Assert.That(PvpRoster.Load(_folder, "character-one"), Is.Empty, "nothing kept yet");
            PvpRoster.Save(_folder, "character-one", [new("bard", 0, "Cian", 1)]);
            PvpRoster.Save(_folder, "character-two", [new("skald", 0, "Ulf", 1), new("warrior", 0, "Sigrun", 2)]);
            Assert.That(PvpRoster.Load(_folder, "character-one"), Is.EqualTo(new[] { new PvpRosterEntry("bard", 0, "Cian", 1) }));
            Assert.That(PvpRoster.Load(_folder, "character-two"), Has.Count.EqualTo(2));
            Assert.That(PvpRoster.Load(_folder, "somebody-else"), Is.Empty);
        }

        [Test]
        public void AFileThatCannotBeReadIsAnEmptyRoster()
        {
            File.WriteAllText(Path.Combine(_folder, PvpRoster.FileName), "not json");
            Assert.That(PvpRoster.Load(_folder, "character-one"), Is.Empty);
            // And saving over it works.
            PvpRoster.Save(_folder, "character-one", [new("bard", 0, "Cian", 1)]);
            Assert.That(PvpRoster.Load(_folder, "character-one"), Has.Count.EqualTo(1));
        }

        [Test]
        public void AGuildKeepsOneRosterForAllItsCharacters()
        {
            Assert.That(PvpRoster.OwnerKey("hero-id", null), Is.EqualTo("hero-id"));
            Assert.That(PvpRoster.OwnerKey("hero-id", "Stags of Emain"), Is.EqualTo(PvpRoster.OwnerKey("druid-id", " stags of emain ")));
        }

        [Test]
        public void AGuildTakesTheRosterOfTheCharacterThatFormedItOnce()
        {
            string key = PvpRoster.OwnerKey("hero-id", "Stags");
            PvpRoster.Save(_folder, "hero-id", [new(PvpRealmPoints.PlayerBuild, 0, "Hero", 0, 900), new("bard", 0, "Cian", 1, 500)]);
            Assert.That(PvpRoster.Adopt(_folder, "hero-id", key), Is.True);
            Assert.That(PvpRoster.Find(PvpRoster.Load(_folder, key), PvpRealmPoints.PlayerBuild, 0), Is.Null, "the character's own rank is not the guild's");
            Assert.That(PvpRoster.Find(PvpRoster.Load(_folder, "hero-id"), PvpRealmPoints.PlayerBuild, 0)?.RealmPoints, Is.EqualTo(900));
            Assert.That(PvpRoster.Load(_folder, key), Is.EqualTo(new[] { new PvpRosterEntry("bard", 0, "Cian", 1, 500) }));
            // A second character that has a roster of its own does not overwrite the guild's.
            PvpRoster.Save(_folder, "druid-id", [new("skald", 0, "Ulf", 1)]);
            Assert.That(PvpRoster.Adopt(_folder, "druid-id", key), Is.False);
            Assert.That(PvpRoster.Load(_folder, key)[0].Name, Is.EqualTo("Cian"));
            Assert.That(PvpRoster.Adopt(_folder, "hero-id", "hero-id"), Is.False, "no guild: nothing to adopt");
        }

        [Test]
        public void AGuildIsJoinedOnlyWhenItIsYoursAndOfYourRealm()
        {
            static string Problem(string name, string has = "", bool exists = true, bool realm = true, bool bots = false, bool roster = true) =>
                DOL.GS.Commands.Pvp8v8CommandHandler.JoinProblem(name, has, exists, realm, bots, roster);
            Assert.That(Problem("Stags"), Is.Null);
            Assert.That(Problem("Stags", has: "Other"), Does.Contain("Other already"));
            Assert.That(Problem(""), Does.Contain("guild join <name>"));
            Assert.That(Problem("Nope", exists: false), Does.Contain("no guild of yours"));
            Assert.That(Problem("Wolves", bots: true), Does.Contain("no guild of yours"));
            Assert.That(Problem("Stags", realm: false), Does.Contain("another realm"));
            Assert.That(Problem("Stags", roster: false), Does.Contain("no companions"));
        }

        [Test]
        public void AGuildTakesTheRosterOfAMemberThatHasNotPlayedSince()
        {
            string key = PvpRoster.OwnerKey("alice-id", "HHH");
            PvpRoster.Save(_folder, "nayas-id", [new(PvpRealmPoints.PlayerBuild, 0, "Nayas", 0, 900), new("bard", 0, "Cian", 1, 500)]);
            Assert.That(PvpRoster.AdoptFromMembers(_folder, key, ["no-roster-id", "nayas-id"]), Is.True);
            Assert.That(PvpRoster.Load(_folder, key).Select(entry => entry.Name), Is.EqualTo(new[] { "Cian" }));
            Assert.That(PvpRoster.AdoptFromMembers(_folder, key, ["nayas-id"]), Is.False, "once");
        }
    }
}
