using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace HouseInAClick.Common
{
	/// <summary>
	/// Boss arena: an open field with an asphalt floor (running speed), stacked rows of
	/// platforms, and every stationary buff source spread along it: campfires on every layer,
	/// heart lanterns and stars in bottles hanging under the platforms, a strip of buff stations
	/// on the floor and a honey pool in the middle.
	/// </summary>
	public static class ArenaBuilder
	{
		private const int FloorItem = ItemID.AsphaltBlock;
		private const int PlatformItem = ItemID.WoodPlatform;
		private const int TopHeadroom = 6;
		private const int PoolHalfWidth = 3;
		private const int Spread = 30;

		/// <summary>Floor stations, each giving its own buff when used or stood near.</summary>
		private static readonly int[] BuffStations = {
			ItemID.Sunflower,
			ItemID.CrystalBall,
			ItemID.AmmoBox,
			ItemID.BewitchingTable,
			ItemID.SharpeningStation,
			ItemID.WarTable,
			ItemID.SliceOfCake,
			ItemID.CatBast,
			ItemID.GardenGnome
		};

		public static Rectangle GetFootprint(int cursorX, int cursorY)
		{
			GetSize(out int width, out int layers, out int spacing);
			int height = layers * spacing + TopHeadroom;

			// Two extra rows below the floor hold the honey pool.
			return new Rectangle(cursorX - width / 2, cursorY - height, width, height + 3);
		}

		public static bool TryBuild(int cursorX, int cursorY, out string message)
		{
			GetSize(out _, out int layers, out int spacing);
			Rectangle area = GetFootprint(cursorX, cursorY);
			int left = area.X;
			int right = area.X + area.Width - 1;
			int top = area.Y;
			int floorY = cursorY;

			if (!BuildUtils.AreaInBounds(area.X, area.Y, area.Width, area.Height))
			{
				message = "Nao ha espaco para a arena aqui. Tente mais longe das bordas e do ceu.";
				return false;
			}

			// An arena this wide will often cross a chest or an altar; leave those standing.
			int preserved = BuildUtils.CountProtectedTiles(area.X, area.Y, area.Width, area.Height);

			// Open sky above the floor. No drops: the area is far too large for that.
			BuildUtils.ClearArea(left, top, area.Width, floorY - top, false, preserveProtected: true);
			BuildUtils.ClearWalls(left, top, area.Width, floorY - top);

			ushort floor = BuildUtils.TileFromItem(FloorItem);
			for (int x = left; x <= right; x++)
				BuildUtils.SetTileUnlessProtected(x, floorY, floor);

			// Honey pool, two tiles deep and flush with the floor.
			int poolLeft = cursorX - PoolHalfWidth;
			int poolRight = cursorX + PoolHalfWidth - 1;
			for (int x = poolLeft - 1; x <= poolRight + 1; x++)
			{
				for (int y = floorY; y <= floorY + 2; y++)
				{
					bool inside = x >= poolLeft && x <= poolRight && y <= floorY + 1;
					if (BuildUtils.IsProtected(Main.tile[x, y]))
						continue;

					if (inside)
						BuildUtils.ClearTile(x, y);
					else
						BuildUtils.SetTile(x, y, floor);
				}
			}

			// Anchor blocks at both ends of every layer so the platforms have support.
			int[] layerYs = new int[layers];
			for (int k = 0; k < layers; k++)
			{
				int y = floorY - (k + 1) * spacing;
				layerYs[k] = y;
				BuildUtils.SetTileUnlessProtected(left, y, floor);
				BuildUtils.SetTileUnlessProtected(right, y, floor);
			}

			BuildUtils.FrameArea(area.X, area.Y, area.Width, area.Height);

			ushort platform = BuildUtils.TileFromItem(PlatformItem);
			int platformStyle = BuildUtils.StyleFromItem(PlatformItem);
			foreach (int y in layerYs)
			{
				for (int x = left + 1; x < right; x++)
				{
					// Forced placement would overwrite whatever is there, chests included.
					if (!BuildUtils.IsProtected(Main.tile[x, y]))
						WorldGen.PlaceTile(x, y, platform, true, true, -1, platformStyle);
				}
			}

			for (int x = poolLeft; x <= poolRight; x++)
			{
				for (int y = floorY; y <= floorY + 1; y++)
				{
					Tile tile = Main.tile[x, y];
					tile.LiquidType = LiquidID.Honey;
					tile.LiquidAmount = 255;
				}
			}

			// Buff stations go first so the campfires simply skip any spot they took.
			int stations = 0;
			int stationX = poolRight + 4;
			foreach (int item in BuffStations)
			{
				int width = BuildUtils.GetItemObjectWidth(item);
				if (stationX + width > right - 1)
					break;

				// Sunflowers only grow on grass, so they get a small patch of it in the asphalt.
				if (item == ItemID.Sunflower)
				{
					for (int x = stationX; x < stationX + width; x++)
						BuildUtils.SetTile(x, floorY, TileID.Grass);

					BuildUtils.FrameArea(stationX, floorY, width, 1);
				}

				if (BuildUtils.PlaceItemOnFloor(stationX, floorY, item))
					stations++;

				stationX += width + 2;
			}

			int campfires = 0;
			int hearts = 0;
			int stars = 0;

			for (int x = left + 5; x + 3 < right; x += Spread)
			{
				if (BuildUtils.PlaceItemOnFloor(x, floorY, ItemID.Campfire))
					campfires++;

				foreach (int y in layerYs)
				{
					if (BuildUtils.PlaceItemOnFloor(x, y, ItemID.Campfire))
						campfires++;
				}
			}

			// Lanterns hang under every layer, offset from the campfires.
			foreach (int y in layerYs)
			{
				for (int x = left + 15; x + 1 < right; x += Spread)
				{
					if (BuildUtils.PlaceItemHanging(x, y, ItemID.HeartLantern))
						hearts++;

					if (x + 7 < right && BuildUtils.PlaceItemHanging(x + 7, y, ItemID.StarinaBottle))
						stars++;
				}
			}

			BuildUtils.SyncArea(area.X - 1, area.Y - 1, area.Width + 2, area.Height + 2);

			message = $"Arena pronta: {area.Width} de largura, {layers} camadas de plataforma, {campfires} fogueiras, "
				+ $"{hearts} lanternas de coracao, {stars} estrelas na garrafa, {stations} estacoes de buff e piscina de mel.";
			if (preserved > 0)
				message += $" {preserved} tiles de baus ou altares foram preservados.";
			return true;
		}

		private static void GetSize(out int width, out int layers, out int spacing)
		{
			HouseInAClickConfig config = ModContent.GetInstance<HouseInAClickConfig>();
			width = Math.Clamp(config.ArenaWidth, 80, 500);
			layers = Math.Clamp(config.ArenaLayers, 2, 10);
			spacing = Math.Clamp(config.ArenaLayerSpacing, 6, 20);
		}
	}
}
