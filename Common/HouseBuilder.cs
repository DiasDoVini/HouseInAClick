using System;
using Microsoft.Xna.Framework;
using Terraria.ModLoader;

namespace HouseInAClick.Common
{
	/// <summary>
	/// Builds a closed, furnished, NPC valid house in any theme. The click point becomes the
	/// middle of the floor row, so the house grows upwards from where the cursor is.
	/// </summary>
	public static class HouseBuilder
	{
		public static Rectangle GetFootprint(int cursorX, int cursorY)
		{
			HouseInAClickConfig config = ModContent.GetInstance<HouseInAClickConfig>();
			int totalW = Math.Clamp(config.HouseInteriorWidth, 10, 40) + 2;
			int totalH = Math.Clamp(config.HouseInteriorHeight, 6, 25) + 2;

			return new Rectangle(cursorX - totalW / 2, cursorY - totalH + 1, totalW, totalH);
		}

		public static bool TryBuild(int cursorX, int cursorY, BiomeTheme themeId, out string message)
		{
			HouseInAClickConfig config = ModContent.GetInstance<HouseInAClickConfig>();
			Theme theme = Themes.Get(themeId);

			Rectangle area = GetFootprint(cursorX, cursorY);
			int left = area.X;
			int right = left + area.Width - 1;
			int top = area.Y;
			int floorY = cursorY;

			if (!BuildUtils.AreaInBounds(area.X, area.Y, area.Width, area.Height))
			{
				message = "Muito perto da borda do mundo para construir aqui.";
				return false;
			}

			if (BuildUtils.AreaHasProtectedTiles(area.X, area.Y, area.Width, area.Height))
			{
				message = "Tem um bau, comoda, altar ou peca do Magic Storage no caminho. Escolha outro lugar.";
				return false;
			}

			BuildUtils.ClearArea(area.X, area.Y, area.Width, area.Height, config.DropClearedTiles);
			RoomKit.Shell(area.X, area.Y, area.Width, area.Height, theme);
			RoomKit.OpenDoorway(left, floorY);
			RoomKit.OpenDoorway(right, floorY);
			BuildUtils.FrameArea(area.X, area.Y, area.Width, area.Height);

			int doors = (RoomKit.PlaceDoor(left, floorY, theme) ? 1 : 0) + (RoomKit.PlaceDoor(right, floorY, theme) ? 1 : 0);
			RoomKit.Furnish(left + 1, right - 1, floorY, theme, withBed: true);

			// Torches low on both sides plus the chandelier in the middle.
			RoomKit.PlaceThemeTorch(left + 1, top + 2, theme);
			RoomKit.PlaceThemeTorch(right - 1, top + 2, theme);
			RoomKit.Light(left + area.Width / 2, top, theme);

			BuildUtils.SyncArea(area.X - 1, area.Y - 1, area.Width + 2, area.Height + 2);

			bool valid = BuildUtils.IsValidHousing(left + area.Width / 2, floorY - 2);
			message = valid
				? $"Casa ({theme.Name}) pronta! O quarto passou na checagem de moradia ({doors} portas)."
				: doors > 0
					? $"Casa ({theme.Name}) construida, mas a checagem de moradia falhou. Veja se algo bloqueia as paredes."
					: $"Casa ({theme.Name}) construida, mas as portas nao couberam. Confira as entradas.";

			return true;
		}
	}
}
