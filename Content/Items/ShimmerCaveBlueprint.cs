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

		protected override string[] UsageLines => new[] {
			"Clique no subsolo: uma caverna de shimmer nasce no tile apontado",
			"Cupula de aetherium com lago de shimmer e ponte de cristal",
			"Tochas e fogueiras de aether e shimmerflies penduradas",
			"Um poco com corda leva ate a superficie",
			"Cuidado: o shimmer transforma itens e faz voce atravessar o chao"
		};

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
