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

		protected override string[] UsageLines => new[] {
			"Clique no ceu: a estacao nasce no tile apontado, flutuando",
			"Modulo central habitavel de meteorito com janelas de vidro",
			"Passarelas, bracos com paineis solares, antena e motor",
			"Fica melhor bem no alto, na camada do espaco"
		};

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
