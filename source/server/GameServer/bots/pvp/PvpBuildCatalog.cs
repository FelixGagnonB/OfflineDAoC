using System;
using System.Collections.Generic;
using System.Linq;

namespace DOL.GS
{
    /// <summary>A named 8v8 group: eight builds of one realm.</summary>
    /// <param name="Places">
    /// For a guild's eight of an evening: each member's place among the guild's members of its build (PvpGuildBench.Tonight), by
    /// which its name and realm points are kept. Null: its place among the eight.
    /// </param>
    public sealed record PvpGroupTemplate(string Id, eRealm Realm, IReadOnlyList<string> BuildIds, IReadOnlyList<int> Places = null)
    {
        public int PlaceOf(int index) => Places != null && index < Places.Count ? Places[index] : PvpRoster.PlaceOf(BuildIds, index);
    }

    /// <summary>
    /// The level-50 builds and meta groups of the 8v8 mode (docs/PVP-8V8-ROADMAP.md, M1.1).
    /// One line per build so the owner can retune a spec in place; the unit tests check that
    /// every build fits its class's specialization points.
    /// </summary>
    public static class PvpBuildCatalog
    {
        private static PvpSpecLine L(string spec, int level) => new(spec, level);

        private static PvpBuild Caster(string id, eCharacterClass c, eSpecType type, params PvpSpecLine[] lines) =>
            new(id, c, type, eObjectType.Staff, eObjectType.GenericItem, false, lines);

        private static PvpBuild Melee(string id, eCharacterClass c, eSpecType type, eObjectType one, eObjectType two,
            bool twoHanded, params PvpSpecLine[] lines) => new(id, c, type, one, two, twoHanded, lines);

