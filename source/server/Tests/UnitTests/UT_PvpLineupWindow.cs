using System.Collections.Generic;
using System.Linq;
using DOL.GS;
using DOL.GS.Commands;
using NUnit.Framework;

namespace DOL.Tests.Unit.Gameserver
{
    /// <summary>
    /// The window of a player's seven companions. The owner, 2026-12-05, of the one before: "I want to rework that
    /// /8v8 guild lineup, I do not find it easy to use nor clear".
    /// </summary>
    [TestFixture]
    public class UT_PvpLineupWindow
    {
        private static readonly eRealm[] Realms = [eRealm.Albion, eRealm.Midgard, eRealm.Hibernia];

        private static List<PvpLineupPlace> SevenOf(eRealm realm) =>
            PvpBuildCatalog.Groups.First(group => group.Realm == realm).BuildIds.Take(7).Select(id => new PvpLineupPlace(id, "Somebody", "3L2")).ToList();

        [Test]
        public void ABuildIsCalledByItsClassAndWhatItTrained()
        {
            Assert.That(PvpLineupWindow.Label("cleric-enhance"), Is.EqualTo("Cleric Enhancement"));
            Assert.That(PvpLineupWindow.Label("hero"), Is.EqualTo("Hero Large Weapons"));
            Assert.That(PvpLineupWindow.Label("sorcerer-mind"), Is.EqualTo("Sorcerer Mind"));
            Assert.That(PvpLineupWindow.Label("animist-creeping"), Is.EqualTo("Animist Creeping"));
            // Two builds of a class that begin with the same line are told apart by the next.
            Assert.That(PvpLineupWindow.Label("bard"), Is.EqualTo("Bard Music Nurture"));
            Assert.That(PvpLineupWindow.Label("bard-battle"), Is.EqualTo("Bard Music Blades"));
            Assert.That(PvpLineupWindow.Label("thane-axe"), Is.EqualTo("Thane Stormcalling Axe"));
            Assert.That(PvpLineupWindow.Label("thane-storm"), Is.EqualTo("Thane Stormcalling Sword"));
            // A retired build goes by its successor's name, and what is no build by itself.
            Assert.That(PvpLineupWindow.Label("enchanter-mana"), Is.EqualTo("Enchanter Light"));
            Assert.That(PvpLineupWindow.Label("nothing"), Is.EqualTo("nothing"));
        }

        [TestCase(eRealm.Albion)]
        [TestCase(eRealm.Midgard)]
        [TestCase(eRealm.Hibernia)]
        public void EveryBuildHasANameOfItsOwnThatAClickFinds(eRealm realm)
        {
            List<PvpBuild> builds = PvpPlayerReady.BuildsFor(realm).ToList();
            List<string> labels = builds.Select(PvpLineupWindow.Label).ToList();
            Assert.That(labels, Is.Unique);
            // The client makes a word in brackets a click: letters, digits and spaces only.
            Assert.That(labels.Where(label => label.Any(letter => !char.IsLetterOrDigit(letter) && letter != ' ')), Is.Empty);
            foreach (PvpBuild build in builds)
            {
                Assert.That(PvpLineupWindow.Find(realm, PvpLineupWindow.Label(build)), Is.SameAs(build));
                Assert.That(PvpLineupWindow.Find(realm, build.Id), Is.SameAs(build), "its id typed in a whisper");
            }
            // No label is a word of the window, a group's name or a place.
            Assert.That(labels, Has.None.EqualTo(PvpLineupWindow.MainWord).And.None.EqualTo(PvpLineupWindow.MineWord).And.None.EqualTo(PvpLineupWindow.CancelWord));
            Assert.That(labels.Where(label => PvpLineupWindow.PlaceOf(label) > 0 || PvpBuildCatalog.FindGroup(label) != null), Is.Empty);
            Assert.That(PvpLineupWindow.Find(realm, "Main"), Is.Null);
            Assert.That(PvpLineupWindow.Find(realm == eRealm.Albion ? eRealm.Midgard : eRealm.Albion, labels[0]), Is.Null, "another realm's build");
        }

