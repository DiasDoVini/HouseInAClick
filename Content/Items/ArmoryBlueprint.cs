using System.Collections.Generic;
using System.IO;
using HouseInAClick.Common;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace HouseInAClick.Content.Items
{
	/// <summary>
	/// Two armories in one blueprint: everything in the game, or the categories from the
	/// Artes da Guerra coverage document. Right click switches.
	/// </summary>
	public class ArmoryBlueprint : BlueprintItem
	{
		private byte variant;

		public override StructureKind Kind => StructureKind.Armory;

		public override Color PreviewColor => new(200, 200, 215);

		protected override int Rarity => ItemRarityID.Red;

		protected override int UseTime => 45;

		protected override string[] UsageLines => new[] {
			"Clique no chao: um arsenal de testes sobe a partir do tile apontado",
			"Tudo do jogo: armas, ferramentas e municoes separadas por categoria",
			"Artes da Guerra: baus nas categorias do documento de cobertura, com as listas de cada arte",
			"Plano tematico: um bau por familia de material, nas listas do plano tematico",
			"O nome do bau mostra a categoria; cada categoria usa um tipo de bau diferente",
			"Terreo com bonecos de treino para testar o dano",
			"Clique direito troca entre os tres arsenais"
		};

		public override byte GetVariant(Player player) => variant;

		public override bool AltFunctionUse(Player player) => true;

		public override bool? UseItem(Player player)
		{
			if (player.altFunctionUse != 2)
				return base.UseItem(player);

			if (player.whoAmI == Main.myPlayer)
			{
				variant = (byte)((variant + 1) % ArmoryBuilder.VariantCount);
				Main.NewText("Arsenal: " + ArmoryBuilder.NameOf(variant), PreviewColor);
			}

			return true;
		}

		public override void ModifyTooltips(List<TooltipLine> tooltips)
		{
			base.ModifyTooltips(tooltips);
			tooltips.Add(new TooltipLine(Mod, "Variant", "Arsenal atual: " + ArmoryBuilder.NameOf(variant)) {
				OverrideColor = PreviewColor
			});
		}

		public override void SaveData(TagCompound tag)
		{
			if (variant != 0)
				tag["variant"] = variant;
		}

		public override void LoadData(TagCompound tag)
		{
			variant = tag.GetByte("variant");
			if (variant >= ArmoryBuilder.VariantCount)
				variant = ArmoryBuilder.VariantAll;
		}

		public override void NetSend(BinaryWriter writer) => writer.Write(variant);

		public override void NetReceive(BinaryReader reader) => variant = reader.ReadByte();

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ItemID.Chest, 10)
				.AddRecipeGroup(RecipeGroupID.IronBar, 10)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}