        // There are no buffbots, so one member of each group is its buffer. The owner's standard
        // (2026-11-16) is the second-best ("yellow") Str/Con and Dex/Qui on every member, which
        // keeps the buffer a useful healer and costs less concentration than the best ("red").
        // Spell levels, best / second best (spell table read 2026-11-16):
        //   Cleric Enhancement  Dex/Qui 50 / 40, Str/Con 46 / 35, armour 44 / 34, acuity 42 / 31
        //   Druid Nurture       Dex/Qui 49 / 39, Str/Con 44 / 34, haste 50 / 40, acuity 42 / 31
        //   Shaman Augmentation Dex/Qui 47 / 37, Str/Con 46 / 36, acuity 42 / 31, endurance 42
        // So 42 in the line gives yellow Dex/Qui and Str/Con and the best acuity. The Shaman is a
        // buffer first and took 47 for the best of all three, until the owner, 2026-11-20: "I'd
        // change the shaman spec to have that instant pbaoe disease. It's somewhat common to see
        // a shaman run and pbaoe disease then kite". That is Cave 27 (Mold Cloud: no cast time,
        // 350 units around the Shaman, every 8 seconds; Mold Burst is 37, Mold Explosion 47), so
        // the group's Shaman has Augmentation 46: the best Str/Con still, and yellow Dex/Qui.
        // The single-stat and base armour buffs are baseline: any level-50 Cleric, Druid, Healer
        // or Shaman casts the best one whatever its spec.
        public static readonly IReadOnlyList<PvpBuild> Builds =
        [
            // ---- Albion
            Melee("cleric-rejuv", eCharacterClass.Cleric, eSpecType.RejuvCleric, eObjectType.CrushingWeapon, eObjectType.GenericItem, false,
                L(Specs.Rejuvenation, 46), L(Specs.Enhancement, 28), L(Specs.Smite, 4)),
            Melee("cleric-enhance", eCharacterClass.Cleric, eSpecType.EnhanceCleric, eObjectType.CrushingWeapon, eObjectType.GenericItem, false,
                L(Specs.Enhancement, 42), L(Specs.Rejuvenation, 33), L(Specs.Smite, 7)),
            Caster("sorcerer-mind", eCharacterClass.Sorcerer, eSpecType.MindSorc,
                L(Specs.Mind_Magic, 40), L(Specs.Body_Magic, 35), L(Specs.Matter_Magic, 8)),
            Melee("minstrel", eCharacterClass.Minstrel, eSpecType.Instrument, eObjectType.SlashingWeapon, eObjectType.GenericItem, false,
                L(Specs.Instruments, 47), L(Specs.Slash, 44), L(Specs.Stealth, 13)),
            Caster("theurgist-air", eCharacterClass.Theurgist, eSpecType.AirTheur,
                L(Specs.Wind_Magic, 45), L(Specs.Earth_Magic, 28), L(Specs.Cold_Magic, 9)),
            Melee("paladin", eCharacterClass.Paladin, eSpecType.OneHandAndShield, eObjectType.SlashingWeapon, eObjectType.TwoHandedWeapon, false,
                L(Specs.Chants, 46), L(Specs.Shields, 42), L(Specs.Slash, 39), L(Specs.Parry, 20)),
            Melee("armsman-polearm", eCharacterClass.Armsman, eSpecType.TwoHandHybrid, eObjectType.SlashingWeapon, eObjectType.PolearmWeapon, true,
                L(Specs.Polearms, 50), L(Specs.Shields, 42), L(Specs.Slash, 39), L(Specs.Parry, 6)),
            // The three-line utility Cabalist (owner, 2026-11-18). Each level is where a spell is
            // gained (spell table read that day): Body 34 the disease, Spirit 33 the 30% body
            // resistance debuff (and the best simulacrum, at 32), Matter 25 the 45% nearsight,
            // which Albion's group had none of. The lifedrain it kills with is baseline.
            Caster("cabalist-tri", eCharacterClass.Cabalist, eSpecType.BodyCab,
                L(Specs.Body_Magic, 34), L(Specs.Spirit_Magic, 33), L(Specs.Matter_Magic, 25)),
            Melee("mercenary", eCharacterClass.Mercenary, eSpecType.DualWield, eObjectType.SlashingWeapon, eObjectType.SlashingWeapon, false,
                L(Specs.Dual_Wield, 50), L(Specs.Slash, 50), L(Specs.Parry, 28)),
            Caster("wizard-fire", eCharacterClass.Wizard, eSpecType.FireWiz,
                L(Specs.Fire_Magic, 48), L(Specs.Earth_Magic, 24), L(Specs.Cold_Magic, 6)),

            Melee("buffbot-cleric", eCharacterClass.Cleric, eSpecType.EnhanceCleric, eObjectType.CrushingWeapon, eObjectType.GenericItem, false,
                L(Specs.Enhancement, 50), L(Specs.Rejuvenation, 20), L(Specs.Smite, 4)),

            // The second specs, and the classes that had no build (2026-11-30, the owner: "2 8v8 spec per classes", the stealthers and
            // archers aside), so the companions of /8v8 guild lineup can be any class. The assistant's picks from what each line gives
            // at 1.65, and the owner's to correct. Each spends its class's points (the unit tests check). The classes that had no build
            // before (Friar, Necromancer, Reaver, Thane, Animist, Valewalker) were each watched in bot fights and set right on 2026-12-04.
            Melee("friar-rejuv", eCharacterClass.Friar, eSpecType.RejuvFriar, eObjectType.Staff, eObjectType.GenericItem, false,
                L(Specs.Rejuvenation, 44), L(Specs.Staff, 40), L(Specs.Enhancement, 22), L(Specs.Parry, 17)),
            // The staff Friar fights (the owner, 2026-12-04, kept this spec for its heal over time): as a healer it swung
            // three to ten times a fight and did a tenth of an Armsman's damage.
            new PvpBuild("friar-staff", eCharacterClass.Friar, eSpecType.StaffFriar, eObjectType.Staff, eObjectType.GenericItem, false,
                L(Specs.Staff, 50), L(Specs.Enhancement, 30), L(Specs.Rejuvenation, 30)) { Fights = true },
            Caster("necromancer-pain", eCharacterClass.Necromancer, eSpecType.PainworkingNecro,
                L(Specs.Painworking, 42), L(Specs.Deathsight, 30), L(Specs.Death_Servant, 14)),
            Caster("necromancer-sight", eCharacterClass.Necromancer, eSpecType.DeathsightNecro,
                L(Specs.Deathsight, 40), L(Specs.Painworking, 30), L(Specs.Death_Servant, 18)),
            Melee("reaver-flex", eCharacterClass.Reaver, eSpecType.OneHandAndShield, eObjectType.Flexible, eObjectType.GenericItem, false,
                L(Specs.Flexible, 50), L(Specs.Soulrending, 40), L(Specs.Shields, 32), L(Specs.Parry, 26)),
            Melee("reaver-soul", eCharacterClass.Reaver, eSpecType.OneHandAndShield, eObjectType.Flexible, eObjectType.GenericItem, false,
                L(Specs.Soulrending, 50), L(Specs.Flexible, 44), L(Specs.Shields, 30), L(Specs.Parry, 18)),
            // (Body 45 since 2026-12-11: at 44 it was one level short of Mind Flay, 209 for 29 power where the lifedrain
            // of the base line does 179 for 33; nothing of its Matter line sits between 29 and 30.)
            // It kills with the casters (its part, and its leanings in PvpWeights.BuildLean): played as the class's
            // controller it cast a mez of the fourth level 94 times in three bot fights, half of them resisted, and did
            // 947 damage in all, where the other casters of its group did 13,000 to 36,000 (2026-12-04).
            new PvpBuild("sorcerer-body", eCharacterClass.Sorcerer, eSpecType.BodySorc, eObjectType.Staff, eObjectType.GenericItem, false,
                L(Specs.Body_Magic, 45), L(Specs.Matter_Magic, 29), L(Specs.Mind_Magic, 6)) { Role = PvpRole.Assist },
            Caster("theurgist-ice", eCharacterClass.Theurgist, eSpecType.IceTheur,
                L(Specs.Cold_Magic, 44), L(Specs.Earth_Magic, 28), L(Specs.Wind_Magic, 12)),
            // Earth: its elementals stand a minute where an air sprite stands twenty seconds, at the same power
            // (2026-12-11, for the owner's caster group, which stood out of power).  *Tried in bot fights only.*
            Caster("theurgist-earth", eCharacterClass.Theurgist, eSpecType.EarthTheur,
                L(Specs.Earth_Magic, 45), L(Specs.Wind_Magic, 29), L(Specs.Cold_Magic, 6)),
            Melee("paladin-2h", eCharacterClass.Paladin, eSpecType.TwoHandHybrid, eObjectType.SlashingWeapon, eObjectType.TwoHandedWeapon, true,
                L(Specs.Chants, 40), L(Specs.Two_Handed, 50), L(Specs.Parry, 34), L(Specs.Shields, 23)),
            Melee("armsman-slash", eCharacterClass.Armsman, eSpecType.OneHandAndShield, eObjectType.SlashingWeapon, eObjectType.GenericItem, false,
                L(Specs.Slash, 50), L(Specs.Shields, 48), L(Specs.Parry, 32)),
            Caster("cabalist-matter", eCharacterClass.Cabalist, eSpecType.MatterCab,
                L(Specs.Matter_Magic, 45), L(Specs.Body_Magic, 28), L(Specs.Spirit_Magic, 8)),
            Melee("mercenary-shield", eCharacterClass.Mercenary, eSpecType.OneHandAndShield, eObjectType.SlashingWeapon, eObjectType.GenericItem, false,
                L(Specs.Slash, 50), L(Specs.Shields, 50), L(Specs.Parry, 28)),
            Caster("wizard-ice", eCharacterClass.Wizard, eSpecType.IceWiz,
                L(Specs.Cold_Magic, 47), L(Specs.Earth_Magic, 24), L(Specs.Fire_Magic, 10)),
            Melee("minstrel-song", eCharacterClass.Minstrel, eSpecType.Instrument, eObjectType.ThrustWeapon, eObjectType.GenericItem, false,
                L(Specs.Instruments, 50), L(Specs.Thrust, 40), L(Specs.Stealth, 15)),

            // ---- Midgard
            Melee("buffbot-shaman", eCharacterClass.Shaman, eSpecType.AugShaman, eObjectType.Hammer, eObjectType.GenericItem, false,
                L(Specs.Augmentation, 48), L(Specs.Subterranean, 24), L(Specs.Mending, 6)),
            Melee("healer-pac", eCharacterClass.Healer, eSpecType.PacHealer, eObjectType.Hammer, eObjectType.GenericItem, false,
                L(Specs.Pacification, 44), L(Specs.Mending, 31), L(Specs.Augmentation, 4)),
            Melee("healer-mend", eCharacterClass.Healer, eSpecType.MendHealer, eObjectType.Hammer, eObjectType.GenericItem, false,
                L(Specs.Mending, 40), L(Specs.Augmentation, 36), L(Specs.Pacification, 4)),
            Melee("shaman-aug", eCharacterClass.Shaman, eSpecType.AugShaman, eObjectType.Hammer, eObjectType.GenericItem, false,
                L(Specs.Augmentation, 46), L(Specs.Subterranean, 27), L(Specs.Mending, 8)),
            Melee("skald", eCharacterClass.Skald, eSpecType.Mid, eObjectType.Sword, eObjectType.GenericItem, false,
                L(Specs.Battlesongs, 46), L(Specs.Sword, 44), L(Specs.Parry, 17)),
            Caster("runemaster-rune", eCharacterClass.Runemaster, eSpecType.RuneRune,
                L(Specs.Runecarving, 47), L(Specs.Suppression, 26), L(Specs.Darkness, 5)),
            Melee("savage", eCharacterClass.Savage, eSpecType.DualWield, eObjectType.HandToHand, eObjectType.HandToHand, false,
                L(Specs.Savagery, 49), L(Specs.HandToHand, 44), L(Specs.Parry, 4)),
            Melee("berserker", eCharacterClass.Berserker, eSpecType.LeftAxe, eObjectType.Axe, eObjectType.Axe, false,
                L(Specs.Left_Axe, 50), L(Specs.Axe, 44), L(Specs.Parry, 37)),
            // A two-handed hammer for damage, shield and one-hander for Slam and guard (owner,
            // 2026-11-19: the same as the Hero; PvpWeaponSwap.cs). Midgard's two-handers use the
            // one-hander's line, so the lines are the ones it had.
            Melee("warrior", eCharacterClass.Warrior, eSpecType.Mid, eObjectType.Hammer, eObjectType.GenericItem, true,
                L(Specs.Hammer, 50), L(Specs.Shields, 42), L(Specs.Parry, 39)),
            Caster("spiritmaster-dark", eCharacterClass.Spiritmaster, eSpecType.DarkSpirit,
                L(Specs.Darkness, 47), L(Specs.Suppression, 26), L(Specs.Summoning, 5)),
            // Suppression for the lifedrain that needs no cast (four seconds between two, the strongest at 47), the
            // healing servants and the absorption buff for a fighter (46); Darkness to 26 for the body resistance
            // debuff that needs no cast; the commander is of the base line. 1,491 of a caster's 1,494 points. The
            // owner, 2026-11-26, asked which spec for this server, and who it replaces in Midgard's group: "either
            // berserker or savage. probably berserker" (the group mid-bd, below).
            Caster("bonedancer-supp", eCharacterClass.Bonedancer, eSpecType.SuppBone,
                L(Specs.Suppression, 47), L(Specs.Darkness, 26), L(Specs.BoneArmy, 5)),

            Melee("shaman-mend", eCharacterClass.Shaman, eSpecType.MendShaman, eObjectType.Hammer, eObjectType.GenericItem, false,
                L(Specs.Mending, 44), L(Specs.Augmentation, 28), L(Specs.Subterranean, 13)),
            Melee("skald-axe", eCharacterClass.Skald, eSpecType.Mid, eObjectType.Axe, eObjectType.GenericItem, false,
                L(Specs.Battlesongs, 44), L(Specs.Axe, 44), L(Specs.Parry, 21)),
            Caster("runemaster-dark", eCharacterClass.Runemaster, eSpecType.DarkRune,
                L(Specs.Darkness, 44), L(Specs.Runecarving, 30), L(Specs.Suppression, 7)),
            Melee("savage-sword", eCharacterClass.Savage, eSpecType.OneHanded, eObjectType.Sword, eObjectType.GenericItem, false,
                L(Specs.Sword, 50), L(Specs.Savagery, 40), L(Specs.Parry, 15)),
            Melee("berserker-parry", eCharacterClass.Berserker, eSpecType.LeftAxe, eObjectType.Axe, eObjectType.Axe, false,
                L(Specs.Axe, 50), L(Specs.Left_Axe, 38), L(Specs.Parry, 43)),
            Melee("warrior-sword", eCharacterClass.Warrior, eSpecType.OneHandAndShield, eObjectType.Sword, eObjectType.GenericItem, false,
                L(Specs.Sword, 50), L(Specs.Shields, 46), L(Specs.Parry, 34)),
            Caster("spiritmaster-summ", eCharacterClass.Spiritmaster, eSpecType.SummSpirit,
                L(Specs.Summoning, 44), L(Specs.Darkness, 30), L(Specs.Suppression, 8)),
            Caster("bonedancer-army", eCharacterClass.Bonedancer, eSpecType.ArmyBone,
                L(Specs.BoneArmy, 44), L(Specs.Darkness, 30), L(Specs.Suppression, 6)),
            Melee("thane-storm", eCharacterClass.Thane, eSpecType.OneHandAndShield, eObjectType.Sword, eObjectType.GenericItem, false,
                L(Specs.Stormcalling, 50), L(Specs.Sword, 36), L(Specs.Shields, 30), L(Specs.Parry, 32)),
            Melee("thane-hammer", eCharacterClass.Thane, eSpecType.OneHandAndShield, eObjectType.Hammer, eObjectType.GenericItem, false,
                L(Specs.Hammer, 50), L(Specs.Stormcalling, 40), L(Specs.Shields, 36), L(Specs.Parry, 20)),
            // The owner's own Thane (2026-12-02): Stormcalling first, a deep shield, the axe line, a little parry.
            Melee("thane-axe", eCharacterClass.Thane, eSpecType.OneHandAndShield, eObjectType.Axe, eObjectType.GenericItem, false,
                L(Specs.Stormcalling, 50), L(Specs.Shields, 42), L(Specs.Axe, 39), L(Specs.Parry, 6)),

            // ---- Hibernia
            Melee("buffbot-druid", eCharacterClass.Druid, eSpecType.NurtureDruid, eObjectType.Blunt, eObjectType.GenericItem, false,
                L(Specs.Nurture, 50), L(Specs.Regrowth, 20), L(Specs.Nature, 4)),
            Melee("druid-regrowth", eCharacterClass.Druid, eSpecType.RegrowthDruid, eObjectType.Blunt, eObjectType.GenericItem, false,
                L(Specs.Regrowth, 44), L(Specs.Nurture, 30), L(Specs.Nature, 8)),
            Melee("druid-nurture", eCharacterClass.Druid, eSpecType.NurtureDruid, eObjectType.Blunt, eObjectType.GenericItem, false,
                L(Specs.Nurture, 42), L(Specs.Regrowth, 33), L(Specs.Nature, 7)),
            Melee("bard", eCharacterClass.Bard, eSpecType.Instrument, eObjectType.Blades, eObjectType.GenericItem, false,
                L(Specs.Music, 46), L(Specs.Nurture, 43), L(Specs.Regrowth, 19)),
            // 50 Large Weapons and 42 Shields (owner, 2026-11-19): the shield and an untrained
            // blade for Slam and for guard, the two-hander for everything else (PvpWeaponSwap.cs).
            Melee("hero", eCharacterClass.Hero, eSpecType.TwoHandHybrid, eObjectType.Blades, eObjectType.LargeWeapons, true,
                L(Specs.Large_Weapons, 50), L(Specs.Shields, 42), L(Specs.Parry, 39)),
            Melee("blademaster", eCharacterClass.Blademaster, eSpecType.DualWield, eObjectType.Blades, eObjectType.Blades, false,
                L(Specs.Celtic_Dual, 50), L(Specs.Blades, 44), L(Specs.Parry, 37)),
            Caster("eldritch-light", eCharacterClass.Eldritch, eSpecType.LightEld,
                L(Specs.Light, 45), L(Specs.Mana, 29), L(Specs.Void, 6)),
            // Light for the nuke, Mana for the point-blank area spell and the heat debuff (owner,
            // 2026-11-19: "45 Light / 30 Mana / 4 Enchantment"; it had 29 Enchantments and 6 Mana).
            // 45 and 30 cost 1,498 of a caster's 1,494 points here, so Mana is 29: that keeps the
            // level 45 nuke, and level 30 would add only a stronger damage shield.
            Caster("enchanter-light", eCharacterClass.Enchanter, eSpecType.LightEnchanter,
                L(Specs.Light, 45), L(Specs.Mana, 29), L(Specs.Enchantments, 6)),
            Melee("champion", eCharacterClass.Champion, eSpecType.TwoHanded, eObjectType.Blades, eObjectType.LargeWeapons, true,
                L(Specs.Valor, 50), L(Specs.Large_Weapons, 50), L(Specs.Parry, 28)),
            Caster("mentalist-light", eCharacterClass.Mentalist, eSpecType.LightMenta,
                L(Specs.Light, 45), L(Specs.Mana, 29), L(Specs.Mentalism, 6)),
            Melee("bard-battle", eCharacterClass.Bard, eSpecType.BattleBard, eObjectType.Blades, eObjectType.GenericItem, false,
                L(Specs.Music, 48), L(Specs.Blades, 38), L(Specs.Nurture, 20)),
            Melee("hero-blades", eCharacterClass.Hero, eSpecType.OneHandAndShield, eObjectType.Blades, eObjectType.GenericItem, false,
                L(Specs.Blades, 50), L(Specs.Shields, 50), L(Specs.Parry, 28)),
            Melee("blademaster-blunt", eCharacterClass.Blademaster, eSpecType.DualWield, eObjectType.Blunt, eObjectType.Blunt, false,
                L(Specs.Celtic_Dual, 50), L(Specs.Blunt, 44), L(Specs.Parry, 36)),
            Caster("eldritch-void", eCharacterClass.Eldritch, eSpecType.VoidEld,
                L(Specs.Void, 46), L(Specs.Mana, 24), L(Specs.Light, 14)),
            // (No Mana Enchanter: Mana 45, Enchantments 28, Light 8 is a spec for area damage on monsters. Its point-blank
            // spell is not cast at players, and without it it is a heat debuffer with the base line's nuke: 720 damage a
            // minute beside a Light Mentalist's 1,800 in six bot fights. The owner, 2026-12-05: "I think the mana enchanter is
            // the PvE AoE specs", "remove the mana enchanter spec". Retired, below.)
            // Nurture 26 for the bladeturn chant (Nature's Guard, every ten seconds on the whole group): with Nurture 20, until
            // 2026-12-04, the fighting Warden had none, and that chant is what a group brings a Warden for.
            // The Warden heals: a group's second healer beside the Nurture Druid (the owner, 2026-12-05: "a classic dual healing
            // group composition in the last few years"; how good it was in 1.65 is not known). Regrowth 42 for its largest heal
            // (387) and its cure for nearsight, Nurture 45 for the bladeturn chant that pulses every six seconds. Its only
            // build: the two that fought (warden, warden-battle) did a quarter and a half of a fighter's damage, and the owner
            // the same day: "I would drop the battle warden and any build that make it fight" (Retired).
            Melee("warden-regrowth", eCharacterClass.Warden, eSpecType.RegrowthWarden, eObjectType.Blades, eObjectType.GenericItem, false,
                L(Specs.Regrowth, 42), L(Specs.Nurture, 45), L(Specs.Blades, 23)),
            Melee("champion-shield", eCharacterClass.Champion, eSpecType.OneHandAndShield, eObjectType.Blades, eObjectType.GenericItem, false,
                L(Specs.Valor, 50), L(Specs.Blades, 44), L(Specs.Shields, 30), L(Specs.Parry, 20)),
            Caster("mentalist-mind", eCharacterClass.Mentalist, eSpecType.MentaMenta,
                L(Specs.Mentalism, 45), L(Specs.Mana, 28), L(Specs.Light, 8)),
            Caster("animist-creeping", eCharacterClass.Animist, eSpecType.CreepingAnimist,
                L(Specs.Creeping_Path, 44), L(Specs.Arboreal_Path, 30), L(Specs.Verdant_Path, 8)),
            Caster("animist-verdant", eCharacterClass.Animist, eSpecType.VerdantAnimist,
                L(Specs.Verdant_Path, 44), L(Specs.Arboreal_Path, 30), L(Specs.Creeping_Path, 7)),
            Melee("valewalker-scythe", eCharacterClass.Valewalker, eSpecType.TwoHanded, eObjectType.Scythe, eObjectType.GenericItem, true,
                L(Specs.Scythe, 50), L(Specs.Arboreal_Path, 38), L(Specs.Parry, 19)),
            Melee("valewalker-path", eCharacterClass.Valewalker, eSpecType.TwoHanded, eObjectType.Scythe, eObjectType.GenericItem, true,
                L(Specs.Arboreal_Path, 46), L(Specs.Scythe, 44), L(Specs.Parry, 12)),
        ];

