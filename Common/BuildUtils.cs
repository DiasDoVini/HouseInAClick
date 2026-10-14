using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ObjectData;

namespace HouseInAClick.Common
{
	/// <summary>
	/// Low level tile helpers shared by every structure builder.
	/// Everything here runs world side: single player or the server in multiplayer.
	/// </summary>
	public static class BuildUtils
	{
		/// <summary>Keeps structures away from the hard world borders.</summary>
		public const int WorldEdgeMargin = 50;

		public static bool TileInBounds(int x, int y)
			=> x >= WorldEdgeMargin && y >= WorldEdgeMargin
			&& x < Main.maxTilesX - WorldEdgeMargin && y < Main.maxTilesY - WorldEdgeMargin;

		public static bool AreaInBounds(int left, int top, int width, int height)
			=> TileInBounds(left, top) && TileInBounds(left + width - 1, top + height - 1);

		/// <summary>Refuses to build over containers, altars or Magic Storage pieces: those must never be silently destroyed.</summary>
		public static bool AreaHasProtectedTiles(int left, int top, int width, int height)
		{
			for (int x = left; x < left + width; x++)
			{
				for (int y = top; y < top + height; y++)
				{
					if (IsProtected(Main.tile[x, y]))
						return true;
				}
			}

			return false;
		}

		public static bool IsProtected(Tile tile)
		{
			if (!tile.HasTile)
				return false;

			ushort type = tile.TileType;
			return type == TileID.Containers || type == TileID.Containers2
				|| type == TileID.FakeContainers || type == TileID.FakeContainers2
				|| type == TileID.Dressers || type == TileID.DemonAltar
				|| MagicStorageBridge.IsMagicStorageTile(type);
		}

		/// <summary>Counts protected tiles in an area; used by builds that work around them instead of refusing.</summary>
		public static int CountProtectedTiles(int left, int top, int width, int height)
		{
			int count = 0;
			for (int x = left; x < left + width; x++)
			{
				for (int y = top; y < top + height; y++)
				{
					if (IsProtected(Main.tile[x, y]))
						count++;
				}
			}

			return count;
		}

		/// <summary>
		/// Empties an area. With <paramref name="preserveProtected"/> chests, altars and Magic
		/// Storage pieces are left standing instead of the caller having to refuse the build.
		/// </summary>
		public static void ClearArea(int left, int top, int width, int height, bool dropItems, bool preserveProtected = false)
		{
			for (int x = left; x < left + width; x++)
			{
				for (int y = top; y < top + height; y++)
				{
					if (preserveProtected && IsProtected(Main.tile[x, y]))
						continue;

					if (Main.tile[x, y].HasTile)
						WorldGen.KillTile(x, y, false, false, !dropItems);

					Tile tile = Main.tile[x, y];
					tile.LiquidAmount = 0;
					tile.Slope = SlopeType.Solid;
					tile.IsHalfBlock = false;
				}
			}
		}

		/// <summary>Writes a plain block directly; framing is fixed later by <see cref="FrameArea"/>.</summary>
		public static void SetTile(int x, int y, ushort type)
		{
			Tile tile = Main.tile[x, y];
			if (tile.HasTile && tile.TileType != type)
				WorldGen.KillTile(x, y, false, false, true);

			tile = Main.tile[x, y];
			tile.HasTile = true;
			tile.TileType = type;
			tile.Slope = SlopeType.Solid;
			tile.IsHalfBlock = false;
			tile.LiquidAmount = 0;
			tile.TileFrameX = -1;
			tile.TileFrameY = -1;
		}

		/// <summary>
		/// Writes a platform directly, keeping its style: platforms store the style in frameY
		/// and only recompute frameX when framed, unlike plain blocks.
		/// </summary>
		public static void SetPlatform(int x, int y, int itemId)
		{
			SetTile(x, y, TileFromItem(itemId));

			Tile tile = Main.tile[x, y];
			tile.TileFrameX = 0;
			tile.TileFrameY = (short)(StyleFromItem(itemId) * 18);
		}

		public static void SetTileUnlessProtected(int x, int y, ushort type)
		{
			if (!IsProtected(Main.tile[x, y]))
				SetTile(x, y, type);
		}

		public static void ClearTile(int x, int y)
		{
			if (Main.tile[x, y].HasTile)
				WorldGen.KillTile(x, y, false, false, true);
		}

		public static void SetWall(int x, int y, ushort wall)
		{
			Main.tile[x, y].WallType = wall;
		}

		/// <summary>
		/// Resolves what an item actually places. Going through the item avoids guessing
		/// between natural and crafted tile or wall ids, which matters because only crafted
		/// walls count as housing.
		/// </summary>
		public static ushort TileFromItem(int itemId) => (ushort)ContentSamples.ItemsByType[itemId].createTile;

		public static ushort WallFromItem(int itemId) => (ushort)ContentSamples.ItemsByType[itemId].createWall;

		public static int StyleFromItem(int itemId) => ContentSamples.ItemsByType[itemId].placeStyle;

		public static bool PlaceItemOnFloor(int leftX, int floorY, int itemId, int direction = -1)
			=> PlaceOnFloor(leftX, floorY, TileFromItem(itemId), StyleFromItem(itemId), direction);

		public static int GetItemObjectWidth(int itemId)
			=> GetObjectWidth(TileFromItem(itemId), StyleFromItem(itemId));

		public static int GetObjectWidth(ushort type, int style = 0)
			=> TileObjectData.GetTileData(type, style)?.Width ?? 1;

