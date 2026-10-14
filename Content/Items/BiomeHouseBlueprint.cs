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
	/// A house themed after a biome. By default it matches the biome the player stands in;
	/// right click cycles through a fixed theme instead. The choice lives on the item, so it
	/// is saved with it.
	/// </summary>
	public class BiomeHouseBlueprint : BlueprintItem
	{
		/// <summary>0 means automatic; otherwise the theme index plus one.</summary>
		private byte mode;

		public override StructureKind Kind => StructureKind.House;

		public override Color PreviewColor => new(120, 220, 200);

		protected override int Rarity => ItemRarityID.Green;

		protected override string[] UsageLines => new[] {
			"Clique onde quiser: uma casa habitavel no tema do bioma",
			"Madeira, parede, porta, moveis, tocha e lustre do conjunto de cada bioma",
			"Clique direito troca o tema: automatico ou um bioma fixo"
		};

		public override byte GetVariant(Player player)
			=> mode == 0 ? (byte)Themes.Detect(player) : (byte)(mode - 1);

		public override bool AltFunctionUse(Player player) => true;

		public override bool? UseItem(Player player)
		{
			if (player.altFunctionUse != 2)
				return base.UseItem(player);

			if (player.whoAmI == Main.myPlayer)
			{
				mode = (byte)((mode + 1) % (Themes.BiomeHouseCount + 1));
				Main.NewText("Casa do bioma: " + ModeText(player), new Color(120, 220, 200));
			}

			return true;
		}

		public override void ModifyTooltips(List<TooltipLine> tooltips)
		{
			base.ModifyTooltips(tooltips);
			tooltips.Add(new TooltipLine(Mod, "Mode", "Tema atual: " + ModeText(Main.LocalPlayer)) {
				OverrideColor = new Color(120, 220, 200)
			});
		}

		private string ModeText(Player player)
		{
			string current = Themes.Get((BiomeTheme)GetVariant(player)).Name;
			return mode == 0 ? $"automatico (agora: {current})" : current;
		}

		public override void SaveData(TagCompound tag)
		{
			if (mode != 0)
				tag["mode"] = mode;
		}

		public override void LoadData(TagCompound tag)
		{
			mode = tag.GetByte("mode");
			if (mode > Themes.BiomeHouseCount)
				mode = 0;
		}

		public override void NetSend(BinaryWriter writer) => writer.Write(mode);

		public override void NetReceive(BinaryReader reader) => mode = reader.ReadByte();

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<HouseBlueprint>())
				.AddRecipeGroup(RecipeGroupID.Wood, 100)
				.AddTile(TileID.Sawmill)
				.Register();
		}
	}
}
