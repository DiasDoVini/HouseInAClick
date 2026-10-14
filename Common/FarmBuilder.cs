using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

namespace HouseInAClick.Common
{
	public enum FarmKind : byte
	{
		Mobs,
		Herbs,
		Statues,
		Crystals,
		Mushrooms
	}

	/// <summary>
	/// The classic Terraria farms. One blueprint builds all of them; the variant byte picks
	/// which. Each is a chamber with doors and lights, plus whatever that farm needs.
	/// </summary>
	public static class FarmBuilder
	{
		public const int KindCount = (int)FarmKind.Mushrooms + 1;

		/// <summary>Thin enough that enemies burn but item drops survive, like a hand poured lava trap.</summary>
		private const byte ThinLava = 40;

		public static string NameOf(FarmKind kind) => kind switch {
			FarmKind.Mobs => "Mobs (AFK)",
			FarmKind.Herbs => "Ervas",
			FarmKind.Statues => "Estatuas",
			FarmKind.Crystals => "Cristais",
			FarmKind.Mushrooms => "Cogumelos",
			_ => "Fazenda"
		};

		private static (int Width, int Height, BiomeTheme Theme) Shape(FarmKind kind) => kind switch {
			FarmKind.Mobs => (70, 32, BiomeTheme.Dungeon),
			FarmKind.Herbs => (80, 10, BiomeTheme.Forest),
			FarmKind.Statues => (44, 12, BiomeTheme.Granite),
			FarmKind.Crystals => (50, 24, BiomeTheme.Hallow),
			FarmKind.Mushrooms => (54, 22, BiomeTheme.Mushroom),
			_ => (40, 12, BiomeTheme.Forest)
		};

		public static Rectangle GetFootprint(FarmKind kind, int cursorX, int cursorY)
		{
			(int width, int height, _) = Shape(kind);
			return new Rectangle(cursorX - width / 2, cursorY - height + 1, width, height);
		}

		public static bool TryBuild(FarmKind kind, int cursorX, int cursorY, out string message)
		{
			(_, _, BiomeTheme themeId) = Shape(kind);
			Theme theme = Themes.Get(themeId);
			Rectangle area = GetFootprint(kind, cursorX, cursorY);
			int left = area.X;
			int right = area.Right - 1;
			int floorY = cursorY;

			if (!BuildUtils.AreaInBounds(area.X, area.Y, area.Width, area.Height))
			{
				message = "Muito perto da borda do mundo para a fazenda.";
				return false;
			}

			if (BuildUtils.AreaHasProtectedTiles(area.X, area.Y, area.Width, area.Height))
			{
				message = "Tem um bau, comoda, altar ou peca do Magic Storage na area. Escolha outro lugar.";
				return false;
			}

			BuildUtils.ClearArea(area.X, area.Y, area.Width, area.Height, false);
			RoomKit.Shell(area.X, area.Y, area.Width, area.Height, theme);
			RoomKit.OpenDoorway(left, floorY);
			RoomKit.OpenDoorway(right, floorY);
			BuildUtils.FrameArea(area.X, area.Y, area.Width, area.Height);
			RoomKit.PlaceDoor(left, floorY, theme);
			RoomKit.PlaceDoor(right, floorY, theme);

			string detail = kind switch {
				FarmKind.Mobs => BuildMobFarm(left, right, floorY, area.Y, theme),
				FarmKind.Herbs => BuildHerbFarm(left, right, floorY),
				FarmKind.Statues => BuildStatueFarm(left, right, floorY),
				FarmKind.Crystals => BuildCrystalFarm(left, right, floorY, area.Y),
				FarmKind.Mushrooms => BuildMushroomFarm(left, right, floorY, area.Y),
				_ => ""
			};

			// Lights go last so they never take a spot the farm itself needs.
			for (int x = left + 3; x < right - 2; x += 12)
				RoomKit.PlaceThemeTorch(x, area.Y + 2, theme);

			BuildUtils.FrameArea(area.X, area.Y, area.Width, area.Height);
			BuildUtils.SyncArea(area.X - 1, area.Y - 1, area.Width + 2, area.Height + 2);

			message = $"Fazenda de {NameOf(kind)} pronta: {detail}";
			return true;
		}

