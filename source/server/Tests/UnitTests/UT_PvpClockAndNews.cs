using System.Linq;
using DOL.Database;
using DOL.GS;
using DOL.GS.PacketHandler;
using NUnit.Framework;

namespace DOL.UnitTests
{
    /// <summary>The owner's session of 2026-11-26 on Agramon (docs/PVP-8V8-ROADMAP.md, M13.37 to M13.39).</summary>
    [TestFixture]
    public class UT_PvpClockAndNews
    {
        private const double Tick = 1000.0 / 30;

        [Test]
        public void TheGamesClockMakesUpForATickThatRanLong()
        {
            // A tick on time: the clock goes on by what it took, and owes nothing.
            double owed = 0;
            Assert.That(GameLoopTickPacer.Advance(Tick, Tick, ref owed), Is.EqualTo(Tick).Within(0.001));
            Assert.That(owed, Is.EqualTo(0).Within(0.001));

            // The turn of an evening took 130 ms: two ticks' time now, the rest in the ticks after it, and then it is level.
            double clock = GameLoopTickPacer.Advance(130, Tick, ref owed);
            Assert.That(clock, Is.EqualTo(2 * Tick).Within(0.001), "no more than two ticks' time in one tick");
            double wall = 130;
            for (int tick = 0; tick < 5; tick++)
            {
                clock += GameLoopTickPacer.Advance(Tick, Tick, ref owed);
                wall += Tick;
            }
            Assert.That(clock, Is.EqualTo(wall).Within(0.001), "nothing of the long tick is lost");
            Assert.That(owed, Is.EqualTo(0).Within(0.001));

            // A server that stood for three seconds does not run at twice its speed for three seconds after it.
            GameLoopTickPacer.Advance(3_000, Tick, ref owed);
            Assert.That(owed, Is.EqualTo(GameLoopTickPacer.MostOwedMilliseconds));

            // A server that cannot keep its rate at all (every tick 50 ms) runs by the wall's clock, at fewer ticks.
            owed = 0;
            Assert.That(GameLoopTickPacer.Advance(50, Tick, ref owed), Is.EqualTo(50).Within(0.001));
            Assert.That(owed, Is.EqualTo(0).Within(0.001));
        }

        [Test]
        public void ABotLosesNoTimeAtAPointOfItsPath()
        {
            Assert.That(NpcMovementComponent.LateAtAPathPoint(18, Tick), Is.EqualTo(18));
            Assert.That(NpcMovementComponent.LateAtAPathPoint(0, Tick), Is.EqualTo(0));
            Assert.That(NpcMovementComponent.LateAtAPathPoint(-12, Tick), Is.EqualTo(0), "early: nothing to give back");
            Assert.That(NpcMovementComponent.LateAtAPathPoint(500, Tick), Is.EqualTo(66), "held for longer: it is not thrown forward");
        }

        [Test]
        public void ADeathIsReadByTheRealmsOfTheDeadAndOfTheKiller()
        {
            Assert.That(PvpDeathNews.Text("Arngenmund", "Jade", "Agramon"), Is.EqualTo("Arngenmund was just killed by Jade in Agramon."));
            Assert.That(PvpDeathNews.Text("Arngenmund", "Jade", null), Is.EqualTo("Arngenmund was just killed by Jade."));
            Assert.That(PvpDeathNews.Text("Arngenmund", null, "Agramon"), Is.EqualTo("Arngenmund was just killed in Agramon."));

            Assert.That(PvpDeathNews.Reads(eRealm.Hibernia, eRealm.Midgard, eRealm.Hibernia, true), Is.True, "one of its realm killed");
            Assert.That(PvpDeathNews.Reads(eRealm.Hibernia, eRealm.Hibernia, eRealm.Albion, true), Is.True, "one of its realm died");
            Assert.That(PvpDeathNews.Reads(eRealm.Hibernia, eRealm.Midgard, eRealm.Albion, true), Is.False, "the two other realms: not its news");
            Assert.That(PvpDeathNews.Reads(eRealm.Hibernia, eRealm.Hibernia, eRealm.Albion, false), Is.False, "another frontier");
            Assert.That(PvpDeathNews.Reads(eRealm.Hibernia, eRealm.Hibernia, null, true), Is.True);

            Assert.That(PvpDeathNews.Colour(eRealm.Midgard), Is.EqualTo(eChatType.CT_KilledByMid));
            Assert.That(PvpDeathNews.Colour(null), Is.EqualTo(eChatType.CT_PlayerDied));
        }

