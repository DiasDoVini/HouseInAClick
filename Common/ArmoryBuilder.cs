using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace HouseInAClick.Common
{
	/// <summary>
	/// Test armory: every weapon, tool and ammo in the game in named chests, one category per
	/// run of chests (a category never shares a chest with another), with a different chest
	/// style per category. The ground floor is a firing range with training dummies; the chest
	/// floors stack above it, joined by a platform shaft on the left.
	/// </summary>
	public static class ArmoryBuilder
	{
		private const int StairWidth = 3;
		private const int FloorHeight = 6;
		private const int ChestPitch = 3;
		private const int Dummies = 4;
		private const int DummySpacing = 10;
		private const int PlatformItem = ItemID.GranitePlatform;

		private sealed class Plan
		{
			public List<(string Name, int ChestItem, List<int> Items)> Chests;
			public int Categories;
			public int ItemCount;
			public int PerRow;
			public int Floors;
			public int Width;
			public int Height;
			public bool IncludeModded;
			public byte Variant;
		}

		private static Plan cachedPlan;

		/// <summary>Variant 0 is every weapon and tool in the game; variant 1 follows the Artes da Guerra document.</summary>
		public const byte VariantAll = 0;
		public const byte VariantWarArts = 1;
		public const byte VariantThemed = 2;
		public const byte VariantCount = 3;

		public static string NameOf(byte variant) => variant switch {
			VariantWarArts => "Artes da Guerra",
			VariantThemed => "Plano tematico",
			_ => "Tudo do jogo"
		};

		public static Rectangle GetFootprint(int cursorX, int cursorY, byte variant)
		{
			Plan plan = GetPlan(variant);
			return new Rectangle(cursorX - plan.Width / 2, cursorY - plan.Height + 1, plan.Width, plan.Height);
		}

		public static bool TryBuild(int cursorX, int cursorY, byte variant, out string message)
		{
			Plan plan = GetPlan(variant);
			Theme theme = Themes.Get(BiomeTheme.Granite);
			Rectangle area = GetFootprint(cursorX, cursorY, variant);
			int left = area.X;
			int right = area.Right - 1;
			int floorY = cursorY;

			if (!BuildUtils.AreaInBounds(area.X, area.Y, area.Width, area.Height))
			{
				message = "Muito perto da borda do mundo para o arsenal.";
				return false;
			}

			if (BuildUtils.AreaHasProtectedTiles(area.X, area.Y, area.Width, area.Height))
			{
				message = "Tem um bau, comoda, altar ou peca do Magic Storage na area. Escolha outro lugar.";
				return false;
			}

			if (CountFreeChests() < plan.Chests.Count)
			{
				message = $"O mundo nao tem espaco para mais {plan.Chests.Count} baus.";
				return false;
			}

			BuildUtils.ClearArea(area.X, area.Y, area.Width, area.Height, false);
			RoomKit.Shell(area.X, area.Y, area.Width, area.Height, theme);

			for (int k = 1; k < plan.Floors; k++)
			{
				int floor = FloorRow(floorY, k);
				for (int x = left + 1; x < right; x++)
					BuildUtils.SetTile(x, floor, theme.Block);

				for (int x = left + 1; x <= left + StairWidth; x++)
					BuildUtils.SetPlatform(x, floor, PlatformItem);
			}

			RoomKit.OpenDoorway(left, floorY);
			RoomKit.OpenDoorway(right, floorY);
			BuildUtils.FrameArea(area.X, area.Y, area.Width, area.Height);

			RoomKit.PlaceDoor(left, floorY, theme);
			RoomKit.PlaceDoor(right, floorY, theme);

			for (int k = 0; k < plan.Floors; k++)
			{
				int torchY = FloorRow(floorY, k) - FloorHeight;
				for (int x = left + 2; x < right - 1; x += 10)
					RoomKit.PlaceThemeTorch(x, torchY, theme);
			}

			// Firing range: training dummies spread over the ground floor.
			int dummies = 0;
			int dummyHeight = BuildUtils.GetObjectHeight(BuildUtils.TileFromItem(ItemID.TargetDummy), BuildUtils.StyleFromItem(ItemID.TargetDummy));
			for (int i = 0; i < Dummies; i++)
			{
				int x = right - 6 - i * DummySpacing;
				if (x <= left + StairWidth + 2)
					break;

				if (BuildUtils.PlaceItemWithHooks(ItemID.TargetDummy, x, floorY - dummyHeight))
					dummies++;
			}

			int firstChestX = left + 1 + StairWidth + 1;
			int placedChests = 0;
			int stored = 0;

			for (int c = 0; c < plan.Chests.Count; c++)
			{
				(string name, int chestItem, List<int> items) = plan.Chests[c];
				if (name == null)
					continue;

				int floor = FloorRow(floorY, 1 + c / plan.PerRow);
				int x = firstChestX + c % plan.PerRow * ChestPitch;

				int index = BuildUtils.PlaceChestItemOnFloor(chestItem, x, floor);
				if (index < 0)
					continue;

				Chest chest = Main.chest[index];
				chest.name = name;
				for (int s = 0; s < items.Count && s < Chest.maxItems; s++)
				{
					chest.item[s] = new Item(items[s], ArmoryCatalog.StackFor(items[s]));
					stored++;
				}

				if (Main.netMode == NetmodeID.Server)
					NetMessage.SendData(MessageID.ChestName, -1, -1, null, index, chest.x, chest.y);

				placedChests++;
			}

			BuildUtils.SyncArea(area.X - 1, area.Y - 1, area.Width + 2, area.Height + 2);

			message = $"Arsenal ({NameOf(variant)}) pronto: {stored} de {plan.ItemCount} itens em {placedChests} baus, "
				+ $"{plan.Categories} categorias, {dummies} bonecos de treino. Passe o mouse no bau para ver a categoria.";

			if (variant != VariantAll && WarArtsCatalog.Unresolved.Count > 0)
				message += $" Nao encontrei {WarArtsCatalog.Unresolved.Count} itens citados: {string.Join(", ", WarArtsCatalog.Unresolved)}.";
			return true;
		}

		private static int FloorRow(int floorY, int level) => floorY - level * (FloorHeight + 1);

		private static int CountFreeChests()
		{
			int free = 0;
			for (int i = 0; i < Main.maxChests; i++)
			{
				if (Main.chest[i] == null)
					free++;
			}

			return free;
		}

		/// <summary>Splits every category into 40 slot chests and sizes the building to fit them.</summary>
		private static Plan GetPlan(byte variant)
		{
			HouseInAClickConfig config = ModContent.GetInstance<HouseInAClickConfig>();
			int perRow = Math.Clamp(config.ArmoryChestsPerRow, 8, 40);

			// Cached because the preview asks for the footprint every frame.
			Plan cached = cachedPlan;
			if (cached != null && cached.PerRow == perRow && cached.IncludeModded == config.ArmoryIncludeModded && cached.Variant == variant)
				return cached;

			var catalog = variant switch {
				VariantWarArts => WarArtsCatalog.Build(config.ArmoryIncludeModded),
				VariantThemed => ThemedFamilyCatalog.Build(config.ArmoryIncludeModded),
				_ => ArmoryCatalog.BuildNamed(config.ArmoryIncludeModded)
			};
			var chests = new List<(string, int, List<int>)>();
			int itemCount = 0;

			foreach ((string name, int chestItem, List<int> items) in catalog)
			{
				int parts = (items.Count + Chest.maxItems - 1) / Chest.maxItems;
				itemCount += items.Count;

				for (int p = 0; p < parts; p++)
				{
					string label = parts > 1 ? $"{name} {p + 1}/{parts}" : name;
					chests.Add((label, chestItem, items.GetRange(p * Chest.maxItems, Math.Min(Chest.maxItems, items.Count - p * Chest.maxItems))));
				}
			}

			// Keep a weapon chest and its ammo chest side by side: if the pair would straddle the
			// end of a row, push an empty slot so both land on the next one.
			for (int i = 0; i + 1 < chests.Count; i++)
			{
				bool pair = chests[i + 1].Item1.StartsWith("Mun ");
				if (pair && i % perRow == perRow - 1)
				{
					chests.Insert(i, (null, 0, null));
					i++;
				}
			}

			int rows = Math.Max(1, (chests.Count + perRow - 1) / perRow);
			int floors = rows + 1;

			return cachedPlan = new Plan {
				Chests = chests,
				Categories = catalog.Count,
				ItemCount = itemCount,
				PerRow = perRow,
				Floors = floors,
				Width = StairWidth + 1 + perRow * ChestPitch + 2,
				Height = floors * (FloorHeight + 1) + 1,
				IncludeModded = config.ArmoryIncludeModded,
				Variant = variant
			};
		}
	}
}
