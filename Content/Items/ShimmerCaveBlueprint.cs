using HouseInAClick.Common;
using Microsoft.Xna.Framework;
using Terraria.ID;
using Terraria.ModLoader;

namespace HouseInAClick.Content.Items
{
	public class ShimmerCaveBlueprint : BlueprintItem
	{
		public override StructureKind Kind => StructureKind.ShimmerCave;

		public override Color PreviewColor => new(230, 160, 255);

		protected override int Rarity => ItemRarityID.LightPurple;

		protected override int UseTime => 45;

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ItemID.FallenStar, 10)
				.AddIngredient(ItemID.Glass, 30)
				.AddIngredient(ItemID.StoneBlock, 100)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}
