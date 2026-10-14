using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

namespace HouseInAClick.Common
{
	/// <summary>
	/// Enchanted Sword shrine, modelled on the game's own EnchantedSwordBiome: an elliptical
	/// cave lined with grass and backed by flower walls, flower vines hanging from the ceiling,
	/// water filling the lower half, and a grassy dirt mound rising out of it with the real
	/// sword in stone on top (LargePiles2, style 17; style 15 of LargePiles is the fake one).
	/// A roped shaft leads up to the surface.
	///
	/// The click point is the centre of the cave.
	/// </summary>
	public static class SwordShrineBuilder
	{
		private const double RadiusX = 20;
		private const double RadiusY = 15;
		private const double ShellThickness = 1.3;
		private const int MoundBelowCenter = 10;
		private const int MoundRadius = 14;
		private const int SwordStyle = 17;
		private const int ShaftOffset = 8;

		public static Rectangle GetFootprint(int cursorX, int cursorY)
		{
			int rx = (int)Math.Ceiling(RadiusX * ShellThickness);
			int ry = (int)Math.Ceiling(RadiusY * ShellThickness);
			return new Rectangle(cursorX - rx, cursorY - ry, rx * 2 + 1, ry * 2 + 1);
		}

		public static bool TryBuild(int cursorX, int cursorY, out string message)
		{
			Rectangle area = GetFootprint(cursorX, cursorY);
			int cy = cursorY;
			int moundCy = cy + MoundBelowCenter;

			if (!BuildUtils.AreaInBounds(area.X, area.Y, area.Width, area.Height))
			{
				message = "Muito perto da borda do mundo para o santuario.";
				return false;
			}

			if (BuildUtils.AreaHasProtectedTiles(area.X, area.Y, area.Width, area.Height))
			{
				message = "Tem um bau, comoda, altar ou peca do Magic Storage na area. Escolha outro lugar.";
				return false;
			}

			// Pass 1: shell of dirt where there is nothing solid, carve the cave, raise the mound.
			for (int x = area.X; x < area.X + area.Width; x++)
			{
				for (int y = area.Y; y < area.Y + area.Height; y++)
				{
					int dx = x - cursorX;
					int dy = y - cy;
					if (!RoomKit.InEllipse(dx, dy, RadiusX * ShellThickness, RadiusY * ShellThickness))
						continue;

					Tile tile = Main.tile[x, y];
					if (!RoomKit.InEllipse(dx, dy, RadiusX, RadiusY))
					{
						if (!tile.HasTile || !Main.tileSolid[tile.TileType])
							BuildUtils.SetTile(x, y, TileID.Dirt);

						continue;
					}

					BuildUtils.SetWall(x, y, WallID.Flower);

					if (IsMound(x - cursorX, y - moundCy))
					{
						BuildUtils.SetTile(x, y, TileID.Dirt);
						continue;
					}

					BuildUtils.ClearTile(x, y);
					Main.tile[x, y].LiquidAmount = 0;
				}
			}

			// Level the mound top so the three wide sword has a flat bed.
			int moundTop = moundCy - MoundRadius;
			for (int x = cursorX - 2; x <= cursorX + 2; x++)
			{
				BuildUtils.SetTile(x, moundTop, TileID.Dirt);
				BuildUtils.SetTile(x, moundTop + 1, TileID.Dirt);
			}

			// Pass 2: any solid tile touching the open cave turns to grass, like the original.
			for (int x = area.X; x < area.X + area.Width; x++)
			{
				for (int y = area.Y; y < area.Y + area.Height; y++)
				{
					Tile tile = Main.tile[x, y];
					if (tile.HasTile && tile.TileType == TileID.Dirt && TouchesOpenCave(x, y, cursorX, cy))
						tile.TileType = TileID.Grass;
				}
			}

			// Pass 3: water in the lower half of the cave, around the mound.
			int water = 0;
			for (int x = area.X; x < area.X + area.Width; x++)
			{
				for (int y = cy; y < area.Y + area.Height; y++)
				{
					Tile tile = Main.tile[x, y];
					if (!tile.HasTile && RoomKit.InEllipse(x - cursorX, y - cy, RadiusX, RadiusY))
					{
						tile.LiquidType = LiquidID.Water;
						tile.LiquidAmount = 255;
						water++;
					}
				}
			}

			// Pass 4: flower vines hanging from ceiling grass, three to five tiles long.
			int vines = 0;
			for (int x = area.X; x < area.X + area.Width; x++)
			{
				for (int y = area.Y; y < cy - 2; y++)
				{
					Tile tile = Main.tile[x, y];
					if (!tile.HasTile || tile.TileType != TileID.Grass || Main.tile[x, y + 1].HasTile)
						continue;

					// Keep the access shaft column clear so its rope reaches into the cave.
					if (Math.Abs(x - (cursorX + ShaftOffset)) <= 1)
						continue;

					int length = 3 + Math.Abs(x * 7) % 3;
					for (int v = 1; v <= length; v++)
					{
						Tile below = Main.tile[x, y + v];
						if (below.HasTile || below.LiquidAmount > 0)
							break;

						BuildUtils.SetTile(x, y + v, TileID.VineFlowers);
						vines++;
					}
				}
			}

			BuildUtils.FrameArea(area.X, area.Y, area.Width, area.Height);

			WorldGen.PlaceTile(cursorX, moundTop - 1, TileID.LargePiles2, true, false, -1, SwordStyle);
			Tile sword = Main.tile[cursorX, moundTop - 1];
			bool hasSword = sword.HasTile && sword.TileType == TileID.LargePiles2;

			// A few plants on the mound grass, skipping the sword.
			for (int x = cursorX - 9; x <= cursorX + 9; x++)
			{
				if (Math.Abs(x - cursorX) <= 2)
					continue;

				int y = SurfaceOfMound(x, moundCy);
				if (y > 0 && Main.tile[x, y - 1].LiquidAmount == 0)
					WorldGen.PlaceTile(x, y - 1, TileID.Plants, true);
			}

			BuildUtils.SyncArea(area.X - 1, area.Y - 1, area.Width + 2, area.Height + 2);

			int shaft = RoomKit.DigAccessShaft(cursorX + ShaftOffset, cy - (int)RadiusY + 1, 400, cy - 4);

			message = hasSword
				? $"Santuario pronto: espada encantada no monte, {water} tiles de agua, {vines} trepadeiras, poco de acesso de {shaft} tiles."
				: "Santuario construido, mas a espada nao encaixou no monte.";
			return true;
		}

		private static bool IsMound(int dx, int dy) => dx * dx + dy * dy <= MoundRadius * MoundRadius && dy >= -MoundRadius;

		private static bool TouchesOpenCave(int x, int y, int cx, int cy)
		{
			foreach ((int ox, int oy) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
			{
				int nx = x + ox;
				int ny = y + oy;
				if (!Main.tile[nx, ny].HasTile && RoomKit.InEllipse(nx - cx, ny - cy, RadiusX, RadiusY))
					return true;
			}

			return false;
		}

		/// <summary>Topmost solid row of the mound at a column, or -1.</summary>
		private static int SurfaceOfMound(int x, int moundCy)
		{
			for (int y = moundCy - MoundRadius - 1; y <= moundCy; y++)
			{
				if (Main.tile[x, y].HasTile)
					return y;
			}

			return -1;
		}
	}
}