        [Test]
        public void AtARestATimerThatIsHalfRunIsCastAgain()
        {
            // A Druid's resistances: twenty minutes.
            Assert.That(DOL.AI.Brain.BotBrain.CastsTimerAgainAtRest(1_200, 1_100), Is.False, "cast a moment ago");
            Assert.That(DOL.AI.Brain.BotBrain.CastsTimerAgainAtRest(1_200, 601), Is.False);
            Assert.That(DOL.AI.Brain.BotBrain.CastsTimerAgainAtRest(1_200, 599), Is.True, "half run: it would not last the next fights");
            Assert.That(DOL.AI.Brain.BotBrain.CastsTimerAgainAtRest(1_200, 20), Is.True);
            // A buff of half a minute is no timer: it is for the fight it is cast in.
            Assert.That(DOL.AI.Brain.BotBrain.CastsTimerAgainAtRest(30, 5), Is.False);
        }

        [Test]
        public void ATeamDoesNotGoBackToAPointItHasJustBeenAt()
        {
            PvpRoamMap map = PvpRoamZones.Agramon;
            (int X, int Y) farNorthWest = (514288, 451752), westField = (510288, 465752), northWestField = (517288, 458752), middle = (524288, 465752);
            // At the west field, come from the far north-west, having been at the north-west field before that: the middle is the way on.
            for (int roll = 0; roll < 20; roll++)
                Assert.That(PvpRoam.NextPoint(map, westField, farNorthWest, 0, roll, [northWestField, farNorthWest, westField]), Is.EqualTo(middle));
            // Without the memory the north-west field was a way like the other.
            Assert.That(Enumerable.Range(0, 20).Select(roll => PvpRoam.NextPoint(map, westField, farNorthWest, 0, roll)).Distinct().Count(), Is.EqualTo(2));
            // Where every way leads to a point it has just been at, it takes one of them all the same.
            Assert.That(PvpRoam.NextPoint(map, farNorthWest, westField, 0, 0, [northWestField, westField, farNorthWest]), Is.EqualTo(northWestField));
        }

        [Test]
        public void TheAlchemistHasThePotionsOfThePlayersRealm()
        {
            // The owner, 2026-11-27: "elixir of Instant power, draught of replenishment", and "the equivalent for endurance".
            Assert.That(PvpPotionSeller.ItemsFor(eRealm.Albion), Is.EqualTo(new[]
                { "Elixir_of_Instant_Power", "Strong_Draught_of_Replenishment", "Elixir_of_Instant_Endurance", "Strong_Draught_of_Invigoration" }));
            // Midgard's and Hibernia's potions are items of their own.
            Assert.That(PvpPotionSeller.ItemsFor(eRealm.Midgard), Is.All.EndsWith("2"));
            Assert.That(PvpPotionSeller.ItemsFor(eRealm.Hibernia), Is.All.EndsWith("3"));
            Assert.That(PvpPotionSeller.ItemsFor(eRealm.Midgard), Has.Count.EqualTo(4));
            Assert.That(new[] { eRealm.Albion, eRealm.Midgard, eRealm.Hibernia }.Select(realm => PvpPotionSeller.LooksFor(realm).Model).Distinct().Count(), Is.EqualTo(3));

            // It stands on the ground most level with the buffbot's: not on the ledge 259 units above it (Agramon, first test).
            Assert.That(PvpPotionSeller.LevelPlace([9477f, 9230f, null, 9215f, 9100f], 9218), Is.EqualTo(3));
            Assert.That(PvpPotionSeller.LevelPlace([9218f, 9218f], 9218), Is.EqualTo(0), "the first of two that are as level");
            // No level ground around it: none, and it stands on the buffbot's spot.
            Assert.That(PvpPotionSeller.LevelPlace([9477f, null, 9100f], 9218), Is.EqualTo(-1));
            Assert.That(PvpPotionSeller.LevelPlace([], 9218), Is.EqualTo(-1));
        }

