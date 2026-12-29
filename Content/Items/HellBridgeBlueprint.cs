using HouseInAClick.Common;
using Microsoft.Xna.Framework;
using Terraria.ID;
using Terraria.ModLoader;

namespace HouseInAClick.Content.Items
{
	public class HellBridgeBlueprint : BlueprintItem
	{
		public override StructureKind Kind => StructureKind.HellBridge;

		public override Color PreviewColor => new(255, 90, 60);

		protected override int Rarity => ItemRarityID.LightRed;

		protected override int UseTime => 45;

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ItemID.Obsidian, 50)
				.AddIngredient(ItemID.WoodPlatform, 100)
				.AddIngredient(ItemID.Campfire, 5)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}