        [Test]
        public void AClickOnACompanionNamesItsPlace()
        {
            Assert.That(PvpLineupWindow.PlaceOf("3 Bard Music Nurture"), Is.EqualTo(3));
            Assert.That(PvpLineupWindow.PlaceOf("#7 hero"), Is.EqualTo(7));
            Assert.That(PvpLineupWindow.PlaceOf("8 Hero"), Is.EqualTo(0));
            Assert.That(PvpLineupWindow.PlaceOf("0 Hero"), Is.EqualTo(0));
            Assert.That(PvpLineupWindow.PlaceOf("Hero Blades"), Is.EqualTo(0));
            Assert.That(PvpLineupWindow.PlaceOf(null), Is.EqualTo(0));
        }

        [Test]
        public void TheSevenAreAListWithNamesAndRanks()
        {
            List<PvpLineupPlace> seven = SevenOf(eRealm.Hibernia);
            seven[6] = new PvpLineupPlace("valewalker-scythe");
            string own = PvpBuildCatalog.Groups.First(group => group.Realm == eRealm.Hibernia).BuildIds[7];
            string text = PvpLineupWindow.Text(new PvpLineupView(eRealm.Hibernia, own, "Hero", seven, 0,
                [("Main", false), ("hib-2bard", false), ("My own", true)],
                [new PvpLineupPlace("champion", "Dara", "2L1")], "Kept at each click."));
            Assert.That(text, Does.Contain($"You: {PvpLineupWindow.Label(own)}"));
            Assert.That(text, Does.Contain($"[1 {PvpLineupWindow.Label(seven[0].Build)}]   Somebody, 3L2"));
            Assert.That(text, Does.Contain("[7 Valewalker Scythe]   new"));
            Assert.That(text, Does.Contain("[Main]   [hib-2bard]   <My own>"));
            Assert.That(text, Does.Contain("Not out with you: Dara (Champion Valor Large Weapons, 2L1)."));
            Assert.That(text, Does.Contain("With you:").And.Contain("Kept at each click."));
            Assert.That(text, Does.Not.Contain("druid-nurture"), "no build goes by its id");
            // Opened from the setup window it has the word that goes back there.
            Assert.That(PvpLineupWindow.Text(new PvpLineupView(eRealm.Hibernia, own, "Hero", seven, Leave: "Done")), Does.EndWith("[Done]"));
        }

        [Test]
        public void AnOpenPlaceOffersTheRealmsBuildsByWhatTheyDo()
        {
            List<PvpLineupPlace> seven = SevenOf(eRealm.Albion);
            int cleric = seven.FindIndex(place => place.Build == "cleric-enhance");
            string text = PvpLineupWindow.Text(new PvpLineupView(eRealm.Albion, "paladin", "Paladin", seven, cleric + 1));
            Assert.That(text, Does.StartWith($"Place {cleric + 1} is Somebody, a Cleric Enhancement (3L2). Give the place to:"));
            string[] rows = text.Split('\n');
            string healers = rows.Single(row => row.StartsWith("Healers:"));
            Assert.That(healers, Does.Contain("<Cleric Enhancement>").And.Contain("[Cleric Rejuvenation]").And.Contain("[Friar Rejuvenation]"));
            Assert.That(healers, Does.Not.Contain("Friar Staff"), "the Friar with 50 Staff fights");
            Assert.That(rows.Single(row => row.StartsWith("Speed:")), Does.Contain("Minstrel"));
            Assert.That(rows.Single(row => row.StartsWith("Fighters:")), Does.Contain("[Friar Staff]").And.Contain("[Paladin Chants Shields]").And.Contain("[Reaver Flexible]"));
            Assert.That(rows.Single(row => row.StartsWith("Casters:")), Does.Contain("[Sorcerer Mind]").And.Contain("[Necromancer Painworking]"));
            Assert.That(text, Does.EndWith("[Cancel]"));
            // Every build of the realm is offered once, and no buffbot.
            foreach (PvpBuild build in PvpPlayerReady.BuildsFor(eRealm.Albion))
                Assert.That(text.Split(PvpLineupWindow.Label(build) + "]").Length + text.Split(PvpLineupWindow.Label(build) + ">").Length, Is.EqualTo(3), build.Id);
        }

