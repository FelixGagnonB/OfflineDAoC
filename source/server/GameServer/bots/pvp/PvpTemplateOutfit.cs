using System;
using System.Collections.Generic;
using System.Linq;
using DOL.Database;

namespace DOL.GS
{
    /// <summary>What a build's template should reach, in order of need.</summary>
    public static class PvpTemplateNeeds
    {
        private static readonly eProperty[] Resists =
        [
            eProperty.Resist_Crush, eProperty.Resist_Slash, eProperty.Resist_Thrust,
            eProperty.Resist_Body, eProperty.Resist_Cold, eProperty.Resist_Heat,
            eProperty.Resist_Energy, eProperty.Resist_Matter, eProperty.Resist_Spirit,
        ];

        /// <param name="manaStat">The class's casting stat, or UNDEFINED for a pure fighter.</param>
        /// <param name="specToSkill">Maps a specialization line to its +skill property; SkillBase.SpecToSkill in the game.</param>
        public static IReadOnlyList<PvpTemplateNeed> For(PvpBuild build, eStat manaStat, Func<string, eProperty> specToSkill)
        {
            var needs = new List<PvpTemplateNeed>();
            void Stat(eProperty property, int priority)
            {
                if (property != eProperty.Undefined && needs.All(need => need.Property != property))
                    needs.Add(new(property, PvpBonusKind.Stat, PvpTemplateGenerator.StatCap, priority));
            }

            eProperty casting = manaStat == eStat.UNDEFINED ? eProperty.Undefined : (eProperty)manaStat;
            bool fighter = PvpBuffPlan.ArchetypeOf(build.Class) == PvpBuffArchetype.Melee;
            if (fighter)
            {
                Stat(eProperty.Strength, 1);
                Stat(eProperty.Constitution, 1);
                Stat(eProperty.Dexterity, 1);
            }
            else
            {
                Stat(casting, 1);
                Stat(eProperty.Dexterity, 1);
                Stat(eProperty.Constitution, 1);
            }
            needs.Add(new(eProperty.MaxHealth, PvpBonusKind.Hits, PvpTemplateGenerator.HitsCap, 1));

            // The two lines the build is made of first; lesser lines only once resists are in.
            int rank = 0;
            foreach (PvpSpecLine line in build.Lines.OrderByDescending(line => line.Level))
            {
                eProperty skill = specToSkill(line.Spec);
                if (skill == eProperty.Undefined || needs.Any(need => need.Property == skill))
                    continue;
                if (rank < 2)
                    needs.Add(new(skill, PvpBonusKind.Skill, PvpTemplateGenerator.SkillCap, 1));
                else if (line.Level >= 20)
                    needs.Add(new(skill, PvpBonusKind.Skill, PvpTemplateGenerator.SkillCap, 3));
                rank++;
            }

            foreach (eProperty resist in Resists)
                needs.Add(new(resist, PvpBonusKind.Resist, PvpTemplateGenerator.ResistCap, 2));

            if (fighter)
            {
                Stat(eProperty.Quickness, 3);
                Stat(casting, 3);
            }
            else if (build.SpecType == eSpecType.Instrument)
                Stat(eProperty.Strength, 3);
            return needs;
        }
    }

