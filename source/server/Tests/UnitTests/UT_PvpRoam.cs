using System.Collections.Generic;
using System.Linq;
using DOL.GS;
using NUnit.Framework;

namespace DOL.UnitTests
{
    /// <summary>The roam: the owner's answers of 2026-11-20 (docs/PVP-8V8-ROADMAP.md, M9.7).</summary>
    [TestFixture]
    public class UT_PvpRoam
    {
        [Test]
        public void EachRealmStartsWhereTheOwnerSaid()
        {
            // "Albion would spawn (and release) at their principal keep. Same for midgard."
            Assert.That(PvpRoam.EmainStarts.Select(start => start.Realm), Is.EquivalentTo(new[] { eRealm.Albion, eRealm.Midgard, eRealm.Hibernia }));
            // In front of the outer gate: a bot does not open a keep door, and the keeps' middles are behind two.
            (int X, int Y) albion = PvpRoam.EmainStarts.Single(start => start.Realm == eRealm.Albion).Point;
            (int X, int Y) midgard = PvpRoam.EmainStarts.Single(start => start.Realm == eRealm.Midgard).Point;
            Assert.That(System.Math.Sqrt(System.Math.Pow(albion.X - 475844, 2) + System.Math.Pow(albion.Y - 343696, 2)), Is.InRange(1_500, 3_500), "the Albion Portal Keep");
            Assert.That(System.Math.Sqrt(System.Math.Pow(midgard.X - 474129, 2) + System.Math.Pow(midgard.Y - 295207, 2)), Is.InRange(1_500, 3_500), "the Midgard Portal Keep");
            // First "on the hill near the tower in front of Albion Main Gate" (the owner's /loc, 440776,337761), 6,600 units
            // from the south end of the middle; then, 2026-11-21: "hibernia could start at Dun Crauchon to balance the
            // starting location". In front of the keep, as the two others are in front of theirs.
            PvpRoamStart hibernia = PvpRoam.EmainStarts.Single(start => start.Realm == eRealm.Hibernia);
            Assert.That(System.Math.Sqrt(System.Math.Pow(hibernia.Point.X - 425877, 2) + System.Math.Pow(hibernia.Point.Y - 318720, 2)), Is.InRange(1_500, 3_500), "Dun Crauchon");
            // Its two teams go opposite ways, each first to the west side, which lies before its keep.
            Assert.That(hibernia.RouteOf(1).First(), Is.EqualTo(PvpRoam.WestSouth));
            Assert.That(hibernia.RouteOf(2).First(), Is.EqualTo(PvpRoam.WestNorth));
            // Albion and Midgard first walk to their own end of the road: never a far goal across the mountains.
            Assert.That(PvpRoam.EmainStarts.Single(start => start.Realm == eRealm.Albion).Route.First(), Is.EqualTo(PvpRoam.South));
            Assert.That(PvpRoam.EmainStarts.Single(start => start.Realm == eRealm.Midgard).Route.First(), Is.EqualTo(PvpRoam.North));
            // Six points, and a realm's two teams go round them different ways (2026-11-22: with two points all six stood at one).
            var six = new[] { PvpRoam.North, PvpRoam.South, PvpRoam.Middle, PvpRoam.WestNorth, PvpRoam.WestMiddle, PvpRoam.WestSouth };
            foreach (PvpRoamStart start in PvpRoam.EmainStarts)
            {
                Assert.That(start.RouteOf(1), Is.EquivalentTo(six), start.Realm.ToString());
                Assert.That(start.RouteOf(2), Is.EquivalentTo(six), start.Realm.ToString());
                Assert.That(start.RouteOf(2)[1], Is.Not.EqualTo(start.RouteOf(1)[1]), "the second team turns the other way");
            }
        }

        [Test]
        public void TheSecondTeamOfALineUpHasItsOwnNameAndSoItsOwnRoster()
        {
            // "I guess if we add teams, we'd need to make sure to persist all the bot / companions and their rps."
            Assert.That(PvpRoam.TeamName("mid-main", 1), Is.EqualTo("mid-main"));
            Assert.That(PvpRoam.TeamName("mid-main", 2), Is.EqualTo("mid-main#2"));
            Assert.That(PvpRealmPoints.EnemyRoster("abc", PvpRoam.TeamName("mid-main", 2)), Is.Not.EqualTo(PvpRealmPoints.EnemyRoster("abc", PvpRoam.TeamName("mid-main", 1))));
        }