        /// <summary>
        /// The buffbot each group gets at its spawn point (owner's rule, 2026-11-16): it gives
        /// every base and specialization buff, so the group's own buffers start with all their
        /// concentration free and spend it only on members who died and came back.
        /// </summary>
        public static PvpBuild BuffbotFor(eRealm realm) => Find(realm switch
        {
            eRealm.Albion => "buffbot-cleric",
            eRealm.Midgard => "buffbot-shaman",
            _ => "buffbot-druid",
        });

        /// <summary>The owner's main groups (set 2026-11-16).</summary>
        public static readonly IReadOnlyList<PvpGroupTemplate> Groups =
        [
            new("alb-main", eRealm.Albion,
                ["cleric-rejuv", "cleric-enhance", "sorcerer-mind", "minstrel", "theurgist-air", "paladin", "armsman-polearm", "cabalist-tri"]),
            new("mid-main", eRealm.Midgard,
                ["healer-pac", "healer-mend", "shaman-aug", "skald", "runemaster-rune", "savage", "berserker", "warrior"]),
            new("hib-main", eRealm.Hibernia,
                ["druid-regrowth", "druid-nurture", "bard", "hero", "blademaster", "blademaster", "eldritch-light", "enchanter-light"]),
        ];

        /// <summary>
        /// Groups to try beside the main ones: a scrim, a batch or <c>/8v8 play</c> takes one by its
        /// name, and nothing picks one by itself.
        /// hib-2bard, the owner, 2026-11-20, on the Bard being Hibernia's only cure for mez and the
        /// first to be caught: "we could always try this setup, that we ran for many years. I just
        /// don't know how it would behave in 1.65. We use to run: bard, bard, druid, druid, hero, bm,
        /// bm, eld". The second Bard has the first one's spec until the owner says otherwise.
        /// </summary>
        public static readonly IReadOnlyList<PvpGroupTemplate> Variants =
        [
            new("hib-2bard", eRealm.Hibernia,
                ["druid-regrowth", "druid-nurture", "bard", "bard", "hero", "blademaster", "blademaster", "eldritch-light"]),
            // mid-bd, 2026-11-26: Midgard's main group with a Suppression Bonedancer in the Berserker's place.
            new("mid-bd", eRealm.Midgard,
                ["healer-pac", "healer-mend", "shaman-aug", "skald", "runemaster-rune", "bonedancer-supp", "savage", "warrior"]),
        ];