        [Test]
        public void TheRechargerFillsAPieceForNothingAndStandsBesideTheAlchemist()
        {
            // The owner, 2026-12-07: "I was going to suggest to add a free recharger npc beside the alchemist npc."
            static DbInventoryItem Piece(int spell, int charges, int max, int type = (int)eObjectType.Magical, int slot = (int)eInventorySlot.Jewelry)
            {
                DbInventoryItem piece = GameInventoryItem.Create(new DbItemTemplate { Id_nb = "piece" + spell, Object_Type = type, Item_Type = slot, SpellID = spell, MaxCharges = max, PackSize = 1 });
                piece.Charges = charges;
                return piece;
            }
            // As the game's recharger has it: a piece with a charge that is not full, not a potion, not a poison.
            Assert.That(PvpRecharger.Fills(Piece(33034, 0, 1)), Is.True, "the stone, spent");
            Assert.That(PvpRecharger.Fills(Piece(33034, 1, 1)), Is.False, "full");
            Assert.That(PvpRecharger.Fills(Piece(0, 0, 0)), Is.False, "a piece with no charge");
            Assert.That(PvpRecharger.Fills(Piece(31008, 3, 10, slot: 40)), Is.False, "a potion");
            Assert.That(PvpRecharger.Fills(Piece(30019, 0, 5, type: (int)eObjectType.Poison)), Is.False, "a poison");
            Assert.That(PvpRecharger.Fills(null), Is.False);
            DbInventoryItem stone = Piece(33034, 0, 1), tiara = Piece(31999, 4, 10, (int)eObjectType.Chain, (int)eInventorySlot.HeadArmor), full = Piece(33035, 5, 5);
            Assert.That(PvpRecharger.Fill([stone, tiara, full, null]), Is.EqualTo(new[] { stone, tiara }));
            Assert.That((stone.Charges, tiara.Charges, full.Charges), Is.EqualTo((1, 10, 5)));
            Assert.That(PvpRecharger.Fill(null), Is.Empty);
            Assert.That(new[] { eRealm.Albion, eRealm.Midgard, eRealm.Hibernia }.Select(realm => PvpRecharger.LooksFor(realm).Model).Distinct().Count(), Is.EqualTo(3));

            // It does not stand where the alchemist stands: of the level places, the next most level.
            Assert.That(PvpPotionSeller.LevelPlace([9477f, 9230f, null, 9215f, 9100f], 9218, taken: 3), Is.EqualTo(1));
            Assert.That(PvpPotionSeller.LevelPlace([9218f, 9218f], 9218, taken: 0), Is.EqualTo(1));
            Assert.That(PvpPotionSeller.LevelPlace([9218f], 9218, taken: 0), Is.EqualTo(-1), "none left: the buffbot's spot, to its west");

            // The owner, 2026-12-07: "Bot should also recharge their rechargable items when they release and are near the
            // recharger npc". A bot of its realm that stands by it, out of a fight.
            Assert.That(PvpRecharger.Serves(true, true, 300, false), Is.True);
            Assert.That(PvpRecharger.Serves(true, true, PvpRecharger.FillsBotsWithin, false), Is.True);
            Assert.That(PvpRecharger.Serves(true, true, PvpRecharger.FillsBotsWithin + 1, false), Is.False, "not from the field");
            Assert.That(PvpRecharger.Serves(true, true, 300, true), Is.False, "not in a fight");
            Assert.That(PvpRecharger.Serves(false, true, 300, false), Is.False, "not an enemy that walks by");
            Assert.That(PvpRecharger.Serves(true, false, 300, false), Is.False);
        }

        [Test]
        public void TheMiddleOfTwoFightsIsNoFight()
        {
            // The owner's group near the middle of Agramon, on its way back to the south-west field, with a fight left alone
            // at the north-west field and another at the south-east field.
            (double X, double Y) group = (523168, 467144), southWestField = (517288, 472752);
            (double X, double Y) northWestFight = PvpRoam.MiddleOf([(518702, 458496), (518710, 459396)]);
            (double X, double Y) southEastFight = PvpRoam.MiddleOf([(530809, 472711), (530312, 473191)]);
            int side = 0;
            Assert.That(PvpRoam.AroundAFight(group, southWestField, northWestFight, ref side), Is.Null, "its road does not pass that fight");
            Assert.That(PvpRoam.AroundAFight(group, southWestField, southEastFight, ref side), Is.Null, "nor that one");
            // Their middle is 1,950 units from the group: taken for a fight, the group went round it.
            (double X, double Y) middle = PvpRoam.MiddleOf([northWestFight, southEastFight]);
            Assert.That(PvpRoam.AroundAFight(group, southWestField, middle, ref side), Is.Not.Null);
        }