        [Test]
        public void AWipedTeamStandsUpAtItsStartOnceTheEnemyHasLeftIt()
        {
            // "We revive at our start point."
            var real = new PvpRealWeights();
            Assert.That(PvpRealWeights.StandsUp(10, false, real), Is.False, "not at once");
            Assert.That(PvpRealWeights.StandsUp(30, false, real), Is.True);
            Assert.That(PvpRealWeights.StandsUp(60, true, real), Is.False, "not under the enemy's feet");
            Assert.That(PvpRealWeights.StandsUp(120, true, real), Is.True, "but it is not kept down for ever");
            // "I used /release and respawn at correct location... The whole team did not release": it does not wait out the thirty seconds.
            Assert.That(PvpRealWeights.StandsUp(10, false, real, playerIsBack: true), Is.True);
            Assert.That(PvpRealWeights.StandsUp(10, true, real, playerIsBack: true), Is.False, "still not under an enemy's feet");
        }

        [Test]
        public void ATeamAtItsOwnStartIsLeftAloneUnlessTheFightIsAlreadyOn()
        {
            var real = new PvpRealWeights();
            Assert.That(PvpRealWeights.LeftAtItsStart(1_000, false, false, real), Is.True, "nobody camps a start");
            Assert.That(PvpRealWeights.LeftAtItsStart(1_000, true, false, real), Is.False, "a fight that came there goes on");
            Assert.That(PvpRealWeights.LeftAtItsStart(1_000, false, true, real), Is.False, "attacked from there, it answers");
            Assert.That(PvpRealWeights.LeftAtItsStart(6_000, false, false, real), Is.False, "out in the open it is fair game");
            Assert.That(PvpRealWeights.LeftAtItsStart(1_000, false, false, new PvpRealWeights { StartIsSafeWithin = 0 }), Is.False, "off");
        }

        [Test]
        public void ATeamAddsOnAFightOneTimeInTen()
        {
            // "It could be random, like 30% would add 70% won't add or so."
            var real = new PvpRealWeights();
            // And after a roam of 48 minutes: "I feel like 30% add 70% run by is too high... it always ends up like a huge brawl".
            // And the number the owner then gave: "maybe 15% add 85% run by".
            Assert.That(real.AddChancePercent, Is.EqualTo(15));
            Assert.That(Enumerable.Range(0, 100).Count(roll => PvpRoam.Joins(real.AddChancePercent, roll)), Is.EqualTo(15));
            Assert.That(PvpRoam.Joins(0, 0), Is.False, "never");
            Assert.That(PvpRoam.Joins(100, 99), Is.True, "always");
        }

        [Test]
        public void ThePlayersGroupPassesByWhatThePlayerDoesNotTakeOn()
        {
            // "When /8v8 roam, group should not spread / bard play endurance if we do not engage."
            Assert.That(PvpRoam.PlayerTakesItOn(false, false, false), Is.False, "an enemy team in sight is passed by");
            Assert.That(PvpRoam.PlayerTakesItOn(false, false, true), Is.True, "the player picks one of them as a target");
            Assert.That(PvpRoam.PlayerTakesItOn(false, true, false), Is.True, "they come for the group");
            Assert.That(PvpRoam.PlayerTakesItOn(true, false, false), Is.True, "the fight is on, whatever the player has targeted since");
        }

        [Test]
        public void AnEightVersusEightBardNeverPutsItsDrumAwayToFight()
        {
            // The owner, 2026-11-21: "we had no endurance up during the fight... bard was not dead".
            Assert.That(DOL.AI.Brain.BotBrain.PlaysThroughTheFight(true, eCharacterClass.Bard), Is.True);
            Assert.That(DOL.AI.Brain.BotBrain.PlaysThroughTheFight(false, eCharacterClass.Bard), Is.False, "a gamebot or a companion Bard fights as before");
            Assert.That(DOL.AI.Brain.BotBrain.PlaysThroughTheFight(true, eCharacterClass.Skald), Is.False, "a Skald and a Minstrel are fighters");
            Assert.That(DOL.AI.Brain.BotBrain.PlaysThroughTheFight(true, eCharacterClass.Eldritch), Is.False);
        }

