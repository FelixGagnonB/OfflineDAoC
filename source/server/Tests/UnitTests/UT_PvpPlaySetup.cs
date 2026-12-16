using System.Collections.Generic;
using System.Linq;
using DOL.Database;
using DOL.GS;
using DOL.GS.Commands;
using NUnit.Framework;

namespace DOL.UnitTests
{
    /// <summary>The choices before a play session: the setup window and the build a player takes.</summary>
    [TestFixture]
    public class UT_PvpPlaySetup
    {
        private static readonly string[] AlbMain =
            ["cleric-rejuv", "cleric-enhance", "sorcerer-mind", "minstrel", "theurgist-air", "paladin", "armsman-polearm", "cabalist-tri"];

        [Test]
        public void TheCompanionsLeaveOutTheBuildThePlayerTook()
        {
            // Albion has two Clerics: a player made ready as the second keeps the first among the companions.
            Assert.That(PvpPlayerReady.SlotOf(AlbMain, eCharacterClass.Cleric, "cleric-enhance"), Is.EqualTo(1));
            Assert.That(PvpPlayerReady.SlotOf(AlbMain, eCharacterClass.Cleric, "cleric-rejuv"), Is.EqualTo(0));
        }

        [Test]
        public void APlayerThatHasLeftTheGameSinceIsKnownByItsTraining()
        {
            // The owner's Cleric, 2026-11-25: Enhancement 42, Rejuvenation 33, Smite 7. Back in the game, its companion was a
            // second Enhancement Cleric, and the group had no Rejuvenation Cleric.
            List<PvpBuild> clerics = AlbMain.Select(PvpBuildCatalog.Find).Where(build => build.Class == eCharacterClass.Cleric).ToList();
            Assert.That(clerics.Select(build => build.Id), Is.EqualTo(new[] { "cleric-rejuv", "cleric-enhance" }));
            var owner = new Dictionary<string, int> { [Specs.Enhancement] = 42, [Specs.Rejuvenation] = 33, [Specs.Smite] = 7 };
            string build = PvpPlayerReady.BuildOf(clerics, spec => owner.GetValueOrDefault(spec));
            Assert.That(build, Is.EqualTo("cleric-enhance"));
            Assert.That(PvpPlayerReady.SlotOf(AlbMain, eCharacterClass.Cleric, build), Is.EqualTo(1), "the Rejuvenation Cleric stays among the companions");
            // Each build is nearest to itself; one that has trained nothing is the first of its class, as before.
            foreach (PvpBuild cleric in clerics)
                Assert.That(PvpPlayerReady.BuildOf(clerics, spec => cleric.Lines.FirstOrDefault(line => line.Spec == spec).Level), Is.EqualTo(cleric.Id));
            Assert.That(PvpPlayerReady.BuildOf([], _ => 0), Is.Null);
            Assert.That(PvpPlayerReady.BuildOf(null, _ => 0), Is.Null);
        }

        [Test]
        public void ThePlayersPiecesAreItsClasssToWear()
        {
            // The owner's Hero (44) with the Champion's shield (45), 2026-11-29.
            Assert.That(PvpPlayerReady.ClassMayWear("45", 44), Is.False);
            Assert.That(PvpPlayerReady.ClassMayWear("45", 45), Is.True);
            Assert.That(PvpPlayerReady.ClassMayWear("1;2;19", 2), Is.True);
            Assert.That(PvpPlayerReady.ClassMayWear("", 44), Is.True, "no list: every class");
            Assert.That(PvpPlayerReady.ClassMayWear(null, 44), Is.True);
        }

        [Test]
        public void ALargeShieldIsShownAsASmallOne()
        {
            // The owner, 2026-11-29: "The Midgard Troll large shield is bigger than the model".
            Assert.That(PvpTemplateOutfitter.ShownShieldModel(3, 1123), Is.EqualTo(PvpTemplateOutfitter.SmallShieldModel));
            Assert.That(PvpTemplateOutfitter.ShownShieldModel(2, 61), Is.EqualTo(61), "a medium shield as it is");
            Assert.That(PvpTemplateOutfitter.ShownShieldModel(1, 1047), Is.EqualTo(1047), "a small shield as it is");
        }

