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
	/// The classic farms in one blueprint: right click cycles which one is built. The choice
	/// lives on the item, so it is saved with it.
	/// </summary>
	public class FarmBlueprint : BlueprintItem
	{
		private byte kind;

		public override StructureKind Kind => StructureKind.Farm;

		public override Color PreviewColor => new(160, 230, 120);

		protected override int Rarity => ItemRarityID.Lime;

		protected override int UseTime => 45;

		protected override string[] UsageLines => new[] {
			"Clique no chao: a fazenda escolhida sobe a partir do tile apontado",
			"Mobs (AFK): plataformas de spawn, lava rasa, velas d agua e cabine segura",
			"Ervas: as 7 ervas plantadas nos vasos certos, crescem em qualquer bioma",
			"Estatuas: estatuas de slime, coracao e estrela ligadas a temporizadores",
			"Cristais: fileiras de pedra perola (use no Consagrado)",
			"Cogumelos: grama de cogumelo sobre lama, para o bioma e os vermes trufa",
			"Clique direito troca a fazenda"
		};

		public override byte GetVariant(Player player) => kind;

		public override bool AltFunctionUse(Player player) => true;

		public override bool? UseItem(Player player)
		{
			if (player.altFunctionUse != 2)
				return base.UseItem(player);

			if (player.whoAmI == Main.myPlayer)
			{
				kind = (byte)((kind + 1) % FarmBuilder.KindCount);
				Main.NewText("Fazenda: " + FarmBuilder.NameOf((FarmKind)kind), PreviewColor);
			}

			return true;
		}

		public override void ModifyTooltips(List<TooltipLine> tooltips)
		{
			base.ModifyTooltips(tooltips);
			tooltips.Add(new TooltipLine(Mod, "Kind", "Fazenda atual: " + FarmBuilder.NameOf((FarmKind)kind)) {
				OverrideColor = PreviewColor
			});
		}

		public override void SaveData(TagCompound tag)
		{
			if (kind != 0)
				tag["kind"] = kind;
		}

		public override void LoadData(TagCompound tag)
		{
			kind = tag.GetByte("kind");
			if (kind >= FarmBuilder.KindCount)
				kind = 0;
		}

		public override void NetSend(BinaryWriter writer) => writer.Write(kind);

		public override void NetReceive(BinaryReader reader) => kind = reader.ReadByte();

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<HouseBlueprint>())
				.AddIngredient(ItemID.DaybloomSeeds, 5)
				.AddIngredient(ItemID.WaterCandle)
				.AddTile(TileID.WorkBenches)
				.Register();
		}
	}
}
