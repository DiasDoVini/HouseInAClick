using System;
using Microsoft.Xna.Framework;
using Terraria.ID;
using Terraria.ModLoader;

namespace HouseInAClick.Common
{
	/// <summary>
	/// Large underground mansion in the Dynasty style. Every floor is a row of rooms mirrored
	/// around a central stair hall:
	///
	///   [room][room][ hall ][room][room]
	///
	/// Doors join neighbouring rooms and the hall, the hall floors are platforms so you can
	/// move between levels, and a roped shaft climbs from the roof to the surface. Each room is
	/// a separate, valid NPC home.
	/// </summary>
	public static class MansionBuilder
	{
		private const int RoomWidth = 14;
		private const int RoomHeight = 8;
		private const int HallWidth = 8;
		private const int Segment = RoomWidth + 1;
		private const int PlatformItem = ItemID.DynastyPlatform;

		public static Rectangle GetFootprint(int cursorX, int cursorY)
		{
			GetSize(out int floors, out int roomsPerSide);
			int width = 2 * roomsPerSide * Segment + HallWidth + 2;
			int height = floors * (RoomHeight + 1) + 1;
			return new Rectangle(cursorX - width / 2, cursorY - height + 1, width, height);
		}

		public static bool TryBuild(int cursorX, int cursorY, out string message)
		{
			GetSize(out int floors, out int roomsPerSide);
			Theme theme = Themes.Get(BiomeTheme.Dynasty);
			Rectangle area = GetFootprint(cursorX, cursorY);
			int left = area.X;
			int floorY = cursorY;
			int roof = area.Y;

			if (!BuildUtils.AreaInBounds(area.X, area.Y, area.Width, area.Height))
			{
				message = "Muito perto da borda do mundo para a mansao.";
				return false;
			}

			if (BuildUtils.AreaHasProtectedTiles(area.X, area.Y, area.Width, area.Height))
			{
				message = "Tem um bau, comoda, altar ou peca do Magic Storage na area. Escolha outro lugar.";
				return false;
			}

			BuildUtils.ClearArea(area.X, area.Y, area.Width, area.Height, false);

			int hallWallLeft = left + roomsPerSide * Segment;
			int hallWallRight = hallWallLeft + HallWidth + 1;

			// Room shells. Neighbours share their wall column, which Shell simply writes twice.
			for (int k = 0; k < floors; k++)
			{
				int floor = FloorRow(floorY, k);
				int ceiling = FloorRow(floorY, k + 1);
				foreach (int wallX in RoomLeftWalls(left, hallWallRight, roomsPerSide))
					RoomKit.Shell(wallX, ceiling, Segment + 1, floor - ceiling + 1, theme);
			}

			// The hall runs the full height; its inner floors become platforms below.
			RoomKit.Shell(hallWallLeft, roof, HallWidth + 2, area.Height, theme);

			for (int k = 0; k < floors; k++)
			{
				int floor = FloorRow(floorY, k);
				RoomKit.OpenDoorway(hallWallLeft, floor);
				RoomKit.OpenDoorway(hallWallRight, floor);

				for (int i = 1; i < roomsPerSide; i++)
				{
					RoomKit.OpenDoorway(left + i * Segment, floor);
					RoomKit.OpenDoorway(hallWallRight + i * Segment, floor);
				}
			}

			for (int k = 1; k < floors; k++)
			{
				for (int x = hallWallLeft + 1; x < hallWallRight; x++)
					BuildUtils.SetPlatform(x, FloorRow(floorY, k), PlatformItem);
			}

			BuildUtils.FrameArea(area.X, area.Y, area.Width, area.Height);

			int doors = 0;
			for (int k = 0; k < floors; k++)
			{
				int floor = FloorRow(floorY, k);
				doors += RoomKit.PlaceDoor(hallWallLeft, floor, theme) ? 1 : 0;
				doors += RoomKit.PlaceDoor(hallWallRight, floor, theme) ? 1 : 0;

				for (int i = 1; i < roomsPerSide; i++)
				{
					doors += RoomKit.PlaceDoor(left + i * Segment, floor, theme) ? 1 : 0;
					doors += RoomKit.PlaceDoor(hallWallRight + i * Segment, floor, theme) ? 1 : 0;
				}
			}

			int rooms = 0;
			int valid = 0;
			for (int k = 0; k < floors; k++)
			{
				int floor = FloorRow(floorY, k);
				int ceiling = FloorRow(floorY, k + 1);

				foreach (int wallX in RoomLeftWalls(left, hallWallRight, roomsPerSide))
				{
					RoomKit.Furnish(wallX + 1, wallX + RoomWidth, floor, theme, withBed: true);
					RoomKit.Light(wallX + 1 + RoomWidth / 2, ceiling, theme);
					rooms++;
				}

				// Hall lit from the walls so nothing blocks the way up.
				RoomKit.PlaceThemeTorch(hallWallLeft + 1, floor - 5, theme);
				RoomKit.PlaceThemeTorch(hallWallRight - 1, floor - 5, theme);
			}

			// Validity is checked once everything, including the hall platforms, is in place.
			for (int k = 0; k < floors; k++)
			{
				foreach (int wallX in RoomLeftWalls(left, hallWallRight, roomsPerSide))
				{
					if (BuildUtils.IsValidHousing(wallX + 1 + RoomWidth / 2, FloorRow(floorY, k) - 2))
						valid++;
				}
			}

			BuildUtils.SyncArea(area.X - 1, area.Y - 1, area.Width + 2, area.Height + 2);

			// Shaft from the hall roof to the surface, rope hanging down to the top floor.
			int hallCenter = hallWallLeft + 1 + HallWidth / 2;
			int shaft = RoomKit.DigAccessShaft(hallCenter, roof, 400, FloorRow(floorY, floors - 1) - 1);

			message = $"Mansao pronta: {floors} andares, {rooms} quartos ({valid} validos para NPC), {doors} portas, poco de acesso de {shaft} tiles.";
			return true;
		}

		private static int FloorRow(int floorY, int level) => floorY - level * (RoomHeight + 1);

		/// <summary>Left wall column of every room on a floor, both sides of the hall.</summary>
		private static int[] RoomLeftWalls(int left, int hallWallRight, int roomsPerSide)
		{
			int[] walls = new int[roomsPerSide * 2];
			for (int i = 0; i < roomsPerSide; i++)
			{
				walls[i] = left + i * Segment;
				walls[roomsPerSide + i] = hallWallRight + i * Segment;
			}

			return walls;
		}

		private static void GetSize(out int floors, out int roomsPerSide)
		{
			HouseInAClickConfig config = ModContent.GetInstance<HouseInAClickConfig>();
			floors = Math.Clamp(config.MansionFloors, 1, 6);
			roomsPerSide = Math.Clamp(config.MansionRoomsPerSide, 1, 3);
		}
	}
}
