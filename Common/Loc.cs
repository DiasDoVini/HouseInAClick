using Terraria.Localization;

namespace HouseInAClick.Common
{
	/// <summary>
	/// Thin wrapper over tModLoader's localization. Every player-facing string lives in
	/// Localization/*.hjson (English is the default, Portuguese is provided as pt-BR) and is
	/// looked up under the "Mods.HouseInAClick." prefix.
	/// </summary>
	public static class Loc
	{
		private const string Prefix = "Mods.HouseInAClick.";

		public static string T(string key, params object[] args) => Language.GetTextValue(Prefix + key, args);

		public static bool Exists(string key) => Language.Exists(Prefix + key);

		/// <summary>Localized chest name from the Chests table (keep these short: chest names cap at 20 characters).</summary>
		public static string Chest(string slug) => T("Chests." + slug);
	}
}
