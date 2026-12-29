using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace HouseInAClick.Common
{
	public enum ArmoryCategory
	{
		Melee,
		Spears,
		Yoyos,
		Bows,
		Guns,
		Launchers,
		OtherRanged,
		Magic,
		Minions,
		Sentries,
		Whips,
		Throwing,
		OtherWeapons,
		Pickaxes,
		Hamaxes,
		Axes,
		Hammers,
		FishingPoles,
		Hooks,
		Ammo
	}

	/// <summary>
	/// Sorts every weapon, tool and ammo in the game into categories straight from the item
	/// data (damage class, pick/axe/hammer power, ammo type, hook projectile...), so nothing
	/// is hand listed and new items land in the right chest on their own.
	/// </summary>
	public static class ArmoryCatalog
	{
		/// <summary>Chest name (max 20 characters in game, leaving room for " 10/12") and the chest item used.</summary>
		public static readonly Dictionary<ArmoryCategory, (string Name, int Chest)> Info = new() {
			[ArmoryCategory.Melee] = ("CorpoACorpo", ItemID.GoldChest),
			[ArmoryCategory.Spears] = ("Lancas", ItemID.ShadowChest),
			[ArmoryCategory.Yoyos] = ("Ioios", ItemID.IvyChest),
			[ArmoryCategory.Bows] = ("Arcos", ItemID.LivingWoodChest),
			[ArmoryCategory.Guns] = ("ArmasDeFogo", ItemID.MeteoriteChest),
			[ArmoryCategory.Launchers] = ("Lancadores", ItemID.MartianChest),
			[ArmoryCategory.OtherRanged] = ("LongoAlcance", ItemID.Barrel),
			[ArmoryCategory.Magic] = ("Magia", ItemID.CrystalChest),
			[ArmoryCategory.Minions] = ("Lacaios", ItemID.PearlwoodChest),
			[ArmoryCategory.Sentries] = ("Sentinelas", ItemID.SkywareChest),
			[ArmoryCategory.Whips] = ("Chicotes", ItemID.RichMahoganyChest),
			[ArmoryCategory.Throwing] = ("Arremessaveis", ItemID.WaterChest),
			[ArmoryCategory.OtherWeapons] = ("OutrasArmas", ItemID.Chest),
			[ArmoryCategory.Pickaxes] = ("Picaretas", ItemID.GraniteChest),
			[ArmoryCategory.Hamaxes] = ("MarteloMachados", ItemID.MarbleChest),
			[ArmoryCategory.Axes] = ("Machados", ItemID.BorealWoodChest),
			[ArmoryCategory.Hammers] = ("Martelos", ItemID.ObsidianChest),
			[ArmoryCategory.FishingPoles] = ("VarasDePesca", ItemID.IceChest),
			[ArmoryCategory.Hooks] = ("Ganchos", ItemID.SpiderChest),
			[ArmoryCategory.Ammo] = ("Municao", ItemID.DynastyChest)
		};

		private static readonly HashSet<int> Excluded = new() {
			ItemID.CopperCoin, ItemID.SilverCoin, ItemID.GoldCoin, ItemID.PlatinumCoin
		};

		private static List<(ArmoryCategory Category, List<int> Items)> cached;
		private static bool cachedModded;
		private static int cachedLang;

		/// <summary>Categories in display order, each with its items sorted by id.</summary>
		public static List<(ArmoryCategory Category, List<int> Items)> Build(bool includeModded)
		{
			if (cached != null && cachedModded == includeModded && cachedLang == Terraria.Localization.Language.ActiveCulture.LegacyId)
				return cached;

			var buckets = new SortedDictionary<ArmoryCategory, List<int>>();
			int count = includeModded ? ItemLoader.ItemCount : ItemID.Count;

			for (int type = 1; type < count; type++)
			{
				if (!ContentSamples.ItemsByType.TryGetValue(type, out Item item) || item.IsAir)
					continue;

				if (ItemID.Sets.Deprecated[type] || Excluded.Contains(type))
					continue;

				if (Classify(item) is not ArmoryCategory category)
					continue;

				if (!buckets.TryGetValue(category, out List<int> list))
					buckets[category] = list = new List<int>();

				list.Add(type);
			}

			cached = new List<(ArmoryCategory, List<int>)>();
			foreach (var pair in buckets)
				cached.Add((pair.Key, pair.Value));

			cachedModded = includeModded;
			cachedLang = Terraria.Localization.Language.ActiveCulture.LegacyId;
			return cached;
		}

		/// <summary>The catalog in the shape the armory builder wants: chest label, chest style, items.</summary>
		public static List<(string Name, int Chest, List<int> Items)> BuildNamed(bool includeModded)
		{
			var named = new List<(string, int, List<int>)>();
			foreach ((ArmoryCategory category, List<int> items) in Build(includeModded))
			{
				(string key, int chest) = Info[category];
				named.Add((Loc.Chest(key), chest, items));
			}

			return named;
		}

		/// <summary>How many of an item go in a slot: a full stack for ammo and throwables, one otherwise.</summary>
		public static int StackFor(int type)
		{
			// Coins are the Coin Gun's ammo, so they belong in the armory, but a full stack of
			// platinum would be silly: a hundred of each is plenty to test with.
			if (Excluded.Contains(type))
				return 100;

			int max = ContentSamples.ItemsByType[type].maxStack;
			return max > 1 ? max : 1;
		}

		/// <summary>Tools first (a pickaxe also has damage), then hooks and ammo, then weapons by class.</summary>
		private static ArmoryCategory? Classify(Item item)
		{
			if (item.accessory)
				return null;

			if (item.pick > 0) return ArmoryCategory.Pickaxes;
			if (item.axe > 0 && item.hammer > 0) return ArmoryCategory.Hamaxes;
			if (item.axe > 0) return ArmoryCategory.Axes;
			if (item.hammer > 0) return ArmoryCategory.Hammers;
			if (item.fishingPole > 0) return ArmoryCategory.FishingPoles;

			if (item.shoot > ProjectileID.None && item.shoot < Main.projHook.Length && Main.projHook[item.shoot])
				return ArmoryCategory.Hooks;

			if (item.ammo > 0 && item.damage > 0)
				return ArmoryCategory.Ammo;

			// Weapons: must deal damage, be usable and not be a block or furniture.
			if (item.damage <= 0 || item.useStyle == ItemUseStyleID.None || item.createTile != -1 || item.ammo > 0)
				return null;

			if (item.consumable)
				return ArmoryCategory.Throwing;

			if (item.DamageType == DamageClass.SummonMeleeSpeed)
				return ArmoryCategory.Whips;

			if (item.CountsAsClass(DamageClass.Summon))
				return item.sentry ? ArmoryCategory.Sentries : ArmoryCategory.Minions;

			if (item.CountsAsClass(DamageClass.Magic))
				return ArmoryCategory.Magic;

			// Anything that consumes ammo is ranged, even when its damage class is generic (Flare Gun).
			if (item.CountsAsClass(DamageClass.Ranged) || item.useAmmo != AmmoID.None)
			{
				if (item.useAmmo == AmmoID.Arrow) return ArmoryCategory.Bows;
				if (item.useAmmo == AmmoID.Bullet) return ArmoryCategory.Guns;
				if (item.useAmmo == AmmoID.Rocket) return ArmoryCategory.Launchers;
				return ArmoryCategory.OtherRanged;
			}

			if (item.CountsAsClass(DamageClass.Melee))
			{
				if (ItemID.Sets.Yoyo[item.type]) return ArmoryCategory.Yoyos;
				if (ItemID.Sets.Spears[item.type]) return ArmoryCategory.Spears;
				return ArmoryCategory.Melee;
			}

			return ArmoryCategory.OtherWeapons;
		}
	}
}