        [Test]
        public void StandingByAFightIsNotBeingInIt()
        {
            // "I think I am also gaining rps for just being close to the fight."
            Assert.That(PvpRoam.IsAt(true, true, true), Is.True, "in combat and aimed at one of theirs");
            Assert.That(PvpRoam.IsAt(true, true, false), Is.False, "in combat with somebody else");
            Assert.That(PvpRoam.IsAt(true, false, true), Is.False, "a target looked at is not a blow");
            Assert.That(PvpRoam.IsAt(false, true, true), Is.False);
        }

        [Test]
        public void ATeamInAFightLetsAnybodyElseWalkBy()
        {
            // "Let say mids are fighting alb and I walk by. Neither mids or albs will try to attack my group."
            Assert.That(PvpRoam.TooBusyFor(1, false, false), Is.True, "in a fight, and the group walking by does nothing");
            Assert.That(PvpRoam.TooBusyFor(1, false, true), Is.False, "\"Only if I decide to add on their fight, they will need to react.\"");
            Assert.That(PvpRoam.TooBusyFor(1, true, false), Is.False, "the one it is fighting");
            Assert.That(PvpRoam.TooBusyFor(0, false, false), Is.False, "a team on its own takes on whom it meets");
            // A group that comes for its fight is seen before it lands.
            Assert.That(PvpRoam.SeesItComing(1, false, true, true), Is.True);
            Assert.That(PvpRoam.SeesItComing(1, false, false, true), Is.False, "a group that walks by, or has left them to it");
            Assert.That(PvpRoam.SeesItComing(1, false, true, false), Is.False, "too far off, or behind a hill");
            Assert.That(PvpRoam.SeesItComing(0, false, true, true), Is.False, "it is in no fight: whom it meets it meets");
            Assert.That(PvpRoam.SeesItComing(1, true, true, true), Is.False, "the one it is fighting already");
        }

        [Test]
        public void MonstersGoAndGuardsAndMerchantsStay()
        {
            // "Could you remove all monsters from Emain Macha? useless for our tests."
            Assert.That(PvpArena.IsMonster(false, false, false, false, false), Is.True, "a monster: of no realm and not peaceful");
            Assert.That(PvpArena.IsMonster(true, false, false, false, false), Is.False, "a bot");
            Assert.That(PvpArena.IsMonster(false, true, false, false, false), Is.False, "a keep's guard");
            Assert.That(PvpArena.IsMonster(false, false, true, false, false), Is.False, "somebody's pet");
            Assert.That(PvpArena.IsMonster(false, false, false, true, false), Is.False, "a merchant, a teleporter or a hastener of a realm");
            Assert.That(PvpArena.IsMonster(false, false, false, false, true), Is.False, "a peaceful one");
            Assert.That(new PvpWeights().ClearMonsters, Is.True);
        }

        [Test]
        public void ATeamGoesOffItsRoadToRest()
        {
            // "it would be nice a team decides to go hide somewhere off, or out of the route the teams make to meet each other and rest"
            var places = PvpRoam.HidePlaces((1_000, 1_000), (1_000, 9_000), new[] { 7_500, 5_500 }, true);
            Assert.That(places, Has.Count.EqualTo(4));
            // Walking south (y grows): straight off the road is east and west, the farther place first.
            Assert.That(places.Select(place => place.Y).Distinct().Single(), Is.EqualTo(1_000));
            Assert.That(places.Select(place => System.Math.Abs(place.X - 1_000)), Is.EqualTo(new[] { 7_500, 7_500, 5_500, 5_500 }));
            Assert.That(places[0].X, Is.Not.EqualTo(places[1].X), "one to each side");
            Assert.That(PvpRoam.HidePlaces((0, 0), (0, 0), new[] { 7_500 }, true), Is.Empty, "nowhere to go: no side");
            Assert.That(new PvpRealWeights().RestsOffTheRoadBy.Min(), Is.GreaterThan(5_000), "beyond where a passing group forms up");
        }

