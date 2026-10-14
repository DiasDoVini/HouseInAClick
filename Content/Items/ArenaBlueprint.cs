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

		protected override string[] UsageLines => new[] {
			"Clique no chao: a arena sobe a partir do tile apontado",
			"Chao de asfalto e varias camadas de plataforma",
			"Fogueiras, lanternas de coracao, estrelas na garrafa e piscina de mel",
			"Girassol, bola de cristal, caixa de municao, mesa enfeiticada, afiador, mesa de guerra, bolo, estatua de Bast e gnomo",
			"Largura, camadas e espacamento ajustaveis na configuracao do mod"
		};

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
