using HouseInAClick.Common;
using Microsoft.Xna.Framework;
using Terraria.ID;

namespace HouseInAClick.Content.Items
{
	public class FlatlandBlueprint : BlueprintItem
	{
		public override StructureKind Kind => StructureKind.Flatland;

		public override Color PreviewColor => new(150, 240, 120);

		protected override int Rarity => ItemRarityID.Green;

		protected override Terraria.Audio.SoundStyle BuildSound => SoundID.Item14;

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ItemID.DirtBlock, 100)
				.AddIngredient(ItemID.Bomb, 10)
				.AddIngredient(ItemID.GrassSeeds)
				.AddTile(TileID.WorkBenches)
				.Register();
		}
	}
}
