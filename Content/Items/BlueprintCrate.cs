using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace HouseInAClick.Content.Items
{
	/// <summary>
	/// Crafted from a single dirt block; right click to open and get one of every blueprint
	/// currently loaded (the Magic Storage one included only when that mod is on).
	/// </summary>
	public class BlueprintCrate : ModItem
	{
		public override string Texture => $"Terraria/Images/Item_{ItemID.WoodenCrate}";

		public override void SetStaticDefaults()
		{
			Item.ResearchUnlockCount = 1;
		}

		public override void SetDefaults()
		{
			Item.width = 34;
			Item.height = 34;
			Item.maxStack = Item.CommonMaxStack;
			Item.consumable = true;
			Item.rare = ItemRarityID.Blue;
			Item.value = 0;
		}

		public override void ModifyTooltips(List<TooltipLine> tooltips)
		{
			tooltips.Add(new TooltipLine(Mod, "CrateOpen", "Clique direito para abrir: uma de cada planta do House In A Click"));
		}

		public override bool CanRightClick() => true;

		public override void RightClick(Player player)
		{
			var source = player.GetSource_OpenItem(Type);
			foreach (ModItem item in Mod.GetContent<ModItem>())
			{
				if (item is BlueprintItem)
					player.QuickSpawnItem(source, item.Type);
			}
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ItemID.DirtBlock)
				.Register();
		}
	}
}
