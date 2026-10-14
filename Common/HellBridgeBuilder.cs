using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace HouseInAClick.Common
{
	/// <summary>
	/// Wall of Flesh battle bridge: a long tunnel through the underworld with an asphalt floor,
	/// an obsidian roof and end caps to keep the lava out, a second platform lane for dodging,
	/// and campfires, heart lanterns and stars in bottles all along it.
	///
	/// The underworld is full of ruined houses with shadow chests, so unlike the other builds
	/// this one never refuses: chests and other protected tiles are left standing and the
	/// bridge simply goes around them.
	/// </summary>
	public static class HellBridgeBuilder
	{
		private const int TunnelHeight = 12;
		private const int LaneHeight = 6;
		private const int Spread = 40;
		private const int FloorItem = ItemID.AsphaltBlock;
		private const int RoofItem = ItemID.ObsidianBrick;
		private const int LaneItem = ItemID.ObsidianPlatform;

		public static Rectangle GetFootprint(int cursorX, int cursorY)
		{
			int width = Math.Clamp(ModContent.GetInstance<HouseInAClickConfig>().HellBridgeWidth, 200, 2000);
			return new Rectangle(cursorX - width / 2, cursorY - TunnelHeight - 1, width, TunnelHeight + 2);
		}

		public static bool TryBuild(int cursorX, int cursorY, out string message)
		{
			Rectangle area = GetFootprint(cursorX, cursorY);
			int left = area.X;
			int right = area.X + area.Width - 1;
			int floorY = cursorY;
			int roof = area.Y;

			// Clamp to the world instead of refusing: the bridge is meant to span most of it.
			left = Math.Max(left, BuildUtils.WorldEdgeMargin);
			right = Math.Min(right, Main.maxTilesX - BuildUtils.WorldEdgeMargin - 1);
			int width = right - left + 1;

			if (!BuildUtils.AreaInBounds(left, roof, width, area.Height))
			{
				message = "Muito perto da borda do mundo para a ponte.";
				return false;
			}

			int preserved = BuildUtils.CountProtectedTiles(left, roof, width, area.Height);

			BuildUtils.ClearArea(left, roof + 1, width, TunnelHeight, false, preserveProtected: true);
			BuildUtils.ClearWalls(left, roof + 1, width, TunnelHeight);

			ushort floor = BuildUtils.TileFromItem(FloorItem);
			ushort roofBlock = BuildUtils.TileFromItem(RoofItem);

			for (int x = left; x <= right; x++)
			{
				BuildUtils.SetTileUnlessProtected(x, floorY, floor);
				BuildUtils.SetTileUnlessProtected(x, roof, roofBlock);
			}

			// End caps seal the tunnel so lava lakes beside it cannot pour in.
			for (int y = roof; y <= floorY; y++)
			{
				BuildUtils.SetTileUnlessProtected(left, y, roofBlock);
				BuildUtils.SetTileUnlessProtected(right, y, roofBlock);
			}

			int laneY = floorY - LaneHeight;
			for (int x = left + 1; x < right; x++)
			{
				if (!BuildUtils.IsProtected(Main.tile[x, laneY]))
					BuildUtils.SetPlatform(x, laneY, LaneItem);
			}

			BuildUtils.FrameArea(left, roof, width, area.Height);

			int campfires = 0, hearts = 0, stars = 0;
			for (int x = left + 10; x + 3 < right; x += Spread)
			{
				if (BuildUtils.PlaceItemOnFloor(x, floorY, ItemID.Campfire))
					campfires++;

				// Second campfire on the lane, halfway between the floor ones.
				if (x + Spread / 2 + 3 < right && BuildUtils.PlaceItemOnFloor(x + Spread / 2, laneY, ItemID.Campfire))
					campfires++;
			}

			for (int x = left + 25; x + 1 < right; x += Spread)
			{
				if (BuildUtils.PlaceItemHanging(x, roof, ItemID.HeartLantern))
					hearts++;

				if (x + 8 < right && BuildUtils.PlaceItemHanging(x + 8, roof, ItemID.StarinaBottle))
					stars++;
			}

			BuildUtils.SyncArea(left - 1, roof - 1, width + 2, area.Height + 2);

			message = $"Ponte para a Parede de Carne pronta: {width} tiles, {campfires} fogueiras, {hearts} lanternas de coracao, {stars} estrelas na garrafa.";
			if (preserved > 0)
				message += $" {preserved} tiles de baus ou altares foram preservados no caminho.";

			if (floorY < Main.UnderworldLayer)
				message += " Dica: ela foi feita para o submundo.";

			return true;
		}
	}
}
