using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace HouseInAClick.Common
{
	/// <summary>
	/// Chest layout that mirrors the "Artes da Guerra" coverage document: the 23 generic art
	/// classes (filled by the same condition the arts use), the exclusive art lists item by
	/// item, the coverage gaps and the suggested lists, plus the mod's own emblems.
	///
	/// Named items are resolved by internal name, which does not change with the game language.
	/// Anything that fails to resolve is recorded in <see cref="Unresolved"/> so it shows up in
	/// the build message instead of silently going missing.
	/// </summary>
	public static class WarArtsCatalog
	{
		/// <summary>Internal names from the document that no loaded mod provides.</summary>
		public static readonly List<string> Unresolved = new();

		private const int GenericChest = ItemID.Chest;
		private const int ExclusiveChest = ItemID.GoldChest;
		private const int GapChest = ItemID.ShadowChest;
		private const int SuggestedChest = ItemID.IvyChest;
		private const int EmblemChest = ItemID.CrystalChest;
		private const int AmmoChest = ItemID.MartianChest;

		private static List<(string Name, int Chest, List<int> Items)> cached;
		private static bool cachedModded;
		private static int cachedLang;

		public static List<(string Name, int Chest, List<int> Items)> Build(bool includeModded)
		{
			if (cached != null && cachedModded == includeModded && cachedLang == Terraria.Localization.Language.ActiveCulture.LegacyId)
				return cached;

			Unresolved.Clear();
			var list = new List<(string, int, List<int>)>();

			// 1. Generic arts: one chest per weapon class, same condition as the art itself.
			Generic(list, Loc.Chest("GLancas"), includeModded, i => ItemID.Sets.Spears[i.type] || ProjAI(i) == ProjAIStyleID.Spear);
			Generic(list, Loc.Chest("GEspadasCurtas"), includeModded, i => i.damage > 0 && i.useStyle == ItemUseStyleID.Rapier);
			Generic(list, Loc.Chest("GEspadasLongas"), includeModded, i => i.damage > 0 && i.useStyle == ItemUseStyleID.Swing
				&& i.CountsAsClass(DamageClass.Melee) && i.pick == 0 && i.axe == 0 && i.hammer == 0);
			Generic(list, Loc.Chest("GIoios"), includeModded, i => ItemID.Sets.Yoyo[i.type] || ProjAI(i) == ProjAIStyleID.Yoyo);
			Generic(list, Loc.Chest("GManguais"), includeModded, i => ProjAI(i) == ProjAIStyleID.Flail);
			Generic(list, Loc.Chest("GBumerangues"), includeModded, i => ProjAI(i) == ProjAIStyleID.Boomerang);
			Generic(list, Loc.Chest("GArcos"), includeModded, i => i.useAmmo == AmmoID.Arrow);
			Generic(list, Loc.Chest("GMetralhadoras"), includeModded, i => i.useAmmo == AmmoID.Bullet && i.useTime <= 12);
			Generic(list, Loc.Chest("GLancaFoguetes"), includeModded, i => i.useAmmo == AmmoID.Rocket);
			Generic(list, Loc.Chest("GCajadosMagicos"), includeModded, i => IsMagic(i) && Item.staff[i.type]);
			Generic(list, Loc.Chest("GLivrosDeMagia"), includeModded, i => IsMagic(i) && !Item.staff[i.type]);
			Generic(list, Loc.Chest("GInvocacao"), includeModded, i => i.damage > 0 && i.CountsAsClass(DamageClass.Summon)
				&& !i.sentry && i.DamageType != DamageClass.SummonMeleeSpeed);
			Generic(list, Loc.Chest("GChicotes"), includeModded, i => i.DamageType == DamageClass.SummonMeleeSpeed);
			Generic(list, Loc.Chest("GPicaretas"), includeModded, i => i.pick > 0 && !i.channel);
			Generic(list, Loc.Chest("GMachados"), includeModded, i => i.axe > 0 && !i.channel);
			Generic(list, Loc.Chest("GMartelos"), includeModded, i => i.hammer > 0 && i.axe == 0);
			Generic(list, Loc.Chest("GBrocas"), includeModded, i => (i.pick > 0 || i.axe > 0) && i.channel);
			Generic(list, Loc.Chest("GRedes"), includeModded, i => ItemID.Sets.CatchingTool[i.type]);
			Generic(list, Loc.Chest("GVarasDePesca"), includeModded, i => i.fishingPole > 0);
			Generic(list, Loc.Chest("GMunicEspecial"), includeModded, i => IsShooter(i) && i.useAmmo != AmmoID.None
				&& i.useAmmo != AmmoID.Arrow && i.useAmmo != AmmoID.Bullet && i.useAmmo != AmmoID.Rocket);
			Generic(list, Loc.Chest("GArremesso"), includeModded, i => i.consumable && i.damage > 0 && i.useAmmo == AmmoID.None
				&& i.CountsAsClass(DamageClass.Ranged) && i.createTile == -1);
			Generic(list, Loc.Chest("GBombas"), includeModded, i => ItemID.Sets.ItemsThatCountAsBombsForDemolitionistToSpawn[i.type]);
			Generic(list, Loc.Chest("GSemMunicao"), includeModded, i => IsShooter(i) && i.useAmmo == AmmoID.None && !i.consumable);

			// 2. Exclusive arts, exactly the weapons the document names.
			Named(list, Loc.Chest("XEspadas"), ExclusiveChest,
				"Muramasa", "Katana", "EnchantedSword", "Excalibur", "TrueExcalibur", "NightsEdge", "TrueNightsEdge",
				"TerraBlade", "BluePhaseblade", "RedPhaseblade", "GreenPhaseblade", "PurplePhaseblade", "WhitePhaseblade",
				"YellowPhaseblade", "BluePhasesaber", "RedPhasesaber", "GreenPhasesaber", "PurplePhasesaber",
				"WhitePhasesaber", "YellowPhasesaber", "Terragrim", "Arkhalis", "TheHorsemansBlade", "Zenith");
			Named(list, Loc.Chest("XLancasECorrent"), ExclusiveChest,
				"NorthPole", "MushroomSpear", "Gungnir", "SolarEruption", "DayBreak", "ChainKnife", "ChainGuillotines",
				"GolemFist", "KOCannon", "Flairon", "FlyingKnife", "ScourgeoftheCorruptor", "VampireKnives",
				"ShadowFlameKnife", "Umbrella", "TragicUmbrella");
			Named(list, Loc.Chest("XADistancia"), ExclusiveChest,
				"Revolver", "QuadBarrelShotgun", "Xenopopper", "OnyxBlaster", "VortexBeater", "DD2PhoenixBow", "Phantasm");
			Named(list, Loc.Chest("XMunicEspecial"), ExclusiveChest,
				"StarCannon", "SuperStarCannon", "Sandgun", "Blowpipe", "Blowgun", "DartPistol", "DartRifle",
				"Flamethrower", "ElfMelter", "CoinGun", "FlareGun", "Stynger", "SnowballCannon", "CandyCornRifle",
				"JackOLanternLauncher", "StakeLauncher", "NailGun", "Clentaminator", "Clentaminator2");
			Named(list, Loc.Chest("XArremesso"), ExclusiveChest,
				"Shuriken", "SpikyBall", "Beenade", "FrostDaggerfish", "BoneJavelin", "BoneDagger", "MolotovCocktail",
				"HolyWater", "UnholyWater", "BloodWater");
			Named(list, Loc.Chest("XSemMunicao"), ExclusiveChest,
				"Harpoon", "PiranhaGun", "Toxikarp", "PainterPaintballGun", "ConfettiGun");

			// 3.1 Coverage gaps: whole classes that get no art today.
			Generic(list, Loc.Chest("FBalaLenta"), includeModded, i => i.useAmmo == AmmoID.Bullet && i.useTime > 12, GapChest);
			Generic(list, Loc.Chest("FMagiaCanaliz"), includeModded, i => IsMagic(i) && i.channel, GapChest);
			Generic(list, Loc.Chest("FMagiaSemGrafic"), includeModded, i => IsMagic(i) && i.noUseGraphic, GapChest);
			Generic(list, Loc.Chest("FSentinelas"), includeModded, i => i.sentry, GapChest);

			// 3.2 Suggested exclusives.
			Named(list, Loc.Chest("SEspadas"), SuggestedChest,
				"Meowmere", "StarWrath", "Starfury", "InfluxWaver", "Seedler", "DeathSickle", "ChristmasTreeSword",
				"BeeKeeper", "BreakerBlade", "FieryGreatsword", "BladeofGrass", "LightsBane", "BloodButcherer");
			Named(list, Loc.Chest("SIoios"), SuggestedChest, "Terrarian", "Kraken", "ValkyrieYoyo", "Yelets", "Amarok", "HiveFive");
			Named(list, Loc.Chest("SManguais"), SuggestedChest, "Sunfury", "DaoofPow", "BlueMoon", "BallOHurt", "Anchor");
			Named(list, Loc.Chest("SBumerangues"), SuggestedChest,
				"PossessedHatchet", "PaladinsHammer", "LightDisc", "Bananarang", "Shroomerang");
			Named(list, Loc.Chest("SArcos"), SuggestedChest,
				"Tsunami", "PulseBow", "DaedalusStormbow", "FairyQueenRangedItem", "DD2BetsyBow", "HellwingBow");
			Named(list, Loc.Chest("SArmasDeFogo"), SuggestedChest,
				"SDMG", "Megashark", "ChainGun", "Celeb2", "ElectrosphereLauncher", "SnowmanCannon");
			Named(list, Loc.Chest("SMagicas"), SuggestedChest,
				"LastPrism", "RazorbladeTyphoon", "NebulaBlaze", "LunarFlareBook", "BatScepter", "MagnetSphere",
				"RainbowGun", "GoldenShower", "CrystalStorm", "MedusaHead", "NimbusRod");
			Named(list, Loc.Chest("SInvocacao"), SuggestedChest,
				"StardustDragonStaff", "EmpressBlade", "XenoStaff", "OpticStaff", "Smolstar", "RavenStaff");
			Named(list, Loc.Chest("SChicotes"), SuggestedChest,
				"RainbowWhip", "MaceWhip", "FireWhip", "SwordWhip", "ScytheWhip");
			Named(list, Loc.Chest("SFerramentas"), SuggestedChest,
				"Drax", "Picksaw", "LaserDrill", "ShroomiteDiggingClaw", "ChlorophyteJackhammer");

			// The mod's own items, wherever they are loaded from.
			var emblems = new List<int>();
			foreach (string name in new[] { "WarEmblem", "DebugMedallion" })
			{
				if (FindModItem(name) is int type)
					emblems.Add(type);
				else
					Unresolved.Add(name);
			}

			if (emblems.Count > 0)
				list.Add((Loc.Chest("Emblemas"), EmblemChest, emblems));

			cached = list;
			cachedModded = includeModded;
			cachedLang = Terraria.Localization.Language.ActiveCulture.LegacyId;
			return cached;
		}

		internal static void Generic(List<(string, int, List<int>)> list, string name, bool includeModded, Func<Item, bool> match, int chest = GenericChest)
		{
			var items = new List<int>();
			int count = includeModded ? ItemLoader.ItemCount : ItemID.Count;

			for (int type = 1; type < count; type++)
			{
				if (!ContentSamples.ItemsByType.TryGetValue(type, out Item item) || item.IsAir)
					continue;

				if (ItemID.Sets.Deprecated[type] || item.accessory)
					continue;

				if (match(item))
					items.Add(type);
			}

			if (items.Count > 0)
				AddWithAmmo(list, name, chest, items);
		}

		/// <summary>
		/// Adds the weapon chest and, right after it, a chest with what those weapons consume:
		/// every ammo type any of them uses (sand for the Sandgun, stars for the Star Cannon,
		/// darts, gel, stakes, nails, solutions...) and bait for fishing poles.
		/// </summary>
		internal static void AddWithAmmo(List<(string, int, List<int>)> list, string name, int chest, List<int> items)
		{
			list.Add((name, chest, items));

			var ammoKinds = new HashSet<int>();
			bool needsBait = false;
			foreach (int type in items)
			{
				Item item = ContentSamples.ItemsByType[type];
				if (item.useAmmo != AmmoID.None)
					ammoKinds.Add(item.useAmmo);

				if (item.fishingPole > 0)
					needsBait = true;
			}

			if (ammoKinds.Count == 0 && !needsBait)
				return;

			var supplies = new List<int>();
			for (int type = 1; type < ItemID.Count; type++)
			{
				if (!ContentSamples.ItemsByType.TryGetValue(type, out Item item) || item.IsAir || ItemID.Sets.Deprecated[type])
					continue;

				if ((item.ammo != AmmoID.None && ammoKinds.Contains(item.ammo)) || (needsBait && item.bait > 0))
					supplies.Add(type);
			}

			if (supplies.Count > 0)
				list.Add((Shorten(Loc.T("Chests.AmmoPrefix") + name, 16), AmmoChest, supplies));
		}

		/// <summary>Chest names are capped at 20 characters in game, and a part suffix may still be appended.</summary>
		private static string Shorten(string text, int max) => text.Length <= max ? text : text[..max].TrimEnd();

		internal static void Named(List<(string, int, List<int>)> list, string name, int chest, params string[] internalNames)
		{
			var items = new List<int>();
			foreach (string internalName in internalNames)
			{
				if (ItemID.Search.TryGetId(internalName, out int type))
					items.Add(type);
				else if (FindModItem(internalName) is int modded)
					items.Add(modded);
				else if (FindByDisplayName(internalName) is int byName)
					items.Add(byName);
				else
					Unresolved.Add(internalName);
			}

			if (items.Count > 0)
				AddWithAmmo(list, name, chest, items);
		}

		/// <summary>Last resort: match the display name, ignoring spaces and case.</summary>
		private static int? FindByDisplayName(string name)
		{
			string wanted = name.Replace(" ", "").ToLowerInvariant();
			for (int type = 1; type < ItemLoader.ItemCount; type++)
			{
				if (ContentSamples.ItemsByType.TryGetValue(type, out Item item) && !item.IsAir
					&& item.Name.Replace(" ", "").ToLowerInvariant() == wanted)
					return type;
			}

			return null;
		}

		/// <summary>Looks for an item with this internal name in every loaded mod.</summary>
		private static int? FindModItem(string internalName)
		{
			foreach (Mod mod in ModLoader.Mods)
			{
				if (mod.TryFind(internalName, out ModItem item))
					return item.Type;
			}

			return null;
		}

		private static bool IsMagic(Item item) => item.damage > 0 && item.mana > 0 && item.CountsAsClass(DamageClass.Magic);

		private static bool IsShooter(Item item)
			=> item.damage > 0 && item.useStyle == ItemUseStyleID.Shoot && item.CountsAsClass(DamageClass.Ranged);

		/// <summary>AI style of the projectile a weapon fires, which is how the arts tell flails from boomerangs.</summary>
		private static int ProjAI(Item item)
		{
			if (item.shoot <= ProjectileID.None || !ContentSamples.ProjectilesByType.TryGetValue(item.shoot, out Projectile projectile))
				return -1;

			return projectile.aiStyle;
		}
	}
}