        [Test]
        public void TheStatusSaysWhatATeamIsDoing()
        {
            // "It could be just: fighting - resting - respawn (before they leave the keep)"
            string[] nobody = [];
            Assert.That(PvpRoam.Doing("Buffing", false, false, false, false, nobody, 20, 0), Is.EqualTo("at its start, buffing (leaves in 20 s)"));
            Assert.That(PvpRoam.Doing("Fighting", false, false, false, false, new[] { "mid-main", "alb-main#2" }, 0, 0), Is.EqualTo("fighting mid-main and alb-main#2"));
            Assert.That(PvpRoam.Doing("Roaming", false, false, true, false, nobody, 0, 0), Is.EqualTo("resting"));
            Assert.That(PvpRoam.Doing("Roaming", false, true, false, false, nobody, 0, 0), Is.EqualTo("walking off its road to rest"));
            Assert.That(PvpRoam.Doing("Roaming", true, false, false, false, nobody, 0, 0), Is.EqualTo("waiting by a fight"));
            Assert.That(PvpRoam.Doing("Roaming", false, false, false, true, nobody, 0, 0), Is.EqualTo("raising its dead"));
            Assert.That(PvpRoam.Doing("Roaming", false, false, false, false, nobody, 0, 0), Is.EqualTo("roaming"));
            Assert.That(PvpRoam.Doing("Down", false, false, false, false, nobody, 0, 12), Is.EqualTo("wiped, stands up at its start in 12 s"));
        }

        [Test]
        public void AHitFromTheFightNextDoorIsNotAnswered()
        {
            Assert.That(PvpRoam.IgnoresHit(true, true, true, false), Is.True, "somebody of the roam its group is not fighting");
            Assert.That(PvpRoam.IgnoresHit(true, true, true, true), Is.False, "one of its group's enemies");
            Assert.That(PvpRoam.IgnoresHit(true, true, false, false), Is.False, "a guard or anybody else is answered as ever");
            Assert.That(PvpRoam.IgnoresHit(false, true, true, false), Is.False, "no roam: a scrim or a session is as it was");
            Assert.That(PvpRoam.IgnoresHit(true, false, true, false), Is.False, "a team that has not looked round yet defends itself");
        }

        [Test]
        public void EightDoNotWalkIntoSixteen()
        {
            Assert.That(PvpRoam.AvoidsTwo(true, false, false, false), Is.True, "a team with its realm-mate beside it is not started on by one team");
            Assert.That(PvpRoam.AvoidsTwo(true, true, false, false), Is.False, "two against two is a fight");
            Assert.That(PvpRoam.AvoidsTwo(true, false, false, true), Is.False, "they come for it: it answers");
            Assert.That(PvpRoam.AvoidsTwo(true, false, true, false), Is.False, "a fight that is on goes on");
            Assert.That(PvpRoam.AvoidsTwo(false, false, false, false), Is.False, "one against one");
        }

        [Test]
        public void ALullIsNotTheEndOfAFight()
        {
            Assert.That(PvpRoam.FightIsOver(3_000), Is.False, "the player between two targets: the Bard keeps its endurance song");
            Assert.That(PvpRoam.FightIsOver(12_000), Is.False);
            Assert.That(PvpRoam.FightIsOver(13_000), Is.True);
        }

        [Test]
        public void TheDrawIsForAnyFightThatIsOn()
        {
            Assert.That(PvpRoam.ComesOnAFight(true, false, false), Is.True, "its realm-mate's fight, or one between the two other realms");
            Assert.That(PvpRoam.ComesOnAFight(false, false, false), Is.False, "a team on its own is simply an enemy");
            Assert.That(PvpRoam.ComesOnAFight(true, true, false), Is.False, "they came into this team's fight");
            Assert.That(PvpRoam.ComesOnAFight(true, false, true), Is.False, "it is in that fight already");
        }

