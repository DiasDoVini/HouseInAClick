using HouseInAClick.Common;
using Microsoft.Xna.Framework;
using Terraria.ID;

namespace HouseInAClick.Content.Items
{
	public class ArenaBlueprint : BlueprintItem
	{
		public override StructureKind Kind => StructureKind.Arena;

		public override Color PreviewColor => new(255, 110, 90);

		protected override int Rarity => ItemRarityID.Orange;

		protected override int UseTime => 45;

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ItemID.WoodPlatform, 200)
				.AddIngredient(ItemID.Campfire, 5)
				.AddIngredient(ItemID.HeartLantern, 2)
				.AddIngredient(ItemID.HoneyBucket)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}
