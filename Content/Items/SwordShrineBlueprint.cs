using HouseInAClick.Common;
using Microsoft.Xna.Framework;
using Terraria.ID;
using Terraria.ModLoader;

namespace HouseInAClick.Content.Items
{
	public class SwordShrineBlueprint : BlueprintItem
	{
		public override StructureKind Kind => StructureKind.SwordShrine;

		public override Color PreviewColor => new(150, 230, 170);

		protected override int Rarity => ItemRarityID.Orange;

		protected override int UseTime => 45;

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ItemID.StoneBlock, 50)
				.AddIngredient(ItemID.FallenStar, 5)
				.AddRecipeGroup(RecipeGroupID.IronBar, 10)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}
