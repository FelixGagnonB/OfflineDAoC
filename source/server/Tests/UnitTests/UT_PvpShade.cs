using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using DOL.AI.Brain;
using DOL.Database;
using DOL.GS;
using DOL.GS.PlayerClass;
using DOL.GS.ServerRules;
using NUnit.Framework;

namespace DOL.UnitTests
{
    /// <summary>Among a group's enemies a Necromancer's servant stands for its shade (bots/pvp/PvpShade.cs).</summary>
    [TestFixture, NonParallelizable]
    public class UT_PvpShade
    {
        private static readonly BindingFlags Hidden = BindingFlags.Instance | BindingFlags.NonPublic;
        private static readonly IObjectDatabase EmptyDatabase = DispatchProxy.Create<IObjectDatabase, UT_UnobservedConcentration.EmptyReads>();
        private GameServer _previousServer;
        private PetTestLanguageScope _language;
        private readonly List<GameLiving> _actors = new();

        private sealed class Server : GameServer
        {
            protected override IObjectDatabase DataBaseImpl => EmptyDatabase;
        }
        private sealed class Bot : GameBot
        {
            private Bot() : base((OfflineWorldBotRecord)null) { }
            public override bool IsAlive => Health > 0;
            public override int Health { get; set; }
            public override ICharacterClass CharacterClass => new ClassNecromancer();
        }
        private sealed class Fighter : GameBot
        {
            private Fighter() : base((OfflineWorldBotRecord)null) { }
            public override bool IsAlive => true;
            public override ICharacterClass CharacterClass => new ClassArmsman();
        }
        private sealed class Servant : NecromancerPet
        {
            private Servant() : base(null) { }
            public override int Health { get; set; }
            public override bool IsAlive => Health > 0;
        }
        private sealed class Brain : NecromancerPetBrain
        {
            public Brain(GameLiving owner) : base(owner) { }
            public override bool Stop() => true;
        }

        [SetUp]
        public void Setup()
        {
            _language = new PetTestLanguageScope();
            _previousServer = GameServer.Instance;
            GameServer.LoadTestDouble((Server)RuntimeHelpers.GetUninitializedObject(typeof(Server)));
        }

        [TearDown]
        public void Teardown()
        {
            foreach (GameLiving actor in _actors) ServiceObjectStore.Remove(actor.effectListComponent);
            _actors.Clear();
            GameServer.LoadTestDouble(_previousServer);
            _language.Dispose();
        }

        private T Actor<T>() where T : GameLiving
        {
            T actor = (T)RuntimeHelpers.GetUninitializedObject(typeof(T));
            actor.ObjectState = GameObject.eObjectState.Active;
            typeof(GameLiving).GetField("<TempProperties>k__BackingField", Hidden).SetValue(actor, new PropertyCollection());
            if (actor is GameNPC) typeof(GameNPC).GetField("m_brains", Hidden).SetValue(actor, new ArrayList());
            actor.effectListComponent = EffectListComponent.Create(actor);
            _actors.Add(actor);
            return actor;
        }

        private (Bot Necromancer, Servant Servant) NecromancerWithItsServant()
        {
            Bot necromancer = Actor<Bot>();
            necromancer.Health = 100;
            Servant servant = Actor<Servant>();
            servant.Health = 100;
            Brain brain = new(necromancer) { Body = servant };
            typeof(GameNPC).GetField("m_ownBrain", Hidden).SetValue(servant, brain);
            necromancer.InitControlledBrainArray(1);
            necromancer.ControlledBrain = brain;
            return (necromancer, servant);
        }

        [Test]
        public void TheServantStandsForItsShade()
        {
            var (necromancer, servant) = NecromancerWithItsServant();
            Fighter fighter = Actor<Fighter>();
            // The game's own rule, which is left as it is: nobody attacks the shade.
            Assert.That(AbstractServerRules.IsProtectedNecromancerShade(necromancer), Is.True);
            Assert.That(PvpShade.Body(necromancer), Is.SameAs(servant));
            Assert.That(PvpShade.Body(fighter), Is.SameAs(fighter), "anybody else is fought as itself");
            Assert.That(PvpShade.Body(null), Is.Null);
            Assert.That(PvpShade.Bodies([fighter, necromancer]), Is.EqualTo(new GameLiving[] { fighter, servant }));
        }

        [Test]
        public void WithItsServantDownTheNecromancerIsFoughtItself()
        {
            var (necromancer, servant) = NecromancerWithItsServant();
            servant.Health = 0;
            Assert.That(AbstractServerRules.IsProtectedNecromancerShade(necromancer), Is.False);
            Assert.That(PvpShade.Body(necromancer), Is.SameAs(necromancer));
            servant.Health = 100;
            servant.ObjectState = GameObject.eObjectState.Inactive;
            Assert.That(PvpShade.Body(necromancer), Is.SameAs(necromancer), "a servant that is not in the world");
        }

        [Test]
        public void AServantCountsAsItsNecromancer()
        {
            var (necromancer, servant) = NecromancerWithItsServant();
            Fighter fighter = Actor<Fighter>();
            Assert.That(PvpShade.MemberOf(servant), Is.SameAs(necromancer));
            Assert.That(PvpShade.MemberOf(fighter), Is.SameAs(fighter));
            Assert.That(PvpShade.MemberOf(null), Is.Null);
            // What a group weighs of an enemy, its class and whether it fights, it reads from the Necromancer.
            Assert.That(PvpMember.ClassOf(servant), Is.EqualTo(eCharacterClass.Necromancer));
            Assert.That(PvpMember.ArchetypeOf(servant), Is.EqualTo(PvpBuffArchetype.Caster));
            Assert.That(PvpMember.IsFighter(servant), Is.False);
        }

        [Test]
        public void AGroupsEnemiesHoldTheNecromancerByItsServant()
        {
            var (necromancer, servant) = NecromancerWithItsServant();
            Fighter fighter = Actor<Fighter>(), stranger = Actor<Fighter>();
            List<GameLiving> enemies = PvpShade.Bodies([fighter, necromancer]);
            Assert.That(enemies, Does.Not.Contain(necromancer));
            // A hit from the servant is its owner's (PvpRoam.IgnoresHit), and the owner is of the enemies by its servant.
            Assert.That(PvpShade.IsAmong(enemies, necromancer), Is.True);
            Assert.That(PvpShade.IsAmong(enemies, servant), Is.True);
            Assert.That(PvpShade.IsAmong(enemies, fighter), Is.True);
            Assert.That(PvpShade.IsAmong(enemies, stranger), Is.False);
            Assert.That(PvpShade.IsAmong(null, fighter), Is.False);
        }
    }
}
