using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

namespace HouseInAClick.Common
{
	/// <summary>
	/// Shimmer cave: an elliptical dome shelled in Aetherium with Aetherium walls, a bowl of
	/// shimmer in the middle flanked by solid ledges, a crystal platform bridge across it flush
	/// with the ledges, Aether torches, shimmerfly jars hanging from the ceiling, Aether
	/// campfires on the ledges and a roped shaft up to the surface.
	///
	/// The click point is the middle of the cave floor, i.e. the bridge.
	/// </summary>
	public static class ShimmerCaveBuilder
	{
		private const double RadiusX = 26;
		private const double RadiusY = 14;
		private const double ShellThickness = 1.3;
		private const int CenterAboveFloor = 6;
		private const int PoolHalfWidth = 13;

		private const int ShellItem = ItemID.ShimmerBlock;
		private const int WallItem = ItemID.ShimmerWall;
		private const int BridgeItem = ItemID.CrystalPlatform;

		public static Rectangle GetFootprint(int cursorX, int cursorY)
		{
			int rx = (int)Math.Ceiling(RadiusX * ShellThickness);
			int ry = (int)Math.Ceiling(RadiusY * ShellThickness);
			int cy = cursorY - CenterAboveFloor;
			return new Rectangle(cursorX - rx, cy - ry, rx * 2 + 1, ry * 2 + 1);
		}

		public static bool TryBuild(int cursorX, int cursorY, out string message)
		{
			Rectangle area = GetFootprint(cursorX, cursorY);
			int floorY = cursorY;
			int cy = floorY - CenterAboveFloor;

			if (!BuildUtils.AreaInBounds(area.X, area.Y, area.Width, area.Height))
			{
				message = "Muito perto da borda do mundo para a caverna.";
				return false;
			}

			if (BuildUtils.AreaHasProtectedTiles(area.X, area.Y, area.Width, area.Height))
			{
				message = "Tem um bau, comoda, altar ou peca do Magic Storage na area. Escolha outro lugar.";
				return false;
			}

			ushort shell = BuildUtils.TileFromItem(ShellItem);
			ushort wall = BuildUtils.WallFromItem(WallItem);
			int shimmer = 0;

			for (int x = area.X; x < area.X + area.Width; x++)
			{
				for (int y = area.Y; y < area.Y + area.Height; y++)
				{
					int dx = x - cursorX;
					int dy = y - cy;
					bool inside = RoomKit.InEllipse(dx, dy, RadiusX, RadiusY);
					bool inShell = RoomKit.InEllipse(dx, dy, RadiusX * ShellThickness, RadiusY * ShellThickness);
					if (!inShell)
						continue;

					Tile tile = Main.tile[x, y];
					if (!inside)
					{
						BuildUtils.SetTile(x, y, shell);
						continue;
					}

					BuildUtils.SetWall(x, y, wall);

					// Below the floor line: shimmer in the middle, solid ledges on the sides.
					if (y >= floorY && Math.Abs(dx) > PoolHalfWidth)
					{
						BuildUtils.SetTile(x, y, shell);
						continue;
					}

					BuildUtils.ClearTile(x, y);
					tile = Main.tile[x, y];
					tile.LiquidAmount = 0;

					if (y >= floorY)
					{
						tile.LiquidType = LiquidID.Shimmer;
						tile.LiquidAmount = 255;
						shimmer++;
					}
				}
			}

			// Bridge flush with the ledges, so walking across never drops you in.
			for (int x = cursorX - PoolHalfWidth; x <= cursorX + PoolHalfWidth; x++)
				BuildUtils.SetPlatform(x, floorY, BridgeItem);

			BuildUtils.FrameArea(area.X, area.Y, area.Width, area.Height);

			// Counted after the bridge, which displaces the top row of the pool.
			shimmer = 0;
			for (int x = area.X; x < area.X + area.Width; x++)
			{
				for (int y = floorY; y < area.Y + area.Height; y++)
				{
					if (Main.tile[x, y].LiquidAmount > 0 && Main.tile[x, y].LiquidType == LiquidID.Shimmer)
						shimmer++;
				}
			}

			Theme aether = Themes.Get(BiomeTheme.Aether);
			int lights = 0;
			foreach ((int dx, int dy) in new[] { (-20, -3), (20, -3), (-12, -10), (12, -10), (5, -13) })
			{
				if (RoomKit.PlaceThemeTorch(cursorX + dx, floorY + dy, aether))
					lights++;
			}

			foreach (int dx in new[] { -8, 8 })
			{
				int ceiling = CeilingAbove(cursorX + dx, floorY);
				if (ceiling > 0 && BuildUtils.PlaceItemHanging(cursorX + dx, ceiling, ItemID.ShimmerflyinaBottle))
					lights++;
			}

			foreach (int dx in new[] { -19, 17 })
			{
				if (BuildUtils.PlaceItemOnFloor(cursorX + dx, floorY, ItemID.ShimmerCampfire))
					lights++;
			}

			BuildUtils.SyncArea(area.X - 1, area.Y - 1, area.Width + 2, area.Height + 2);

			// Starts inside the dome so it cuts through the shell on its way up.
			int shaft = RoomKit.DigAccessShaft(cursorX, cy - (int)RadiusY, 400, floorY - 1);

			message = $"Caverna de shimmer pronta: {shimmer} tiles de shimmer, ponte de cristal, {lights} luzes, poco de acesso de {shaft} tiles. "
				+ "Cuidado: o shimmer transforma itens e faz voce atravessar o chao.";
			return true;
		}

		/// <summary>The solid row right above the open cave at a column, scanning up from the floor.</summary>
		private static int CeilingAbove(int x, int floorY)
		{
			for (int y = floorY - 1; y > floorY - 40; y--)
			{
				if (Main.tile[x, y].HasTile)
					return y;
			}

			return -1;
		}
	}
}