    /// <summary>Turns the gear a bot already wears into its template gear.</summary>
    public static class PvpTemplateOutfitter
    {
        /// <summary>
        /// Keeps each equipped item's kind and look, makes it a level-51, 100% quality piece and
        /// replaces its bonuses with the template's. The piece keeps the procs and the charges it
        /// came with (<see cref="KeepMagic"/>).
        /// </summary>
        public static PvpTemplate Outfit(GameBot bot, Func<string, eProperty> specToSkill = null)
        {
            // None of the 8v8 builds is an archer. A fighter handed a bow kept it as its active
            // weapon, which switched off every bonus on its real weapons (build audit, 2026-11-16).
            DbInventoryItem ranged = bot.Inventory?.GetItem(eInventorySlot.DistanceWeapon);
            if (ranged != null)
                bot.Inventory.RemoveItem(ranged);

            WearPowerPieces(bot);
            List<DbInventoryItem> worn = (bot.Inventory?.EquippedItems ?? []).ToList();
            IReadOnlyList<PvpTemplateNeed> needs = PvpTemplateNeeds.For(bot.PvpBuild,
                bot.CharacterClass?.ManaStat ?? eStat.UNDEFINED, specToSkill ?? SkillBase.SpecToSkill);
            // Casters hold their staff in the two-hand slot.
            bool twoHanded = bot.PvpBuild.TwoHanded || bot.PvpBuild.WeaponOne == eObjectType.Staff;
            PvpTemplate template = PvpTemplateGenerator.Generate(needs,
                PvpTemplateGenerator.SlotsFor(worn.Select(item => (eInventorySlot)item.SlotPosition), twoHanded));

            foreach (PvpTemplateItem plan in template.Items)
            {
                DbInventoryItem item = worn.First(candidate => candidate.SlotPosition == (int)plan.Slot);
                Apply(item, plan);
            }
            // One colour per realm on armour and cloak (owner, 2026-11-18: so that it is easier to
            // see who is from which realm when flying over a fight). Looks only: no bonus changes.
            int colour = RealmColour(bot.Realm);
            if (colour != 0)
            {
                foreach (DbInventoryItem item in worn.Where(item => (eInventorySlot)item.SlotPosition is eInventorySlot.HeadArmor or
                             eInventorySlot.HandsArmor or eInventorySlot.FeetArmor or eInventorySlot.TorsoArmor or eInventorySlot.LegsArmor or
                             eInventorySlot.ArmsArmor or eInventorySlot.Cloak))
                    item.Color = colour;
            }
            // A large shield is shown as a small one (ShownShieldModel). Looks only: it blocks as the shield it is.
            foreach (DbInventoryItem shield in worn.Where(item => item.Object_Type == (int)eObjectType.Shield))
                shield.Model = ShownShieldModel(shield.Type_Damage, shield.Model);
            // Only the weapons in hand count, and a new bot may start with its bow out: put the
            // build's own weapons in hand (this also recounts the item bonuses).
            bot.SwitchWeapon(twoHanded ? eActiveWeaponSlot.TwoHanded : eActiveWeaponSlot.Standard);
            bot.RefreshItemBonuses();
            bot.BroadcastLivingEquipmentUpdate();
            return template;
        }

        /// <summary>
        /// The pieces of a realm that give power, and where they are worn, best first: its level 50 stone (120
        /// power, one charge), its Twinkling Tiara (a fifth of the wearer's power, ten charges) and its Darkspire
        /// Arcane Cloak (30 power, ten charges). The owner, 2026-12-07: "Ideally, casters wants to have item with
        /// instant power in their template, like 2, while capping all their stats and resists". A caster wears
        /// <see cref="ChargePiecesWorn"/> of them: the stone, and the tiara where its head takes it, else the cloak.
        ///
        /// The cloak's charge is listed with a cast of three seconds, and was left out for that at first. The game
        /// runs no cast for the charge of a worn piece (GamePlayer.UseItemCharge starts the spell): it lands at
        /// once, as the stone's does. The owner, told: "that's also the case for casters? Any items shoul be
        /// adjusted for them ?"
        ///
        /// The caps are not touched: a template is made by slot, and these slots hold the bonuses they held.
        /// As the game has it (GamePlayer.UseSlot, UseItemCharge), a worn piece is discharged, not while stunned or
        /// mesmerized, and after one no other for two minutes: the second piece is more charges, not more power a
        /// minute.
        /// </summary>
        public static IReadOnlyList<(eInventorySlot Slot, string Item)> PowerPieces(eRealm realm) => realm switch
        {
            eRealm.Albion => [(eInventorySlot.Jewelry, "Pulsing_Fiery_Stone"), (eInventorySlot.HeadArmor, "Twinkling_Tiara1"), (eInventorySlot.Cloak, "Maleficent_Darkspire_Arcane_Cloak")],
            eRealm.Midgard => [(eInventorySlot.Jewelry, "Encrusted_Totem_of_Odin"), (eInventorySlot.HeadArmor, "Arcanite_Twinkling_Tiara"), (eInventorySlot.Cloak, "Villianous_Darkspire_Arcane_Cloak")],
            eRealm.Hibernia => [(eInventorySlot.Jewelry, "Precious_Crystal_of_Fintan"), (eInventorySlot.HeadArmor, "Twinkling_Tiara"), (eInventorySlot.Cloak, "Malevolent Darkspire Arcane Cloak")],
            _ => [],
        };