        /// <summary>
        /// More compositions for the Decent and Strong teams of a prime-time evening (PvpLineup.MetaVariant), 2026-11-30, after the
        /// owner: "work some group composition for the non elite, to add variety". They are not offered in the setup window. Each keeps the
        /// main group's healers and speed class and changes its damage dealers; the assistant's picks from the builds there are,
        /// and the owner's to correct.
        /// </summary>
        public static readonly IReadOnlyList<PvpGroupTemplate> PoolVariants =
        [
            new("alb-wiz", eRealm.Albion,
                ["cleric-rejuv", "cleric-enhance", "sorcerer-mind", "minstrel", "theurgist-air", "wizard-fire", "paladin", "armsman-polearm"]),
            new("alb-merc", eRealm.Albion,
                ["cleric-rejuv", "cleric-enhance", "sorcerer-mind", "minstrel", "theurgist-air", "mercenary", "paladin", "armsman-polearm"]),
            new("mid-sm", eRealm.Midgard,
                ["healer-pac", "healer-mend", "shaman-aug", "skald", "runemaster-rune", "spiritmaster-dark", "savage", "warrior"]),
            new("hib-champ", eRealm.Hibernia,
                ["druid-regrowth", "druid-nurture", "bard", "hero", "champion", "blademaster", "eldritch-light", "enchanter-light"]),
            // (The Warden in the Regrowth Druid's place since 2026-12-05: it heals, and does not fight.)
            new("hib-warden", eRealm.Hibernia,
                ["warden-regrowth", "druid-nurture", "bard", "hero", "blademaster", "blademaster", "eldritch-light", "mentalist-light"]),
            // 2026-12-04, the owner: "make sure the bot team can use these classes". The six classes that came with the second specs,
            // each in the place of one damage dealer of its realm's main group.
            new("alb-reaver", eRealm.Albion,
                ["cleric-rejuv", "cleric-enhance", "sorcerer-mind", "minstrel", "theurgist-air", "paladin", "reaver-flex", "cabalist-tri"]),
            new("alb-friar", eRealm.Albion,
                ["cleric-rejuv", "cleric-enhance", "sorcerer-mind", "minstrel", "friar-staff", "paladin", "armsman-polearm", "cabalist-tri"]),
            // (A fighter train around the Necromancer and its armor factor debuff, and casters behind the Hero around the Animist:
            // the owner, 2026-12-05, PvpLineupStyle. Until then each stood in one seat of the main group.)
            new("alb-necro", eRealm.Albion,
                ["cleric-rejuv", "cleric-enhance", "sorcerer-mind", "minstrel", "mercenary", "paladin", "armsman-polearm", "necromancer-sight"]),
            new("mid-thane", eRealm.Midgard,
                ["healer-pac", "healer-mend", "shaman-aug", "skald", "runemaster-rune", "thane-storm", "savage", "warrior"]),
            new("mid-thane2", eRealm.Midgard,
                ["healer-pac", "healer-mend", "shaman-aug", "skald", "runemaster-rune", "thane-hammer", "savage", "berserker"]),
            new("hib-animist", eRealm.Hibernia,
                ["druid-regrowth", "druid-nurture", "bard", "hero", "mentalist-light", "enchanter-light", "eldritch-light", "animist-creeping"]),
            new("hib-vale", eRealm.Hibernia,
                ["druid-regrowth", "druid-nurture", "bard", "hero", "valewalker-scythe", "blademaster", "eldritch-light", "enchanter-light"]),
        ];