        [Test]
        public void AFightLeftAloneIsLeftAloneByBothSides()
        {
            Assert.That(PvpRoam.LeavesAlone(true, false, false, false), Is.True, "the team that drew it does not attack");
            Assert.That(PvpRoam.LeavesAlone(false, true, false, false), Is.True, "and the team it left to its fight does not turn on it");
            Assert.That(PvpRoam.LeavesAlone(true, false, true, false), Is.False, "attacked, it answers");
            Assert.That(PvpRoam.LeavesAlone(false, true, false, true), Is.False, "the player picks its own fights");
            Assert.That(PvpRoam.LeavesAlone(false, false, false, false), Is.False, "no draw, no truce");
        }

        [Test]
        public void ThidrankiIsASecondMapWhoseSixTeamsMeetTwoByTwo()
        {
            Assert.That(PvpRoam.MapFor("thid"), Is.SameAs(PvpRoam.Thidranki));
            Assert.That(PvpRoam.MapFor(" Thidranki "), Is.SameAs(PvpRoam.Thidranki));
            Assert.That(PvpRoam.MapFor("emain"), Is.SameAs(PvpRoam.Emain));
            Assert.That(PvpRoam.MapFor("hib-2bard"), Is.Null, "a group's name is no map");
            Assert.That(PvpRoam.MapFor(null), Is.Null);
            Assert.That(PvpRoam.Thidranki.Region, Is.EqualTo(252));
            Assert.That(PvpRoam.Emain.Region, Is.EqualTo(200));
            Assert.That(PvpRoam.Thidranki.Starts.Select(start => start.Realm), Is.EquivalentTo(new[] { eRealm.Albion, eRealm.Midgard, eRealm.Hibernia }));

            // A realm's two teams go round the three points opposite ways...
            foreach (PvpRoamStart start in PvpRoam.Thidranki.Starts)
            {
                Assert.That(start.RouteOf(2), Is.EqualTo(Enumerable.Reverse(start.RouteOf(1)).ToArray()), start.Realm.ToString());
                Assert.That(start.RouteOf(1), Is.EquivalentTo(new[] { PvpRoam.ThidHM, PvpRoam.ThidHA, PvpRoam.ThidMA }));
            }
            // ...so each point is the first of exactly two teams, of two realms.
            var first = PvpRoam.Thidranki.Starts.SelectMany(start => new[] { (start.Realm, Point: start.RouteOf(1)[0]), (start.Realm, Point: start.RouteOf(2)[0]) }).ToList();
            foreach ((int X, int Y) point in new[] { PvpRoam.ThidHM, PvpRoam.ThidHA, PvpRoam.ThidMA })
                Assert.That(first.Where(entry => entry.Point == point).Select(entry => entry.Realm).Distinct().Count(), Is.EqualTo(2), point.ToString());
            // No point within reach of the neutral keep's guards, and none at a start.
            foreach ((int X, int Y) point in new[] { PvpRoam.ThidHM, PvpRoam.ThidHA, PvpRoam.ThidMA })
            {
                Assert.That(System.Math.Sqrt(System.Math.Pow(point.X - 33089, 2) + System.Math.Pow(point.Y - 38271, 2)), Is.GreaterThan(8_000));
                foreach (PvpRoamStart start in PvpRoam.Thidranki.Starts)
                    Assert.That(System.Math.Sqrt(System.Math.Pow(point.X - start.Point.X, 2) + System.Math.Pow(point.Y - start.Point.Y, 2)), Is.GreaterThan(10_000));
            }
            // In Emain Macha too a realm's two teams take different ways.
            Assert.That(PvpRoam.Emain.StartOf(eRealm.Albion).RouteOf(2), Is.Not.EqualTo(PvpRoam.Emain.StartOf(eRealm.Albion).RouteOf(1)));
        }

        [Test]
        public void AfterAFightATeamRaisesItsDeadOrGoesBackToItsStart()
        {
            var real = new PvpRealWeights();
            Assert.That(PvpRealWeights.Reforms(true, 30, real), Is.False, "somebody can raise: it stays with its dead");
            Assert.That(PvpRealWeights.Reforms(true, 90, real), Is.True, "but not for ever");
            Assert.That(PvpRealWeights.Reforms(false, 5, real), Is.False, "nobody can: a moment to be sure the fight is over");
            Assert.That(PvpRealWeights.Reforms(false, 20, real), Is.True, "then it goes back and forms up again");
        }