        /// <summary>
        /// The pieces of a realm that give endurance, and where they are worn: its level 50 stone (100 endurance,
        /// the whole of it, one charge) and its Darkspire Mighty Belt (20 endurance, ten charges). The owner,
        /// 2026-12-07: "Casters gets their items. Do fighter get charge items with endurence /use ?", and, told
        /// what the game has: "You can add the fighter endurence charge items. Elixir could also help". No worn
        /// piece is listed with endurance at once; these are listed with a cast of three seconds, which the game
        /// does not run for a worn piece (see <see cref="PowerPieces"/>).
        /// </summary>
        public static IReadOnlyList<(eInventorySlot Slot, string Item)> EndurancePieces(eRealm realm) => realm switch
        {
            eRealm.Albion => [(eInventorySlot.Jewelry, "Pulsing_Earthen_Stone"), (eInventorySlot.Waist, "Maleficent_Darkspire_Mighty_Belt")],
            eRealm.Midgard => [(eInventorySlot.Jewelry, "Encrusted_Totem_of_Heimdal"), (eInventorySlot.Waist, "Villianous_Darkspire_Mighty_Belt")],
            eRealm.Hibernia => [(eInventorySlot.Jewelry, "Precious_Crystal_of_Arduina"), (eInventorySlot.Waist, "Malevolent_Darkspire_Mighty_Belt")],
            _ => [],
        };

        /// <summary>
        /// The elixir a fighter of a realm carries in its pack: the Elixir of Instant Endurance its alchemist has
        /// (PvpPotionSeller: 40 endurance at once, ten charges, every 180 seconds). Null where there is none.
        /// </summary>
        public static string EnduranceElixir(eRealm realm) => realm switch
        {
            eRealm.Albion => "Elixir_of_Instant_Endurance",
            eRealm.Midgard => "Elixir_of_Instant_Endurance2",
            eRealm.Hibernia => "Elixir_of_Instant_Endurance3",
            _ => null,
        };

        /// <summary>How many of its realm's pieces a build wears.</summary>
        public const int ChargePiecesWorn = 2;

        /// <summary>Who wears the power pieces: a build that casts or heals, not one that fights.</summary>
        public static bool WearsPowerPieces(PvpBuild build) => build != null && PvpBuffPlan.ArchetypeOf(build) != PvpBuffArchetype.Melee;

        /// <summary>Who wears the endurance pieces and carries the elixir: a build that fights.</summary>
        public static bool WearsEndurancePieces(PvpBuild build) => build != null && PvpBuffPlan.ArchetypeOf(build) == PvpBuffArchetype.Melee;

        /// <summary>
        /// Whether a piece goes where the bot wears a piece of that kind. A stone, a cloak and a belt do, on
        /// anybody. The tiara is chain in Albion and Midgard and scale in Hibernia: it goes on a head that wears
        /// that armour (a Cleric, a Healer, a Shaman, a Druid, a Warden) and not on one in cloth or reinforced,
        /// which the game does not let wear it.
        /// </summary>
        /// <param name="worn">The kind of the piece worn in that slot, or null when the slot is empty.</param>
        public static bool PowerPieceFits(eInventorySlot slot, eObjectType piece, eObjectType? worn) =>
            slot != eInventorySlot.HeadArmor || worn == piece;

        /// <summary>
        /// Which of a realm's pieces a bot wears: the first <see cref="ChargePiecesWorn"/> that fit it.
        /// </summary>
        /// <param name="fits">Whether each piece, in order, fits the bot (and the item table has it).</param>
        public static List<int> PiecesWorn(IReadOnlyList<bool> fits) =>
            Enumerable.Range(0, fits.Count).Where(piece => fits[piece]).Take(ChargePiecesWorn).ToList();

