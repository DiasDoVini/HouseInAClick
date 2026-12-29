using Terraria;
using Terraria.ID;

namespace HouseInAClick.Common
{
	public enum BiomeTheme : byte
	{
		Forest,
		Snow,
		Desert,
		Jungle,
		Ocean,
		Mushroom,
		Corruption,
		Crimson,
		Hallow,
		Underworld,
		Sky,
		Granite,
		Marble,
		Dungeon,
		Aether,
		Meteorite,
		Dynasty
	}

	/// <summary>
	/// One matching set of shell and furniture. Pieces are items, so the crafted wall is
	/// always the one used (only crafted walls count as housing); a few blocks that have no
	/// item form are given as tiles directly.
	/// </summary>
	public sealed class Theme
	{
		public string Name;
		public ushort BlockTile;
		public int BlockItem;
		public int WallItem;
		public int Door;
		public int Table;
		public int Chair;
		public int WorkBench;
		public int Bed;
		public int Torch;
		public int Chandelier;

		public ushort Block => BlockTile != 0 ? BlockTile : BuildUtils.TileFromItem(BlockItem);

		public ushort Wall => BuildUtils.WallFromItem(WallItem);
	}

	public static class Themes
	{
		/// <summary>Themes the biome house cycles through; the last two are used by other builds.</summary>
		public const int BiomeHouseCount = (int)BiomeTheme.Aether + 1;

		public static Theme Get(BiomeTheme theme) => theme switch {
			BiomeTheme.Forest => Set("Forest", ItemID.LivingWoodWall, "LivingWood", ItemID.Torch, blockTile: TileID.LivingWood),
			BiomeTheme.Snow => Set("Snow", ItemID.BorealWoodWall, "BorealWood", ItemID.IceTorch, blockItem: ItemID.BorealWood),
			BiomeTheme.Desert => Set("Desert", ItemID.SandstoneBrickWall, "Sandstone", ItemID.DesertTorch, blockItem: ItemID.SandstoneBrick),
			BiomeTheme.Jungle => Set("Jungle", ItemID.RichMahoganyWall, "RichMahogany", ItemID.JungleTorch, blockItem: ItemID.RichMahogany),
			BiomeTheme.Ocean => Set("Ocean", ItemID.PalmWoodWall, "Coral", ItemID.CoralTorch, blockItem: ItemID.PalmWood),
			BiomeTheme.Mushroom => Set("Mushroom", ItemID.MushroomWall, "Mushroom", ItemID.MushroomTorch, blockTile: TileID.MushroomBlock),
			BiomeTheme.Corruption => Set("Corruption", ItemID.EbonwoodWall, "Ebonwood", ItemID.CorruptTorch, blockItem: ItemID.Ebonwood),
			BiomeTheme.Crimson => Set("Crimson", ItemID.ShadewoodWall, "Shadewood", ItemID.CrimsonTorch, blockItem: ItemID.Shadewood),
			BiomeTheme.Hallow => Set("Hallow", ItemID.PearlwoodWall, "Pearlwood", ItemID.HallowedTorch, blockItem: ItemID.Pearlwood),
			BiomeTheme.Underworld => Set("Underworld", ItemID.ObsidianBrickWall, "Obsidian", ItemID.DemonTorch, blockItem: ItemID.ObsidianBrick),
			BiomeTheme.Sky => Set("Sky", ItemID.DiscWall, "Skyware", ItemID.Torch, blockItem: ItemID.SunplateBlock),
			BiomeTheme.Granite => Set("Granite", ItemID.GraniteBlockWall, "Granite", ItemID.Torch, blockItem: ItemID.GraniteBlock),
			BiomeTheme.Marble => Set("Marble", ItemID.MarbleBlockWall, "Marble", ItemID.Torch, blockItem: ItemID.MarbleBlock),
			BiomeTheme.Dungeon => Set("Dungeon", ItemID.BlueBrickWall, "BlueDungeon", ItemID.BoneTorch, blockItem: ItemID.BlueBrick),
			BiomeTheme.Aether => Set("Aether", ItemID.ShimmerBrickWall, "Crystal", ItemID.ShimmerTorch, blockItem: ItemID.ShimmerBrick),
			BiomeTheme.Meteorite => Set("Meteorite", ItemID.MeteoriteBrickWall, "Meteorite", ItemID.UltrabrightTorch, blockItem: ItemID.MeteoriteBrick),
			BiomeTheme.Dynasty => Set("Dynasty", ItemID.WhiteDynastyWall, "Dynasty", ItemID.Torch, blockItem: ItemID.DynastyWood),
			_ => Set("Forest", ItemID.LivingWoodWall, "LivingWood", ItemID.Torch, blockTile: TileID.LivingWood)
		};

		/// <summary>Picks the theme for where the player stands; the rarest zones win ties.</summary>
		public static BiomeTheme Detect(Player player)
		{
			if (player.ZoneShimmer) return BiomeTheme.Aether;
			if (player.ZoneUnderworldHeight) return BiomeTheme.Underworld;
			if (player.ZoneDungeon) return BiomeTheme.Dungeon;
			if (player.ZoneGlowshroom) return BiomeTheme.Mushroom;
			if (player.ZoneGranite) return BiomeTheme.Granite;
			if (player.ZoneMarble) return BiomeTheme.Marble;
			if (player.ZoneCorrupt) return BiomeTheme.Corruption;
			if (player.ZoneCrimson) return BiomeTheme.Crimson;
			if (player.ZoneHallow) return BiomeTheme.Hallow;
			if (player.ZoneSkyHeight) return BiomeTheme.Sky;
			if (player.ZoneSnow) return BiomeTheme.Snow;
			if (player.ZoneJungle) return BiomeTheme.Jungle;
			if (player.ZoneDesert || player.ZoneUndergroundDesert) return BiomeTheme.Desert;
			if (player.ZoneBeach) return BiomeTheme.Ocean;
			return BiomeTheme.Forest;
		}

		/// <summary>Builds a theme from a furniture set prefix, e.g. "BorealWood" gives BorealWoodDoor and so on.</summary>
		private static Theme Set(string name, int wallItem, string furniture, int torch, int blockItem = 0, ushort blockTile = 0)
		{
			return new Theme {
				Name = Loc.T("Themes." + name),
				BlockItem = blockItem,
				BlockTile = blockTile,
				WallItem = wallItem,
				Door = Furniture(furniture, "Door"),
				Table = Furniture(furniture, "Table"),
				Chair = Furniture(furniture, "Chair"),
				WorkBench = Furniture(furniture, "WorkBench"),
				Bed = Furniture(furniture, "Bed"),
				Torch = torch,
				Chandelier = Furniture(furniture, "Chandelier")
			};
		}

		/// <summary>Vanilla spells the bench two ways (WorkBench and Workbench), so both are tried.</summary>
		private static int Furniture(string set, string piece)
		{
			if (ItemID.Search.TryGetId(set + piece, out int id))
				return id;

			if (piece == "WorkBench" && ItemID.Search.TryGetId(set + "Workbench", out id))
				return id;

			return ItemID.None;
		}
	}
}
