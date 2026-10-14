using System.ComponentModel;
using Terraria.ModLoader.Config;

namespace HouseInAClick.Common
{
	public class HouseInAClickConfig : ModConfig
	{
		public override ConfigScope Mode => ConfigScope.ServerSide;

		[Header("Casa")]
		[Range(10, 40)]
		[DefaultValue(16)]
		public int HouseInteriorWidth { get; set; }

		[Range(6, 25)]
		[DefaultValue(8)]
		public int HouseInteriorHeight { get; set; }

		[Header("Oficina")]
		[Range(24, 120)]
		[DefaultValue(60)]
		public int WorkshopRowWidth { get; set; }

		[DefaultValue(true)]
		public bool WorkshopChests { get; set; }

		[Header("MagicStorage")]
		[DefaultValue(MagicStorageTier.Hellstone)]
		public MagicStorageTier MagicStorageUnitTier { get; set; }

		[Range(1, 100)]
		[DefaultValue(20)]
		public int MagicStorageUnits { get; set; }

		[Header("Terreno")]
		[Range(50, 600)]
		[DefaultValue(200)]
		public int FlatlandWidth { get; set; }

		[Range(10, 100)]
		[DefaultValue(40)]
		public int FlatlandClearHeight { get; set; }

		[Range(0, 60)]
		[DefaultValue(25)]
		public int FlatlandFillDepth { get; set; }

		[Header("Arena")]
		[Range(80, 500)]
		[DefaultValue(200)]
		public int ArenaWidth { get; set; }

		[Range(2, 10)]
		[DefaultValue(5)]
		public int ArenaLayers { get; set; }

		[Range(6, 20)]
		[DefaultValue(10)]
		public int ArenaLayerSpacing { get; set; }

		[Header("Mansao")]
		[Range(1, 6)]
		[DefaultValue(3)]
		public int MansionFloors { get; set; }

		[Range(1, 3)]
		[DefaultValue(2)]
		public int MansionRoomsPerSide { get; set; }

		[Header("PonteSubmundo")]
		[Range(200, 2000)]
		[DefaultValue(600)]
		public int HellBridgeWidth { get; set; }

		[Header("Arsenal")]
		[Range(8, 40)]
		[DefaultValue(20)]
		public int ArmoryChestsPerRow { get; set; }

		[DefaultValue(false)]
		public bool ArmoryIncludeModded { get; set; }

		[Header("Geral")]
		[DefaultValue(true)]
		public bool DropClearedTiles { get; set; }

		/// <summary>Multiplayer only: how far from the player a build request may land.</summary>
		[Range(20, 500)]
		[DefaultValue(200)]
		public int MaxBuildDistance { get; set; }
	}
}