        private static readonly Dictionary<string, PvpBuild> _byId =
            Builds.ToDictionary(build => build.Id, StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// Builds that are no more, and the build a bot kept under one of them has now: a guild's list, a roster or a player's
        /// own group may still name them. The two Wardens that fought and the Mana Enchanter, 2026-12-05.
        /// </summary>
        public static readonly IReadOnlyDictionary<string, string> Retired = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["warden"] = "warden-regrowth",
            ["warden-battle"] = "warden-regrowth",
            ["enchanter-mana"] = "enchanter-light",
        };

        /// <summary>A build's id as it is now: its own, or its successor's for one that is no more.</summary>
        public static string Current(string id) => id != null && Retired.TryGetValue(id, out string now) ? now : id;

        public static PvpBuild Find(string id) =>
            id != null && _byId.TryGetValue(Current(id), out PvpBuild build) ? build : null;

        public static IEnumerable<PvpBuild> ForClass(eCharacterClass characterClass) =>
            Builds.Where(build => build.Class == characterClass);

        public static PvpGroupTemplate FindGroup(string id) =>
            Groups.Concat(Variants).FirstOrDefault(group => string.Equals(group.Id, id, StringComparison.OrdinalIgnoreCase));

        /// <summary>
        /// A group written as its eight builds joined by '+', all of one realm: for a scrim of bots asked for from
        /// the control channel with a group the catalogue does not have (a Valewalker's, 2026-12-04). Null when it is not one.
        /// </summary>
        public static PvpGroupTemplate AdHocGroup(string written)
        {
            string[] ids = written?.Split('+', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries) ?? [];
            List<PvpBuild> builds = ids.Select(Find).ToList();
            if (ids.Length != 8 || builds.Any(build => build == null))
                return null;
            eRealm realm = RealmOf(builds[0].Class);
            return builds.All(build => RealmOf(build.Class) == realm)
                ? new PvpGroupTemplate("test-" + (realm == eRealm.Albion ? "alb" : realm == eRealm.Midgard ? "mid" : "hib"), realm, builds.Select(build => build.Id).ToList())
                : null;
        }