		/// <summary>
		/// Spawn platforms over a thin lava floor, water candles to raise spawn rates and a
		/// walled AFK booth on the left that enemies cannot open (the way in is a platform).
		/// </summary>
		private static string BuildMobFarm(int left, int right, int floorY, int top, Theme theme)
		{
			int lava = 0;
			for (int x = left + 10; x < right; x++)
			{
				Tile tile = Main.tile[x, floorY - 1];
				tile.LiquidType = LiquidID.Lava;
				tile.LiquidAmount = ThinLava;
				lava++;
			}

			int platforms = 0;
			for (int layer = 1; layer <= 3; layer++)
			{
				int y = floorY - 6 * layer;
				if (y <= top + 3)
					break;

				for (int x = left + 10; x < right; x++)
				{
					BuildUtils.SetPlatform(x, y, ItemID.WoodPlatform);
					platforms++;
				}
			}

			// AFK booth: sealed box, platform doorway, chair inside.
			int boothRight = left + 9;
			for (int y = floorY - 5; y < floorY; y++)
				BuildUtils.SetTile(boothRight, y, theme.Block);

			for (int x = left + 1; x < boothRight; x++)
				BuildUtils.SetTile(x, floorY - 5, theme.Block);

			BuildUtils.SetPlatform(boothRight, floorY - 1, ItemID.WoodPlatform);
			BuildUtils.FrameArea(left, floorY - 6, 12, 7);
			BuildUtils.PlaceItemOnFloor(left + 3, floorY, theme.Chair);

			// One water candle per stretch of the first spawn platform.
			for (int x = left + 14; x < right - 2; x += 14)
				PlaceCandle(x, floorY - 6);

			// Framed here so the count below is what survives, not what was attempted.
			BuildUtils.FrameArea(left, top, right - left + 1, floorY - top + 1);

			ushort candleTile = BuildUtils.TileFromItem(ItemID.WaterCandle);
			int candleTiles = 0;
			for (int x = left + 1; x < right; x++)
			{
				for (int y = top + 1; y < floorY; y++)
				{
					if (Main.tile[x, y].HasTile && Main.tile[x, y].TileType == candleTile)
						candleTiles++;
				}
			}

			// The water candle is a single tile, so tiles and candles are the same count.
			int candles = candleTiles;

			return $"{platforms} tiles de plataforma de spawn, lava rasa em {lava} tiles (as drops sobrevivem), "
				+ $"{candles} velas d agua e cabine AFK com cadeira.";
		}

		/// <summary>Places a water candle on a surface, falling back to a direct placement.</summary>
		private static void PlaceCandle(int x, int surfaceY)
		{
			if (BuildUtils.PlaceItemOnFloor(x, surfaceY, ItemID.WaterCandle))
				return;

			WorldGen.PlaceTile(x, surfaceY - 1, BuildUtils.TileFromItem(ItemID.WaterCandle), true, true, -1, BuildUtils.StyleFromItem(ItemID.WaterCandle));
		}