        // A hauberk as the item table has them: a proc when struck (an ablative, say), a second proc, and two charges.
        private static DbInventoryItem AHauberkWithProcsAndCharges()
        {
            DbInventoryItem hauberk = GameInventoryItem.Create(new DbItemTemplate
            {
                Id_nb = "keeps_its_magic", Object_Type = (int)eObjectType.Chain, Item_Type = (int)eInventorySlot.TorsoArmor, Level = 49,
                ProcSpellID = 31001, ProcSpellID1 = 31002,
                SpellID = 31003, MaxCharges = 10, SpellID1 = 31004, Charges1 = 3, MaxCharges1 = 5,
                Bonus1 = 9, Bonus1Type = (int)eProperty.Strength,
            });
            hauberk.SlotPosition = (int)eInventorySlot.TorsoArmor;
            return hauberk;
        }

        private static readonly PvpTemplateItem ATemplatePiece = new(eInventorySlot.TorsoArmor, PvpTemplateGenerator.CraftedCapacity, 0,
            [new PvpTemplateBonus(eProperty.Constitution, PvpBonusKind.Stat, 22)]);

        [Test]
        public void ATemplatePieceKeepsItsProcsAndItsCharges()
        {
            // The owner, 2026-12-07: "template items should not remove charge and proc. Similarly, if template item have
            // ablative,it should always not be removed". Until then every piece lost all of them.
            DbInventoryItem hauberk = AHauberkWithProcsAndCharges();
            PvpTemplateOutfitter.Apply(hauberk, ATemplatePiece, _ => true);
            Assert.That(hauberk.Level, Is.EqualTo(PvpTemplateGenerator.ItemLevel));
            Assert.That((hauberk.Bonus1, hauberk.Bonus1Type), Is.EqualTo((22, (int)eProperty.Constitution)), "its bonuses are the template's");
            Assert.That((hauberk.ProcSpellID, hauberk.ProcSpellID1), Is.EqualTo((31001, 31002)), "both procs");
            Assert.That((hauberk.SpellID, hauberk.Charges, hauberk.MaxCharges), Is.EqualTo((31003, 10, 10)), "the first charge, full");
            Assert.That((hauberk.SpellID1, hauberk.Charges1, hauberk.MaxCharges1), Is.EqualTo((31004, 3, 5)), "the second charge, as it was");
        }

        [Test]
        public void ACasterWearsItsRealmsTwoPowerPieces()
        {
            // The owner, 2026-12-07: "Ideally, casters wants to have item with instant power in their template, like 2".
            foreach (eRealm realm in new[] { eRealm.Albion, eRealm.Midgard, eRealm.Hibernia })
            {
                var pieces = PvpTemplateOutfitter.PowerPieces(realm);
                Assert.That(pieces.Select(piece => piece.Slot), Is.EqualTo(new[] { eInventorySlot.Jewelry, eInventorySlot.HeadArmor, eInventorySlot.Cloak }), realm.ToString());
                Assert.That(pieces.Select(piece => piece.Item), Is.Unique.And.None.Empty);
            }
            Assert.That(PvpTemplateOutfitter.PowerPieces(eRealm.None), Is.Empty);
            // Two of the three: the stone, and the tiara where the head takes it, else the cloak (its charge is
            // listed with a cast, which the game does not run for a worn piece).
            Assert.That(PvpTemplateOutfitter.ChargePiecesWorn, Is.EqualTo(2));
            Assert.That(PvpTemplateOutfitter.PiecesWorn([true, true, true]), Is.EqualTo(new[] { 0, 1 }), "a Cleric: stone and tiara");
            Assert.That(PvpTemplateOutfitter.PiecesWorn([true, false, true]), Is.EqualTo(new[] { 0, 2 }), "a Sorcerer: stone and cloak");
            Assert.That(PvpTemplateOutfitter.PiecesWorn([false, false, true]), Is.EqualTo(new[] { 2 }), "the item table has no stone");
            Assert.That(PvpTemplateOutfitter.PiecesWorn([]), Is.Empty);
            Assert.That(PvpTemplateOutfitter.PowerPieceFits(eInventorySlot.Cloak, eObjectType.Magical, null), Is.True);
            foreach (string caster in new[] { "cleric-rejuv", "cleric-enhance", "sorcerer-mind", "theurgist-air", "cabalist-tri" })
                Assert.That(PvpTemplateOutfitter.WearsPowerPieces(PvpBuildCatalog.Find(caster)), Is.True, caster);
            foreach (string fighter in new[] { "paladin", "armsman-polearm", "minstrel" })
                Assert.That(PvpTemplateOutfitter.WearsPowerPieces(PvpBuildCatalog.Find(fighter)), Is.False, fighter);
            Assert.That(PvpTemplateOutfitter.WearsPowerPieces(null), Is.False);
            // The stone on anybody, in place of a jewel or in an empty slot; the tiara only on a head in its own armour.
            Assert.That(PvpTemplateOutfitter.PowerPieceFits(eInventorySlot.Jewelry, eObjectType.Magical, eObjectType.Magical), Is.True);
            Assert.That(PvpTemplateOutfitter.PowerPieceFits(eInventorySlot.Jewelry, eObjectType.Magical, null), Is.True);
            Assert.That(PvpTemplateOutfitter.PowerPieceFits(eInventorySlot.HeadArmor, eObjectType.Chain, eObjectType.Chain), Is.True, "a Cleric");
            Assert.That(PvpTemplateOutfitter.PowerPieceFits(eInventorySlot.HeadArmor, eObjectType.Chain, eObjectType.Cloth), Is.False, "a Sorcerer");
            Assert.That(PvpTemplateOutfitter.PowerPieceFits(eInventorySlot.HeadArmor, eObjectType.Scale, eObjectType.Reinforced), Is.False, "a Bard");
            Assert.That(PvpTemplateOutfitter.PowerPieceFits(eInventorySlot.HeadArmor, eObjectType.Scale, null), Is.False);
        }

