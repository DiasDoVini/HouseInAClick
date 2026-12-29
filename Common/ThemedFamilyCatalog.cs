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
		private static int cachedLang;

		public static List<(string Name, int Chest, List<int> Items)> Build(bool includeModded)
		{
			if (cached != null && cachedModded == includeModded && cachedLang == Terraria.Localization.Language.ActiveCulture.LegacyId)
				return cached;

			WarArtsCatalog.Unresolved.Clear();
			var list = new List<(string, int, List<int>)>();

			// Pre hardmode families.
			WarArtsCatalog.Named(list, Loc.Chest("Madeiras"), PreHardmodeChest,
				"WoodenSword", "BorealWoodSword", "RichMahoganySword", "PalmWoodSword", "EbonwoodSword",
				"ShadewoodSword", "PearlwoodSword", "AshWoodSword", "WoodenBow", "BorealWoodBow",
				"RichMahoganyBow", "PalmWoodBow", "EbonwoodBow", "ShadewoodBow", "PearlwoodBow", "AshWoodBow",
				"WoodYoyo");
			WarArtsCatalog.Named(list, Loc.Chest("Cactos"), PreHardmodeChest, "CactusSword");
			WarArtsCatalog.Named(list, Loc.Chest("CobreEEstanho"), PreHardmodeChest,
				"CopperShortsword", "CopperBroadsword", "CopperBow", "TinShortsword", "TinBroadsword", "TinBow");
			WarArtsCatalog.Named(list, Loc.Chest("FerroEChumbo"), PreHardmodeChest,
				"IronShortsword", "IronBroadsword", "IronBow", "LeadShortsword", "LeadBroadsword", "LeadBow",
				"GravediggerShovel");
			WarArtsCatalog.Named(list, Loc.Chest("PrataETungstenio"), PreHardmodeChest,
				"SilverShortsword", "SilverBroadsword", "SilverBow", "TungstenShortsword", "TungstenBroadsword",
				"TungstenBow");
			WarArtsCatalog.Named(list, Loc.Chest("OuroEPlatina"), PreHardmodeChest,
				"GoldShortsword", "GoldBroadsword", "GoldBow", "PlatinumShortsword", "PlatinumBroadsword",
				"PlatinumBow", "FlinxStaff");
			WarArtsCatalog.Named(list, Loc.Chest("CajadosDeGema"), PreHardmodeChest,
				"AmethystStaff", "TopazStaff", "SapphireStaff", "EmeraldStaff", "RubyStaff", "DiamondStaff",
				"AmberStaff");
			WarArtsCatalog.Named(list, Loc.Chest("Meteorito"), PreHardmodeChest,
				"SpaceGun", "MeteorStaff", "BluePhaseblade", "RedPhaseblade", "GreenPhaseblade",
				"PurplePhaseblade", "WhitePhaseblade", "YellowPhaseblade");
			WarArtsCatalog.Named(list, Loc.Chest("Cristal"), PreHardmodeChest, "Chik", "CrystalStorm", "MagicalHarp");
			WarArtsCatalog.Named(list, Loc.Chest("DemonitaEEscama"), PreHardmodeChest,
				"LightsBane", "DemonBow", "CorruptYoyo", "WarAxeoftheNight", "TheBreaker");
			WarArtsCatalog.Named(list, Loc.Chest("CarmimETecido"), PreHardmodeChest,
				"BloodButcherer", "TendonBow", "TheMeatball", "CrimsonYoyo");
			WarArtsCatalog.Named(list, Loc.Chest("Hellstone"), PreHardmodeChest,
				"FieryGreatsword", "MoltenFury", "PhoenixBlaster", "Flamarang", "ImpStaff", "Sunfury",
				"DarkLance", "FlowerofFire", "Flamelash");
			WarArtsCatalog.Named(list, Loc.Chest("Selva"), PreHardmodeChest,
				"BladeofGrass", "ThornChakram", "ThornWhip", "JungleYoyo");
			WarArtsCatalog.Named(list, Loc.Chest("Abelha"), PreHardmodeChest,
				"BeeKeeper", "HornetStaff", "HiveFive", "BeeGun", "BeesKnees", "Beenade");
			WarArtsCatalog.Named(list, Loc.Chest("OssoEMasmorra"), PreHardmodeChest,
				"BoneWhip", "BoneSword", "Marrow", "Bone", "Muramasa", "BlueMoon", "AquaScepter", "WaterBolt",
				"MagicMissile", "Handgun", "BookofSkulls");
			WarArtsCatalog.Named(list, Loc.Chest("Gelo"), PreHardmodeChest,
				"Frostbrand", "IceSickle", "NorthPole", "IceBlade", "IceBoomerang", "IceBow", "FrostStaff",
				"SnowballCannon", "CoolWhip", "WandofFrosting", "FrostDaggerfish");
			WarArtsCatalog.Named(list, Loc.Chest("DesertoEFossil"), PreHardmodeChest,
				"AmberStaff", "Sandgun", "MandibleBlade", "StormSpear", "ThunderZapper");
			WarArtsCatalog.Named(list, Loc.Chest("Ceu"), PreHardmodeChest, "Starfury", "NimbusRod");
			WarArtsCatalog.Named(list, Loc.Chest("OrbeECoracao"), PreHardmodeChest,
				"Musket", "Vilethorn", "BallOHurt", "TheUndertaker", "TheRottedFork", "CrimsonRod");

			// Hardmode ores and souls.
			WarArtsCatalog.Named(list, Loc.Chest("CobaltoEPaladio"), HardmodeChest,
				"CobaltSword", "CobaltNaginata", "CobaltRepeater", "PalladiumSword", "PalladiumPike",
				"PalladiumRepeater");
			WarArtsCatalog.Named(list, Loc.Chest("MithrilEOricalco"), HardmodeChest,
				"MythrilSword", "MythrilHalberd", "MythrilRepeater", "OrichalcumSword", "OrichalcumHalberd",
				"OrichalcumRepeater");
			WarArtsCatalog.Named(list, Loc.Chest("AdamantiteETitan"), HardmodeChest,
				"AdamantiteSword", "AdamantiteGlaive", "AdamantiteRepeater", "TitaniumSword", "TitaniumTrident",
				"TitaniumRepeater");
			WarArtsCatalog.Named(list, Loc.Chest("Consagrado"), HardmodeChest,
				"Excalibur", "TrueExcalibur", "Gungnir", "HallowedRepeater", "SwordWhip", "JoustingLance",
				"LightDisc", "OpticStaff", "Drax");
			WarArtsCatalog.Named(list, Loc.Chest("Clorofita"), HardmodeChest,
				"ChlorophyteClaymore", "ChlorophyteSaber", "ChlorophytePartisan", "ChlorophyteShotbow",
				"VenomStaff", "ChlorophyteGreataxe", "ChlorophyteWarhammer");
			WarArtsCatalog.Named(list, Loc.Chest("AlmasDaLuz"), HardmodeChest,
				"SkyFracture", "CrystalVileShard", "CrystalStorm", "LightDisc", "Chik");
			WarArtsCatalog.Named(list, Loc.Chest("AlmasDaNoite"), HardmodeChest,
				"CursedFlames", "GoldenShower", "OnyxBlaster", "DaoofPow", "MagicalHarp");
			WarArtsCatalog.Named(list, Loc.Chest("AlmasPoderVisao"), HardmodeChest,
				"Megashark", "OpticStaff", "Flamethrower");
			WarArtsCatalog.Named(list, Loc.Chest("Espectro"), HardmodeChest,
				"ShadowbeamStaff", "InfernoFork", "SpectreStaff", "PaladinsHammer", "SniperRifle",
				"MagnetSphere", "Keybrand", "TacticalShotgun");
			WarArtsCatalog.Named(list, Loc.Chest("Mimicos"), HardmodeChest,
				"DaedalusStormbow", "FlyingKnife", "CrystalVileShard", "DartRifle", "ClingerStaff",
				"ChainGuillotines", "SoulDrain", "FetidBaghnakhs", "MagicDagger");

			// Lunar fragments, kept apart the way the theme table has them.
			WarArtsCatalog.Named(list, Loc.Chest("Solar"), HardmodeChest, "SolarEruption", "DayBreak");
			WarArtsCatalog.Named(list, Loc.Chest("Vortex"), HardmodeChest, "VortexBeater", "Phantasm");
			WarArtsCatalog.Named(list, Loc.Chest("Nebulosa"), HardmodeChest, "NebulaBlaze", "NebulaArcanum");
			WarArtsCatalog.Named(list, Loc.Chest("PoeiraEstelar"), HardmodeChest, "StardustDragonStaff", "StardustCellStaff");

			// Events and bosses.
			WarArtsCatalog.Named(list, Loc.Chest("Duende"), EventChest,
				"ShadowFlameBow", "ShadowFlameHexDoll", "ShadowFlameKnife", "CombatWrench");
			WarArtsCatalog.Named(list, Loc.Chest("Pirata"), EventChest, "Cutlass", "PirateStaff", "Anchor");
			WarArtsCatalog.Named(list, Loc.Chest("LuaDeAbobora"), EventChest,
				"TheHorsemansBlade", "BatScepter", "RavenStaff", "CandyCornRifle", "JackOLanternLauncher",
				"ScytheWhip", "StakeLauncher", "SpookyTwig");
			WarArtsCatalog.Named(list, Loc.Chest("LuaGelada"), EventChest,
				"ChristmasTreeSword", "Razorpine", "BlizzardStaff", "SnowmanCannon", "ElfMelter", "ChainGun",
				"CandyCaneSword", "FruitcakeChakram", "RedRyder");
			WarArtsCatalog.Named(list, Loc.Chest("Marciano"), EventChest,
				"Xenopopper", "XenoStaff", "LaserMachinegun", "ElectrosphereLauncher", "InfluxWaver",
				"ChargedBlasterCannon");
			WarArtsCatalog.Named(list, Loc.Chest("ExercitoAntigo"), EventChest,
				"BrandoftheInferno", "MonkStaffT1", "MonkStaffT2", "MonkStaffT3", "DD2BetsyBow", "ApprenticeStaffT3",
				"DD2PhoenixBow", "DD2SquireDemonSword", "DD2SquireBetsySword", "DD2BallistraTowerT1Popper",
				"DD2ExplosiveTrapT1Popper", "DD2FlameburstTowerT1Popper", "DD2LightningAuraT1Popper");
			WarArtsCatalog.Named(list, Loc.Chest("EclipseSolar"), EventChest,
				"DeathSickle", "PsychoKnife", "ToxicFlask", "NailGun", "BrokenHeroSword");
			WarArtsCatalog.Named(list, Loc.Chest("LuaDeSangue"), EventChest,
				"SanguineStaff", "BloodRainBow", "DripplerCrippler", "VampireFrogStaff", "BloodyMachete");
			WarArtsCatalog.Named(list, Loc.Chest("ChefesPreHardmode"), BossChest,
				"PewMaticHorn", "WeatherPain", "HoundiusShootius", "BreakerBlade", "ClockworkAssaultRifle",
				"LaserRifle", "Vilethorn", "BallOHurt");
			WarArtsCatalog.Named(list, Loc.Chest("Plantera"), BossChest,
				"GrenadeLauncher", "VenusMagnum", "NettleBurst", "LeafBlower", "FlowerPow", "WaspGun",
				"Seedler", "PygmyStaff", "ThornHook");
			WarArtsCatalog.Named(list, Loc.Chest("Golem"), BossChest,
				"Stynger", "PossessedHatchet", "HeatRay", "StaffofEarth", "GolemFist", "SunStone");
			WarArtsCatalog.Named(list, Loc.Chest("DuqueFishron"), BossChest,
				"Flairon", "Tsunami", "RazorbladeTyphoon", "TempestStaff", "BubbleGun");
			WarArtsCatalog.Named(list, Loc.Chest("Imperatriz"), BossChest,
				"PiercingStarlight", "FairyQueenMagicItem", "FairyQueenRangedItem", "RainbowWhip",
				"EmpressBlade", "StellarTune");
			WarArtsCatalog.Named(list, Loc.Chest("SenhorDaLua"), BossChest,
				"Meowmere", "StarWrath", "Terrarian", "SDMG", "Celeb2", "LastPrism", "LunarFlareBook",
				"RainbowCrystalStaff", "LunarPortalStaff", "MoonlordTurretStaff");

			// Families the theme table lists without a weapon by weapon breakdown.
			WarArtsCatalog.Named(list, Loc.Chest("Marinho"), PreHardmodeChest,
				"PurpleClubberfish", "Swordfish", "SawtoothShark", "ReaverShark", "Harpoon", "Trident",
				"SlapHand", "FishronWings");
			WarArtsCatalog.Named(list, Loc.Chest("ShroomiteECogumelo"), HardmodeChest,
				"MushroomSpear", "Hammush", "ShroomiteDiggingClaw");
			WarArtsCatalog.Named(list, Loc.Chest("Besouro"), HardmodeChest, "BeetleHusk");

			// Every yoyo, the document's own family.
			WarArtsCatalog.Generic(list, Loc.Chest("Ioios"), includeModded, i => ItemID.Sets.Yoyo[i.type], HardmodeChest);

			// Section 7: one chest per tool family.
			WarArtsCatalog.Named(list, Loc.Chest("FerrHellstone"), ToolChest, "MoltenPickaxe", "MoltenHamaxe");
			WarArtsCatalog.Named(list, Loc.Chest("FerrConsagradas"), ToolChest, "PickaxeAxe", "Drax", "Picksaw");
			WarArtsCatalog.Named(list, Loc.Chest("FerrOuroPlatina"), ToolChest, "GoldPickaxe", "PlatinumPickaxe");
			WarArtsCatalog.Named(list, Loc.Chest("FerrEspectrais"), ToolChest, "SpectrePickaxe", "SpectreHamaxe");
			WarArtsCatalog.Named(list, Loc.Chest("FerrLuminita"), ToolChest,
				"LunarHamaxeSolar", "LunarHamaxeVortex", "LunarHamaxeNebula", "LunarHamaxeStardust");
			WarArtsCatalog.Named(list, Loc.Chest("FerrClorofita"), ToolChest,
				"ChlorophytePickaxe", "ChlorophyteDrill", "ChlorophyteGreataxe", "ChlorophyteChainsaw",
				"ChlorophyteWarhammer", "ChlorophyteJackhammer");
			WarArtsCatalog.Named(list, Loc.Chest("FerrCobreATungst"), ToolChest,
				"CopperPickaxe", "TinPickaxe", "IronPickaxe", "LeadPickaxe", "SilverPickaxe", "TungstenPickaxe");

			// Fishing poles got their own art in section 7, so they get their own chest (and bait).
			WarArtsCatalog.Generic(list, Loc.Chest("VarasDePesca"), includeModded, i => i.fishingPole > 0, ToolChest);

			cached = list;
			cachedModded = includeModded;
			cachedLang = Terraria.Localization.Language.ActiveCulture.LegacyId;
			return cached;
		}
	}
}
