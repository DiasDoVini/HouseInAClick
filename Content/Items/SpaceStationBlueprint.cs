using HouseInAClick.Common;
using Microsoft.Xna.Framework;
using Terraria.ID;
using Terraria.ModLoader;

namespace HouseInAClick.Content.Items
{
	public class SpaceStationBlueprint : BlueprintItem
	{
		public override StructureKind Kind => StructureKind.SpaceStation;

		public override Color PreviewColor => new(140, 200, 255);

		protected override int Rarity => ItemRarityID.LightRed;

		protected override int UseTime => 45;

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<HouseBlueprint>())
				.AddIngredient(ItemID.MeteoriteBar, 30)
				.AddIngredient(ItemID.Glass, 50)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}
