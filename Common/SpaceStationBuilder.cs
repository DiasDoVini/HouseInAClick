using Microsoft.Xna.Framework;
using Terraria.ID;

namespace HouseInAClick.Common
{
	/// <summary>
	/// Space station: a habitable meteorite hub with a glass window band, docking walkways out
	/// of both doors, long arms carrying glowing sapphire solar panels, an antenna on the roof
	/// and a small engine block with ruby thrusters underneath. Meant for the sky, but it
	/// floats anywhere since none of it needs ground.
	/// </summary>
	public static class SpaceStationBuilder
	{
		private const int HubInnerWidth = 30;
		private const int HubInnerHeight = 10;
		private const int Walkway = 12;
		private const int ArmLength = 44;
		private const int PanelWidth = 5;
		private const int PanelHalfHeight = 4;
		private const int PanelEvery = 8;
		private const int AntennaHeight = 10;
		private const int EngineRows = 3;

		private const int ArmItem = ItemID.MartianConduitPlating;
		private const int WalkwayItem = ItemID.MartianPlatform;
		private const int PanelItem = ItemID.SapphireGemsparkBlock;
		private const int ThrusterItem = ItemID.RubyGemsparkBlock;
		private const int WindowItem = ItemID.GlassWall;

		public static Rectangle GetFootprint(int cursorX, int cursorY)
		{
			int hubWidth = HubInnerWidth + 2;
			int left = cursorX - hubWidth / 2 - ArmLength;
			int top = cursorY - (HubInnerHeight + 1) - AntennaHeight - 2;
			return new Rectangle(left, top, hubWidth + 2 * ArmLength, cursorY + EngineRows + 1 - top + 1);
		}

		public static bool TryBuild(int cursorX, int cursorY, out string message)
		{
			Theme theme = Themes.Get(BiomeTheme.Meteorite);
			Rectangle area = GetFootprint(cursorX, cursorY);
			int floorY = cursorY;
			int hubLeft = cursorX - (HubInnerWidth + 2) / 2;
			int hubRight = hubLeft + HubInnerWidth + 1;
			int hubTop = floorY - HubInnerHeight - 1;

			if (!BuildUtils.AreaInBounds(area.X, area.Y, area.Width, area.Height))
			{
				message = "Muito perto da borda do mundo para a estacao.";
				return false;
			}

			if (BuildUtils.AreaHasProtectedTiles(area.X, area.Y, area.Width, area.Height))
			{
				message = "Tem um bau, comoda, altar ou peca do Magic Storage na area. Escolha outro lugar.";
				return false;
			}

			BuildUtils.ClearArea(area.X, area.Y, area.Width, area.Height, false);
			BuildUtils.ClearWalls(area.X, area.Y, area.Width, area.Height);

			// Hub, with the upper band of the back wall swapped for glass.
			RoomKit.Shell(hubLeft, hubTop, HubInnerWidth + 2, HubInnerHeight + 2, theme);
			ushort window = BuildUtils.WallFromItem(WindowItem);
			for (int x = hubLeft + 1; x < hubRight; x++)
			{
				for (int y = hubTop + 1; y <= hubTop + 4; y++)
					BuildUtils.SetWall(x, y, window);
			}

			RoomKit.OpenDoorway(hubLeft, floorY);
			RoomKit.OpenDoorway(hubRight, floorY);

			// Arms at mid height, solar panels spaced along them past the walkways.
			ushort arm = BuildUtils.TileFromItem(ArmItem);
			ushort panel = BuildUtils.TileFromItem(PanelItem);
			int armY = floorY - HubInnerHeight / 2 - 1;
			int panels = 0;

			foreach (int dir in new[] { -1, 1 })
			{
				int start = dir < 0 ? hubLeft - 1 : hubRight + 1;
				for (int i = 0; i < ArmLength; i++)
					BuildUtils.SetTile(start + dir * i, armY, arm);

				for (int offset = Walkway + 2; offset + PanelWidth <= ArmLength; offset += PanelEvery)
				{
					for (int w = 0; w < PanelWidth; w++)
					{
						int x = start + dir * (offset + w);
						for (int y = armY - PanelHalfHeight; y <= armY + PanelHalfHeight; y++)
							BuildUtils.SetTile(x, y, panel);
					}

					panels++;
				}

				for (int i = 0; i < Walkway; i++)
					BuildUtils.SetPlatform(start + dir * i, floorY, WalkwayItem);
			}

			// Antenna with a crossbar; a torch sits on its tip.
			for (int y = hubTop - 1; y >= hubTop - AntennaHeight; y--)
				BuildUtils.SetTile(cursorX, y, arm);

			for (int x = cursorX - 2; x <= cursorX + 2; x++)
				BuildUtils.SetTile(x, hubTop - AntennaHeight / 2, arm);

			// Engine block narrowing under the floor, thrusters on the bottom row.
			ushort thruster = BuildUtils.TileFromItem(ThrusterItem);
			for (int r = 1; r <= EngineRows; r++)
			{
				int inset = 2 + (r - 1) * 3;
				for (int x = hubLeft + inset; x <= hubRight - inset; x++)
					BuildUtils.SetTile(x, floorY + r, theme.Block);
			}

			int thrusterRow = floorY + EngineRows + 1;
			foreach (int x in new[] { hubLeft + 9, cursorX, hubRight - 9 })
			{
				for (int t = -1; t <= 1; t++)
					BuildUtils.SetTile(x + t, thrusterRow, thruster);
			}

			BuildUtils.FrameArea(area.X, area.Y, area.Width, area.Height);

			int doors = (RoomKit.PlaceDoor(hubLeft, floorY, theme) ? 1 : 0) + (RoomKit.PlaceDoor(hubRight, floorY, theme) ? 1 : 0);
			RoomKit.Furnish(hubLeft + 1, hubRight - 1, floorY, theme, withBed: true);
			RoomKit.Light(hubLeft + 8, hubTop, theme);
			RoomKit.Light(hubRight - 8, hubTop, theme);
			RoomKit.PlaceThemeTorch(hubLeft + 1, hubTop + 6, theme);
			RoomKit.PlaceThemeTorch(hubRight - 1, hubTop + 6, theme);
			RoomKit.PlaceThemeTorch(cursorX, hubTop - AntennaHeight - 1, theme);

			BuildUtils.SyncArea(area.X - 1, area.Y - 1, area.Width + 2, area.Height + 2);

			bool valid = BuildUtils.IsValidHousing(cursorX, floorY - 2);
			message = $"Estacao espacial pronta: modulo central {(valid ? "habitavel" : "construido, mas a checagem de moradia falhou")}, "
				+ $"{doors} portas, {panels} paineis solares.";

			if (floorY > WorldSpaceHint())
				message += " Dica: ela fica mais bonita no espaco, bem no alto do ceu.";

			return true;
		}

		/// <summary>Rows above this count as the space layer, where the station is meant to be.</summary>
		private static int WorldSpaceHint() => (int)(Terraria.Main.worldSurface * 0.35);
	}
}