        [Test]
        public void TheWindowSaysWhatTheGroupLacks()
        {
            string[] main = PvpBuildCatalog.Groups.First(group => group.Realm == eRealm.Midgard).BuildIds.ToArray();
            string whole = PvpLineupWindow.Summary(eRealm.Midgard, main);
            Assert.That(whole, Does.StartWith("With you: 3 healers, ").And.Contain("speed from your Skald").And.Not.Contain("Nobody"));
            string noHealer = PvpLineupWindow.Summary(eRealm.Midgard, main.Select(id => PvpLineupWindow.PartOf(PvpBuildCatalog.Find(id)) == 0 ? "berserker" : id));
            Assert.That(noHealer, Does.Contain("0 healers").And.Contain("Nobody heals: a Healer, a Shaman would."));
            string noSpeed = PvpLineupWindow.Summary(eRealm.Midgard, main.Select(id => id == "skald" ? "warrior" : id));
            Assert.That(noSpeed, Does.Contain("Nobody has the speed song: a Skald would."));
            // The player's class with no build of its own (an archer) is left out of the count.
            Assert.That(PvpLineupWindow.Summary(eRealm.Midgard, main.Take(7).Append(null)), Does.StartWith("With you:"));
        }

        // The client's packets stop at 2048 bytes and the server discards a longer one (UT_PvpPlaySetup.TheWidestWindowFitsInOnePacket).
        [TestCase(eRealm.Albion)]
        [TestCase(eRealm.Midgard)]
        [TestCase(eRealm.Hibernia)]
        public void TheWidestWindowFitsInOnePacket(eRealm realm)
        {
            // The seven with the longest names, each with a long name of its own, a full bench, every group and the longest note.
            List<PvpBuild> longest = PvpPlayerReady.BuildsFor(realm).OrderByDescending(build => PvpLineupWindow.Label(build).Length).ToList();
            List<PvpLineupPlace> seven = longest.Take(7).Select(build => new PvpLineupPlace(build.Id, "Abcdefghijklmnopqrst", "12L9")).ToList();
            List<PvpLineupPlace> bench = longest.Take(12).Select(build => new PvpLineupPlace(build.Id, "Abcdefghijklmnopqrst", "12L9")).ToList();
            var groups = PvpBuildCatalog.Variants.Where(group => group.Realm == realm).Select(group => (group.Id, false)).Prepend(("Main", true)).Append(("My own", false)).ToList();
            string note = "Your evening is out with another group. [Bring them in] changes it now, out of a fight; otherwise your next evening begins with this one.";
            int list = System.Text.Encoding.UTF8.GetByteCount(PvpLineupWindow.Text(new PvpLineupView(realm, longest[0].Id, "Hero", seven, 0, groups, bench, note, "Done")));
            int place = System.Text.Encoding.UTF8.GetByteCount(PvpLineupWindow.Text(new PvpLineupView(realm, longest[0].Id, "Hero", seven, 1, groups, bench, note, "Done")));
            Assert.That(new[] { list, place }, Has.All.LessThanOrEqualTo(Pvp8v8Setup.MaxWindowBytes), $"{realm}: {list} bytes the list, {place} a place open");
        }

        [Test]
        public void AGroupIsChangedOnlyOutOfAFight()
        {
            Assert.That(PvpRoam.CannotChangeGroup(false, true, false), Does.Contain("not out on an evening"));
            Assert.That(PvpRoam.CannotChangeGroup(true, true, true), Does.Contain("Not in a fight"));
            Assert.That(PvpRoam.CannotChangeGroup(true, false, false), Does.Contain("Not in a fight"));
            Assert.That(PvpRoam.CannotChangeGroup(true, true, false), Is.Null);
        }
    }
}
