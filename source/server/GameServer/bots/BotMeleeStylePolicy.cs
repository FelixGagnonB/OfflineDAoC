using DOL.Database;
using DOL.GS.Styles;

namespace DOL.GS
{
    /// <summary>Shared companion/world-bot selection; native openings and costs remain authoritative.</summary>
    public static class BotMeleeStylePolicy
    {
        public static bool IsEligible(Style style) => style != null &&
            style.OpeningRequirementType != Style.eOpening.Positional && !style.StealthRequirement;

        public static bool Better(Style candidate, Style current) => current == null ||
            candidate.GrowthRate > current.GrowthRate ||
            candidate.GrowthRate == current.GrowthRate && candidate.Level > current.Level;

        // An 8v8 fighter counts the damage a style does besides its growth (PvpStylePolicy.Worth): the Reaver's Leviathan.
        private static bool BetterFor(GameBot bot, Style candidate, Style current)
        {
            if (!bot.IsPvpBot || current == null)
                return Better(candidate, current);
            int classId = bot.CharacterClass?.ID ?? 0;
            double worth = PvpStylePolicy.Worth(candidate, classId), other = PvpStylePolicy.Worth(current, classId);
            return worth > other || worth == other && candidate.Level > current.Level;
        }

        public static DbInventoryItem Weapon(GameBot bot, Style style) =>
            style?.WeaponTypeRequirement == (int)eObjectType.Shield && bot.ActiveWeaponSlot == eActiveWeaponSlot.Standard
                ? bot.Inventory.GetItem(eInventorySlot.LeftHandWeapon) : bot.ActiveWeapon;

        public static bool Usable(GameBot bot, Style style, AttackData lastAttack) =>
            // 8v8 bots: a taunt only where it is the line's style without an opening, a shield's stun only where it lands, positional styles allowed.
            (bot.IsPvpBot ? style != null && !style.StealthRequirement && PvpStylePolicy.Allows(bot, style) : IsEligible(style)) &&
            style.Level <= bot.Level &&
            MatchesWeapon(style, bot.ActiveWeapon, bot.Inventory.GetItem(eInventorySlot.LeftHandWeapon), bot.ActiveWeaponSlot) &&
            StyleProcessor.CheckEnduranceCost(bot, Weapon(bot, style), style) &&
            // (CheckStyleStun refuses a stun style while its own stun is on the target: not for a line that swings it for the damage.)
            (bot.IsPvpBot && PvpStylePolicy.StunStyleIsSwungForItsDamage(style) || bot.CheckStyleStun(style)) &&
            StyleProcessor.CanUseStyle(lastAttack, bot, style, Weapon(bot, style));

        public static bool MatchesWeapon(Style style, DbInventoryItem primary, DbInventoryItem left, eActiveWeaponSlot slot)
        {
            if (style == null || primary == null || slot == eActiveWeaponSlot.Distance) return false;
            if (style.WeaponTypeRequirement == Style.SpecialWeaponType.DualWield)
            {
                if (slot != eActiveWeaponSlot.Standard || left == null ||
                    primary.Item_Type is not Slot.RIGHTHAND and not Slot.LEFTHAND ||
                    left.Object_Type == (int)eObjectType.Shield) return false;
                if (style.Spec == Specs.HandToHand)
                    return primary.Object_Type == (int)eObjectType.HandToHand && left.Object_Type == (int)eObjectType.HandToHand;
                if (style.Spec == Specs.Left_Axe) return left.Object_Type is (int)eObjectType.LeftAxe or (int)eObjectType.Axe;
                return GlobalConstants.IsWeapon(left.Object_Type);
            }
            if (style.WeaponTypeRequirement == Style.SpecialWeaponType.AnyWeapon)
                return GlobalConstants.IsWeapon(primary.Object_Type) && primary.Object_Type != (int)eObjectType.Shield;
            if (style.WeaponTypeRequirement == (int)eObjectType.Shield)
                return slot == eActiveWeaponSlot.Standard && left?.Object_Type == (int)eObjectType.Shield;
            eObjectType type = primary.Object_Type == (int)eObjectType.LeftAxe ? eObjectType.Axe : (eObjectType)primary.Object_Type;
            return GameServer.ServerRules.IsObjectTypesEqual((eObjectType)style.WeaponTypeRequirement, type);
        }

        public static Style Select(GameBot bot, AttackData lastAttack, bool preserveQueued = true)
        {
            if (bot?.Styles == null || !BotWeaponStats.FitsConfiguredSlot(bot, bot.ActiveWeapon,
                    bot.ActiveWeaponSlot == eActiveWeaponSlot.TwoHanded ? eInventorySlot.TwoHandWeapon : eInventorySlot.RightHandWeapon) ||
                bot.ActiveWeaponSlot == eActiveWeaponSlot.Distance)
                return null;
            // An 8v8 fighter told to stop its target looks for a stun or a snare first.
            bool control = bot.IsPvpBot && bot.Brain is DOL.AI.Brain.BotBrain { PvpWantsControlStyle: true };
            // Preserve a deliberate tank taunt, but revalidate at the actual swing. A style queued
            // for the fighter's last target is not kept when this one is to be stopped and that
            // style does not stop it: the first swing of a peel is the Slam, not what was left over.
            Style queued = bot.styleComponent.NextCombatStyle;
            // An 8v8 fighter that took its shield out for the Slam throws the Slam (PvpWeaponSwap.cs).
            if (bot.IsPvpBot && PvpWeaponSwap.SlamNow(bot) is { } slam && Usable(bot, slam, lastAttack))
                return slam;
            // An 8v8 fighter of a slow level did not press a style for this swing (PvpHands). Asked at the swing, not when one is queued.
            if (preserveQueued && PvpHands.SwingsPlain(bot))
            {
                bot.styleComponent.NextCombatBackupStyle = null;
                return null;
            }
            // An 8v8 bot chooses again at the swing: the style its brain queued a moment ago was the best from where it
            // stood then, and a fighter that has since walked behind its target would still swing the one for the front.
            if (preserveQueued && !bot.IsPvpBot && Usable(bot, queued, lastAttack)) return queued;
            Style best = null;
            Style anytime = null;
            var usable = control ? new System.Collections.Generic.List<Style>() : null;
            foreach (Style style in bot.Styles)
            {
                if (!Usable(bot, style, lastAttack)) continue;
                usable?.Add(style);
                if (BetterFor(bot, style, best)) best = style;
                if (SavageBotCombatPolicy.IsReliableAnytimeStyle(style) && Better(style, anytime)) anytime = style;
            }
            bot.styleComponent.NextCombatBackupStyle = anytime;
            if (usable != null && PvpStylePolicy.ControlStyle(bot, usable) is { } stopper)
                return stopper;
            return best;
        }
    }
}
