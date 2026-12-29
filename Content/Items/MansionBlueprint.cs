using HouseInAClick.Common;
using Microsoft.Xna.Framework;
using Terraria.ID;
using Terraria.ModLoader;

namespace HouseInAClick.Content.Items
{
	public class MansionBlueprint : BlueprintItem
	{
		public override StructureKind Kind => StructureKind.Mansion;

		public override Color PreviewColor => new(210, 170, 110);

		protected override int Rarity => ItemRarityID.Orange;

		protected override int UseTime => 45;

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<HouseBlueprint>())
				.AddIngredient(ItemID.StoneBlock, 300)
				.AddRecipeGroup(RecipeGroupID.Wood, 200)
				.AddTile(TileID.Sawmill)
				.Register();
		}
	}
}