        [Test]
        public void AFighterWearsItsRealmsEndurancePiecesAndCarriesTheElixir()
        {
            // The owner, 2026-12-07: "You can add the fighter endurence charge items. Elixir could also help".
            foreach (eRealm realm in new[] { eRealm.Albion, eRealm.Midgard, eRealm.Hibernia })
            {
                var pieces = PvpTemplateOutfitter.EndurancePieces(realm);
                Assert.That(pieces.Select(piece => piece.Slot), Is.EqualTo(new[] { eInventorySlot.Jewelry, eInventorySlot.Waist }), realm.ToString());
                Assert.That(pieces.Select(piece => piece.Item).Concat(PvpTemplateOutfitter.PowerPieces(realm).Select(piece => piece.Item)), Is.Unique.And.None.Empty);
                Assert.That(pieces.All(piece => PvpTemplateOutfitter.PowerPieceFits(piece.Slot, eObjectType.Magical, null)), Is.True, "a stone and a belt on anybody");
                Assert.That(PvpTemplateOutfitter.EnduranceElixir(realm), Does.StartWith("Elixir_of_Instant_Endurance"));
            }
            Assert.That(new[] { eRealm.Albion, eRealm.Midgard, eRealm.Hibernia }.Select(PvpTemplateOutfitter.EnduranceElixir), Is.Unique);
            Assert.That(PvpTemplateOutfitter.EndurancePieces(eRealm.None), Is.Empty);
            Assert.That(PvpTemplateOutfitter.EnduranceElixir(eRealm.None), Is.Null);
            // A build wears the one kind or the other.
            foreach (string fighter in new[] { "paladin", "armsman-polearm", "minstrel" })
                Assert.That(PvpTemplateOutfitter.WearsEndurancePieces(PvpBuildCatalog.Find(fighter)), Is.True, fighter);
            foreach (string caster in new[] { "cleric-rejuv", "sorcerer-mind", "theurgist-air" })
                Assert.That(PvpTemplateOutfitter.WearsEndurancePieces(PvpBuildCatalog.Find(caster)), Is.False, caster);
            Assert.That(PvpTemplateOutfitter.WearsEndurancePieces(null), Is.False);
        }

