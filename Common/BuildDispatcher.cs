using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Chat;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace HouseInAClick.Common
{
	public enum MessageType : byte
	{
		BuildRequest
	}

	/// <summary>
	/// Single entry point for the items. In multiplayer the client only asks; the server
	/// does the building so tiles, chests and framing stay authoritative.
	/// </summary>
	public static class BuildDispatcher
	{
		public static void Request(Mod mod, StructureKind kind, int tileX, int tileY, Player player, byte variant = 0)
		{
			if (Main.netMode == NetmodeID.MultiplayerClient)
			{
				ModPacket packet = mod.GetPacket();
				packet.Write((byte)MessageType.BuildRequest);
				packet.Write((byte)kind);
				packet.Write(variant);
				packet.Write(tileX);
				packet.Write(tileY);
				packet.Send();
				return;
			}

			Build(kind, tileX, tileY, variant, player.whoAmI);
		}

		public static void HandleRequest(BinaryReader reader, int whoAmI)
		{
			StructureKind kind = (StructureKind)reader.ReadByte();
			byte variant = reader.ReadByte();
			int tileX = reader.ReadInt32();
			int tileY = reader.ReadInt32();

			if (Main.netMode != NetmodeID.Server)
				return;

			Player player = Main.player[whoAmI];
			if (!player.active)
				return;

			float limit = ModContent.GetInstance<HouseInAClickConfig>().MaxBuildDistance * 16f;
			Vector2 target = new(tileX * 16 + 8, tileY * 16 + 8);
			if (Vector2.DistanceSquared(player.Center, target) > limit * limit)
			{
				Feedback("Longe demais para construir ai.", new Color(255, 120, 120), whoAmI);
				return;
			}

			Build(kind, tileX, tileY, variant, whoAmI);
		}

		private static void Build(StructureKind kind, int tileX, int tileY, byte variant, int playerId)
		{
			bool ok = Structures.Build(kind, tileX, tileY, variant, out string message);
			Feedback(message, ok ? new Color(120, 220, 120) : new Color(255, 120, 120), playerId);
		}

		private static void Feedback(string text, Color color, int playerId)
		{
			if (Main.netMode == NetmodeID.Server)
				ChatHelper.SendChatMessageToClient(NetworkText.FromLiteral(text), color, playerId);
			else
				Main.NewText(text, color);
		}
	}
}