        /// <summary>
        /// One race per class, so two bots of a build have the same base stats. It has to be a race the class may
        /// be on this server: a bot asked for with any other is given one of the class's races at random.
        /// </summary>
        public static eRace RaceOf(eCharacterClass characterClass) => characterClass switch
        {
            eCharacterClass.Armsman or eCharacterClass.Paladin or eCharacterClass.Mercenary => eRace.Highlander,
            eCharacterClass.Cleric or eCharacterClass.Minstrel or eCharacterClass.Friar => eRace.Briton,
            // The owner, 2026-12-06: the Reaver a Saracen (it was a Highlander, which a Reaver cannot be), and the
            // Necromancer one too, as the other casters have their dexterity race (80 against the Briton's 60).
            eCharacterClass.Reaver or eCharacterClass.Necromancer => eRace.Saracen,
            // The owner, 2026-11-20: Sorcerer, Theurgist and Cabalist Saracen (dexterity 80 against 60). A
            // Theurgist cannot be one on this server (Avalonian, Briton or Half Ogre) and stays Avalonian.
            eCharacterClass.Sorcerer or eCharacterClass.Cabalist => eRace.Saracen,
            eCharacterClass.Theurgist or eCharacterClass.Wizard => eRace.Avalonian,
            // The Healer: Frostalf if there were one; of Dwarf and Norseman, both of dexterity 50, the Dwarf for its constitution (80 against 70).
            eCharacterClass.Healer => eRace.Dwarf,
            // The Runemaster: not a Norseman; a Kobold (dexterity and quickness 70).
            eCharacterClass.Runemaster => eRace.Kobold,
            // The Bonedancer: Kobold, Troll or Valkyn; the Kobold as for the Runemaster.
            eCharacterClass.Bonedancer => eRace.Kobold,
            // The owner, 2026-12-06: the Spiritmaster a Kobold too (dexterity 70 against the Norseman's 50).
            eCharacterClass.Spiritmaster => eRace.Kobold,
            eCharacterClass.Thane => eRace.Norseman,
            eCharacterClass.Shaman => eRace.Kobold,
            eCharacterClass.Skald or eCharacterClass.Savage or eCharacterClass.Berserker or eCharacterClass.Warrior => eRace.Troll,
            // Hibernia, the owner, 2026-11-20: casters Lurikeen, the Hero Firbolg, the rest Celt.
            eCharacterClass.Hero => eRace.Firbolg,
            eCharacterClass.Druid or eCharacterClass.Bard or eCharacterClass.Blademaster or
                eCharacterClass.Champion or eCharacterClass.Warden or eCharacterClass.Valewalker => eRace.Celt,
            eCharacterClass.Eldritch or eCharacterClass.Enchanter or eCharacterClass.Mentalist => eRace.Lurikeen,
            // The owner, 2026-12-06: the Animist a Sylvan (it was a Lurikeen, which an Animist cannot be).
            eCharacterClass.Animist => eRace.Sylvan,
            _ => eRace.Unknown,
        };

