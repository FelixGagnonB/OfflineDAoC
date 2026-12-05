using System.Linq;
using System.Collections.Generic;
using DOL.GS;
using NUnit.Framework;

namespace DOL.UnitTests
{
    [TestFixture]
    public class UT_PvpRoles
    {
        [TestCase(eCharacterClass.Sorcerer, PvpRole.Control)]
        [TestCase(eCharacterClass.Bard, PvpRole.Control)]
        [TestCase(eCharacterClass.Theurgist, PvpRole.Interrupt)]
        [TestCase(eCharacterClass.Cleric, PvpRole.Heal)]
        [TestCase(eCharacterClass.Shaman, PvpRole.Heal)]
        [TestCase(eCharacterClass.Warden, PvpRole.Heal)]
        [TestCase(eCharacterClass.Armsman, PvpRole.Assist)]
        [TestCase(eCharacterClass.Cabalist, PvpRole.Assist)]
        [TestCase(eCharacterClass.Minstrel, PvpRole.Assist)]
        [TestCase(eCharacterClass.Paladin, PvpRole.Peel)]
        [TestCase(eCharacterClass.Warrior, PvpRole.Peel)]
        [TestCase(eCharacterClass.Hero, PvpRole.Peel)]
        public void RoleByClass(eCharacterClass characterClass, PvpRole expected)
        {
            Assert.That(PvpRoles.Of(characterClass), Is.EqualTo(expected));
        }

        [Test]
        public void TheStaffFriarFightsAndTheOtherFriarHeals()
        {
            // The owner, 2026-12-04: a melee build and a healing build. As a healer the staff Friar swung three to ten
            // times a fight and did a tenth of an Armsman's damage.
            PvpBuild staff = PvpBuildCatalog.Find("friar-staff"), rejuvenation = PvpBuildCatalog.Find("friar-rejuv");
            Assert.That(PvpRoles.Of(staff), Is.EqualTo(PvpRole.Assist));
            Assert.That(PvpBuffPlan.ArchetypeOf(staff), Is.EqualTo(PvpBuffArchetype.Melee));
            Assert.That(PvpRoles.Of(rejuvenation), Is.EqualTo(PvpRole.Heal));
            Assert.That(PvpBuffPlan.ArchetypeOf(rejuvenation), Is.EqualTo(PvpBuffArchetype.Healer));
            // No other build is read apart from its class.
            Assert.That(PvpBuildCatalog.Builds.Where(build => build.Fights).Select(build => build.Id), Is.EqualTo(new[] { "friar-staff" }));
        }

        [TestCase(PvpRole.Assist, 100, true)]
        [TestCase(PvpRole.Control, 100, false)]
        [TestCase(PvpRole.Interrupt, 36, false)]
        [TestCase(PvpRole.Interrupt, 35, true)]
        [TestCase(PvpRole.Control, 10, true)]
        [TestCase(PvpRole.Heal, 5, false)]
        [TestCase(PvpRole.Peel, 5, false)]
        public void ControllersAndInterruptersAssistOnlyWhenItIsCritical(PvpRole role, int health, bool expected)
        {
            Assert.That(PvpRoles.JoinsKill(role, health), Is.EqualTo(expected));
        }
    }
}