        [Test]
        public void AReleasedPlayersGroupStandsUpWhenItsCompanionsAreDown()
        {
            Assert.That(PvpRoam.IsWiped(0, false, false, false), Is.True, "a team of bots with nobody alive");
            Assert.That(PvpRoam.IsWiped(3, false, false, false), Is.False);
            Assert.That(PvpRoam.IsWiped(0, true, false, false), Is.True, "the player and the seven dead");
            Assert.That(PvpRoam.IsWiped(0, true, true, true), Is.True, "the player released to the start, the seven dead");
            Assert.That(PvpRoam.IsWiped(0, true, true, false), Is.False, "the player is the last one standing in the fight");
            Assert.That(PvpRoam.IsWiped(2, true, true, true), Is.False, "two companions still fight: the player waits for them");
            Assert.That(PvpRoam.ReleasePoint(null), Is.Null, "nobody in a roam releases as the game has it");
        }

        [Test]
        public void ATeamThatLeavesAFightAloneWaitsItOutWhereItIs()
        {
            Assert.That(PvpRoam.WaitsOutAFight(true, 0, false), Is.True, "it does not walk through the fight it left alone");
            Assert.That(PvpRoam.WaitsOutAFight(true, 8, false), Is.False, "another enemy team has come for it");
            Assert.That(PvpRoam.WaitsOutAFight(false, 0, false), Is.False, "nothing near: it walks its route");
            Assert.That(PvpRoam.WaitsOutAFight(true, 0, true), Is.False, "the player goes where the player likes");
        }

        [Test]
        public void AGroupThatWalksBehindAnotherDoesNotFollowItIntoAFightItLeftAlone()
        {
            // The owner, 2026-12-07, of a group that stays near others and was in its host's fight where nobody adds:
            // "That 2 groups thing, sounds like a bug."
            Assert.That(PvpRoam.WalksOnPastAFight(gaveUpWaiting: false, walksBehindAnother: true, thatOneIsInTheFight: false), Is.True,
                "the one it walks behind walks on past a fight: so does it");
            Assert.That(PvpRoam.WalksOnPastAFight(false, true, true), Is.False, "the one it walks behind is in that fight: it stands by it");
            Assert.That(PvpRoam.WalksOnPastAFight(true, true, true), Is.False, "for as long as it lasts");
            Assert.That(PvpRoam.WalksOnPastAFight(true, false, false), Is.True, "a group alone that has given up waiting goes on, as before");
            Assert.That(PvpRoam.WalksOnPastAFight(false, false, false), Is.False, "and waits until then, as before");
            // So it waits (WaitsOutAFight), where before a group with somebody to walk behind never did.
            Assert.That(PvpRoam.WaitsOutAFight(true, 0, PvpRoam.WalksOnPastAFight(false, true, true)), Is.True);
        }

