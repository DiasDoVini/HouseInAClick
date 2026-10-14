using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace HouseInAClick.Common
{
	/// <summary>
	/// Levels a wide strip of land. The clicked row becomes a grass surface: everything above
	/// it is removed (blocks, trees, walls and liquid) and every gap below it is filled with
	/// dirt until solid ground is reached, so valleys and caves at the surface disappear too.
	/// </summary>
	public static class FlatlandBuilder
	{
		public static Rectangle GetFootprint(int cursorX, int cursorY)
		{
			HouseInAClickConfig config = ModContent.GetInstance<HouseInAClickConfig>();
			int width = Math.Clamp(config.FlatlandWidth, 50, 600);
			int clear = Math.Clamp(config.FlatlandClearHeight, 10, 100);
			int depth = Math.Clamp(config.FlatlandFillDepth, 0, 60);

			return new Rectangle(cursorX - width / 2, cursorY - clear, width, clear + 1 + depth);
		}

		public static bool TryBuild(int cursorX, int cursorY, out string message)
		{
			Rectangle area = GetFootprint(cursorX, cursorY);
			int left = area.X;
			int right = area.X + area.Width - 1;
			int surface = cursorY;
			int clear = surface - area.Y;
			int depth = area.Y + area.Height - 1 - surface;

			if (!BuildUtils.AreaInBounds(area.X, area.Y, area.Width, area.Height))
			{
				message = "Muito perto da borda do mundo para aplainar aqui.";
				return false;
			}

			// Terraforming this wide will often cross a chest or an altar; leave those standing.
			int preserved = BuildUtils.CountProtectedTiles(area.X, area.Y, area.Width, area.Height);

			// Never drop items here: an area this size would flood the world item cap.
			BuildUtils.ClearArea(left, area.Y, area.Width, clear, false, preserveProtected: true);
			BuildUtils.ClearWalls(left, area.Y, area.Width, clear);

			int filled = 0;
			for (int x = left; x <= right; x++)
			{
				if (!BuildUtils.IsProtected(Main.tile[x, surface]))
					BuildUtils.SetTile(x, surface, TileID.Grass);

				for (int y = surface + 1; y <= surface + depth; y++)
				{
					Tile tile = Main.tile[x, y];
					if (BuildUtils.IsProtected(tile) || (tile.HasTile && Main.tileSolid[tile.TileType] && !Main.tileSolidTop[tile.TileType]))
						break;

					BuildUtils.SetTile(x, y, TileID.Dirt);
					filled++;
				}
			}

			BuildUtils.FrameArea(area.X, area.Y, area.Width, area.Height);
			BuildUtils.SyncArea(area.X - 1, area.Y - 1, area.Width + 2, area.Height + 2);

			message = $"Terreno plano pronto: {area.Width} tiles de largura, {clear} de altura livre, {filled} tiles aterrados.";
			if (preserved > 0)
				message += $" {preserved} tiles de baus ou altares foram preservados.";
			return true;
		}
	}
}
