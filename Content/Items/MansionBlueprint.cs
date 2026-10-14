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

		protected override string[] UsageLines => new[] {
			"Clique no subsolo: a mansao sobe a partir do tile apontado",
			"Andares de quartos da Dinastia em volta de um salao central com plataformas",
			"Cada quarto e uma moradia de NPC, com portas entre quartos e para o salao",
			"Um poco com corda leva do telhado ate a superficie",
			"Andares e quartos por lado ajustaveis na configuracao do mod"
		};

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