		/// <summary>One planter box strip per herb, each herb planted on its own box type.</summary>
		private static string BuildHerbFarm(int left, int right, int floorY)
		{
			(int box, int herbStyle)[] herbs = {
				(ItemID.DayBloomPlanterBox, 0),
				(ItemID.MoonglowPlanterBox, 1),
				(ItemID.BlinkrootPlanterBox, 2),
				(ItemID.CorruptPlanterBox, 3),
				(ItemID.WaterleafPlanterBox, 4),
				(ItemID.FireBlossomPlanterBox, 5),
				(ItemID.ShiverthornPlanterBox, 6)
			};

			int span = (right - left - 2) / herbs.Length;
			int planted = 0;
			int boxes = 0;

			for (int h = 0; h < herbs.Length; h++)
			{
				(int box, int herbStyle) = herbs[h];
				ushort boxTile = BuildUtils.TileFromItem(box);
				int boxStyle = BuildUtils.StyleFromItem(box);

				for (int i = 0; i < span - 1; i++)
				{
					int x = left + 1 + h * span + i;
					WorldGen.PlaceTile(x, floorY - 1, boxTile, true, true, -1, boxStyle);
					if (!Main.tile[x, floorY - 1].HasTile || Main.tile[x, floorY - 1].TileType != boxTile)
						continue;

					boxes++;
					WorldGen.PlaceTile(x, floorY - 2, TileID.ImmatureHerbs, true, false, -1, herbStyle);
					if (Main.tile[x, floorY - 2].HasTile && Main.tile[x, floorY - 2].TileType == TileID.ImmatureHerbs)
						planted++;
				}
			}

			return $"{planted} mudas em {boxes} vasos, as 7 ervas do jogo (crescem em qualquer bioma no vaso certo).";
		}

		/// <summary>Statues wired to one second timers; the player still has to switch the timers on.</summary>
		private static string BuildStatueFarm(int left, int right, int floorY)
		{
			int[] statues = { ItemID.SlimeStatue, ItemID.HeartStatue, ItemID.StarStatue };
			int placed = 0;
			int wires = 0;
			int x = left + 3;

			foreach (int statue in statues)
			{
				int width = BuildUtils.GetItemObjectWidth(statue);
				if (x + width + 4 > right - 1)
					break;

				if (!BuildUtils.PlaceItemOnFloor(x, floorY, statue))
				{
					x += width + 5;
					continue;
				}

				placed++;
				int timerX = x + width + 2;
				BuildUtils.PlaceItemOnFloor(timerX, floorY, ItemID.Timer1Second);

				// Red wire along the row from the statue base to the timer.
				for (int wx = x; wx <= timerX; wx++)
				{
					Tile wire = Main.tile[wx, floorY - 1];
					wire.RedWire = true;
					wires++;
				}

				x = timerX + 5;
			}

			return $"{placed} estatuas ligadas por {wires} tiles de fio vermelho a temporizadores de 1 segundo. "
				+ "Clique direito no temporizador para ligar.";
		}

		/// <summary>Rows of pearlstone with space above for crystal shards; only grows in the Hallow.</summary>
		private static string BuildCrystalFarm(int left, int right, int floorY, int top)
		{
			ushort pearlstone = BuildUtils.TileFromItem(ItemID.PearlstoneBlock);
			int blocks = 0;
			int rows = 0;

			for (int y = floorY - 1; y > top + 2; y -= 4)
			{
				for (int x = left + 2; x < right - 1; x++)
				{
					BuildUtils.SetTile(x, y, pearlstone);
					blocks++;
				}

				rows++;
			}

			return $"{rows} fileiras com {blocks} blocos de pedra perola. Os cristais so nascem no Consagrado.";
		}

		/// <summary>Mud topped with mushroom grass; enough of it to count as a glowing mushroom biome.</summary>
		private static string BuildMushroomFarm(int left, int right, int floorY, int top)
		{
			int grass = 0;
			int rows = 0;

			for (int y = floorY - 1; y > top + 2; y -= 4)
			{
				for (int x = left + 2; x < right - 1; x++)
				{
					BuildUtils.SetTile(x, y, TileID.MushroomGrass);
					BuildUtils.SetTile(x, y + 1, TileID.Mud);
					grass++;
				}

				rows++;
			}

			return $"{rows} fileiras com {grass} blocos de grama de cogumelo sobre lama"
				+ (grass >= 100 ? ", o suficiente para formar o bioma." : ".");
		}
	}
}