        [Test]
        public void AProcOrAChargeTheGameHasNoSpellForIsTakenOff()
        {
            // Of the weapons a level 50 bot is given from, 653 of the 1,006 with a proc name a spell the game does not have.
            DbInventoryItem hauberk = AHauberkWithProcsAndCharges();
            PvpTemplateOutfitter.Apply(hauberk, ATemplatePiece, spell => spell is 31002 or 31004);
            Assert.That((hauberk.ProcSpellID, hauberk.ProcSpellID1), Is.EqualTo((0, 31002)));
            Assert.That((hauberk.SpellID, hauberk.Charges), Is.EqualTo((0, 0)));
            Assert.That((hauberk.SpellID1, hauberk.Charges1), Is.EqualTo((31004, 3)));
            // A piece with none is asked nothing.
            DbInventoryItem plain = GameInventoryItem.Create(new DbItemTemplate { Id_nb = "plain", Object_Type = (int)eObjectType.Chain });
            plain.SlotPosition = (int)eInventorySlot.TorsoArmor;
            Assert.DoesNotThrow(() => PvpTemplateOutfitter.Apply(plain, ATemplatePiece, _ => throw new System.InvalidOperationException()));
        }

        [Test]
        public void AProcThatStrikesAnAreaIsTakenOff()
        {
            // The owner, 2026-12-13: "I would remove that weapon aoe proc". It had woken sleeping enemies that were not the called target.
            DbInventoryItem hauberk = AHauberkWithProcsAndCharges();
            PvpTemplateOutfitter.Apply(hauberk, ATemplatePiece, _ => true, spell => spell is 31001 or 31003);
            Assert.That((hauberk.ProcSpellID, hauberk.ProcSpellID1), Is.EqualTo((0, 31002)), "the area proc goes, the other stays");
            Assert.That((hauberk.SpellID, hauberk.Charges), Is.EqualTo((31003, 10)), "a charge with an area stays: its wearer chooses when");
            Assert.That((hauberk.SpellID1, hauberk.Charges1), Is.EqualTo((31004, 3)));
            // The second proc as well as the first.
            hauberk = AHauberkWithProcsAndCharges();
            PvpTemplateOutfitter.KeepMagic(hauberk, _ => true, spell => spell == 31002);
            Assert.That((hauberk.ProcSpellID, hauberk.ProcSpellID1), Is.EqualTo((31001, 0)));
            // Asked about spells only, a piece keeps an area proc: the rule is told what strikes an area.
            hauberk = AHauberkWithProcsAndCharges();
            PvpTemplateOutfitter.KeepMagic(hauberk, _ => true);
            Assert.That((hauberk.ProcSpellID, hauberk.ProcSpellID1), Is.EqualTo((31001, 31002)));
        }

        [Test]
        public void An8v8BotDoesNotMakeItselfAMonsterToCharm()
        {
            // The owner, 2026-11-25: "sorc seems to have issue with it's controlled pet and losing speed".
            Assert.That(AutonomousPetSupport.MakesItsOwnCharmPet(isABot: true, isAn8v8Bot: true), Is.False);
            Assert.That(AutonomousPetSupport.MakesItsOwnCharmPet(true, false), Is.True, "a gamebot, and a companion of the game as it was, as before");
            Assert.That(AutonomousPetSupport.MakesItsOwnCharmPet(false, false), Is.False, "never a player");
            // The switch to try it with (PvpRealWeights.SorcererCharms), off as built.
            Assert.That(new PvpRealWeights().SorcererCharms, Is.False);
            Assert.That(AutonomousPetSupport.MakesItsOwnCharmPet(true, true, theSettingsLetIt: true), Is.True);
            Assert.That(AutonomousPetSupport.MakesItsOwnCharmPet(false, true, true), Is.False, "never a player");
            // The owner, 2026-12-05, of the Mentalist: "Should charm a pet, like the sorcerer". The same switch lets both.
            Assert.That(AutonomousPetSupport.CharmsIn8v8(eCharacterClass.Sorcerer), Is.True);
            Assert.That(AutonomousPetSupport.CharmsIn8v8(eCharacterClass.Mentalist), Is.True);
            Assert.That(AutonomousPetSupport.CharmsIn8v8(eCharacterClass.Minstrel), Is.False);
        }