        [Test]
        public void AGroupThatWaitsOutAFightStepsBackFromIt()
        {
            static double Away((int X, int Y) a, (double X, double Y) b) => System.Math.Sqrt(System.Math.Pow(a.X - b.X, 2) + System.Math.Pow(a.Y - b.Y, 2));
            // The owner, 2026-12-07: "Aren't group suppose to walk XXX units away from a fight, from one of the rules we appied ?"
            // Where its draw fell, 9,000 from the fight, it stands; and anywhere a road may pass a fight.
            Assert.That(PvpRoam.StandOffPlaces((9_000, 0), [(0, 0)], true), Is.Empty);
            Assert.That(PvpRoam.StandOffPlaces((PvpRoam.PassesAFightAt, 0), [(0, 0)], true), Is.Empty);
            Assert.That(PvpRoam.StandOffPlaces((2_000, 0), [], true), Is.Empty, "no fight left alone");
            // The 8v8 zone, 2026-12-07: a strong group stood 2,200 from the owner's group in its fight. It goes straight away from it first.
            (double X, double Y) fight = (434_129, 387_244);
            List<(int X, int Y)> places = PvpRoam.StandOffPlaces((436_138, 386_347), [fight], true);
            Assert.That(places, Has.Count.EqualTo(5));
            foreach ((int X, int Y) place in places)
                Assert.That(Away(place, fight), Is.EqualTo(PvpRoam.StandsOffAFightAt).Within(2));
            Assert.That(Away(places[0], (436_138, 386_347)), Is.EqualTo(PvpRoam.StandsOffAFightAt - Away((436_138, 386_347), fight)).Within(2), "on the line from the fight through it");
            Assert.That(places.Skip(1).Select(place => Away(place, (436_138, 386_347))), Is.All.GreaterThan(Away(places[0], (436_138, 386_347))), "then round to either side");
            Assert.That(PvpRoam.StandOffPlaces((436_138, 386_347), [fight], false)[1], Is.EqualTo(places[2]), "the other side first");
            // A group that walks behind another, 600 from its host in the fight (Collory, 2026-12-07): the same.
            Assert.That(Away(PvpRoam.StandOffPlaces((600, 0), [(0, 0)], true)[0], (0, 0)), Is.EqualTo(PvpRoam.StandsOffAFightAt).Within(2));
            Assert.That(PvpRoam.StandOffPlaces((0, 0), [(0, 0)], true), Is.Not.Empty, "in the middle of it: any way out");
            // Never to a place beside another fight it has left alone.
            (double X, double Y) second = (PvpRoam.StandsOffAFightAt, 0);
            List<(int X, int Y)> between = PvpRoam.StandOffPlaces((1_000, 0), [(0, 0), second], true);
            Assert.That(between, Is.Not.Empty);
            foreach ((int X, int Y) place in between)
                Assert.That(Away(place, second), Is.GreaterThanOrEqualTo(PvpRoam.PassesAFightAt));
            Assert.That(between, Has.None.EqualTo((PvpRoam.StandsOffAFightAt, 0)), "straight away from the first is the middle of the second");
            // The nearest fight is the one it steps back from.
            Assert.That(Away(PvpRoam.StandOffPlaces((1_000, 0), [(20_000, 0), (0, 0)], true)[0], (0, 0)), Is.EqualTo(PvpRoam.StandsOffAFightAt).Within(2));
        }

        [Test]
        public void ATeamDoesNotStandAtTheEndOfItsRoadForAGroupItDoesNotSee()
        {
            Assert.That(PvpRoam.GoesOnFromItsPoint(0, false, false), Is.True, "nobody about: it picks its next point");
            Assert.That(PvpRoam.GoesOnFromItsPoint(8, false, false), Is.True, "it has picked a group it does not see yet: it goes on, and does not stand");
            Assert.That(PvpRoam.GoesOnFromItsPoint(8, false, true), Is.False, "it sees them: it goes for them, not for a point");
            Assert.That(PvpRoam.GoesOnFromItsPoint(8, true, false), Is.False, "in a fight it does not walk off to its next point");
            Assert.That(PvpRoam.GoesOnFromItsPoint(0, true, false), Is.True);
        }

        [Test]
        public void ATeamThatStoodAsideJoinsWhenTheOtherSideAdds()
        {
            Assert.That(PvpRoam.EvensTheOdds(1), Is.False, "one against one is theirs to settle");
            Assert.That(PvpRoam.EvensTheOdds(2), Is.True, "two of one realm on its realm-mate: it joins after all");
            Assert.That(PvpRoam.EvensTheOdds(0), Is.False);
            Assert.That(PvpRoam.EvensTheOdds(2, true), Is.False, "its realm-mate jumped that fight itself: no help is owed");
        }

        [Test]
        public void ARealmsSecondTeamOfBotsFollowsItsFirstByHalfAMinute()
        {
            // The owner, 2026-11-21, of a gap of ninety seconds: "The 2nd hib team never left the spawn point".
            var real = new PvpRealWeights();
            Assert.That(PvpRealWeights.SetsOffAfterSeconds(0, real), Is.EqualTo(45), "a realm's first team of bots, the player's realm-mate among them");
            Assert.That(PvpRealWeights.SetsOffAfterSeconds(1, real), Is.EqualTo(75));
            // Albion's first needs some hundred seconds from its gate to the south end of the middle, 6,600 from Hibernia's hill.
            Assert.That(PvpRealWeights.SetsOffAfterSeconds(1, real), Is.LessThan(45 + 100));
        }
    }
}
