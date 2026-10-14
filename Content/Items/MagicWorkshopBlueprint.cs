using HouseInAClick.Common;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace HouseInAClick.Content.Items
{
	/// <summary>
	/// Workshop variant wired to Magic Storage. Only exists when that mod is enabled,
	/// so House In A Click never depends on it.
	/// </summary>
	public class MagicWorkshopBlueprint : BlueprintItem
	{
		/// <summary>Item id, or 0 when Magic Storage is not loaded and this item does not exist.</summary>
		public static int LoadedType => ModContent.GetInstance<MagicWorkshopBlueprint>()?.Type ?? ItemID.None;

		public override bool IsLoadingEnabled(Mod mod) => ModLoader.HasMod(MagicStorageBridge.ModName);

		public override StructureKind Kind => StructureKind.MagicWorkshop;

		public override Color PreviewColor => new(200, 140, 255);

		protected override int Rarity => ItemRarityID.Pink;

		protected override int UseTime => 45;

		protected override Terraria.Audio.SoundStyle BuildSound => SoundID.Item4;

		protected override string[] UsageLines => new[] {
			"Clique no chao: o galpao sobe a partir do tile apontado",
			"Todas as bancadas do jogo, sem baus: tudo fica no Magic Storage",
			"Terreo com Storage Heart, acessos de armazenamento, criacao, descriacao e ambiente, e unidades ja conectadas",
			"A Crafting Access ja vem carregada com todas as bancadas",
			"Tier e quantidade de unidades ajustaveis na configuracao do mod"
		};

		public override void AddRecipes()
		{
			Recipe recipe = CreateRecipe()
				.AddIngredient(ModContent.ItemType<WorkshopBlueprint>());

			if (MagicStorageBridge.TryGetItem("StorageHeart", out int heart))
				recipe.AddIngredient(heart);

			if (MagicStorageBridge.TryGetItem("CraftingAccess", out int crafting))
				recipe.AddIngredient(crafting);

			recipe.AddTile(TileID.Anvils).Register();
		}
	}
}