        [Test]
        public void WithoutABuildTheFirstOfThePlayersClassIsLeftOut()
        {
            Assert.That(PvpPlayerReady.SlotOf(AlbMain, eCharacterClass.Cleric, null), Is.EqualTo(0));
            Assert.That(PvpPlayerReady.SlotOf(AlbMain, eCharacterClass.Paladin, null), Is.EqualTo(5));
            // A build that is not in the group (another realm's, or an old one) falls back to the class.
            Assert.That(PvpPlayerReady.SlotOf(AlbMain, eCharacterClass.Minstrel, "druid-nurture"), Is.EqualTo(3));
        }

        [Test]
        public void AClassTheGroupDoesNotHaveTakesTheLastPlace()
        {
            Assert.That(PvpPlayerReady.SlotOf(AlbMain, eCharacterClass.Wizard, null), Is.EqualTo(7));
        }

        [Test]
        public void ARealmWithASecondGroupOffersItInTheWindow()
        {
            // The owner, 2026-11-20: asked for two Bards, started from the window, and got the main group.
            Pvp8v8Setup setup = Pvp8v8Setup.DefaultFor(eRealm.Hibernia);
            Assert.That(setup.Own, Is.Null, "the main group unless another is picked");
            setup = setup.After("hib-2bard", eRealm.Hibernia);
            Assert.That(setup.Own, Is.EqualTo("hib-2bard"));
            Assert.That(setup.After("hib-main", eRealm.Hibernia).Own, Is.Null);
            // Another realm's player cannot pick it.
            Assert.That(Pvp8v8Setup.DefaultFor(eRealm.Midgard).After("hib-2bard", eRealm.Midgard).Own, Is.Null);
            // The groups are picked in the window of the seven since 2026-12-05 (PvpLineupWindow): the setup has one line that opens it.
            Assert.That(setup.Text(eRealm.Hibernia, null, ["Druid", "Bard"]), Does.Contain("Your seven:   Druid, Bard   [Change group]").And.Not.Contain("hib-main"));
            Assert.That(setup.Text(eRealm.Hibernia), Does.Not.Contain("Change group"));
            // Midgard has a second group since 2026-11-26: the main one with a Bonedancer in the Berserker's place.
            Assert.That(PvpBuildCatalog.FindGroup("mid-bd").BuildIds, Does.Contain("bonedancer-supp").And.Not.Contain("berserker"));
            // "/8v8 ready bd", "/8v8 ready bonedancer" and the build's own name all give it, to a player of Midgard only.
            Assert.That(PvpPlayerReady.Find(eRealm.Midgard, "bd")?.Id, Is.EqualTo("bonedancer-supp"));
            Assert.That(PvpPlayerReady.Find(eRealm.Midgard, "Bonedancer")?.Id, Is.EqualTo("bonedancer-supp"));
            Assert.That(PvpPlayerReady.Find(eRealm.Midgard, "bonedancer-supp")?.Id, Is.EqualTo("bonedancer-supp"));
            Assert.That(PvpPlayerReady.Find(eRealm.Hibernia, "bd"), Is.Null);
            Assert.That(PvpPlayerReady.Find(eRealm.Midgard, "zerk")?.Id, Is.EqualTo("berserker"));
        }

        [TestCase(eRealm.Albion, "alb-main")]
        [TestCase(eRealm.Midgard, "mid-main")]
        [TestCase(eRealm.Hibernia, "hib-main")]
        public void EveryBuildOfTheMainGroupCanBeTakenAndNoBuffbot(eRealm realm, string group)
        {
            string[] offered = PvpPlayerReady.BuildsFor(realm).Select(build => build.Id).ToArray();
            Assert.That(offered, Is.SupersetOf(PvpBuildCatalog.FindGroup(group).BuildIds.Distinct()));
            Assert.That(offered.Any(id => id.StartsWith("buffbot")), Is.False);
            Assert.That(PvpPlayerReady.BuildsFor(realm).All(build => PvpBuildCatalog.RealmOf(build.Class) == realm), Is.True);
        }

        [Test]
        public void ABuildIsFoundByItsNameOrItsClass()
        {
            Assert.That(PvpPlayerReady.Find(eRealm.Albion, "Cleric-Enhance")?.Id, Is.EqualTo("cleric-enhance"));
            Assert.That(PvpPlayerReady.Find(eRealm.Albion, "cleric")?.Id, Is.EqualTo("cleric-rejuv"));
            Assert.That(PvpPlayerReady.Find(eRealm.Albion, "druid"), Is.Null);
            Assert.That(PvpPlayerReady.Find(eRealm.Albion, "buffbot-cleric"), Is.Null);
        }

