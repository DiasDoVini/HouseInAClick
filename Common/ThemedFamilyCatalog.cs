using System.Collections.Generic;
using Terraria.ID;

namespace HouseInAClick.Common
{
	/// <summary>
	/// Chest layout for the "Plano temático das Artes da Guerra": one chest per crafting
	/// material family, in the order of the document (pre hardmode, hardmode ores and souls,
	/// events and bosses, then the tool families of section 7). Ammo rides along in the
	/// neighbouring chest, same as the coverage armory.
	/// </summary>
	public static class ThemedFamilyCatalog
	{
		private const int PreHardmodeChest = ItemID.Chest;
		private const int HardmodeChest = ItemID.GoldChest;
		private const int EventChest = ItemID.ShadowChest;
		private const int BossChest = ItemID.IvyChest;
		private const int ToolChest = ItemID.GraniteChest;

		private static List<(string Name, int Chest, List<int> Items)> cached;
		private static bool cachedModded;

		public static List<(string Name, int Chest, List<int> Items)> Build(bool includeModded)
		{
			if (cached != null && cachedModded == includeModded)
				return cached;

			WarArtsCatalog.Unresolved.Clear();
			var list = new List<(string, int, List<int>)>();

			// Pre hardmode families.
			WarArtsCatalog.Named(list, "Madeiras", PreHardmodeChest,
				"WoodenSword", "BorealWoodSword", "RichMahoganySword", "PalmWoodSword", "EbonwoodSword",
				"ShadewoodSword", "PearlwoodSword", "AshWoodSword", "WoodenBow", "BorealWoodBow",
				"RichMahoganyBow", "PalmWoodBow", "EbonwoodBow", "ShadewoodBow", "PearlwoodBow", "AshWoodBow",
				"WoodYoyo");
			WarArtsCatalog.Named(list, "Cactos", PreHardmodeChest, "CactusSword");
			WarArtsCatalog.Named(list, "Cobre e estanho", PreHardmodeChest,
				"CopperShortsword", "CopperBroadsword", "CopperBow", "TinShortsword", "TinBroadsword", "TinBow");
			WarArtsCatalog.Named(list, "Ferro e chumbo", PreHardmodeChest,
				"IronShortsword", "IronBroadsword", "IronBow", "LeadShortsword", "LeadBroadsword", "LeadBow",
				"GravediggerShovel");
			WarArtsCatalog.Named(list, "Prata e tungstenio", PreHardmodeChest,
				"SilverShortsword", "SilverBroadsword", "SilverBow", "TungstenShortsword", "TungstenBroadsword",
				"TungstenBow");
			WarArtsCatalog.Named(list, "Ouro e platina", PreHardmodeChest,
				"GoldShortsword", "GoldBroadsword", "GoldBow", "PlatinumShortsword", "PlatinumBroadsword",
				"PlatinumBow", "FlinxStaff");
			WarArtsCatalog.Named(list, "Cajados de gema", PreHardmodeChest,
				"AmethystStaff", "TopazStaff", "SapphireStaff", "EmeraldStaff", "RubyStaff", "DiamondStaff",
				"AmberStaff");
			WarArtsCatalog.Named(list, "Meteorito", PreHardmodeChest,
				"SpaceGun", "MeteorStaff", "BluePhaseblade", "RedPhaseblade", "GreenPhaseblade",
				"PurplePhaseblade", "WhitePhaseblade", "YellowPhaseblade");
			WarArtsCatalog.Named(list, "Cristal", PreHardmodeChest, "Chik", "CrystalStorm", "MagicalHarp");
			WarArtsCatalog.Named(list, "Demonita e escama", PreHardmodeChest,
				"LightsBane", "DemonBow", "CorruptYoyo", "WarAxeoftheNight", "TheBreaker");
			WarArtsCatalog.Named(list, "Carmim e tecido", PreHardmodeChest,
				"BloodButcherer", "TendonBow", "TheMeatball", "CrimsonYoyo");
			WarArtsCatalog.Named(list, "Hellstone", PreHardmodeChest,
				"FieryGreatsword", "MoltenFury", "PhoenixBlaster", "Flamarang", "ImpStaff", "Sunfury",
				"DarkLance", "FlowerofFire", "Flamelash");
			WarArtsCatalog.Named(list, "Selva", PreHardmodeChest,
				"BladeofGrass", "ThornChakram", "ThornWhip", "JungleYoyo");
			WarArtsCatalog.Named(list, "Abelha", PreHardmodeChest,
				"BeeKeeper", "HornetStaff", "HiveFive", "BeeGun", "BeesKnees", "Beenade");
			WarArtsCatalog.Named(list, "Osso e masmorra", PreHardmodeChest,
				"BoneWhip", "BoneSword", "Marrow", "Bone", "Muramasa", "BlueMoon", "AquaScepter", "WaterBolt",
				"MagicMissile", "Handgun", "BookofSkulls");
			WarArtsCatalog.Named(list, "Gelo", PreHardmodeChest,
				"Frostbrand", "IceSickle", "NorthPole", "IceBlade", "IceBoomerang", "IceBow", "FrostStaff",
				"SnowballCannon", "CoolWhip", "WandofFrosting", "FrostDaggerfish");
			WarArtsCatalog.Named(list, "Deserto e fossil", PreHardmodeChest,
				"AmberStaff", "Sandgun", "MandibleBlade", "StormSpear", "ThunderZapper");
			WarArtsCatalog.Named(list, "Ceu", PreHardmodeChest, "Starfury", "NimbusRod");
			WarArtsCatalog.Named(list, "Orbe e coracao", PreHardmodeChest,
				"Musket", "Vilethorn", "BallOHurt", "TheUndertaker", "TheRottedFork", "CrimsonRod");

			// Hardmode ores and souls.
			WarArtsCatalog.Named(list, "Cobalto e paladio", HardmodeChest,
				"CobaltSword", "CobaltNaginata", "CobaltRepeater", "PalladiumSword", "PalladiumPike",
				"PalladiumRepeater");
			WarArtsCatalog.Named(list, "Mithril e oricalco", HardmodeChest,
				"MythrilSword", "MythrilHalberd", "MythrilRepeater", "OrichalcumSword", "OrichalcumHalberd",
				"OrichalcumRepeater");
			WarArtsCatalog.Named(list, "Adamantite e titan", HardmodeChest,
				"AdamantiteSword", "AdamantiteGlaive", "AdamantiteRepeater", "TitaniumSword", "TitaniumTrident",
				"TitaniumRepeater");
			WarArtsCatalog.Named(list, "Consagrado", HardmodeChest,
				"Excalibur", "TrueExcalibur", "Gungnir", "HallowedRepeater", "SwordWhip", "JoustingLance",
				"LightDisc", "OpticStaff", "Drax");
			WarArtsCatalog.Named(list, "Clorofita", HardmodeChest,
				"ChlorophyteClaymore", "ChlorophyteSaber", "ChlorophytePartisan", "ChlorophyteShotbow",
				"VenomStaff", "ChlorophyteGreataxe", "ChlorophyteWarhammer");
			WarArtsCatalog.Named(list, "Almas da Luz", HardmodeChest,
				"SkyFracture", "CrystalVileShard", "CrystalStorm", "LightDisc", "Chik");
			WarArtsCatalog.Named(list, "Almas da Noite", HardmodeChest,
				"CursedFlames", "GoldenShower", "OnyxBlaster", "DaoofPow", "MagicalHarp");
			WarArtsCatalog.Named(list, "Almas Poder Visao", HardmodeChest,
				"Megashark", "OpticStaff", "Flamethrower");
			WarArtsCatalog.Named(list, "Espectro", HardmodeChest,
				"ShadowbeamStaff", "InfernoFork", "SpectreStaff", "PaladinsHammer", "SniperRifle",
				"MagnetSphere", "Keybrand", "TacticalShotgun");
			WarArtsCatalog.Named(list, "Mimicos", HardmodeChest,
				"DaedalusStormbow", "FlyingKnife", "CrystalVileShard", "DartRifle", "ClingerStaff",
				"ChainGuillotines", "SoulDrain", "FetidBaghnakhs", "MagicDagger");

			// Lunar fragments, kept apart the way the theme table has them.
			WarArtsCatalog.Named(list, "Solar", HardmodeChest, "SolarEruption", "DayBreak");
			WarArtsCatalog.Named(list, "Vortex", HardmodeChest, "VortexBeater", "Phantasm");
			WarArtsCatalog.Named(list, "Nebulosa", HardmodeChest, "NebulaBlaze", "NebulaArcanum");
			WarArtsCatalog.Named(list, "Poeira Estelar", HardmodeChest, "StardustDragonStaff", "StardustCellStaff");

			// Events and bosses.
			WarArtsCatalog.Named(list, "Duende", EventChest,
				"ShadowFlameBow", "ShadowFlameHexDoll", "ShadowFlameKnife", "CombatWrench");
			WarArtsCatalog.Named(list, "Pirata", EventChest, "Cutlass", "PirateStaff", "Anchor");
			WarArtsCatalog.Named(list, "Lua de Abobora", EventChest,
				"TheHorsemansBlade", "BatScepter", "RavenStaff", "CandyCornRifle", "JackOLanternLauncher",
				"ScytheWhip", "StakeLauncher", "SpookyTwig");
			WarArtsCatalog.Named(list, "Lua Gelada", EventChest,
				"ChristmasTreeSword", "Razorpine", "BlizzardStaff", "SnowmanCannon", "ElfMelter", "ChainGun",
				"CandyCaneSword", "FruitcakeChakram", "RedRyder");
			WarArtsCatalog.Named(list, "Marciano", EventChest,
				"Xenopopper", "XenoStaff", "LaserMachinegun", "ElectrosphereLauncher", "InfluxWaver",
				"ChargedBlasterCannon");
			WarArtsCatalog.Named(list, "Exercito Antigo", EventChest,
				"BrandoftheInferno", "MonkStaffT1", "MonkStaffT2", "MonkStaffT3", "DD2BetsyBow", "ApprenticeStaffT3",
				"DD2PhoenixBow", "DD2SquireDemonSword", "DD2SquireBetsySword", "DD2BallistraTowerT1Popper",
				"DD2ExplosiveTrapT1Popper", "DD2FlameburstTowerT1Popper", "DD2LightningAuraT1Popper");
			WarArtsCatalog.Named(list, "Eclipse Solar", EventChest,
				"DeathSickle", "PsychoKnife", "ToxicFlask", "NailGun", "BrokenHeroSword");
			WarArtsCatalog.Named(list, "Lua de Sangue", EventChest,
				"SanguineStaff", "BloodRainBow", "DripplerCrippler", "VampireFrogStaff", "BloodyMachete");
			WarArtsCatalog.Named(list, "Chefes pre-hardmode", BossChest,
				"PewMaticHorn", "WeatherPain", "HoundiusShootius", "BreakerBlade", "ClockworkAssaultRifle",
				"LaserRifle", "Vilethorn", "BallOHurt");
			WarArtsCatalog.Named(list, "Plantera", BossChest,
				"GrenadeLauncher", "VenusMagnum", "NettleBurst", "LeafBlower", "FlowerPow", "WaspGun",
				"Seedler", "PygmyStaff", "ThornHook");
			WarArtsCatalog.Named(list, "Golem", BossChest,
				"Stynger", "PossessedHatchet", "HeatRay", "StaffofEarth", "GolemFist", "SunStone");
			WarArtsCatalog.Named(list, "Duque Fishron", BossChest,
				"Flairon", "Tsunami", "RazorbladeTyphoon", "TempestStaff", "BubbleGun");
			WarArtsCatalog.Named(list, "Imperatriz", BossChest,
				"PiercingStarlight", "FairyQueenMagicItem", "FairyQueenRangedItem", "RainbowWhip",
				"EmpressBlade", "StellarTune");
			WarArtsCatalog.Named(list, "Senhor da Lua", BossChest,
				"Meowmere", "StarWrath", "Terrarian", "SDMG", "Celeb2", "LastPrism", "LunarFlareBook",
				"RainbowCrystalStaff", "LunarPortalStaff", "MoonlordTurretStaff");

			// Families the theme table lists without a weapon by weapon breakdown.
			WarArtsCatalog.Named(list, "Marinho", PreHardmodeChest,
				"PurpleClubberfish", "Swordfish", "SawtoothShark", "ReaverShark", "Harpoon", "Trident",
				"SlapHand", "FishronWings");
			WarArtsCatalog.Named(list, "Shroomite e cogumelo", HardmodeChest,
				"MushroomSpear", "Hammush", "ShroomiteDiggingClaw");
			WarArtsCatalog.Named(list, "Besouro", HardmodeChest, "BeetleHusk");

			// Every yoyo, the document's own family.
			WarArtsCatalog.Generic(list, "Ioios", includeModded, i => ItemID.Sets.Yoyo[i.type], HardmodeChest);

			// Section 7: one chest per tool family.
			WarArtsCatalog.Named(list, "Ferr hellstone", ToolChest, "MoltenPickaxe", "MoltenHamaxe");
			WarArtsCatalog.Named(list, "Ferr consagradas", ToolChest, "PickaxeAxe", "Drax", "Picksaw");
			WarArtsCatalog.Named(list, "Ferr ouro platina", ToolChest, "GoldPickaxe", "PlatinumPickaxe");
			WarArtsCatalog.Named(list, "Ferr espectrais", ToolChest, "SpectrePickaxe", "SpectreHamaxe");
			WarArtsCatalog.Named(list, "Ferr luminita", ToolChest,
				"LunarHamaxeSolar", "LunarHamaxeVortex", "LunarHamaxeNebula", "LunarHamaxeStardust");
			WarArtsCatalog.Named(list, "Ferr clorofita", ToolChest,
				"ChlorophytePickaxe", "ChlorophyteDrill", "ChlorophyteGreataxe", "ChlorophyteChainsaw",
				"ChlorophyteWarhammer", "ChlorophyteJackhammer");
			WarArtsCatalog.Named(list, "Ferr cobre a tungst", ToolChest,
				"CopperPickaxe", "TinPickaxe", "IronPickaxe", "LeadPickaxe", "SilverPickaxe", "TungstenPickaxe");

			// Fishing poles got their own art in section 7, so they get their own chest (and bait).
			WarArtsCatalog.Generic(list, "Varas de pesca", includeModded, i => i.fishingPole > 0, ToolChest);

			cached = list;
			cachedModded = includeModded;
			return cached;
		}
	}
}
