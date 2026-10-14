using System.IO;
using HouseInAClick.Common;
using Terraria.ModLoader;

namespace HouseInAClick
{
	public class HouseInAClick : Mod
	{
		public override void HandlePacket(BinaryReader reader, int whoAmI)
		{
			MessageType type = (MessageType)reader.ReadByte();

			switch (type)
			{
				case MessageType.BuildRequest:
					BuildDispatcher.HandleRequest(reader, whoAmI);
					break;
			}
		}
	}
}
