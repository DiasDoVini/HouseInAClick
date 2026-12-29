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

		public override byte GetVariant(Player player) => variant;

		public override bool AltFunctionUse(Player player) => true;

		public override bool? UseItem(Player player)
		{
			if (player.altFunctionUse != 2)
				return base.UseItem(player);

			if (player.whoAmI == Main.myPlayer)
			{
				variant = (byte)((variant + 1) % ArmoryBuilder.VariantCount);
				Main.NewText(Loc.T("Items.ArmoryBlueprint.Switched", ArmoryBuilder.NameOf(variant)), PreviewColor);
			}

			return true;
		}

		public override void ModifyTooltips(List<TooltipLine> tooltips)
		{
			base.ModifyTooltips(tooltips);
			tooltips.Add(new TooltipLine(Mod, "Variant", Loc.T("Items.ArmoryBlueprint.Current", ArmoryBuilder.NameOf(variant))) {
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
