using System.Collections.Generic;
using System.Linq;
using DOL.GS;
using DOL.GS.Commands;
using NUnit.Framework;

namespace DOL.Tests.Unit.Gameserver
{
    /// <summary>
    /// The window of a player's seven companions. The owner, 2026-12-05, of the one before: "I want to rework that
    /// /8v8 guild lineup, I do not find it easy to use nor clear"; and of the second, which opened the builds on a page
    /// of their own: "It works fine, but I am not sure if I like it", asking for the group and the bench in one window.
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
            Assert.That(labels, Has.None.EqualTo(PvpLineupWindow.MainWord).And.None.EqualTo(PvpLineupWindow.MineWord).And.None.EqualTo(PvpLineupWindow.BringWord));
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
        public void TheGroupIsAListWithNamesAndRanksAboveTheBench()
        {
            List<PvpLineupPlace> seven = SevenOf(eRealm.Hibernia);
            seven[6] = new PvpLineupPlace("valewalker-scythe");
            string own = PvpBuildCatalog.Groups.First(group => group.Realm == eRealm.Hibernia).BuildIds[7];
            string text = PvpLineupWindow.Text(new PvpLineupView(eRealm.Hibernia, own, "Hero", seven, 0,
                [("Main", false), ("hib-2bard", false), ("My own", true)],
                [new PvpLineupPlace("champion", "Dara", "2L1")], "Kept at each click."));
            Assert.That(text, Does.StartWith("YOUR GROUP\n"));
            Assert.That(text, Does.Contain($"You: {PvpLineupWindow.Label(own)}"));
            Assert.That(text, Does.Contain($"[1 {PvpLineupWindow.Label(seven[0].Build)}]   Somebody, 3L2"));
            Assert.That(text, Does.Contain("[7 Valewalker Scythe]   new"));
            Assert.That(text, Does.Contain("[Main]   [hib-2bard]   <My own>"));
            Assert.That(text, Does.Contain("With you:").And.Contain("Kept at each click."));
            Assert.That(text, Does.Not.Contain("druid-nurture"), "no build goes by its id");
            // The bench is under the group, and says who the roster keeps of a build.
            Assert.That(text.IndexOf("THE BENCH"), Is.GreaterThan(text.IndexOf("[7 Valewalker Scythe]")));
            Assert.That(text, Does.Contain("[Champion Valor Large Weapons] (Dara 2L1)"));
            Assert.That(text, Does.Contain("Click one in your group and one on the bench, in either order"));
            // Opened from the setup window it has the word that goes back there.
            Assert.That(PvpLineupWindow.Text(new PvpLineupView(eRealm.Hibernia, own, "Hero", seven, Leave: "Done")), Does.EndWith("[Done]"));
        }

        [Test]
        public void TheBenchOffersTheRealmsBuildsByWhatTheyDo()
        {
            List<PvpLineupPlace> seven = SevenOf(eRealm.Albion);
            string text = PvpLineupWindow.Text(new PvpLineupView(eRealm.Albion, "paladin", "Paladin", seven));
            string[] rows = text.Split('\n');
            string healers = rows.Single(row => row.StartsWith("Healers:"));
            Assert.That(healers, Does.Contain("[Cleric Enhancement]").And.Contain("[Cleric Rejuvenation]").And.Contain("[Friar Rejuvenation]"));
            Assert.That(healers, Does.Not.Contain("Friar Staff"), "the Friar with 50 Staff fights");
            Assert.That(rows.Single(row => row.StartsWith("Speed:")), Does.Contain("Minstrel"));
            Assert.That(rows.Single(row => row.StartsWith("Fighters:")), Does.Contain("[Friar Staff]").And.Contain("[Paladin Chants Shields]").And.Contain("[Reaver Flexible]"));
            Assert.That(rows.Single(row => row.StartsWith("Casters:")), Does.Contain("[Sorcerer Mind]").And.Contain("[Necromancer Painworking]"));
            // Every build of the realm is on the bench once, one that is in the group too (a second of it can be taken), and no buffbot.
            string bench = text[text.IndexOf("THE BENCH")..];
            foreach (PvpBuild build in PvpPlayerReady.BuildsFor(eRealm.Albion))
                Assert.That(bench.Split($"[{PvpLineupWindow.Label(build)}]").Length, Is.EqualTo(2), build.Id);
        }

        [Test]
        public void WhatIsPickedIsShownAndSaid()
        {
            List<PvpLineupPlace> seven = SevenOf(eRealm.Albion);
            int cleric = seven.FindIndex(place => place.Build == "cleric-enhance");
            string place = PvpLineupWindow.Text(new PvpLineupView(eRealm.Albion, "paladin", "Paladin", seven, cleric + 1));
            Assert.That(place, Does.Contain($"<{cleric + 1} Cleric Enhancement>   Somebody, 3L2"));
            Assert.That(place, Does.Contain($"Place {cleric + 1} is picked: click who takes it on the bench."));
            Assert.That(place, Does.Contain("[Cleric Enhancement]"), "on the bench it is still a click");
            string build = PvpLineupWindow.Text(new PvpLineupView(eRealm.Albion, "paladin", "Paladin", seven, Picked: "friar-staff"));
            Assert.That(build, Does.Contain("<Friar Staff>").And.Contain("Friar Staff is picked: click the place it takes in your group."));
            Assert.That(build, Does.Contain($"[{cleric + 1} Cleric Enhancement]"));
        }

