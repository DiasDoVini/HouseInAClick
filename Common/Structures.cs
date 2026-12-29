using Microsoft.Xna.Framework;

namespace HouseInAClick.Common
{
	public enum StructureKind : byte
	{
		House,
		Workshop,
		MagicWorkshop,
		Flatland,
		Arena,
		Mansion,
		SpaceStation,
		HellBridge,
		Oasis,
		ShimmerCave,
		SwordShrine,
		Armory,
		Farm
	}

	/// <summary>
	/// Single table from structure kind to its footprint and builder, shared by the preview,
	/// the server side dispatcher and the self test. The variant byte carries per build
	/// options: the house theme and the farm kind.
	/// </summary>
	public static class Structures
	{
		public static Rectangle GetFootprint(StructureKind kind, int x, int y, byte variant) => kind switch {
			StructureKind.House => HouseBuilder.GetFootprint(x, y),
			StructureKind.Workshop => WorkshopBuilder.GetFootprint(x, y, false),
			StructureKind.MagicWorkshop => WorkshopBuilder.GetFootprint(x, y, true),
			StructureKind.Flatland => FlatlandBuilder.GetFootprint(x, y),
			StructureKind.Arena => ArenaBuilder.GetFootprint(x, y),
			StructureKind.Mansion => MansionBuilder.GetFootprint(x, y),
			StructureKind.SpaceStation => SpaceStationBuilder.GetFootprint(x, y),
			StructureKind.HellBridge => HellBridgeBuilder.GetFootprint(x, y),
			StructureKind.Oasis => OasisBuilder.GetFootprint(x, y),
			StructureKind.ShimmerCave => ShimmerCaveBuilder.GetFootprint(x, y),
			StructureKind.SwordShrine => SwordShrineBuilder.GetFootprint(x, y),
			StructureKind.Armory => ArmoryBuilder.GetFootprint(x, y, variant),
			StructureKind.Farm => FarmBuilder.GetFootprint((FarmKind)variant, x, y),
			_ => Rectangle.Empty
		};

		public static bool Build(StructureKind kind, int x, int y, byte variant, out string message)
		{
			switch (kind)
			{
				case StructureKind.House:
					return HouseBuilder.TryBuild(x, y, (BiomeTheme)variant, out message);
				case StructureKind.Workshop:
					return WorkshopBuilder.TryBuild(x, y, false, out message);
				case StructureKind.MagicWorkshop:
					return WorkshopBuilder.TryBuild(x, y, true, out message);
				case StructureKind.Flatland:
					return FlatlandBuilder.TryBuild(x, y, out message);
				case StructureKind.Arena:
					return ArenaBuilder.TryBuild(x, y, out message);
				case StructureKind.Mansion:
					return MansionBuilder.TryBuild(x, y, out message);
				case StructureKind.SpaceStation:
					return SpaceStationBuilder.TryBuild(x, y, out message);
				case StructureKind.HellBridge:
					return HellBridgeBuilder.TryBuild(x, y, out message);
				case StructureKind.Oasis:
					return OasisBuilder.TryBuild(x, y, out message);
				case StructureKind.ShimmerCave:
					return ShimmerCaveBuilder.TryBuild(x, y, out message);
				case StructureKind.SwordShrine:
					return SwordShrineBuilder.TryBuild(x, y, out message);
				case StructureKind.Armory:
					return ArmoryBuilder.TryBuild(x, y, variant, out message);
				case StructureKind.Farm:
					return FarmBuilder.TryBuild((FarmKind)variant, x, y, out message);
				default:
					message = Loc.T("Messages.UnknownStructure");
					return false;
			}
		}
	}
}