        /// <summary>
        /// Puts its realm's pieces on a build, in place of what it had there: power on one that casts or heals,
        /// endurance on one that fights, and the elixir in the fighter's pack. Each worn piece is the bot's own
        /// copy: the outfit writes its bonuses on the piece, and every bot of the realm has this one. A piece the
        /// item table does not have is left out, and the bot keeps what it wore.
        /// </summary>
        private static void WearPowerPieces(GameBot bot)
        {
            if (bot.Inventory == null || bot.PvpBuild == null)
                return;
            bool fights = WearsEndurancePieces(bot.PvpBuild);
            var pieces = fights ? EndurancePieces(bot.Realm) : PowerPieces(bot.Realm);
            List<DbItemTemplate> rows = pieces.Select(piece => GameServer.Database.FindObjectByKey<DbItemTemplate>(piece.Item)).ToList();
            List<bool> fits = pieces.Select((piece, at) => rows[at] != null && PowerPieceFits(piece.Slot, (eObjectType)rows[at].Object_Type,
                bot.Inventory.GetItem(piece.Slot) is { } worn ? (eObjectType)worn.Object_Type : null)).ToList();
            foreach (int at in PiecesWorn(fits))
            {
                if (bot.Inventory.GetItem(pieces[at].Slot) is { } old)
                    bot.Inventory.RemoveItem(old);
                bot.Inventory.AddItem(pieces[at].Slot, GameInventoryItem.Create(new DbItemUnique(rows[at]) { AllowAdd = false }));
            }
            // (A potion's row is not written on, so the pack holds the game's own.)
            if (fights && EnduranceElixir(bot.Realm) is { } elixir &&
                bot.Inventory.GetItemRange(eInventorySlot.FirstBackpack, eInventorySlot.LastBackpack).All(item => item.Id_nb != elixir) &&
                GameServer.Database.FindObjectByKey<DbItemTemplate>(elixir) is { } potion)
                bot.Inventory.AddItem(eInventorySlot.FirstEmptyBackpack, GameInventoryItem.Create(potion));
        }

        /// <summary>The small round shield of the three realms' old gear, which takes a guild's emblem.</summary>
        public const int SmallShieldModel = 59;

        /// <summary>
        /// What an 8v8 bot's shield looks like: a large shield (size 3) as a small one, any other as it is. The owner,
        /// 2026-11-29: "could you change all bot large shield for small shield? They just need a shield to slam. The
        /// Midgard Troll large shield is bigger than the model, it's quite hilarious". The look only: on this server a
        /// shield blocks as many attackers a round as its size (GameLiving.TryBlock), and the fighters that guard
        /// (a Paladin, a Warrior or Hero beside its ward) would block one where they block three, so the item stays
        /// the large shield it is.
        /// </summary>
        public static int ShownShieldModel(int size, int model) => size >= 3 ? SmallShieldModel : model;

        /// <summary>Albion red, Midgard blue, Hibernia green: the old dyes, which take on cloth, leather and metal alike.</summary>
        public static int RealmColour(eRealm realm) => realm switch
        {
            eRealm.Albion => (int)eColor.Old_Red,
            eRealm.Midgard => (int)eColor.Old_Blue,
            eRealm.Hibernia => (int)eColor.Old_Green,
            _ => 0,
        };

        /// <summary>
        /// A piece keeps what it does besides its bonuses: the procs of a weapon, the procs of armour struck (an
        /// ablative among them) and the charges of any piece. The owner, 2026-12-07: "template items should not
        /// remove charge and proc. Similarly, if template item have ablative,it should always not be removed". Until
        /// then all three were taken off every piece, "so every 8v8 bot starts from the same plain crafted gear".
        ///
        /// Only a proc or a charge this server has no spell for is taken off. Of the weapons a level 50 bot is given
        /// from, 1,006 have a proc and 653 of those name a spell the game does not have (the play install's item
        /// table, 2026-12-07): it does nothing, and a player's every blow with such a weapon writes an error in the
        /// server's log (GameLiving.CheckWeaponMagicalEffect).
        ///
        /// A proc that strikes an area is taken off too. The owner, 2026-12-13, told that the area heat proc on
        /// their Hero's weapon had woken five sleeping enemies that were not the called target in four evenings:
        /// "I would remove that weapon aoe proc". Of the items of level 45 and over, 113 have such a proc, 107 of
        /// them weapons: seven spells, each with a radius of 350 or 700 around the enemy struck (the scrim copy's
        /// item table, that day). A charge with an area stays: its wearer chooses when to use it.
        /// </summary>
        /// <param name="hasSpell">Whether the server has a spell of that number.</param>
        /// <param name="strikesAnArea">Whether the spell of that number strikes around its target; left out, none does.</param>
        public static void KeepMagic(DbInventoryItem item, Func<int, bool> hasSpell, Func<int, bool> strikesAnArea = null)
        {
            bool Goes(int proc) => !hasSpell(proc) || strikesAnArea?.Invoke(proc) == true;
            if (item.ProcSpellID != 0 && Goes(item.ProcSpellID))
                item.ProcSpellID = 0;
            if (item.ProcSpellID1 != 0 && Goes(item.ProcSpellID1))
                item.ProcSpellID1 = 0;
            if (item.SpellID != 0 && !hasSpell(item.SpellID))
                item.SpellID = item.Charges = 0;
            if (item.SpellID1 != 0 && !hasSpell(item.SpellID1))
                item.SpellID1 = item.Charges1 = 0;
        }

