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

		public static List<(string Name, int Chest, List<int> Items)> Build(bool includeModded)
		{
			if (cached != null && cachedModded == includeModded)
				return cached;

			Unresolved.Clear();
			var list = new List<(string, int, List<int>)>();

			// 1. Generic arts: one chest per weapon class, same condition as the art itself.
			Generic(list, "G Lancas", includeModded, i => ItemID.Sets.Spears[i.type] || ProjAI(i) == ProjAIStyleID.Spear);
			Generic(list, "G Espadas curtas", includeModded, i => i.damage > 0 && i.useStyle == ItemUseStyleID.Rapier);
			Generic(list, "G Espadas longas", includeModded, i => i.damage > 0 && i.useStyle == ItemUseStyleID.Swing
				&& i.CountsAsClass(DamageClass.Melee) && i.pick == 0 && i.axe == 0 && i.hammer == 0);
			Generic(list, "G Ioios", includeModded, i => ItemID.Sets.Yoyo[i.type] || ProjAI(i) == ProjAIStyleID.Yoyo);
			Generic(list, "G Manguais", includeModded, i => ProjAI(i) == ProjAIStyleID.Flail);
			Generic(list, "G Bumerangues", includeModded, i => ProjAI(i) == ProjAIStyleID.Boomerang);
			Generic(list, "G Arcos", includeModded, i => i.useAmmo == AmmoID.Arrow);
			Generic(list, "G Metralhadoras", includeModded, i => i.useAmmo == AmmoID.Bullet && i.useTime <= 12);
			Generic(list, "G Lanca-foguetes", includeModded, i => i.useAmmo == AmmoID.Rocket);
			Generic(list, "G Cajados magicos", includeModded, i => IsMagic(i) && Item.staff[i.type]);
			Generic(list, "G Livros de magia", includeModded, i => IsMagic(i) && !Item.staff[i.type]);
			Generic(list, "G Invocacao", includeModded, i => i.damage > 0 && i.CountsAsClass(DamageClass.Summon)
				&& !i.sentry && i.DamageType != DamageClass.SummonMeleeSpeed);
			Generic(list, "G Chicotes", includeModded, i => i.DamageType == DamageClass.SummonMeleeSpeed);
			Generic(list, "G Picaretas", includeModded, i => i.pick > 0 && !i.channel);
			Generic(list, "G Machados", includeModded, i => i.axe > 0 && !i.channel);
			Generic(list, "G Martelos", includeModded, i => i.hammer > 0 && i.axe == 0);
			Generic(list, "G Brocas", includeModded, i => (i.pick > 0 || i.axe > 0) && i.channel);
			Generic(list, "G Redes", includeModded, i => ItemID.Sets.CatchingTool[i.type]);
			Generic(list, "G Varas de pesca", includeModded, i => i.fishingPole > 0);
			Generic(list, "G Munic especial", includeModded, i => IsShooter(i) && i.useAmmo != AmmoID.None
				&& i.useAmmo != AmmoID.Arrow && i.useAmmo != AmmoID.Bullet && i.useAmmo != AmmoID.Rocket);
			Generic(list, "G Arremesso", includeModded, i => i.consumable && i.damage > 0 && i.useAmmo == AmmoID.None
				&& i.CountsAsClass(DamageClass.Ranged) && i.createTile == -1);
			Generic(list, "G Bombas", includeModded, i => ItemID.Sets.ItemsThatCountAsBombsForDemolitionistToSpawn[i.type]);
			Generic(list, "G Sem municao", includeModded, i => IsShooter(i) && i.useAmmo == AmmoID.None && !i.consumable);

			// 2. Exclusive arts, exactly the weapons the document names.
			Named(list, "X Espadas", ExclusiveChest,
				"Muramasa", "Katana", "EnchantedSword", "Excalibur", "TrueExcalibur", "NightsEdge", "TrueNightsEdge",
				"TerraBlade", "BluePhaseblade", "RedPhaseblade", "GreenPhaseblade", "PurplePhaseblade", "WhitePhaseblade",
				"YellowPhaseblade", "BluePhasesaber", "RedPhasesaber", "GreenPhasesaber", "PurplePhasesaber",
				"WhitePhasesaber", "YellowPhasesaber", "Terragrim", "Arkhalis", "TheHorsemansBlade", "Zenith");
			Named(list, "X Lancas e corrent", ExclusiveChest,
				"NorthPole", "MushroomSpear", "Gungnir", "SolarEruption", "DayBreak", "ChainKnife", "ChainGuillotines",
				"GolemFist", "KOCannon", "Flairon", "FlyingKnife", "ScourgeoftheCorruptor", "VampireKnives",
				"ShadowFlameKnife", "Umbrella", "TragicUmbrella");
			Named(list, "X A distancia", ExclusiveChest,
				"Revolver", "QuadBarrelShotgun", "Xenopopper", "OnyxBlaster", "VortexBeater", "DD2PhoenixBow", "Phantasm");
			Named(list, "X Munic especial", ExclusiveChest,
				"StarCannon", "SuperStarCannon", "Sandgun", "Blowpipe", "Blowgun", "DartPistol", "DartRifle",
				"Flamethrower", "ElfMelter", "CoinGun", "FlareGun", "Stynger", "SnowballCannon", "CandyCornRifle",
				"JackOLanternLauncher", "StakeLauncher", "NailGun", "Clentaminator", "Clentaminator2");
			Named(list, "X Arremesso", ExclusiveChest,
				"Shuriken", "SpikyBall", "Beenade", "FrostDaggerfish", "BoneJavelin", "BoneDagger", "MolotovCocktail",
				"HolyWater", "UnholyWater", "BloodWater");
			Named(list, "X Sem municao", ExclusiveChest,
				"Harpoon", "PiranhaGun", "Toxikarp", "PainterPaintballGun", "ConfettiGun");

			// 3.1 Coverage gaps: whole classes that get no art today.
			Generic(list, "F Bala lenta", includeModded, i => i.useAmmo == AmmoID.Bullet && i.useTime > 12, GapChest);
			Generic(list, "F Magia canaliz", includeModded, i => IsMagic(i) && i.channel, GapChest);
			Generic(list, "F Magia sem grafic", includeModded, i => IsMagic(i) && i.noUseGraphic, GapChest);
			Generic(list, "F Sentinelas", includeModded, i => i.sentry, GapChest);

			// 3.2 Suggested exclusives.
			Named(list, "S Espadas", SuggestedChest,
				"Meowmere", "StarWrath", "Starfury", "InfluxWaver", "Seedler", "DeathSickle", "ChristmasTreeSword",
				"BeeKeeper", "BreakerBlade", "FieryGreatsword", "BladeofGrass", "LightsBane", "BloodButcherer");
			Named(list, "S Ioios", SuggestedChest, "Terrarian", "Kraken", "ValkyrieYoyo", "Yelets", "Amarok", "HiveFive");
			Named(list, "S Manguais", SuggestedChest, "Sunfury", "DaoofPow", "BlueMoon", "BallOHurt", "Anchor");
			Named(list, "S Bumerangues", SuggestedChest,
				"PossessedHatchet", "PaladinsHammer", "LightDisc", "Bananarang", "Shroomerang");
			Named(list, "S Arcos", SuggestedChest,
				"Tsunami", "PulseBow", "DaedalusStormbow", "FairyQueenRangedItem", "DD2BetsyBow", "HellwingBow");
			Named(list, "S Armas de fogo", SuggestedChest,
				"SDMG", "Megashark", "ChainGun", "Celeb2", "ElectrosphereLauncher", "SnowmanCannon");
			Named(list, "S Magicas", SuggestedChest,
				"LastPrism", "RazorbladeTyphoon", "NebulaBlaze", "LunarFlareBook", "BatScepter", "MagnetSphere",
				"RainbowGun", "GoldenShower", "CrystalStorm", "MedusaHead", "NimbusRod");
			Named(list, "S Invocacao", SuggestedChest,
				"StardustDragonStaff", "EmpressBlade", "XenoStaff", "OpticStaff", "Smolstar", "RavenStaff");
			Named(list, "S Chicotes", SuggestedChest,
				"RainbowWhip", "MaceWhip", "FireWhip", "SwordWhip", "ScytheWhip");
			Named(list, "S Ferramentas", SuggestedChest,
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
				list.Add(("Emblemas", EmblemChest, emblems));

			cached = list;
			cachedModded = includeModded;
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
				list.Add((Shorten("Mun " + name, 16), AmmoChest, supplies));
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
