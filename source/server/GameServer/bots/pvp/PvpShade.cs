using System.Collections.Generic;
using System.Linq;
using DOL.AI.Brain;

namespace DOL.GS
{
    /// <summary>
    /// A Necromancer whose servant is up is a shade, and the game lets nobody attack a shade
    /// (AbstractServerRules.IsProtectedNecromancerShade: "You can't attack a shadowed necromancer!").
    /// What an enemy group fights of it is the servant. A group's enemies were the members of
    /// the other group, the Necromancer itself among them: it was called as the kill target and
    /// taken as a target by fighters, casters and healers alike. The owner's four evenings of
    /// 2026-12-10: a group had a shade as its kill target for 373 to 4,049 seconds an evening,
    /// its bots stood in their fight state with a shade as their target for 1,380 to 16,731
    /// bot-seconds against 154 to 1,504 with a servant, and of 1,202 blows and spells on a
    /// servant or a shade 15 were on the shade. The owner: "Bot will go for the shade
    /// instead of the summoned pet."
    ///
    /// So among a group's enemies the servant stands in the place of its Necromancer for as
    /// long as it is up, and counts as what its Necromancer is (PvpMember). The game's rule is
    /// left as it is.
    ///
    /// What they can strike they can put to sleep, and a shade does nothing without its servant.
    /// The owner's evening of 2026-12-11, the first with a Necromancer in their group ("I am
    /// not sure if the necromancer did something"): a Midgard Healer mezzed the servant three
    /// seconds into a fight of 144; it slept about 65 seconds, cast six debuffs and one
    /// lifedrain in the sixteen it was awake, and slept 46 more until it was attacked. The
    /// group's Sorcerer had its cure all along: the game lets a cure for mez land on a servant
    /// (a spell for a member of the realm, and RemoveSpellEffectHandler ends the mez on whoever
    /// it is cast on), but a bot looked for sleepers among the members of its group, and found
    /// a shade that was awake. So a bot that looks for a sleeper to wake looks at the
    /// <see cref="Body"/> of each member too.
    /// </summary>
    public static class PvpShade
    {
        /// <summary>What of a member an enemy can strike or put to sleep: the servant of a Necromancer that is a shade, anybody else itself.</summary>
        public static GameLiving Body(GameLiving member) =>
            member?.ControlledBrain?.Body is NecromancerPet { IsAlive: true, ObjectState: GameObject.eObjectState.Active } servant &&
            servant.CurrentRegion == member.CurrentRegion ? servant : member;

        /// <summary>A group's members as its enemies meet them (<see cref="Body"/>).</summary>
        public static List<GameLiving> Bodies(IEnumerable<GameLiving> members) => members.Select(Body).ToList();

        /// <summary>The member a living stands for: a Necromancer's servant its Necromancer, anybody else itself.</summary>
        public static GameLiving MemberOf(GameLiving living) =>
            living is NecromancerPet { Brain: IControlledBrain brain } && brain.GetLivingOwner() is { } owner ? owner : living;

        /// <summary>Whether a living is one of these enemies, itself or by the servant that stands for it.</summary>
        public static bool IsAmong(IEnumerable<GameLiving> enemies, GameLiving living) =>
            living != null && enemies != null && (enemies.Contains(living) || Body(living) is { } body && body != living && enemies.Contains(body));
    }
}