        private static bool HasSpell(int spell) => SkillBase.GetSpellByID(spell) != null;

        private static bool StrikesAnArea(int spell) => SkillBase.GetSpellByID(spell) is { Radius: > 0 };

        /// <param name="hasSpell">Whether the server has a spell of that number; left out, the server is asked.</param>
        /// <param name="strikesAnArea">Whether the spell of that number strikes around its target; left out with <paramref name="hasSpell"/>, the server is asked.</param>
        public static void Apply(DbInventoryItem item, PvpTemplateItem plan, Func<int, bool> hasSpell = null, Func<int, bool> strikesAnArea = null)
        {
            item.Level = PvpTemplateGenerator.ItemLevel;
            item.Quality = 100;
            item.Condition = item.MaxCondition;
            item.Durability = item.MaxDurability;

            var slot = (eInventorySlot)item.SlotPosition;
            bool armour = slot is eInventorySlot.HeadArmor or eInventorySlot.HandsArmor or eInventorySlot.FeetArmor or
                eInventorySlot.TorsoArmor or eInventorySlot.LegsArmor or eInventorySlot.ArmsArmor;
            bool weapon = slot is eInventorySlot.RightHandWeapon or eInventorySlot.LeftHandWeapon or
                    eInventorySlot.TwoHandWeapon or eInventorySlot.DistanceWeapon &&
                item.Object_Type is not ((int)eObjectType.Shield or (int)eObjectType.Instrument);
            // The same level formulas the item generator uses (GeneratedUniqueItem).
            if (armour)
            {
                item.DPS_AF = item.Object_Type == (int)eObjectType.Cloth ? item.Level : item.Level * 2;
                // The absorb of its armor class, which is what the hit piece gives a player.
                item.SPD_ABS = AbsorbOf((eObjectType)item.Object_Type);
            }
            else if (weapon)
                item.DPS_AF = (int)((item.Level * 0.3 + 1.2) * 10);
            // The to-hit bonus of top-quality level 51 gear, on armor and weapons alike, so the two
            // cancel in the miss chance as they do between equally equipped players.
            if (armour || weapon)
                item.Bonus = 35;

            KeepMagic(item, hasSpell ?? HasSpell, strikesAnArea ?? (hasSpell == null ? StrikesAnArea : null));
            item.ExtraBonus = item.ExtraBonusType = 0;
            (item.Bonus1, item.Bonus1Type) = At(plan, 0);
            (item.Bonus2, item.Bonus2Type) = At(plan, 1);
            (item.Bonus3, item.Bonus3Type) = At(plan, 2);
            (item.Bonus4, item.Bonus4Type) = At(plan, 3);
            // A caster's staff focuses every line at 50, as a crafted focus staff does.
            bool staff = item.Object_Type == (int)eObjectType.Staff;
            (item.Bonus5, item.Bonus5Type) = staff ? (50, (int)eProperty.AllFocusLevels) : (0, 0);
            item.Bonus6 = item.Bonus6Type = 0;
            item.Bonus7 = item.Bonus7Type = 0;
            item.Bonus8 = item.Bonus8Type = 0;
            item.Bonus9 = item.Bonus9Type = 0;
            item.Bonus10 = item.Bonus10Type = 0;
        }

        public static int AbsorbOf(eObjectType armor) => armor switch
        {
            eObjectType.Leather => 10,
            eObjectType.Studded or eObjectType.Reinforced => 19,
            eObjectType.Chain or eObjectType.Scale => 27,
            eObjectType.Plate => 34,
            _ => 0,   // cloth
        };

        private static (int Value, int Type) At(PvpTemplateItem plan, int index) =>
            index < plan.Bonuses.Count ? (plan.Bonuses[index].Value, (int)plan.Bonuses[index].Property) : (0, 0);
    }
}