        /// <summary>The attribute points a player has to spend when the character is made.</summary>
        public const int CreationPointBudget = 30;

        /// <summary>What it costs to raise one attribute by so many points at creation: the first 10 cost 1 each, the next 5 cost 2 each.</summary>
        public static int CreationPointCost(int raise) => Math.Min(raise, 10) + 2 * Math.Max(0, raise - 10);

        /// <summary>
        /// True for the classes that spend their creation points as a fighter. The owner's three kinds (2026-12-06)
        /// were casters, "Healers and Support" and "Melee"; the Minstrel, the Skald and the Valewalker were in
        /// neither list given to the owner and are counted here by what they do in a fight, which is hit.
        /// </summary>
        public static bool SpendsCreationPointsAsAFighter(eCharacterClass characterClass) => characterClass is
            eCharacterClass.Armsman or eCharacterClass.Paladin or eCharacterClass.Mercenary or eCharacterClass.Reaver or
            eCharacterClass.Minstrel or
            eCharacterClass.Warrior or eCharacterClass.Savage or eCharacterClass.Berserker or eCharacterClass.Thane or
            eCharacterClass.Skald or
            eCharacterClass.Hero or eCharacterClass.Champion or eCharacterClass.Blademaster or eCharacterClass.Valewalker;

        /// <summary>
        /// The points an 8v8 bot of the class put into one attribute when it was made, as a player does (until
        /// 2026-12-06 a bot spent none of the 30). The owner, 2026-12-06: "Casters: +15dex +10 intel", "Healers
        /// and Support: +15dex +10 stats that increase mana pool", "Melee: +15str +10 con". For a caster whose
        /// power does not come from intelligence the 10 go where its power comes from ("Midgard's goes +15dex +10 piety").
        /// Nothing for a class without a build.
        /// </summary>
        public static int CreationPoints(eCharacterClass characterClass, eStat manaStat, eStat stat)
        {
            if (RaceOf(characterClass) == eRace.Unknown)
                return 0;
            if (SpendsCreationPointsAsAFighter(characterClass))
                return stat == eStat.STR ? 15 : stat == eStat.CON ? 10 : 0;
            return stat == eStat.DEX ? 15 : stat == manaStat ? 10 : 0;
        }