        [Test]
        public void ABuildOfAnotherRealmOrInAFightIsRefused()
        {
            PvpBuild cleric = PvpBuildCatalog.Find("cleric-rejuv");
            Assert.That(PvpPlayerReady.Refusal(eRealm.Albion, false, true, cleric), Is.Null);
            Assert.That(PvpPlayerReady.Refusal(eRealm.Hibernia, false, true, cleric), Is.Not.Null);
            Assert.That(PvpPlayerReady.Refusal(eRealm.Albion, true, true, cleric), Is.Not.Null);
            Assert.That(PvpPlayerReady.Refusal(eRealm.Albion, false, false, cleric), Is.Not.Null);
            Assert.That(PvpPlayerReady.Refusal(eRealm.Albion, false, true, null), Is.Not.Null);
        }

        [Test]
        public void ARankStandsForItsRealmPoints()
        {
            // Rank 5 is realm level 40; rank 1 level 0 is nothing.
            Assert.That(PvpPlayerReady.RealmPointsFor(40), Is.EqualTo(GamePlayer.REALMPOINTS_FOR_LEVEL[40]));
            Assert.That(PvpPlayerReady.RealmPointsFor(40), Is.GreaterThan(PvpPlayerReady.RealmPointsFor(20)));
            Assert.That(PvpPlayerReady.RealmPointsFor(0), Is.EqualTo(0));
            Assert.That(PvpPlayerReady.RaiseRealmRank(null, 40), Is.Null);
        }

        [Test]
        public void TheWindowStartsOnAnotherRealmFaceToFaceAtRankFiveWithThePlayerLeading()
        {
            foreach (eRealm own in new[] { eRealm.Albion, eRealm.Midgard, eRealm.Hibernia })
            {
                Pvp8v8Setup setup = Pvp8v8Setup.DefaultFor(own);
                Assert.That(setup.Enemy, Is.Not.EqualTo(own));
                Assert.That(setup.Start, Is.EqualTo("lane"));
                // Rank 5: at rank 1 nobody has Purge and the first mez decides the fight.
                Assert.That(setup.Rank, Is.EqualTo(5));
                Assert.That(setup.BotDrives, Is.False);
            }
        }

        [Test]
        public void AClickChangesOneChoice()
        {
            Pvp8v8Setup setup = Pvp8v8Setup.DefaultFor(eRealm.Albion);
            Assert.That(setup.After("Hibernia", eRealm.Albion).Enemy, Is.EqualTo(eRealm.Hibernia));
            Assert.That(setup.After("Basin", eRealm.Albion).Start, Is.EqualTo("basin"));
            Assert.That(setup.After("Basin", eRealm.Albion).After("Lane", eRealm.Albion).Start, Is.EqualTo("lane"));
            // The owner, 2026-11-21, having picked Real and found two groups: "There should be 6 teams total?" The roam is a start.
            Assert.That(setup.After("Roam", eRealm.Albion).Start, Is.EqualTo("roam"));
            Assert.That(setup.After("Roam", eRealm.Albion).Text(eRealm.Albion), Does.Contain("<Roam>").And.Contain("[Lane]").And.Contain("six groups"));
            Assert.That(setup.Text(eRealm.Albion), Does.Contain("[Roam]").And.Contain("[Thidranki]"));
            Assert.That(setup.After("Thidranki", eRealm.Albion).Start, Is.EqualTo("thid"));
            Assert.That(setup.After("Thidranki", eRealm.Albion).Text(eRealm.Albion), Does.Contain("<Thidranki>").And.Contain("[Roam]"));
            Assert.That(setup.After("Rank7", eRealm.Albion).Rank, Is.EqualTo(7));
            Assert.That(setup.After("Follow", eRealm.Albion).BotDrives, Is.True);
            // M10.2: a level for the player's group and one for the others, each its own clickable words.
            Assert.That(setup.After("G-Sharp", eRealm.Albion).Group, Is.EqualTo(PvpSkill.Sharp));
            Assert.That(setup.After("O-Casual", eRealm.Albion).Others, Is.EqualTo(PvpSkill.Casual));
            Assert.That(setup.After("O-Casual", eRealm.Albion).Group, Is.Null, "the other line is left as it is set");
            Assert.That(setup.After("G-Sharp", eRealm.Albion).Text(eRealm.Albion), Does.Contain("<G-Sharp>").And.Contain("[G-Casual]").And.Contain("[O-Sharp]"));
            Assert.That(setup.After("Follow", eRealm.Albion).After("Lead", eRealm.Albion).BotDrives, Is.False);
            Assert.That(setup.After(" rank10 ", eRealm.Albion), Is.EqualTo(setup with { Rank = 10 }));
        }

