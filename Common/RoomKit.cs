using System;
using Terraria;
using Terraria.ID;

namespace HouseInAClick.Common
{
	/// <summary>
	/// Pieces shared by every build that has habitable rooms or carved caves.
	/// Coordinates follow the rest of the mod: floorY is the solid row furniture stands on.
	/// </summary>
	public static class RoomKit
	{
		/// <summary>Block border plus background wall inside. Width and height include the border.</summary>
		public static void Shell(int left, int top, int width, int height, Theme theme)
		{
			ushort block = theme.Block;
			ushort wall = theme.Wall;
			int right = left + width - 1;
			int bottom = top + height - 1;

			for (int x = left; x <= right; x++)
			{
				BuildUtils.SetTile(x, top, block);
				BuildUtils.SetTile(x, bottom, block);
			}

			for (int y = top + 1; y < bottom; y++)
			{
				BuildUtils.SetTile(left, y, block);
				BuildUtils.SetTile(right, y, block);
			}

			for (int x = left + 1; x < right; x++)
			{
				for (int y = top + 1; y < bottom; y++)
					BuildUtils.SetWall(x, y, wall);
			}
		}

		/// <summary>Clears the three rows above the floor in a wall column, ready for a door.</summary>
		public static void OpenDoorway(int x, int floorY)
		{
			for (int y = floorY - 3; y < floorY; y++)
				BuildUtils.ClearTile(x, y);
		}

		public static bool PlaceDoor(int x, int floorY, Theme theme)
		{
			ushort type = BuildUtils.TileFromItem(theme.Door);
			WorldGen.PlaceObject(x, floorY - 3, type, true, BuildUtils.StyleFromItem(theme.Door));

			Tile placed = Main.tile[x, floorY - 3];
			return placed.HasTile && placed.TileType == type;
		}

		/// <summary>
		/// Table, chair, work bench and optionally a bed, left to right from innerLeft + 1, with
		/// the first and last interior columns left free so doors on either side can swing.
		/// </summary>
		public static void Furnish(int innerLeft, int innerRight, int floorY, Theme theme, bool withBed)
		{
			int[] pieces = withBed
				? new[] { theme.Table, theme.Chair, theme.WorkBench, theme.Bed }
				: new[] { theme.Table, theme.Chair, theme.WorkBench };

			int x = innerLeft + 1;
			foreach (int item in pieces)
			{
				if (item == ItemID.None)
					continue;

				int width = BuildUtils.GetItemObjectWidth(item);
				if (x + width > innerRight)
					break;

				BuildUtils.PlaceItemOnFloor(x, floorY, item);
				x += width + 1;
			}
		}

		/// <summary>Hangs the theme chandelier centered under the ceiling row; falls back to a torch.</summary>
		public static bool Light(int centerX, int ceilingY, Theme theme)
		{
			if (theme.Chandelier != ItemID.None)
			{
				int width = BuildUtils.GetItemObjectWidth(theme.Chandelier);
				if (BuildUtils.PlaceItemHanging(centerX - width / 2, ceilingY, theme.Chandelier))
					return true;
			}

			return PlaceThemeTorch(centerX, ceilingY + 2, theme);
		}

		public static bool PlaceThemeTorch(int x, int y, Theme theme)
		{
			ushort type = BuildUtils.TileFromItem(theme.Torch);
			WorldGen.PlaceTile(x, y, type, true, true, -1, BuildUtils.StyleFromItem(theme.Torch));

			Tile placed = Main.tile[x, y];
			return placed.HasTile && placed.TileType == type;
		}

		public static bool InEllipse(int dx, int dy, double rx, double ry)
			=> dx * dx / (rx * rx) + dy * dy / (ry * ry) <= 1.0;

		/// <summary>
		/// Digs a three wide shaft straight up from <paramref name="fromY"/> until it reaches open
		/// sky at or above the surface layer, with a rope down the middle to climb. Lets anything
		/// built underground be reached from the surface. Returns the shaft height.
		/// </summary>
		public static int DigAccessShaft(int centerX, int fromY, int maxHeight, int ropeDownTo = -1)
		{
			int height = 0;
			int openRows = 0;

			for (int y = fromY; y > fromY - maxHeight && y > BuildUtils.WorldEdgeMargin; y--)
			{
				bool open = true;
				for (int x = centerX - 1; x <= centerX + 1; x++)
				{
					Tile tile = Main.tile[x, y];
					if (tile.HasTile || tile.WallType != WallID.None)
						open = false;
				}

				openRows = open && y < Main.worldSurface ? openRows + 1 : 0;
				if (openRows >= 3)
					break;

				for (int x = centerX - 1; x <= centerX + 1; x++)
				{
					if (!BuildUtils.IsProtected(Main.tile[x, y]))
					{
						BuildUtils.ClearTile(x, y);
						Main.tile[x, y].LiquidAmount = 0;
					}
				}

				height++;
			}

			// Rope from the top down, each piece hanging from the one above. It may continue
			// below the shaft into the structure, stopping at the first thing in the way.
			int ropeEnd = Math.Max(fromY, ropeDownTo);
			for (int y = fromY - height + 1; y <= ropeEnd; y++)
			{
				if (y > fromY && Main.tile[centerX, y].HasTile)
					break;

				BuildUtils.SetTile(centerX, y, TileID.Rope);
			}

			BuildUtils.FrameArea(centerX - 2, fromY - height, 5, ropeEnd - fromY + height + 2);
			BuildUtils.SyncArea(centerX - 2, fromY - height, 5, ropeEnd - fromY + height + 2);
			return height;
		}
	}
}