        public static eRealm RealmOf(eCharacterClass characterClass) => characterClass switch
        {
            eCharacterClass.Armsman or eCharacterClass.Cabalist or eCharacterClass.Cleric or eCharacterClass.Friar or
            eCharacterClass.Infiltrator or eCharacterClass.Mercenary or eCharacterClass.Minstrel or
            eCharacterClass.Necromancer or eCharacterClass.Paladin or eCharacterClass.Reaver or eCharacterClass.Scout or
            eCharacterClass.Sorcerer or eCharacterClass.Theurgist or eCharacterClass.Wizard => eRealm.Albion,
            eCharacterClass.Berserker or eCharacterClass.Bonedancer or eCharacterClass.Healer or eCharacterClass.Hunter or
            eCharacterClass.Runemaster or eCharacterClass.Savage or eCharacterClass.Shadowblade or
            eCharacterClass.Shaman or eCharacterClass.Skald or eCharacterClass.Spiritmaster or eCharacterClass.Thane or
            eCharacterClass.Warrior => eRealm.Midgard,
            eCharacterClass.Animist or eCharacterClass.Bard or eCharacterClass.Blademaster or eCharacterClass.Champion or
            eCharacterClass.Druid or eCharacterClass.Eldritch or eCharacterClass.Enchanter or eCharacterClass.Hero or
            eCharacterClass.Mentalist or eCharacterClass.Nightshade or eCharacterClass.Ranger or
            eCharacterClass.Valewalker or eCharacterClass.Warden => eRealm.Hibernia,
            _ => eRealm.None,
        };
    }
}