        [Test]
        public void AClickThatIsNoChoiceChangesNothing()
        {
            Pvp8v8Setup setup = Pvp8v8Setup.DefaultFor(eRealm.Albion);
            // Nobody fights their own realm, and only the ranks shown can be picked.
            Assert.That(setup.After("Albion", eRealm.Albion), Is.EqualTo(setup));
            Assert.That(setup.After("Rank4", eRealm.Albion), Is.EqualTo(setup));
            Assert.That(setup.After("Rank", eRealm.Albion), Is.EqualTo(setup));
            Assert.That(setup.After("anything", eRealm.Albion), Is.EqualTo(setup));
            Assert.That(setup.After(null, eRealm.Albion), Is.EqualTo(setup));
        }

        // The client's packets stop at 2048 bytes and the server discards a longer one ("Oversized packet detected and discarded
        // (code: 0xAF) (size: 2062)", 2026-12-02, when thane-axe was added to the Midgard builds): the widest window must stay under it.
        [TestCase(eRealm.Albion)]
        [TestCase(eRealm.Midgard)]
        [TestCase(eRealm.Hibernia)]
        public void TheWidestWindowFitsInOnePacket(eRealm realm)
        {
            // (The longest class names of the realm seven times over: more than any seven are.)
            List<string> seven = PvpPlayerReady.BuildsFor(realm).Select(build => build.Class.ToString()).OrderByDescending(name => name.Length).Take(7).ToList();
            var closed = new Pvp8v8Setup(eRealm.Albion, "basin", 5, true, null, true, PvpSkill.Sharp, PvpSkill.Sharp, 0);
            int size = System.Text.Encoding.UTF8.GetByteCount(closed.Text(realm, "Your rank is 7, the one earned is 3.", seven));
            Assert.That(size, Is.LessThanOrEqualTo(Pvp8v8Setup.MaxWindowBytes), $"{realm}: {size} bytes");
        }

        [Test]
        public void TheWindowOffersTheOtherRealmsAndMarksWhatIsChosen()
        {
            string text = new Pvp8v8Setup(eRealm.Midgard, "basin", 5).Text(eRealm.Albion);
            Assert.That(text, Does.Contain("<Midgard>").And.Contain("[Hibernia]").And.Not.Contain("Albion"));
            Assert.That(text, Does.Contain("<Basin>").And.Contain("[Lane]"));
            Assert.That(text, Does.Contain("<Rank5>").And.Contain("[Rank1]").And.Contain("[Start]"));
            Assert.That(text, Does.Contain("<Lead>").And.Contain("[Follow]"));
            Assert.That(new Pvp8v8Setup(eRealm.Midgard, "basin", 5, true).Text(eRealm.Albion), Does.Contain("[Lead]").And.Contain("<Follow>"));
        }

        [Test]
        public void TheLaneIsFaceToFaceAndTheBasinIsFar()
        {
            PvpArenaBox lane = PvpScrim.PlayBox("lane"), basin = PvpScrim.PlayBox("Basin");
            Assert.That(System.Math.Abs(lane.SpawnA.Y - lane.SpawnB.Y) + System.Math.Abs(lane.SpawnA.X - lane.SpawnB.X), Is.EqualTo(6_000));
            Assert.That(basin, Is.SameAs(PvpArenaBox.EmainSouthEast));
            Assert.That(basin.SpawnB.X - basin.SpawnA.X, Is.EqualTo(21_500));
            Assert.That(PvpScrim.PlayBox(null), Is.SameAs(lane));
        }
    }
}