        [Test]
        public void AHealerOrCasterHitsAGreyPetThatIsOnIt()
        {
            Assert.That(DOL.AI.Brain.BotBrain.StaffsAGreyPet(false, true, true, false), Is.True, "a Druid's lesser spirit on a Cleric: one blow");
            Assert.That(DOL.AI.Brain.BotBrain.StaffsAGreyPet(false, false, true, false), Is.False, "a pet of its own level is not fenced with");
            Assert.That(DOL.AI.Brain.BotBrain.StaffsAGreyPet(false, true, true, true), Is.False, "with an enemy fighter on it the pet is the least of its troubles");
            Assert.That(DOL.AI.Brain.BotBrain.StaffsAGreyPet(true, true, true, false), Is.False, "a fighter has its own targets");
            Assert.That(DOL.AI.Brain.BotBrain.StaffsAGreyPet(false, true, false, false), Is.False);
            // The blow it has begun at the pet is struck: the swing does not ask its brain for a spell first.
            Assert.That(DOL.AI.Brain.BotBrain.StrikesBeforeItChoosesASpell(true, true, false), Is.True);
            Assert.That(DOL.AI.Brain.BotBrain.StrikesBeforeItChoosesASpell(false, true, false), Is.False, "it swings at somebody else, or at nobody");
            Assert.That(DOL.AI.Brain.BotBrain.StrikesBeforeItChoosesASpell(true, false, false), Is.False, "the pet is down, or has turned to somebody else");
            Assert.That(DOL.AI.Brain.BotBrain.StrikesBeforeItChoosesASpell(true, true, true), Is.False, "a cast it has begun comes first");
        }

        [Test]
        public void AGroupTurnsBackOnlyFromAFightItsRoadPasses()
        {
            // The owner's group on Agramon, 2026-12-12, behind its Pacification Healer, on its way from Midgard's start to
            // the point south of it (recording 20261212-132143). At 461 s the fight it had left alone was on that way.
            (int X, int Y)[] road = [(538288, 465752)];
            Assert.That(PvpRoam.RoadPassesAFight((538139, 459709), road, 0, [(538975, 465198)]), Is.True);
            // At 557 s, on the same way again, that fight had moved off to the east: 9,300 units from the group and 6,250
            // from its way. It turned back all the same, and so walked the same two legs again and again.
            Assert.That(PvpRoam.RoadPassesAFight((538143, 456959), road, 0, [(544514, 463793)]), Is.False);
            // What is behind it is not on its road: the fight it turned from at 510 s, seen from the leg it took next.
            Assert.That(PvpRoam.RoadPassesAFight((532195, 459898), road, 0, [(527783, 467223)]), Is.False);
            // Either fight is enough; a group with no road turns as it did before.
            Assert.That(PvpRoam.RoadPassesAFight((538143, 456959), road, 0, [(544514, 463793), (538975, 465198)]), Is.True);
            Assert.That(PvpRoam.RoadPassesAFight((538143, 456959), null, 0, [(544514, 463793)]), Is.True);
            Assert.That(PvpRoam.RoadPassesAFight((538143, 456959), road, 0, []), Is.False, "no fight it has left alone");
        }

        [Test]
        public void ATeamDoesNotTakeAWayThatPassesAFightThatIsNotItsOwn()
        {
            PvpRoamMap map = PvpRoamZones.Agramon;
            (int X, int Y) farNorthWest = (514288, 451752), westField = (510288, 465752), northWestField = (517288, 458752),
                middle = (524288, 465752), northEastField = (531288, 458752);
            // The owner's group at the north-west field, turned away from a fight on its way to the north-east field, the
            // west field and the far north-west among its last three points, and the fight at the middle.
            (double X, double Y)[] fights = [(523800, 465500)];
            Assert.That(PvpRoam.LegPassesAFight(northWestField, middle, fights), Is.True);
            Assert.That(PvpRoam.LegPassesAFight(northWestField, westField, fights), Is.False);
            for (int roll = 0; roll < 20; roll++)
                Assert.That(PvpRoam.NextPoint(map, northWestField, northEastField, 0, roll, [westField, farNorthWest, northWestField], fights),
                    Is.Not.EqualTo(middle), "back to a point it has been at before a way through a fight");
            // Without a fight the middle is where it goes: the only way that is neither back nor a point it has just been at.
            Assert.That(PvpRoam.NextPoint(map, northWestField, northEastField, 0, 0, [westField, farNorthWest, northWestField]), Is.EqualTo(middle));
            // Where every way passes the fight, it takes one all the same.
            Assert.That(map.From(middle), Does.Contain(PvpRoam.NextPoint(map, middle, null, 0, 0, null, fights)));
        }

