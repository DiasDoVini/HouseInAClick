using HouseInAClick.Content.Items;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace HouseInAClick.Common
{
	/// <summary>
	/// While a blueprint is held, outlines the exact area the build would take over,
	/// so nothing gets flattened by surprise.
	/// </summary>
	public class BuildPreviewSystem : ModSystem
	{
		private const int LineThickness = 2;

		public override void PostDrawTiles()
		{
			if (Main.dedServ || Main.gameMenu)
				return;

			Player player = Main.LocalPlayer;
			if (player == null || !player.active || player.dead || player.HeldItem?.ModItem is not BlueprintItem blueprint)
				return;

			Rectangle area = Structures.GetFootprint(blueprint.Kind, Player.tileTargetX, Player.tileTargetY, blueprint.GetVariant(player));
			Color color = blueprint.PreviewColor;

			Main.spriteBatch.Begin(
				SpriteSortMode.Deferred,
				BlendState.AlphaBlend,
				SamplerState.LinearClamp,
				DepthStencilState.None,
				RasterizerState.CullCounterClockwise,
				null,
				Main.GameViewMatrix.TransformationMatrix);

			DrawOutline(area, color);

			Main.spriteBatch.End();
		}

		private static void DrawOutline(Rectangle tileArea, Color color)
		{
			Texture2D pixel = TextureAssets.MagicPixel.Value;

			int x = (int)(tileArea.X * 16 - Main.screenPosition.X);
			int y = (int)(tileArea.Y * 16 - Main.screenPosition.Y);
			int width = tileArea.Width * 16;
			int height = tileArea.Height * 16;

			Color fill = color * 0.12f;
			Color line = color * 0.75f;

			Main.spriteBatch.Draw(pixel, new Rectangle(x, y, width, height), fill);
			Main.spriteBatch.Draw(pixel, new Rectangle(x, y, width, LineThickness), line);
			Main.spriteBatch.Draw(pixel, new Rectangle(x, y + height - LineThickness, width, LineThickness), line);
			Main.spriteBatch.Draw(pixel, new Rectangle(x, y, LineThickness, height), line);
			Main.spriteBatch.Draw(pixel, new Rectangle(x + width - LineThickness, y, LineThickness, height), line);
		}
	}
}