        [Test]
        public void ACompanionAndABuildOfTheBenchClickedInEitherOrderMakeTheChange()
        {
            const eRealm realm = eRealm.Hibernia;
            // The companion first.
            PvpLineupClick click = PvpLineupWindow.Click(realm, 0, null, "3 Bard Music Nurture");
            Assert.That(click, Is.EqualTo(new PvpLineupClick(Slot: 3)));
            Assert.That(PvpLineupWindow.Click(realm, 3, null, "Valewalker Scythe"), Is.EqualTo(new PvpLineupClick(Place: 3, Build: "valewalker-scythe")));
            // The build of the bench first.
            click = PvpLineupWindow.Click(realm, 0, null, "Valewalker Scythe");
            Assert.That(click, Is.EqualTo(new PvpLineupClick(Picked: "valewalker-scythe")));
            Assert.That(PvpLineupWindow.Click(realm, 0, click.Picked, "3 Bard Music Nurture"), Is.EqualTo(new PvpLineupClick(Place: 3, Build: "valewalker-scythe")));
            // Another of the same part moves the pick; what is picked, clicked again, is let go; so it is by any other word.
            Assert.That(PvpLineupWindow.Click(realm, 3, null, "5 Hero Large Weapons"), Is.EqualTo(new PvpLineupClick(Slot: 5)));
            Assert.That(PvpLineupWindow.Click(realm, 0, "valewalker-scythe", "Bard Music Blades"), Is.EqualTo(new PvpLineupClick(Picked: "bard-battle")));
            Assert.That(PvpLineupWindow.Click(realm, 3, null, "3 Bard Music Nurture"), Is.EqualTo(new PvpLineupClick()));
            Assert.That(PvpLineupWindow.Click(realm, 0, "valewalker-scythe", "Valewalker Scythe"), Is.EqualTo(new PvpLineupClick()));
            Assert.That(PvpLineupWindow.Click(realm, 3, null, "Main"), Is.EqualTo(new PvpLineupClick()));
            Assert.That(PvpLineupWindow.Click(realm, 0, "valewalker-scythe", "Done"), Is.EqualTo(new PvpLineupClick()));
            // Another realm's build is no click.
            Assert.That(PvpLineupWindow.Click(realm, 3, null, "Cleric Enhancement"), Is.EqualTo(new PvpLineupClick()));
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
            // The seven with the longest names, each with a long name of its own, somebody kept of every build, every group and the longest note.
            List<PvpBuild> longest = PvpPlayerReady.BuildsFor(realm).OrderByDescending(build => PvpLineupWindow.Label(build).Length).ToList();
            List<PvpLineupPlace> seven = longest.Take(7).Select(build => new PvpLineupPlace(build.Id, "Abcdefghijklmnopqrst", "12L9")).ToList();
            var groups = PvpBuildCatalog.Variants.Where(group => group.Realm == realm).Select(group => (group.Id, false)).Prepend(("Main", true)).Append(("My own", false)).ToList();
            string note = "Your evening is out with another group. [Bring them in] changes it now, out of a fight; otherwise your next evening begins with this one.";
            var sizes = new List<string>();
            foreach (string name in new[] { "Abcdefghijklmnopqrst", "Abcdefgh", null })
            {
                List<PvpLineupPlace> bench = name == null ? [] : longest.Select(build => new PvpLineupPlace(build.Id, name, "12L9")).ToList();
                foreach ((int slot, string picked) in new[] { (0, (string)null), (7, null), (0, longest[0].Id) })
                {
                    string text = PvpLineupWindow.Text(new PvpLineupView(realm, longest[0].Id, "Hero", seven, slot, groups, bench, note, "Done", picked));
                    sizes.Add($"{System.Text.Encoding.UTF8.GetByteCount(text)}");
                    Assert.That(System.Text.Encoding.UTF8.GetByteCount(text), Is.LessThanOrEqualTo(Pvp8v8Setup.MaxWindowBytes), $"{realm}, {name}, {slot}, {picked}");
                    // Whatever the bench leaves out of its companions, every build is on it.
                    Assert.That(longest.Where(build => !text.Contains($"[{PvpLineupWindow.Label(build)}]") && !text.Contains($"<{PvpLineupWindow.Label(build)}>")), Is.Empty);
                }
            }
            TestContext.Out.WriteLine($"{realm}: {string.Join(", ", sizes)} bytes");
        }

        [Test]
        public void TheBenchSaysLessOfItsCompanionsBeforeTheWindowIsTooLong()
        {
            List<PvpBuild> builds = PvpPlayerReady.BuildsFor(eRealm.Midgard).ToList();
            List<PvpLineupPlace> seven = builds.Take(7).Select(build => new PvpLineupPlace(build.Id, "Somebody", "3L2")).ToList();
            List<PvpLineupPlace> Bench(string name) => builds.Select(build => new PvpLineupPlace(build.Id, name, "4L4")).ToList();
            Assert.That(PvpLineupWindow.Text(new PvpLineupView(eRealm.Midgard, null, "Hunter", seven, Bench: Bench("Ab").Take(2).ToList())), Does.Contain("(Ab 4L4)"));
            string crowded = PvpLineupWindow.Text(new PvpLineupView(eRealm.Midgard, null, "Hunter", seven, Bench: Bench("Abcdefghijklmnopqrstuvwxyzabcdefghijklmnopqrstuvwxyz")));
            Assert.That(crowded, Does.Not.Contain("Abcdefgh").And.Contain("(4L4)"));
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
