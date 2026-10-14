using HouseInAClick.Common;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

namespace HouseInAClick.Content.Items
{
	public class HouseBlueprint : BlueprintItem
	{
		public override StructureKind Kind => StructureKind.House;

		public override Color PreviewColor => new(130, 235, 150);

		public override byte GetVariant(Player player) => (byte)BiomeTheme.Marble;

		protected override string[] UsageLines => new[] {
			"Clique onde quiser: o piso da casa nasce no tile apontado",
			"Marmore: portas dos dois lados, tochas, lustre, mesa, cadeira, bancada e cama",
			"O tamanho ja atende a checagem de moradia de NPC",
			"Tamanho do comodo ajustavel na configuracao do mod"
		};

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ItemID.Wood, 200)
				.AddIngredient(ItemID.StoneBlock, 50)
				.AddIngredient(ItemID.Torch, 10)
				.AddTile(TileID.WorkBenches)
				.Register();
		}
	}
}
