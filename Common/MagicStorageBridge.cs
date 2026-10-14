using System.Collections.Generic;
using System.Reflection;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace HouseInAClick.Common
{
	public enum MagicStorageTier
	{
		Basic,
		Demonite,
		Crimtane,
		Hellstone,
		Hallowed,
		BlueChlorophyte,
		Luminite,
		Terra
	}

	/// <summary>
	/// Optional integration with the Magic Storage mod. Nothing here references its assembly:
	/// content is found by name and components are placed exactly the way a player would,
	/// by running each tile's post placement hook, which is what creates the tile entity and
	/// joins it to the adjacent network.
	/// </summary>
	public static class MagicStorageBridge
	{
		public const string ModName = "MagicStorage";

		public static bool Available => ModLoader.HasMod(ModName);

		public static bool TryGetItem(string name, out int type)
		{
			if (Available && ModContent.TryFind(ModName, name, out ModItem item))
			{
				type = item.Type;
				return true;
			}

			type = ItemID.None;
			return false;
		}

		public static string UnitItemName(MagicStorageTier tier)
			=> tier == MagicStorageTier.Basic ? "StorageUnit" : "StorageUnit" + tier;

		public static bool IsMagicStorageTile(ushort type)
			=> TileLoader.GetTile(type) is ModTile tile && tile.Mod.Name == ModName;

		/// <summary>
		/// Places a component item with its top left corner at (leftX, topY), running the tile's
		/// own post placement hook so its entity is created and joined to the adjacent network.
		/// </summary>
		public static bool PlaceComponent(int itemType, int leftX, int topY)
			=> BuildUtils.PlaceItemWithHooks(itemType, leftX, topY);

		/// <summary>
		/// Loads station items into a Crafting Access through its public deposit method.
		/// Returns how many were accepted, or -1 if the entity or method was not found.
		/// </summary>
		public static int FillCraftingAccess(int leftX, int topY, IEnumerable<int> stationItems)
		{
			if (!TileEntity.ByPosition.TryGetValue(new Point16(leftX, topY), out TileEntity entity))
				return -1;

			MethodInfo deposit = entity.GetType().GetMethod("TryDepositStation", new[] { typeof(Item) });
			FieldInfo stationsField = entity.GetType().GetField("stations");
			if (deposit == null || stationsField?.GetValue(entity) is not System.Collections.ICollection stations)
				return -1;

			int before = stations.Count;
			foreach (int type in stationItems)
				deposit.Invoke(entity, new object[] { new Item(type) });

			return stations.Count - before;
		}

		/// <summary>Pushes freshly placed entities to clients; the server builds, clients only watch.</summary>
		public static void SyncEntity(int leftX, int topY)
		{
			if (Main.netMode != NetmodeID.Server)
				return;

			if (TileEntity.ByPosition.TryGetValue(new Point16(leftX, topY), out TileEntity entity))
				NetMessage.SendData(MessageID.TileEntitySharing, -1, -1, null, entity.ID, leftX, topY);
		}
	}
}
