using System.Collections.Generic;
using HouseInAClick.Common;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace HouseInAClick.Content.Items
{
	/// <summary>
	/// Every blueprint works the same way: hold it, see the footprint, click to build. Only
	/// the structure, preview colour, tooltip and recipe differ, so those are all a subclass
	/// provides. The preview and the Blueprint Crate find blueprints through this type.
	/// </summary>
	public abstract class BlueprintItem : ModItem
	{
		public abstract StructureKind Kind { get; }

		public abstract Color PreviewColor { get; }

		protected virtual int Rarity => ItemRarityID.Blue;

		protected virtual int UseTime => 30;

		protected virtual SoundStyle BuildSound => SoundID.Item37;

		/// <summary>Per build option sent with the request, e.g. a house theme.</summary>
		public virtual byte GetVariant(Player player) => 0;

		public override void SetStaticDefaults()
		{
			Item.ResearchUnlockCount = 1;
		}

		public override void SetDefaults()
		{
			Item.width = 30;
			Item.height = 30;
			Item.useStyle = ItemUseStyleID.HoldUp;
			Item.useTime = UseTime;
			Item.useAnimation = UseTime;
			Item.useTurn = true;
			Item.noMelee = true;
			Item.UseSound = BuildSound;
			Item.value = Item.sellPrice(gold: 2);
			Item.rare = Rarity;
			Item.maxStack = 1;
			Item.consumable = false;
		}

		public override void ModifyTooltips(List<TooltipLine> tooltips)
		{
			// Usage lines live in the localization files as Items.<ClassName>.Usage0, Usage1...
			for (int i = 0; Loc.Exists($"Items.{Name}.Usage{i}"); i++)
				tooltips.Add(new TooltipLine(Mod, "Usage" + i, Loc.T($"Items.{Name}.Usage{i}")));
		}

		public override bool? UseItem(Player player)
		{
			if (player.whoAmI == Main.myPlayer)
				BuildDispatcher.Request(Mod, Kind, Player.tileTargetX, Player.tileTargetY, player, GetVariant(player));

			return true;
		}
	}
}
