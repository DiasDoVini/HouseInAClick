using HouseInAClick.Common;
using Microsoft.Xna.Framework;
using Terraria.ID;
using Terraria.ModLoader;

namespace HouseInAClick.Content.Items
{
	public class OasisBlueprint : BlueprintItem
	{
		public override StructureKind Kind => StructureKind.Oasis;

		public override Color PreviewColor => new(240, 210, 120);

		protected override int Rarity => ItemRarityID.Green;

		protected override int UseTime => 45;

		protected override string[] UsageLines => new[] {
			"Clique no chao: um oasis nasce no tile apontado",
			"Lago em forma de tigela, areia, palmeiras, pier e fogueira",
			"Use no deserto para pescar os peixes do oasis"
		};

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ItemID.SandBlock, 100)
				.AddIngredient(ItemID.WaterBucket)
				.AddIngredient(ItemID.Acorn, 5)
				.AddTile(TileID.WorkBenches)
				.Register();
		}
	}
}
