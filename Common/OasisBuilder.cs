using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

namespace HouseInAClick.Common
{
	/// <summary>
	/// Desert oasis: the clicked row becomes a sand surface over hardened sand (which, unlike
	/// sand, does not fall), with a bowl shaped pond in the middle, palm trees grown by the
	/// game's own routine on both banks, a palm wood pier over the water and a campfire.
	/// </summary>
	public static class OasisBuilder
	{
		private const int HalfWidth = 30;
		private const int ClearHeight = 34;
		private const int FillDepth = 20;
		private const int PondHalfWidth = 12;
		private const int PondDepth = 6;
		private const int PierLength = 8;
		private static readonly int[] PalmOffsets = { 16, 22, 28 };

		public static Rectangle GetFootprint(int cursorX, int cursorY)
			=> new Rectangle(cursorX - HalfWidth, cursorY - ClearHeight, HalfWidth * 2, ClearHeight + 1 + FillDepth);

		public static bool TryBuild(int cursorX, int cursorY, out string message)
		{
			Rectangle area = GetFootprint(cursorX, cursorY);
			int surface = cursorY;

			if (!BuildUtils.AreaInBounds(area.X, area.Y, area.Width, area.Height))
			{
				message = "Muito perto da borda do mundo para o oasis.";
				return false;
			}

			if (BuildUtils.AreaHasProtectedTiles(area.X, area.Y, area.Width, area.Height))
			{
				message = "Tem um bau, comoda, altar ou peca do Magic Storage na area. Escolha outro lugar.";
				return false;
			}

			BuildUtils.ClearArea(area.X, area.Y, area.Width, ClearHeight, false);
			BuildUtils.ClearWalls(area.X, area.Y, area.Width, ClearHeight);

			for (int x = area.X; x < area.X + area.Width; x++)
			{
				BuildUtils.SetTile(x, surface, TileID.Sand);

				for (int y = surface + 1; y <= surface + FillDepth; y++)
				{
					Tile tile = Main.tile[x, y];
					if (tile.HasTile && Main.tileSolid[tile.TileType] && !Main.tileSolidTop[tile.TileType])
						break;

					BuildUtils.SetTile(x, y, TileID.HardenedSand);
				}
			}

			// Bowl shaped pond: deepest in the middle, one tile at the rim, solid bed below.
			int water = 0;
			for (int dx = -PondHalfWidth; dx < PondHalfWidth; dx++)
			{
				double t = (dx + 0.5) / PondHalfWidth;
				int depth = Math.Max(1, (int)Math.Round(PondDepth * Math.Sqrt(1 - t * t)));
				int x = cursorX + dx;

				for (int y = surface; y < surface + depth; y++)
					BuildUtils.ClearTile(x, y);

				if (!Main.tile[x, surface + depth].HasTile)
					BuildUtils.SetTile(x, surface + depth, TileID.HardenedSand);

				for (int y = surface; y < surface + depth; y++)
				{
					Tile tile = Main.tile[x, y];
					tile.LiquidType = LiquidID.Water;
					tile.LiquidAmount = 255;
					water++;
				}
			}

			// Pier from the left bank over the water, level with the ground.
			for (int i = -1; i < PierLength; i++)
				BuildUtils.SetPlatform(cursorX - PondHalfWidth + i, surface - 1, ItemID.PalmWoodPlatform);

			BuildUtils.FrameArea(area.X, area.Y, area.Width, area.Height);

			int palms = 0;
			foreach (int offset in PalmOffsets)
			{
				foreach (int dir in new[] { -1, 1 })
				{
					if (WorldGen.GrowPalmTree(cursorX + dir * offset, surface))
						palms++;
				}
			}

			// Banks vary with the terrain, so try a few spots: all sit in gaps between the
			// palms (at 16, 22 and 28 either side) and clear of the pier on the left bank.
			bool campfire = false;
			foreach (int dx in new[] { PondHalfWidth + 1, 17, -21, 23 })
			{
				if (BuildUtils.PlaceItemOnFloor(cursorX + dx, surface, ItemID.Campfire))
				{
					campfire = true;
					break;
				}
			}

			BuildUtils.SyncArea(area.X - 1, area.Y - 1, area.Width + 2, area.Height + 2);

			message = $"Oasis pronto: lago com {water} tiles de agua, {palms} palmeiras, pier{(campfire ? " e fogueira" : "")}.";
			return true;
		}
	}
}
