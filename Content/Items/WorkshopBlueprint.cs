using HouseInAClick.Common;
using Microsoft.Xna.Framework;
using Terraria.ID;
using Terraria.ModLoader;

namespace HouseInAClick.Content.Items
{
	public class WorkshopBlueprint : BlueprintItem
	{
		public override StructureKind Kind => StructureKind.Workshop;

		public override Color PreviewColor => new(255, 190, 90);

		protected override int Rarity => ItemRarityID.LightRed;

		protected override int UseTime => 45;

		protected override string[] UsageLines => new[] {
			"Clique no chao: o galpao sobe a partir do tile apontado",
			"Todas as bancadas de criacao e processamento do jogo, com um bau ao lado de cada uma",
			"Placa de conduite marciano, portas nas duas pontas e plataformas ligando os andares",
			"Ocupa muito espaco: use em terreno livre"
		};

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<HouseBlueprint>())
				.AddIngredient(ItemID.Wood, 300)
				.AddRecipeGroup(RecipeGroupID.IronBar, 30)
				.AddIngredient(ItemID.Chest, 10)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}