        [Test]
        public void AGroupRestsForItsTimersSoThatNoneRunsOutInAFight()
        {
            // After a fight, hurt or not: a timer that is half run is cast again before the next one.
            Assert.That(DOL.AI.Brain.BotBrain.RestsForItsTimers(0.49, false), Is.True);
            Assert.That(DOL.AI.Brain.BotBrain.RestsForItsTimers(0.51, false), Is.False);
            // Later on the road it stops only for one of which a quarter is left.
            Assert.That(DOL.AI.Brain.BotBrain.RestsForItsTimers(0.49, true), Is.False, "it has rested since its fight: it does not stop again at half");
            Assert.That(DOL.AI.Brain.BotBrain.RestsForItsTimers(0.24, true), Is.True, "five minutes of twenty left: it stops");
            Assert.That(DOL.AI.Brain.BotBrain.RestsForItsTimers(1, false), Is.False, "no timer runs low");
        }

        [Test]
        public void UnderExtendAFighterKeepsToTheReachOfItsBackLine()
        {
            // The kill target, a Druid at the back of the other group, 1,600 units from its own healers: it does not set out for it.
            Assert.That(PvpOrders.ExtendFighterTakes(1_600, false, 1_000), Is.False);
            Assert.That(PvpOrders.ExtendFighterTakes(900, false, 1_000), Is.True, "an enemy near its healers is its to take");
            Assert.That(PvpOrders.ExtendFighterTakes(1_200, true, 1_000), Is.True, "the one it is on is kept a little farther out");
            // The owner, 2026-12-06: "If we extend, I don't expect any class to push and getting out of range from healer."
            int within = new PvpOrderWeights().ExtendWithinOfHealers;
            Assert.That(PvpOrders.ExtendKeepsFrom(2_400, false, within), Is.True, "a Skald does not run to an enemy healer out of its own healers' reach");
            Assert.That(PvpOrders.ExtendKeepsFrom(1_500, false, within), Is.False);
            Assert.That(PvpOrders.ExtendKeepsFrom(1_700, true, within), Is.False, "the one it is on is kept a little farther out");
            Assert.That(PvpOrders.ExtendKeepsFrom(1_900, true, within), Is.True);
            Assert.That(PvpOrders.ExtendKeepsFrom(5_000, false, 0), Is.False, "0 turns it off");
            Assert.That(PvpOrders.ExtendFighterTakes(1_200, false, 1_000), Is.False);
            Assert.That(PvpOrders.ExtendFighterTakes(1_300, true, 1_000), Is.False);
            Assert.That(PvpOrders.ExtendFighterTakes(5_000, false, 0), Is.True, "the rule is off");

            // With nobody to take it goes to its healers and stands there; with somebody, it fights, and is not sent
            // back at the edge of the reach and out again a second later.
            Assert.That(PvpOrders.ExtendFighterComesBack(false, 300, 1_000), Is.True);
            Assert.That(PvpOrders.ExtendFighterComesBack(true, 1_100, 1_000), Is.False, "it was sent back here, and set out again the next second");
            Assert.That(PvpOrders.ExtendFighterComesBack(true, 1_600, 1_000), Is.True, "far beyond the reach: back first");
            Assert.That(PvpOrders.ExtendFighterComesBack(false, 2_000, 0), Is.False, "the rule is off");
            Assert.That(PvpOrders.ExtendFighterStands(400, 1_000), Is.True, "it does not walk on to the middle of its healers");
            Assert.That(PvpOrders.ExtendFighterStands(700, 1_000), Is.False);
        }

        [Test]
        public void AGroupItsCompanionDrivesGoesOnlyForAGroupItSees()
        {
            Assert.That(PvpDriver.KnowsOf(false, false, null), Is.False, "9,000 units off behind a hill: it does not know of it");
            // What its player points out is the group's, seen by its seven or not, and for a moment after.
            Assert.That(PvpDriver.GoesForWhatItsPlayerPointsOut(null), Is.False);
            Assert.That(PvpDriver.GoesForWhatItsPlayerPointsOut(0), Is.True, "its player has it as its target");
            Assert.That(PvpDriver.GoesForWhatItsPlayerPointsOut(PvpDriver.RemembersForSeconds), Is.True);
            Assert.That(PvpDriver.GoesForWhatItsPlayerPointsOut(PvpDriver.RemembersForSeconds + 1), Is.False, "its player looked away a while ago");
            Assert.That(PvpDriver.KnowsOf(false, false, 0), Is.True, "one of its seven sees it");
            Assert.That(PvpDriver.KnowsOf(false, false, PvpDriver.RemembersForSeconds), Is.True, "gone behind a hill a moment ago");
            Assert.That(PvpDriver.KnowsOf(false, false, PvpDriver.RemembersForSeconds + 1), Is.False);
            Assert.That(PvpDriver.KnowsOf(true, false, null), Is.True, "it is fighting it");
            Assert.That(PvpDriver.KnowsOf(false, true, null), Is.True, "it is attacked by it");
        }
    }
}
