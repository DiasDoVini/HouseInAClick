**English** | [Português (Brasil)](README.pt-BR.md)

# House In A Click

A tModLoader (1.4.4) mod with instant-build items. You hold the blueprint,
click a point in the world and the structure appears there.

## Table of contents

- [Prerequisites](#prerequisites)
- [Installation](#installation)
- [Blueprint Crate](#blueprint-crate) and [The items](#the-items)
- [How it works](#how-it-works)
- [Configuration](#configuration)
- [Language](#language)
- [Multiplayer](#multiplayer)
- [Repository structure](#repository-structure)
- [Development](#development)

## Prerequisites

- Terraria with [tModLoader](https://github.com/tModLoader/tModLoader) 1.4.4.
- Optional: the Magic Storage mod, needed only for the Blueprint: Magic Workshop.
- To build: .NET SDK 8 (`net8.0`) and tModLoader installed (the project imports its `tMLMod.targets`).

## Installation

Build the mod (see [Development](#development)): `dotnet build` generates
`HouseInAClick.tmod` in tModLoader's `Mods` folder, and the mod shows up in *Workshop > Manage Mods*.
It is marked `side = Both`, so it applies to client and server.

## Blueprint Crate

Made with **1 dirt block**, anywhere. Right-click to open: you get one of each
blueprint in the mod (the Magic Workshop one only if Magic Storage is active). All blueprints
also have their own recipe.

## The items

| Blueprint | What it builds | Where to click |
| --- | --- | --- |
| Cozy House | Livable marble house | Anywhere |
| Biome House | Livable house in a theme of 15 biomes | Anywhere |
| Complete Workshop | 35 crafting stations, each with a chest | Free ground |
| Magic Workshop | 35 stations + Magic Storage network | Free ground |
| Flatland | Huge strip of flattened terrain | At the desired ground height |
| Boss Arena | Platforms and all ambient buffs | Free ground |
| Underground Mansion | 12 NPC rooms on 3 floors | Underground |
| Space Station | Floating livable module with solar panels | Sky |
| Wall of Flesh Bridge | 600-tile battle tunnel | Underworld |
| Oasis | Lake, palm trees, pier | Desert |
| Shimmer Cave | Aetherium dome with a shimmer lake | Underground |
| Sword Shrine | Cave with the true enchanted sword | Underground |
| Test Armory | Chests with all weapons and tools, by category | Free ground |
| Farms | AFK mobs, herbs, statues, crystals or mushrooms | Free ground |

### Blueprint: Test Armory (`ArmoryBlueprint`)

**Right-click switches between three armories** (everything in the game, Arts of War and the theme plan).

#### Mode 1: everything in the game

Granite building with **chests containing all the weapons, tools and ammunition in the game**,
separated by category. Each chest carries the **category name** (shown on mouse hover) and
each category uses a **different chest type**. The ground floor is a range with **target dummies**
to test damage right away.

Classification comes from the item's own properties, not from a fixed list: pickaxe,
axe, hammer and fishing power; ammunition used; grappling hook projectile; and damage type. With the
test numbers, in a world without other mods:

| Category | Items | Category | Items |
| --- | --- | --- | --- |
| Melee | 146 | Throwables | 24 |
| Magic | 75 | Axes | 28 |
| Ammunition | 60 | Hammers | 23 |
| Pickaxes and drills | 44 | Yoyos | 21 |
| Bows | 40 | Minions | 21 |
| Hooks | 27 | Spears | 20 |
| Firearms | 24 | Sentries | 17 |
| Long range | 21 | Fishing rods | 11 |
| Whips | 9 | Hamaxes | 9 |
| Launchers | 7 | | |

Total: **627 items in 25 chests**, with ammunition already at full stock. In the configuration you can
**include items from other mods** (off by default, because with large mods this becomes
hundreds of chests).

#### Mode 2: Arts of War

Chests in the categories of the coverage document of the Arts of War mod (Dynamics Improvements),
in the same order as the text, with a prefix in the chest name:

- **G** — the 23 classes of generic arts, filled by the same condition the art uses
  (spear list, use style, yoyo, projectile `aiStyle` for flail and boomerang, ammunition,
  pickaxe/axe/hammer power, channeling, and so on);
- **X** — the 6 lists of exclusive arts, item by item;
- **F** — the 4 coverage gaps: slow bullet, channeled magic, magic with `noUseGraphic` and sentries;
- **S** — the 10 lists of suggested exclusives;
- **Emblems** — War Emblem and Debug Medallion, searched across all loaded mods.

**Ammunition next to the weapon.** After each weapon chest comes an `Ammo ...` chest with what those
weapons consume: sand for the sand gun, stars for the star cannon, darts, gel,
nails, stakes, solution, bullets, arrows, rockets, and bait for the fishing rods. The code reads the
ammunition of each weapon from the chest, so nothing is written by hand. If a weapon/ammunition pair doesn't fit at the end
of the row, both move down together to the next floor. Common ammunition appears repeated next to
each group that uses it, on purpose. Coins (the Coin Gun's ammunition) come with 100 of each, not with the full
stack.

With Dynamics Improvements active: **1023 items in 59 chests, 54 categories**, no item from the
document missing, no unresolved name and no weapon without its ammunition.

Named items are resolved by **internal name**, which doesn't change with the game's language (and the
internal name is rarely the displayed name: Kaleidoscope is `RainbowWhip`, Eventide is
`FairyQueenRangedItem`, Blade Staff is `Smolstar`). If a name doesn't resolve, the chat message
says which ones, instead of disappearing silently.

#### Mode 3: theme plan

One chest per **material family**, in the order of the theme plan: pre-hardmode (woods, cacti,
copper/tin, iron/lead, silver/tungsten, gold/platinum, gem staves, meteorite, crystal,
demonite, crimtane, hellstone, jungle, bee, bone/dungeon, ice, desert, sky, orb/heart),
hardmode and souls (cobalt/palladium, mithril/orichalcum, adamantite/titanium, hallowed, chlorophyte,
souls of light/night/might, spectre, mimics, the four lunar fragments), events and bosses
(goblin, pirate, pumpkin moon, frost moon, martian, Old One's Army, solar eclipse, blood
moon, pre-hardmode bosses, Plantera, Golem, Fishron, Empress, Moon Lord), the families without
their own list (marine, shroomite, beetle), all yoyos, and the **7 tool families** from
section 7 plus the fishing rods.

With the same ammunition-next-to-the-weapon rule. Verified: **96 categories, 97 chests**, no item
from the plan missing, no unresolved name and no weapon without ammunition.

### Blueprint: Farms (`FarmBlueprint`)

A single item, **right-click switches which farm** will be built:

| Farm | What it has |
| --- | --- |
| Mobs (AFK) | Spawn platforms, shallow lava that kills but doesn't burn the loot, water candles and a safe cabin with a chair |
| Herbs | All 7 herbs planted, each in its own pot, which makes them grow in any biome |
| Statues | Slime, heart and star statues wired to 1-second timers |
| Crystals | Rows of pearlstone for crystals (they only spawn in the Hallow) |
| Mushrooms | Mushroom grass over mud, enough to form the biome and attract truffle worms |

On the statue farm, the timers start off: right-click them to begin.

### Blueprint: Biome House (`BiomeHouseBlueprint`)

By default it detects the biome you are in and uses its furniture set: block, wall,
door, table, chair, work bench, bed, biome torches and chandelier. **Right-click** switches between
automatic and a fixed theme; the choice is saved on the item and shown in the tooltip.

| Theme | Set | Torch |
| --- | --- | --- |
| Forest | Living wood | Torch |
| Snow | Boreal wood | Ice torch |
| Desert | Sandstone | Desert torch |
| Jungle | Rich mahogany | Jungle torch |
| Ocean | Coral, palm wall | Coral torch |
| Mushroom | Glowing mushroom | Mushroom torch |
| Corruption | Ebonwood | Corrupt torch |
| Crimson | Shadewood | Crimson torch |
| Hallow | Pearlwood | Hallowed torch |
| Underworld | Obsidian | Demon torch |
| Sky | Skyware, sunplate | Torch |
| Granite | Granite | Torch |
| Marble | Marble | Torch |
| Dungeon | Blue dungeon | Bone torch |
| Aether | Crystal, aetherium brick | Aether torch |

All 15 themes pass the NPC housing check.

### Blueprint: Underground Mansion (`MansionBlueprint`)

Floors of Dynasty-style rooms, mirrored around a **central hall** whose intermediate
floors are platforms for going up and down. Each room has a table, chair,
work bench, bed and chandelier, and is an **independent NPC home**, with doors connecting neighboring
rooms and the hall. A **rope shaft** climbs from the roof to the surface. Default: 3 floors
with 2 rooms on each side, that is, 12 rooms (configurable).

### Blueprint: Space Station (`SpaceStationBlueprint`)

Livable meteorite central module with a strip of glass windows, doors on both sides and Martian
walkways extending from them; arms with **sapphire gemspark solar panels** that
glow, an antenna with a light at the tip and an engine with ruby gemspark thrusters. Nothing needs
ground, so it floats wherever you click; it looks best in the space layer.

### Blueprint: Wall of Flesh Bridge (`HellBridgeBlueprint`)

600-tile tunnel (configurable up to 2000) with an **asphalt floor**, **obsidian ceiling** and
**closed sides** so lava doesn't get in, a second strip of platforms at half
height for dodging, and campfires, heart lanterns and stars in a bottle along the whole
length. The **shadow chests** of the Underworld's ruined houses are **preserved**: the bridge
goes around them.

### Blueprint: Oasis (`OasisBlueprint`)

The clicked line becomes sand over hardened sand (which doesn't fall), with a **bowl-shaped
lake**, six **palm trees** grown by the game's own routine, a palm wood pier over the
water and a campfire on the shore.

### Blueprint: Shimmer Cave (`ShimmerCaveBlueprint`)

Dome with an **aetherium** shell and wall, a **shimmer lake** in the center between two stone
edges, a **crystal platform bridge** along the edges to cross without falling, aether torches
and campfires, hanging shimmerflies and a rope shaft up to the surface. Shimmer
transforms items and makes the player fall through the floor, as in the game.

### Blueprint: Sword Shrine (`SwordShrineBlueprint`)

Reproduces the game's original generator: grass-outlined cave, flower wall, flowering vines
on the ceiling, water in the lower half and a grass mound in the center with the **true
enchanted sword** in the stone (tile 187, style 17 — 186 style 15 is the fake). It is the same
tile the generator uses for the true sword. Rope shaft up to the surface.

### Blueprint: Cozy House (`HouseBlueprint`)

Builds an enclosed **marble** house (marble block and wall), with a **door on both
sides**, two torches, a chandelier and marble furniture: table, chair, work bench and bed. The
default interior is 16x8 (128 tiles), well above the 60 the game requires, so the room
**passes the NPC housing check** — the mod runs this check after building and
warns in chat if for some reason it fails.

Recipe: 200 Wood + 50 Stone + 10 Torch, at the Work Bench.

### Blueprint: Complete Workshop (`WorkshopBlueprint`)

Builds a multi-floor shed with **35 crafting and processing stations**, each
with a **wooden chest next to it**. It includes everything from the work bench and furnace to the Ancient
Manipulator, the Autohammer, the Lihzahrd Furnace and the Extractinator, plus the sink (water source
for recipes) and a bottle on the table.

The structure is **Martian conduit plating** (block and wall), with a Martian door at each
end of the ground floor and a shaft of Martian platforms on the left connecting the floors. With the default
width (60 tiles per floor) the building comes out with 5 floors.

Blocks, walls, doors and platforms are resolved from the corresponding **item**
(`ContentSamples`), not from fixed IDs — so the right style is always used and the wall is
always the crafted version, which is the one that counts as housing.

Recipe: 1 Blueprint: Cozy House + 300 Wood + 30 Iron/Lead Bars + 10 Chests,
at the Anvil.

### Blueprint: Magic Workshop (`MagicWorkshopBlueprint`) — requires Magic Storage

It only exists when the [Magic Storage](https://steamcommunity.com/sharedfiles/filedetails/?id=2563309347)
mod is active; without it, the item is not loaded and the rest of the mod works normally.

It is the same Martian workshop with the 35 stations, but **without chests**. In their place, the ground floor
receives a complete Magic Storage network, assembled as a continuous strip of adjacent
components, which therefore are born connected without needing connectors:

- Storage Heart, Storage Access, Crafting Access, Decrafting Access and Environment Access;
- Storage Units in the chosen tier (default: 20 Hellstone units), in a second
  stacked row if they don't fit in the first;
- the **Crafting Access comes already loaded** with the stations in item form (34 stations, all
  except the chair, plus the bottle for alchemy). In Magic Storage, stations placed in the
  world don't count for the Crafting Access, only those in its slots.

Each component is placed as a player would place it: the mod runs the tile's own
post-placement hook, which creates the tile entity and links it to the network. The integration does not reference
Magic Storage's assembly — it finds the content by name and uses reflection only to call `TryDepositStation`.

Recipe: 1 Blueprint: Complete Workshop + 1 Storage Heart + 1 Crafting Access, at the Anvil.

### Blueprint: Flatland (`FlatlandBlueprint`)

The clicked line becomes a **grass surface** 200 tiles wide (configurable up to
600). Everything above it, 40 tiles by default, is removed: blocks, trees, background walls and
liquids. Below, each hole is **filled with dirt** until solid ground is found (up to 25
tiles), so valleys and cave mouths disappear. Clicking a bit above the ground raises the level
of the whole terrain.

Removed blocks **don't become items**: in an area this size, that would exceed the limit of
loose items in the world.

Recipe: 100 Dirt + 10 Bombs + 1 Grass Seeds, at the Work Bench.

### Blueprint: Boss Arena (`ArenaBlueprint`)

Open field of 200 tiles with an **asphalt floor** (speed bonus) and **5 layers of
wooden platform** every 10 tiles (width, layers and spacing configurable). All the game's
fixed buff sources are spread across it:

- **campfires** on the floor and on all layers, every 30 tiles (Cozy Fire);
- **heart lanterns** (Heart Lamp) and **stars in a bottle** (mana
  regeneration) hanging beneath all the layers;
- **honey pool** in the center of the floor (Honey);
- on the floor, next to the pool: sunflower (on a small patch of grass, which is where it grows),
  crystal ball, ammo box, bewitching table, sharpening station, war table,
  slice of cake, Bast statue and garden gnome.

Recipe: 200 Wood Platforms + 5 Campfires + 2 Heart Lanterns + 1 Honey
Bucket, at the Anvil.

## How it works

- While the blueprint is in hand, a translucent rectangle in the blueprint's color shows exactly
  the area that will be occupied.
- The clicked tile becomes the structure's **floor**, at its center: the build grows upward
  from the cursor.
- The area is cleared before building. In the house and workshops, removed blocks drop as
  items by default (can be turned off in the configuration); in large builds they vanish.
- Chests, dressers, demon altars and Magic Storage parts are **never destroyed**:
  - flatland, arena and Underworld bridge build **around** them and warn how many
    tiles were preserved;
  - the other builds **refuse** and ask for another place, because a chest in the middle would break
    the room or the cave.
- Mansion, shimmer cave and shrine, made for underground, open a **rope shaft**
  up to the surface.

## Configuration

In the mods menu, under *Settings*:

| Option | Default | What it does |
| --- | --- | --- |
| House interior width/height | 16 x 8 | Room size |
| Width of each workshop floor | 60 | Wider = lower building |
| Chest next to each work bench | on | Turn off for stations only |
| Magic Storage unit tier | Hellstone | Basic to Terra |
| Magic Storage unit count | 20 | Limited to two rows on the ground floor |
| Flatland width / free height / fill | 200 / 40 / 25 | Size of the flattened area |
| Arena width / layers / spacing | 200 / 5 / 10 | Arena size |
| Mansion floors / rooms per side | 3 / 2 | Mansion size |
| Underworld bridge width | 600 | Tunnel length |
| Armory chests per floor | 20 | Building width |
| Include items from other mods in the armory | off | With large mods it becomes hundreds of chests |
| Drop removed blocks | on | Turn off to erase terrain without it becoming items |
| Maximum distance (multiplayer) | 200 | Limit between player and build point |

## Language

English (`en-US`) is the default. Portuguese (`pt-BR`) is included: switch it in Terraria under
*Settings > Language* and the item names, tooltips, build messages, chest names and config labels follow.
All texts, including the ones the code shows in game, live in `Localization/*.hjson` (read through
`Common/Loc.cs`); to add a language, copy `en-US_Mods.HouseInAClick.hjson` and translate the values.

## Multiplayer

The client only sends a request; **the server does the building**, validating the distance and
syncing the tiles back. This way chests and framing stay consistent for everyone.

## Repository structure

| Path | Contents |
| --- | --- |
| `HouseInAClick.cs` | Mod class; receives the build request packet (`BuildRequest`) |
| `Content/Items/` | The blueprint items (code and `.png` icon), the `BlueprintItem` base and the `BlueprintCrate` |
| `Common/` | Builders for each structure (`*Builder.cs`), armory catalogs, themes, utilities, configuration, Magic Storage bridge, area preview and self-test |
| `Localization/` | Texts in `en-US` (default) and `pt-BR` (`.hjson`) |
| `build.txt` | Mod metadata (author, version, name, side) |
| `description.txt` | Mod description |

## Development

`HouseInAClick.csproj` targets `net8.0` and imports tModLoader's `tMLMod.targets` from the
default Steam path (`C:\Program Files (x86)\Steam\steamapps\common\tModLoader`). If your
tModLoader is somewhere else, adjust this path in the `.csproj`. To develop, leave the
project folder at `Documents\My Games\Terraria\tModLoader\ModSources\HouseInAClick` (or create a
junction to it).

```bash
dotnet build
```

This builds and packages the `.tmod` straight into the `Mods` folder.

### Headless self-test

`Common/BuildSelfTest.cs` builds all the structures during worldgen, each in a
coherent place (sky, surface, underground, underworld), and logs what was actually placed:
valid homes, Magic Storage network connected to the Heart, lava inside the tunnel, the true
sword and tiles left without framing. The magic workshop is only included if Magic Storage
is loaded. It only runs with the environment variable
`HIAC_SELFTEST=1`:

```bash
cd "/c/Program Files (x86)/Steam/steamapps/common/tModLoader" && HIAC_SELFTEST=1 ./dotnet/dotnet.exe tModLoader.dll -server -nosteam -noupnp -autocreate 1 -worldname Teste -world /tmp/Teste.wld -players 1 -port 7790
```

Then look for `SELFTEST` in `tModLoader-Logs/server.log`.