		public static int GetObjectHeight(ushort type, int style = 0)
			=> TileObjectData.GetTileData(type, style)?.Height ?? 1;

		/// <summary>
		/// Places a bottom anchored multitile so that its left column is <paramref name="leftX"/>
		/// and it rests on the solid row <paramref name="floorY"/>.
		/// The cursor position is derived from the object's own origin, so it works for any size.
		/// </summary>
		public static bool PlaceOnFloor(int leftX, int floorY, ushort type, int style = 0, int direction = -1)
		{
			TileObjectData data = TileObjectData.GetTileData(type, style);
			int height = data?.Height ?? 1;
			int originX = data?.Origin.X ?? 0;
			int originY = data?.Origin.Y ?? 0;

			WorldGen.PlaceObject(leftX + originX, floorY - height + originY, type, true, style, 0, -1, direction);

			Tile placed = Main.tile[leftX, floorY - 1];
			return placed.HasTile && placed.TileType == type;
		}

		/// <summary>
		/// Places a top anchored object, like a hanging lantern, so its top row sits right
		/// below the solid or platform row <paramref name="ceilingY"/>.
		/// </summary>
		public static bool PlaceItemHanging(int leftX, int ceilingY, int itemId)
		{
			ushort type = TileFromItem(itemId);
			int style = StyleFromItem(itemId);
			TileObjectData data = TileObjectData.GetTileData(type, style);
			int originX = data?.Origin.X ?? 0;
			int originY = data?.Origin.Y ?? 0;

			WorldGen.PlaceObject(leftX + originX, ceilingY + 1 + originY, type, true, style);

			Tile placed = Main.tile[leftX, ceilingY + 1];
			return placed.HasTile && placed.TileType == type;
		}

		public static void ClearWalls(int left, int top, int width, int height)
		{
			for (int x = left; x < left + width; x++)
			{
				for (int y = top; y < top + height; y++)
					Main.tile[x, y].WallType = WallID.None;
			}
		}

		/// <summary>
		/// Places an object with its top left corner at (leftX, topY) and then runs the tile's
		/// post placement hook, exactly as a player placing it would. Needed for anything backed
		/// by a tile entity (training dummies, Magic Storage parts): without the hook the tile
		/// appears but the entity behind it is never created.
		/// </summary>
		public static bool PlaceItemWithHooks(int itemId, int leftX, int topY)
		{
			ushort tile = TileFromItem(itemId);
			int style = StyleFromItem(itemId);
			TileObjectData data = TileObjectData.GetTileData(tile, style);
			if (data == null)
				return false;

			int cursorX = leftX + data.Origin.X;
			int cursorY = topY + data.Origin.Y;

			WorldGen.PlaceObject(cursorX, cursorY, tile, true, style);

			Tile placed = Main.tile[leftX, topY];
			if (!placed.HasTile || placed.TileType != tile)
				return false;

			PlacementHook hook = data.HookPostPlaceMyPlayer;
			if (hook.hook != null)
			{
				int hookX = cursorX;
				int hookY = cursorY;
				if (hook.processedCoordinates)
				{
					hookX -= data.Origin.X;
					hookY -= data.Origin.Y;
				}

				hook.hook(hookX, hookY, tile, style, 1, 0);
			}

			return true;
		}

		/// <summary>Places a chest item (any style, always the unlocked one the item places) on a floor; returns the chest index or -1.</summary>
		public static int PlaceChestItemOnFloor(int itemId, int leftX, int floorY)
			=> WorldGen.PlaceChest(leftX, floorY - 1, TileFromItem(itemId), false, StyleFromItem(itemId));

		/// <summary>Chests occupy (x, y - 1) to (x + 1, y), so the bottom row sits on the floor.</summary>
		public static bool PlaceChestOnFloor(int leftX, int floorY, int style = 0)
			=> WorldGen.PlaceChest(leftX, floorY - 1, TileID.Containers, false, style) >= 0;

		public static bool PlaceTorch(int x, int y, int style = 0)
		{
			WorldGen.PlaceTile(x, y, TileID.Torches, true, true, -1, style);

			Tile placed = Main.tile[x, y];
			return placed.HasTile && placed.TileType == TileID.Torches;
		}

		/// <summary>Recalculates block and wall frames. Run it before placing furniture.</summary>
		public static void FrameArea(int left, int top, int width, int height)
		{
			for (int x = left - 1; x <= left + width; x++)
			{
				for (int y = top - 1; y <= top + height; y++)
				{
					if (!WorldGen.InWorld(x, y, 1))
						continue;

					WorldGen.SquareWallFrame(x, y);
					WorldGen.SquareTileFrame(x, y);
				}
			}
		}

		public static void SyncArea(int left, int top, int width, int height)
		{
			if (Main.netMode == NetmodeID.SinglePlayer)
				return;

			const int chunk = 32;
			for (int x = left; x < left + width; x += chunk)
			{
				for (int y = top; y < top + height; y += chunk)
				{
					int w = Math.Min(chunk, left + width - x);
					int h = Math.Min(chunk, top + height - y);
					NetMessage.SendTileSquare(-1, x, y, w, h);
				}
			}
		}

		/// <summary>Runs the vanilla housing check so we can tell the player if the room is valid.</summary>
		public static bool IsValidHousing(int interiorX, int interiorY)
			=> WorldGen.StartRoomCheck(interiorX, interiorY) && WorldGen.RoomNeeds(NPCID.Guide);
	}
}
