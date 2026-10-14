using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace HouseInAClick.Common
{
	/// <summary>
	/// Headless check: set HIAC_SELFTEST=1 and generate a world on a dedicated server. Every
	/// structure is built somewhere sensible (sky, surface, underground, underworld) during
	/// world generation and what actually landed is written to the log.
	/// </summary>
	public class BuildSelfTest : ModSystem
	{
		public override void PostWorldGen()
		{
			if (Environment.GetEnvironmentVariable("HIAC_SELFTEST") != "1")
				return;

			int sx = Main.spawnTileX;
			int sy = Main.spawnTileY;
			Log($"spawn at {sx},{sy} world {Main.maxTilesX}x{Main.maxTilesY}");

			Run("house", StructureKind.House, sx + 30, sy, (byte)BiomeTheme.Marble);
			Run("workshop", StructureKind.Workshop, sx - 90, sy);

			// Clicking above the ground forces the flatland fill path.
			if (Run("flat", StructureKind.Flatland, sx - 350, sy - 6))
				ReportFlatland(sx - 350, sy - 6);

			if (Run("arena", StructureKind.Arena, sx + 420, sy))
				ReportArena(sx + 420, sy);

			if (MagicStorageBridge.Available && Run("magic", StructureKind.MagicWorkshop, sx + 140, sy))
				ReportMagicStorage(sx + 140, sy);

			// Every biome theme side by side, floating in the air.
			for (int i = 0; i < Themes.BiomeHouseCount; i++)
				Run("biome:" + (BiomeTheme)i, StructureKind.House, sx - 1000 + i * 22, sy - 40, (byte)i);

			Run("mansion", StructureKind.Mansion, sx + 750, sy + 80);
			ReportRope("mansion", sx + 750, sy + 80);

			// Floating islands carry chests, so the station also tries a few spots.
			int stationX = RunFirstFree("station", StructureKind.SpaceStation, sx + 1100, 100, 140);
			if (stationX >= 0)
				ReportTiles("station", StructureKind.SpaceStation, stationX, 100, ItemID.SapphireGemsparkBlock, ItemID.RubyGemsparkBlock);

			int hellY = Main.maxTilesY - 100;
			if (Run("hellbridge", StructureKind.HellBridge, sx, hellY))
				ReportHellBridge(sx, hellY);

			int oasisX = sx + 1400;
			Run("oasis", StructureKind.Oasis, oasisX, SurfaceAt(oasisX));

			// Underground chests are common, so try a few spots until one is free.
			for (int k = 0; k < 6; k++)
			{
				int shimmerX = sx - 1500 + k * 90;
				if (Run("shimmer", StructureKind.ShimmerCave, shimmerX, sy + 120))
				{
					ReportRope("shimmer", shimmerX, sy + 120);
					ReportShimmer(shimmerX, sy + 120);
					break;
				}
			}

			// One of each farm, spread over free surface west of spawn.
			int[] farmSpots = { sx - 1900, sx - 1780, sx - 1660, sx - 1300, sx - 1150 };
			for (int k = 0; k < FarmBuilder.KindCount && k < farmSpots.Length; k++)
			{
				for (int attempt = 0; attempt < 6; attempt++)
				{
					int fx = farmSpots[k] - attempt * 90;
					int fy = SurfaceAt(fx);
					if (Run("farm:" + (FarmKind)k, StructureKind.Farm, fx, fy, (byte)k))
					{
						ReportFarm((FarmKind)k, fx, fy);
						break;
					}
				}
			}

			int armoryX = RunFirstFree("armory", StructureKind.Armory, sx - 560, sy, -80);
			if (armoryX >= 0)
				ReportArmory(armoryX, sy);

			int warX = RunFirstFree("warartsarmory", StructureKind.Armory, sx - 2000, sy, 90, ArmoryBuilder.VariantWarArts);
			if (warX >= 0)
				ReportCatalogArmory("war", ArmoryBuilder.VariantWarArts, WarArtsCatalog.Build(false), warX, sy);

			int themedX = RunFirstFree("thematicarmory", StructureKind.Armory, sx + 2000, sy, -90, ArmoryBuilder.VariantThemed);
			if (themedX >= 0)
				ReportCatalogArmory("tema", ArmoryBuilder.VariantThemed, ThemedFamilyCatalog.Build(false), themedX, sy);

			int swordX = RunFirstFree("sword", StructureKind.SwordShrine, sx + 1700, sy + 100, -60);
			if (swordX >= 0)
				ReportSword(swordX, sy + 100);
		}

		/// <summary>Tries up to six spots stepping by <paramref name="step"/>; returns the x that built, or -1.</summary>
		private int RunFirstFree(string label, StructureKind kind, int x, int y, int step, byte variant = 0)
		{
			for (int k = 0; k < 6; k++)
			{
				if (Run(label, kind, x + k * step, y, variant))
					return x + k * step;
			}

			return -1;
		}

		/// <summary>Builds, logs the builder's own message and any tiles left unframed in the footprint.</summary>
		private bool Run(string label, StructureKind kind, int x, int y, byte variant = 0)
		{
			bool ok = Structures.Build(kind, x, y, variant, out string message);
			Rectangle area = Structures.GetFootprint(kind, x, y, variant);
			Log($"{label} ok={ok} unframed={CountUnframed(area, out string samples)} {samples}msg={message}");
			return ok;
		}

		private static int CountUnframed(Rectangle area, out string samples)
		{
			int count = 0;
			var found = new List<string>();
			for (int x = Math.Max(area.X, 1); x < Math.Min(area.Right, Main.maxTilesX - 1); x++)
			{
				for (int y = Math.Max(area.Y, 1); y < Math.Min(area.Bottom, Main.maxTilesY - 1); y++)
				{
					Tile tile = Main.tile[x, y];
					// Palm trunks store their lean in frameY, which is negative on purpose.
					if (tile.HasTile && tile.TileType != TileID.PalmTree && (tile.TileFrameX < 0 || tile.TileFrameY < 0))
					{
						count++;
						if (found.Count < 6)
							found.Add($"({x - area.X},{y - area.Y}:{tile.TileType})");
					}
				}
			}

			samples = found.Count > 0 ? "samples=" + string.Join("", found) + " " : "";
			return count;
		}

		private static int SurfaceAt(int x)
		{
			for (int y = 60; y < Main.worldSurface + 50; y++)
			{
				Tile tile = Main.tile[x, y];
				if (tile.HasTile && Main.tileSolid[tile.TileType] && !Main.tileSolidTop[tile.TileType])
					return y;
			}

			return (int)Main.worldSurface;
		}

		/// <summary>Rope tiles in the column band above a build, i.e. the access shaft.</summary>
		private void ReportRope(string label, int x, int fromY)
		{
			int rope = 0;
			for (int cx = x - 40; cx <= x + 40; cx++)
			{
				for (int y = 50; y <= fromY + 40; y++)
				{
					if (Main.tile[cx, y].HasTile && Main.tile[cx, y].TileType == TileID.Rope)
						rope++;
				}
			}

			Log($"{label}check: ropeTiles={rope}");
		}

		private void ReportTiles(string label, StructureKind kind, int x, int y, params int[] items)
		{
			Rectangle area = Structures.GetFootprint(kind, x, y, 0);
			IEnumerable<string> counts = items.Select(item => {
				ushort type = BuildUtils.TileFromItem(item);
				int n = 0;
				for (int cx = area.X; cx < area.Right; cx++)
				{
					for (int cy = area.Y; cy < area.Bottom; cy++)
					{
						if (Main.tile[cx, cy].HasTile && Main.tile[cx, cy].TileType == type)
							n++;
					}
				}

				return $"{ContentSamples.ItemsByType[item].Name}={n}";
			});

			Log($"{label}check: {string.Join(" ", counts)}");
		}

		private void ReportHellBridge(int x, int floorY)
		{
			Rectangle area = Structures.GetFootprint(StructureKind.HellBridge, x, floorY, 0);
			int lava = 0, asphalt = 0, lane = 0;
			for (int cx = area.X; cx < area.Right; cx++)
			{
				if (Main.tile[cx, floorY].HasTile && Main.tile[cx, floorY].TileType == TileID.Asphalt)
					asphalt++;

				if (Main.tile[cx, floorY - 6].HasTile && Main.tile[cx, floorY - 6].TileType == TileID.Platforms)
					lane++;

				for (int cy = area.Y + 1; cy < floorY; cy++)
				{
					if (Main.tile[cx, cy].LiquidAmount > 0 && Main.tile[cx, cy].LiquidType == LiquidID.Lava)
						lava++;
				}
			}

			Log($"hellbridgecheck: width={area.Width} asphalt={asphalt} laneTiles={lane} lavaInsideTunnel={lava}");
		}

		private void ReportSword(int cx, int cy)
		{
			int found = 0, frameX = -1;
			for (int x = cx - 3; x <= cx + 3; x++)
			{
				for (int y = cy - 10; y <= cy; y++)
				{
					Tile tile = Main.tile[x, y];
					if (tile.HasTile && tile.TileType == TileID.LargePiles2)
					{
						found++;
						frameX = Math.Max(frameX, tile.TileFrameX);
					}
				}
			}

			// Style 17 of LargePiles2 is 54 pixels wide per style: frames 918 to 970.
			Log($"swordcheck: pileTiles={found} maxFrameX={frameX} realSword={(found == 6 && frameX >= 918 && frameX <= 970)}");
		}

		/// <summary>Counts what each farm needs to actually work: plants, wire, thin lava, grass and so on.</summary>
		private void ReportFarm(FarmKind kind, int x, int floorY)
		{
			Rectangle area = FarmBuilder.GetFootprint(kind, x, floorY);
			int herbs = 0, boxes = 0, wire = 0, thinLava = 0, deepLava = 0;
			int mushroom = 0, pearlstone = 0, candles = 0, statues = 0, timers = 0, platforms = 0;
			ushort pearl = BuildUtils.TileFromItem(ItemID.PearlstoneBlock);

			for (int cx = area.X; cx < area.Right; cx++)
			{
				for (int cy = area.Y; cy < area.Bottom; cy++)
				{
					Tile tile = Main.tile[cx, cy];
					if (tile.RedWire)
						wire++;

					if (tile.LiquidAmount > 0 && tile.LiquidType == LiquidID.Lava)
					{
						if (tile.LiquidAmount <= 64)
							thinLava++;
						else
							deepLava++;
					}

					if (!tile.HasTile)
						continue;

					if (tile.TileType == TileID.ImmatureHerbs || tile.TileType == TileID.MatureHerbs) herbs++;
					else if (tile.TileType == TileID.PlanterBox) boxes++;
					else if (tile.TileType == TileID.MushroomGrass) mushroom++;
					else if (tile.TileType == pearl) pearlstone++;
					else if (tile.TileType == TileID.WaterCandle) candles++;
					else if (tile.TileType == TileID.Statues) statues++;
					else if (tile.TileType == TileID.Timers) timers++;
					else if (tile.TileType == TileID.Platforms) platforms++;
				}
			}

			Log($"farmcheck:{kind} herbs={herbs} planterBoxes={boxes} wire={wire} thinLava={thinLava} deepLava={deepLava} "
				+ $"mushroomGrass={mushroom} pearlstone={pearlstone} waterCandles={candles} statueTiles={statues} timerTiles={timers} platforms={platforms}");
		}

		/// <summary>
		/// Checks the document driven armory: every item the catalog lists must end up in a chest,
		/// every chest holds one category, and nothing the document names may be unresolved.
		/// </summary>
		private void ReportCatalogArmory(string label, byte variant, List<(string Name, int Chest, List<int> Items)> catalog, int x, int floorY)
		{
			var expected = new HashSet<int>();
			int listed = 0;
			foreach ((string name, int _, List<int> items) in catalog)
			{
				listed += items.Count;
				foreach (int type in items)
					expected.Add(type);

				Log($"{label}cat: {name}={items.Count}");
			}

			Rectangle area = Structures.GetFootprint(StructureKind.Armory, x, floorY, variant);
			var stored = new HashSet<int>();
			int chests = 0, named = 0, slots = 0;
			foreach (Chest chest in Main.chest)
			{
				if (chest == null || !area.Contains(chest.x, chest.y))
					continue;

				chests++;
				if (!string.IsNullOrEmpty(chest.name))
					named++;

				foreach (Item item in chest.item)
				{
					if (item != null && !item.IsAir)
					{
						slots++;
						stored.Add(item.type);
					}
				}
			}

			// Every weapon that eats ammo must find its ammo somewhere in the armory.
			var ammoKinds = new HashSet<int>();
			foreach (int type in stored)
			{
				Item sample = ContentSamples.ItemsByType[type];
				if (sample.ammo != AmmoID.None)
					ammoKinds.Add(sample.ammo);
			}

			var starving = new List<string>();
			foreach (int type in stored)
			{
				Item sample = ContentSamples.ItemsByType[type];
				if (sample.useAmmo != AmmoID.None && !ammoKinds.Contains(sample.useAmmo))
					starving.Add(sample.Name);
			}

			// And the ammo chest must be the neighbour of the weapon chest it belongs to.
			var byPosition = Main.chest.Where(c => c != null && area.Contains(c.x, c.y))
				.OrderBy(c => c.y).ThenBy(c => c.x).ToList();
			int strayAmmoChests = 0;
			for (int i = 0; i < byPosition.Count; i++)
			{
				if (!byPosition[i].name.StartsWith("Mun "))
					continue;

				string owner = byPosition[i].name.Substring(4);
				string previous = i > 0 ? byPosition[i - 1].name : "";

				// A split ammo chest legitimately follows its own first part.
				if (previous.StartsWith("Mun ") && previous[..Math.Min(10, previous.Length)] == byPosition[i].name[..Math.Min(10, byPosition[i].name.Length)])
					continue;

				if (i == 0 || !previous.StartsWith(owner[..Math.Min(6, owner.Length)]))
				{
					strayAmmoChests++;
					Log($"{label}strayAmmo: {byPosition[i].name} depois de {previous}");
				}
			}

			Log($"{label}ammo: ammoChests={byPosition.Count(c => c.name.StartsWith("Mun "))} semMunicao={starving.Count} "
				+ $"[{string.Join(", ", starving.Take(8))}] longeDaArma={strayAmmoChests}");

			var missing = expected.Where(t => !stored.Contains(t)).Take(10)
				.Select(t => ContentSamples.ItemsByType[t].Name).ToList();

			Log($"{label}check: categories={catalog.Count} listedItems={listed} distinct={expected.Count} chests={chests} named={named} "
				+ $"filledSlots={slots} missing={expected.Count - stored.Intersect(expected).Count()} [{string.Join(", ", missing)}] "
				+ $"unresolved={WarArtsCatalog.Unresolved.Count} [{string.Join(", ", WarArtsCatalog.Unresolved)}]");
		}

		/// <summary>
		/// Logs the catalog per category with samples, then checks the built chests: every chest named,
		/// filled, and holding a single category; plus the training dummy entities.
		/// </summary>
		private void ReportArmory(int x, int floorY)
		{
			var catalog = ArmoryCatalog.Build(false);
			var categoryOf = new Dictionary<int, ArmoryCategory>();
			foreach ((ArmoryCategory category, List<int> items) in catalog)
			{
				foreach (int type in items)
					categoryOf[type] = category;

				string samples = string.Join(", ", items.Take(4).Select(t => ContentSamples.ItemsByType[t].Name));
				Log($"armorycatalog: {category}={items.Count} [{samples}]");
			}

			Rectangle area = Structures.GetFootprint(StructureKind.Armory, x, floorY, 0);
			int chests = 0, named = 0, slots = 0, mixed = 0;
			foreach (Chest chest in Main.chest)
			{
				if (chest == null || !area.Contains(chest.x, chest.y))
					continue;

				chests++;
				if (!string.IsNullOrEmpty(chest.name))
					named++;

				var kinds = new HashSet<ArmoryCategory>();
				foreach (Item item in chest.item)
				{
					if (item == null || item.IsAir)
						continue;

					slots++;
					if (categoryOf.TryGetValue(item.type, out ArmoryCategory category))
						kinds.Add(category);
				}

				if (kinds.Count > 1)
					mixed++;
			}

			int dummies = TileEntity.ByPosition.Count(p => area.Contains(p.Key.X, p.Key.Y) && p.Value.GetType().Name.Contains("Dummy"));
			Log($"armorycheck: chests={chests} named={named} filledSlots={slots} mixedChests={mixed} dummyEntities={dummies}");
		}

		private void ReportShimmer(int x, int floorY)
		{
			Rectangle area = Structures.GetFootprint(StructureKind.ShimmerCave, x, floorY, 0);
			int shimmer = 0, bridge = 0, aetherium = 0;
			ushort shell = BuildUtils.TileFromItem(ItemID.ShimmerBlock);
			for (int cx = area.X; cx < area.Right; cx++)
			{
				for (int cy = area.Y; cy < area.Bottom; cy++)
				{
					Tile tile = Main.tile[cx, cy];
					if (tile.LiquidAmount > 0 && tile.LiquidType == LiquidID.Shimmer)
						shimmer++;

					if (tile.HasTile && tile.TileType == shell)
						aetherium++;
				}

				if (Main.tile[cx, floorY].HasTile && Main.tile[cx, floorY].TileType == TileID.Platforms)
					bridge++;
			}

			Log($"shimmercheck: shimmerTiles={shimmer} bridgeTiles={bridge} aetheriumTiles={aetherium}");
		}

		/// <summary>A column is flat when its surface is grass, the space above is fully empty and nothing below is hollow.</summary>
		private void ReportFlatland(int cursorX, int surface)
		{
			Rectangle area = FlatlandBuilder.GetFootprint(cursorX, surface);
			int columns = 0, flat = 0, blockedAbove = 0, hollowBelow = 0;

			for (int x = area.X; x < area.X + area.Width; x++)
			{
				columns++;
				bool ok = Main.tile[x, surface].HasTile && Main.tile[x, surface].TileType == TileID.Grass;

				for (int y = area.Y; y < surface; y++)
				{
					Tile tile = Main.tile[x, y];
					if (tile.HasTile || tile.WallType != WallID.None || tile.LiquidAmount > 0)
					{
						blockedAbove++;
						ok = false;
						break;
					}
				}

				// Natural caves deeper down are left alone; only the row right under the surface must be solid.
				if (!Main.tile[x, surface + 1].HasTile)
				{
					hollowBelow++;
					ok = false;
				}

				if (ok)
					flat++;
			}

			Log($"flatcheck: columns={columns} flat={flat} blockedAbove={blockedAbove} hollowBelow={hollowBelow}");
		}

		private void ReportArena(int cursorX, int floorY)
		{
			Rectangle area = ArenaBuilder.GetFootprint(cursorX, floorY);
			ushort campfire = BuildUtils.TileFromItem(ItemID.Campfire);
			int campfireTiles = 0, honey = 0;
			var stations = new HashSet<string>();
			int[] stationItems = {
				ItemID.Sunflower, ItemID.CrystalBall, ItemID.AmmoBox, ItemID.BewitchingTable,
				ItemID.SharpeningStation, ItemID.WarTable, ItemID.SliceOfCake, ItemID.CatBast, ItemID.GardenGnome
			};

			for (int x = area.X; x < area.Right; x++)
			{
				for (int y = area.Y; y < area.Bottom; y++)
				{
					Tile tile = Main.tile[x, y];
					if (tile.LiquidAmount > 0 && tile.LiquidType == LiquidID.Honey)
						honey++;

					if (!tile.HasTile)
						continue;

					if (tile.TileType == campfire)
						campfireTiles++;

					foreach (int item in stationItems)
					{
						if (tile.TileType == BuildUtils.TileFromItem(item))
							stations.Add(ContentSamples.ItemsByType[item].Name);
					}
				}
			}

			Log($"arenacheck: campfires={campfireTiles / 6} honeyTiles={honey} stations={stations.Count}");
		}

		/// <summary>Every Magic Storage entity in the area must resolve a Storage Heart.</summary>
		private void ReportMagicStorage(int centerX, int floorY)
		{
			int entities = 0, linked = 0, stations = -1;
			foreach (var pair in TileEntity.ByPosition)
			{
				if (pair.Key.X < centerX - 70 || pair.Key.X > centerX + 70 || pair.Key.Y < floorY - 80 || pair.Key.Y > floorY + 2)
					continue;

				if (pair.Value is not ModTileEntity modEntity || modEntity.Mod.Name != MagicStorageBridge.ModName)
					continue;

				entities++;
				if (modEntity.GetType().GetMethod("GetHeart", Type.EmptyTypes)?.Invoke(modEntity, null) != null)
					linked++;

				if (modEntity.GetType().GetField("stations")?.GetValue(modEntity) is System.Collections.ICollection list)
					stations = list.Count;
			}

			Log($"magicstorage: entities={entities} linkedToHeart={linked} craftingStations={stations}");
		}

		private void Log(string text) => Mod.Logger.Info("SELFTEST " + text);
	}
}
