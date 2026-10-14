using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace HouseInAClick.Common
{
	/// <summary>
	/// Builds a multi floor workshop holding every vanilla crafting and processing station.
	/// The classic version puts a chest beside each station; the magic version drops the chests
	/// and adds a ground floor with a complete, connected Magic Storage network instead.
	/// Floors are packed automatically from the real tile sizes.
	/// </summary>
	public static class WorkshopBuilder
	{
		/// <summary>Martian shell. Resolved from items so tile, wall and styles always match.</summary>
		private const int BlockItem = ItemID.MartianConduitPlating;
		private const int WallItem = ItemID.MartianConduitWall;
		private const int DoorItem = ItemID.MartianDoor;
		private const int PlatformItem = ItemID.MartianPlatform;

		private const int StairWidth = 3;
		private const int ChestWidth = 2;
		private const int StationChestGap = 1;
		private const int SlotGap = 2;
		private const int Headroom = 3;
		private const int ComponentSize = 2;

		/// <summary>Magic Storage pieces placed before the units, left to right, all touching.</summary>
		private static readonly string[] AccessComponents = {
			"StorageHeart",
			"StorageAccess",
			"CraftingAccess",
			"DecraftingAccess",
			"EnvironmentAccess"
		};

		private readonly struct Station
		{
			public readonly ushort Tile;
			public readonly int Style;

			public Station(ushort tile, int style = 0)
			{
				Tile = tile;
				Style = style;
			}
		}

		private sealed class Slot
		{
			public Station Station;
			public int OffsetX;
			public int Width;
			public int Height;
		}

		private sealed class Layout
		{
			public List<List<Slot>> Rows;
			public int[] FloorHeights;
			public int[] FloorOffsets;
			public int StationFloorStart;
			public List<int> Components;
			public int TotalWidth;
			public int TotalHeight;

			public int RowWidth;
			public bool WithChests;
			public bool Magic;
			public int Units;
			public MagicStorageTier Tier;
		}

		private static readonly Station[] Stations = {
			new Station(TileID.WorkBenches),
			new Station(TileID.HeavyWorkBench),
			new Station(TileID.Tables),
			new Station(TileID.Chairs),
			new Station(TileID.Sinks),
			new Station(TileID.Furnaces),
			new Station(TileID.Hellforge),
			new Station(TileID.AdamantiteForge),
			new Station(TileID.Anvils),
			new Station(TileID.MythrilAnvil),
			new Station(TileID.Sawmill),
			new Station(TileID.Loom),
			new Station(TileID.LivingLoom),
			new Station(TileID.Kegs),
			new Station(TileID.CookingPots),
			new Station(TileID.AlchemyTable),
			new Station(TileID.TinkerersWorkbench),
			new Station(TileID.ImbuingStation),
			new Station(TileID.DyeVat),
			new Station(TileID.CrystalBall),
			new Station(TileID.Autohammer),
			new Station(TileID.LunarCraftingStation),
			new Station(TileID.Bookcases),
			new Station(TileID.MeatGrinder),
			new Station(TileID.BoneWelder),
			new Station(TileID.GlassKiln),
			new Station(TileID.HoneyDispenser),
			new Station(TileID.IceMachine),
			new Station(TileID.SkyMill),
			new Station(TileID.LihzahrdFurnace),
			new Station(TileID.FleshCloningVat),
			new Station(TileID.SteampunkBoiler),
			new Station(TileID.LesionStation),
			new Station(TileID.Extractinator),
			new Station(TileID.Solidifier)
		};

		private static Layout cachedClassic;
		private static Layout cachedMagic;
		private static List<int> cachedStationItems;

		/// <summary>Footprint the next build would occupy, used by the in world preview.</summary>
		public static Rectangle GetFootprint(int cursorX, int cursorY, bool magic)
		{
			Layout layout = GetLayout(magic);
			return new Rectangle(
				cursorX - layout.TotalWidth / 2,
				cursorY - layout.TotalHeight + 1,
				layout.TotalWidth,
				layout.TotalHeight);
		}

		public static bool TryBuild(int cursorX, int cursorY, bool magic, out string message)
		{
			if (magic && !MagicStorageBridge.Available)
			{
				message = "O mod Magic Storage precisa estar ativo para a oficina magica.";
				return false;
			}

			HouseInAClickConfig config = ModContent.GetInstance<HouseInAClickConfig>();
			Layout layout = GetLayout(magic);

			Rectangle area = GetFootprint(cursorX, cursorY, magic);
			int left = area.X;
			int right = area.X + area.Width - 1;
			int top = area.Y;
			int floorY = cursorY;
			int stationsX = left + 2 + StairWidth;

			if (!BuildUtils.AreaInBounds(area.X, area.Y, area.Width, area.Height))
			{
				message = "Nao ha espaco para a oficina aqui. Tente mais longe das bordas e do ceu.";
				return false;
			}

			if (BuildUtils.AreaHasProtectedTiles(area.X, area.Y, area.Width, area.Height))
			{
				message = "Tem um bau, comoda, altar ou peca do Magic Storage na area. Escolha outro lugar.";
				return false;
			}

			BuildUtils.ClearArea(area.X, area.Y, area.Width, area.Height, config.DropClearedTiles);

			ushort block = BuildUtils.TileFromItem(BlockItem);
			ushort wall = BuildUtils.WallFromItem(WallItem);

			// Shell: ground floor, roof and the two side columns.
			for (int x = left; x <= right; x++)
			{
				BuildUtils.SetTile(x, floorY, block);
				BuildUtils.SetTile(x, top, block);
			}

			for (int y = top + 1; y < floorY; y++)
			{
				BuildUtils.SetTile(left, y, block);
				BuildUtils.SetTile(right, y, block);
			}

			for (int x = left + 1; x < right; x++)
			{
				for (int y = top + 1; y < floorY; y++)
					BuildUtils.SetWall(x, y, wall);
			}

			for (int i = 1; i < layout.FloorOffsets.Length; i++)
			{
				int floor = floorY - layout.FloorOffsets[i];
				for (int x = left + 1; x < right; x++)
					BuildUtils.SetTile(x, floor, block);
			}

			// Doors on both ends of the ground floor.
			int doorTop = floorY - 3;
			for (int y = doorTop; y < floorY; y++)
			{
				BuildUtils.ClearTile(left, y);
				BuildUtils.ClearTile(right, y);
			}

			BuildUtils.FrameArea(area.X, area.Y, area.Width, area.Height);

			// Platform shaft on the left so you can hop between floors.
			// A platform needs support beside it, so they go in right to left.
			ushort platform = BuildUtils.TileFromItem(PlatformItem);
			int platformStyle = BuildUtils.StyleFromItem(PlatformItem);

			for (int i = 1; i < layout.FloorOffsets.Length; i++)
			{
				int floor = floorY - layout.FloorOffsets[i];
				for (int x = left + StairWidth; x >= left + 1; x--)
				{
					BuildUtils.ClearTile(x, floor);
					WorldGen.PlaceTile(x, floor, platform, true, true, -1, platformStyle);
				}
			}

			ushort door = BuildUtils.TileFromItem(DoorItem);
			int doorStyle = BuildUtils.StyleFromItem(DoorItem);
			WorldGen.PlaceObject(left, doorTop, door, true, doorStyle);
			WorldGen.PlaceObject(right, doorTop, door, true, doorStyle);

			int placed = 0;
			int failed = 0;
			int chests = 0;

			for (int r = 0; r < layout.Rows.Count; r++)
			{
				int floorIndex = layout.StationFloorStart + r;
				int rowFloor = floorY - layout.FloorOffsets[floorIndex];

				foreach (Slot slot in layout.Rows[r])
				{
					int x = stationsX + slot.OffsetX;

					if (BuildUtils.PlaceOnFloor(x, rowFloor, slot.Station.Tile, slot.Station.Style))
					{
						placed++;

						// A placed bottle on the table doubles as the early game alchemy station.
						if (slot.Station.Tile == TileID.Tables)
							WorldGen.PlaceTile(x + 1, rowFloor - slot.Height - 1, TileID.Bottles, true, false, -1, 0);
					}
					else
					{
						failed++;
					}

					if (layout.WithChests && BuildUtils.PlaceChestOnFloor(x + slot.Width + StationChestGap, rowFloor))
						chests++;
				}
			}

			// Lighting for every level, hung on the background wall.
			for (int i = 0; i < layout.FloorOffsets.Length; i++)
			{
				int torchY = floorY - layout.FloorOffsets[i] - layout.FloorHeights[i];
				for (int x = left + 2; x < right - 1; x += 10)
					BuildUtils.PlaceTorch(x, torchY);
			}

			string storageReport = magic ? BuildStorageNetwork(layout, stationsX, floorY) : null;

			BuildUtils.SyncArea(area.X - 1, area.Y - 1, area.Width + 2, area.Height + 2);

			message = magic
				? $"Oficina magica pronta: {placed} estacoes em {layout.Rows.Count} andares. {storageReport}"
				: $"Oficina pronta: {placed} estacoes e {chests} baus em {layout.Rows.Count} andares.";

			if (failed > 0)
				message += $" {failed} estacoes nao couberam.";

			return true;
		}

		/// <summary>
		/// Lays the components on the ground floor as one touching strip: accesses first, then
		/// the units, wrapping onto a second stacked row when the first is full. Touching
		/// components share a network, so no connectors are needed.
		/// </summary>
		private static string BuildStorageNetwork(Layout layout, int stationsX, int floorY)
		{
			int slotsPerRow = layout.RowWidth / ComponentSize;
			int craftingAccess = MagicStorageBridge.TryGetItem("CraftingAccess", out int type) ? type : ItemID.None;
			int unitItem = MagicStorageBridge.TryGetItem(MagicStorageBridge.UnitItemName(layout.Tier), out type) ? type : ItemID.None;
			int craftingX = -1;
			int craftingY = -1;
			int units = 0;
			int missing = 0;

			for (int k = 0; k < layout.Components.Count; k++)
			{
				int row = k / slotsPerRow;
				int x = stationsX + k % slotsPerRow * ComponentSize;
				int y = floorY - ComponentSize * (row + 1);
				int item = layout.Components[k];

				if (!MagicStorageBridge.PlaceComponent(item, x, y))
				{
					missing++;
					continue;
				}

				if (item == craftingAccess)
				{
					craftingX = x;
					craftingY = y;
				}
				else if (item == unitItem)
				{
					units++;
				}
			}

			int loaded = craftingX >= 0
				? MagicStorageBridge.FillCraftingAccess(craftingX, craftingY, GetStationItems())
				: -1;

			for (int k = 0; k < layout.Components.Count; k++)
			{
				int row = k / slotsPerRow;
				MagicStorageBridge.SyncEntity(stationsX + k % slotsPerRow * ComponentSize, floorY - ComponentSize * (row + 1));
			}

			string report = $"Magic Storage: {units} unidades {layout.Tier}";
			report += loaded >= 0
				? $", {loaded} bancadas carregadas na Crafting Access."
				: ", mas nao consegui carregar as bancadas na Crafting Access.";

			if (missing > 0)
				report += $" {missing} pecas nao encaixaram.";

			return report;
		}

		/// <summary>
		/// Item form of every crafting station, for the Crafting Access slots. Chairs are left
		/// out because they are not a station; the placed bottle is added for alchemy.
		/// </summary>
		private static List<int> GetStationItems()
		{
			if (cachedStationItems != null)
				return cachedStationItems;

			Dictionary<(int tile, int style), int> byPlacement = new();
			for (int i = 1; i < ItemID.Count; i++)
			{
				Item sample = ContentSamples.ItemsByType[i];
				if (sample.createTile != -1)
					byPlacement.TryAdd((sample.createTile, sample.placeStyle), i);
			}

			List<int> items = new();
			foreach (Station station in Stations)
			{
				if (station.Tile == TileID.Chairs)
					continue;

				if (byPlacement.TryGetValue((station.Tile, station.Style), out int item))
					items.Add(item);
			}

			items.Add(ItemID.Bottle);
			cachedStationItems = items;
			return items;
		}

		/// <summary>
		/// Packs the stations into floors and measures the building. Cached because the
		/// preview asks for the footprint every frame.
		/// </summary>
		private static Layout GetLayout(bool magic)
		{
			HouseInAClickConfig config = ModContent.GetInstance<HouseInAClickConfig>();
			int rowWidth = Math.Clamp(config.WorkshopRowWidth, 24, 120);
			bool withChests = !magic && config.WorkshopChests;
			int requestedUnits = magic ? Math.Clamp(config.MagicStorageUnits, 1, 200) : 0;
			MagicStorageTier tier = config.MagicStorageUnitTier;

			Layout cached = magic ? cachedMagic : cachedClassic;
			if (cached != null && cached.RowWidth == rowWidth && cached.WithChests == withChests
				&& cached.Units == requestedUnits && cached.Tier == tier)
				return cached;

			List<List<Slot>> rows = PackStations(rowWidth, withChests);

			List<int> components = new();
			int units = 0;
			if (magic)
			{
				foreach (string name in AccessComponents)
				{
					if (MagicStorageBridge.TryGetItem(name, out int access))
						components.Add(access);
				}

				// Two stacked strips at most, so the ground floor stays walkable.
				int capacity = rowWidth / ComponentSize * 2;
				units = Math.Clamp(requestedUnits, 0, Math.Max(0, capacity - components.Count));

				if (MagicStorageBridge.TryGetItem(MagicStorageBridge.UnitItemName(tier), out int unit))
				{
					for (int i = 0; i < units; i++)
						components.Add(unit);
				}
			}

			List<int> floorHeights = new();
			if (magic)
			{
				int strips = (components.Count + rowWidth / ComponentSize - 1) / (rowWidth / ComponentSize);
				floorHeights.Add(Math.Max(1, strips) * ComponentSize + Headroom);
			}

			foreach (List<Slot> row in rows)
			{
				int tallest = ChestWidth;
				foreach (Slot slot in row)
					tallest = Math.Max(tallest, slot.Height);

				floorHeights.Add(tallest + Headroom);
			}

			int[] offsets = new int[floorHeights.Count];
			int offset = 0;
			for (int i = 0; i < floorHeights.Count; i++)
			{
				offsets[i] = offset;
				offset += floorHeights[i] + 1;
			}

			Layout layout = new() {
				Rows = rows,
				FloorHeights = floorHeights.ToArray(),
				FloorOffsets = offsets,
				StationFloorStart = magic ? 1 : 0,
				Components = components,
				TotalWidth = StairWidth + 1 + rowWidth + 2,
				TotalHeight = offset + 1,
				RowWidth = rowWidth,
				WithChests = withChests,
				Magic = magic,
				Units = requestedUnits,
				Tier = tier
			};

			if (magic)
				cachedMagic = layout;
			else
				cachedClassic = layout;

			return layout;
		}

		/// <summary>Greedy left to right packing of the station list into rows.</summary>
		private static List<List<Slot>> PackStations(int rowWidth, bool withChests)
		{
			List<List<Slot>> rows = new();
			List<Slot> row = new();
			int cursor = 0;

			foreach (Station station in Stations)
			{
				int width = BuildUtils.GetObjectWidth(station.Tile, station.Style);
				int height = BuildUtils.GetObjectHeight(station.Tile, station.Style);
				int slotWidth = withChests ? width + StationChestGap + ChestWidth : width;

				if (row.Count > 0 && cursor + slotWidth > rowWidth)
				{
					rows.Add(row);
					row = new List<Slot>();
					cursor = 0;
				}

				row.Add(new Slot { Station = station, OffsetX = cursor, Width = width, Height = height });
				cursor += slotWidth + SlotGap;
			}

			if (row.Count > 0)
				rows.Add(row);

			return rows;
		}
	}
}
