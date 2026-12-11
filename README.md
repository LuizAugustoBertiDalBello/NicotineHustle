# Nicotine Hustle

A mod for **Probably Stolen** (game version 0.46D). Up to version 1.5.1 it was called *Tobacco Expansion*.

Grow tobacco and corn in your Hydroponic Systems, cure and ferment the leaves, and make hand-rolled cigarettes, Cuban cigarettes, corn husk cigarettes and cigars to sell or smoke. Extract nicotine with the game's chemistry machines and turn it into disposable pods and refills for a luxury, refillable pod device. Corn also gives ears to feed your animals and kernels to pop into popcorn. Seeds, papers and tools come from the game's own sellers, and scavengers turn up used pods.

**[Get it on the Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3848788388)** or download the zip from [Releases](https://github.com/LuizAugustoBertiDalBello/NicotineHustle/releases).

![Nicotine Hustle](workshop/preview.png)

## What the mod adds

### Tobacco
| Item | Value | How it works |
|---|---|---|
| Tobacco Seed (`tbx_tobacco_seed`) | 30 | Goes in the Hydroponic System. Grows in about 4 nights, drinks a lot of water (*Thirsty* trait) and gives 1–2 seeds back (*Fertile* trait). |
| Green Tobacco Leaf (`tbx_tobacco_leaf`) | 9 | A harvest gives 8 leaves (fewer from a weak plant, more with quality modules). Cures by itself after **2 nights** in the shop. |
| Cured Tobacco Leaf (same item, marked as cured) | 16 | New name, sprite and value. Used for papers, corn husks and the cigar mold. |
| Fermented Tobacco Leaf (same item, marked as fermented) | 24 | Dark tobacco. Made in the **AgeWell**: 3 aging days with the machine powered (1 per night; *Quality* modules add +1 per 125%, the same rule as wine). Or in a **Humidor**, with no power, in 5 nights. Both count toward the same fermentation, so a leaf can start in one and finish in the other. |

Leaves are a **Chemical Supply** (1.7.1), like the game's Dream Cap, so the chemists buy them (the Lower Level Chemist, the Shady Buyer, Ashish), not the material buyers. Unlike Dream Cap they are not contraband. Leaves from older saves switch over when they load.

### The AgeWell (the wine aging machine)
Leaves and cigars fit on the AgeWell's shelf. On a night when the machine has power:
- green leaves cure at once (**1 night instead of 2**);
- cured leaves ferment (they gain the machine's aging days until they reach 3);
- cigars age faster (the machine's days on top of the normal day).

If there is wine inside, the tobacco shares its power cycle; with only tobacco, it uses one cycle. Fermented leaves use nothing. Without power nothing happens (green leaves still cure by themselves in 2 nights). On the shelf, leaves show as bundles and cigars as stacked ends. The tooltip of a leaf or cigar on the shelf shows how many days a night this AgeWell gives.

It also works with **More Device Upgrades**, whose upgraded AgeWell (Cellar Conversion, Dual-Effect Yeast, more rows) accepts tobacco again; its extra *Quality* and Dual-Effect Yeast speed tobacco up like wine.

### The Humidor (1.7.0)
| Item | Value | How it works |
|---|---|---|
| Humidor (`tbx_humidor`) | 150 | A lacquered box that ages tobacco with **no power**, apart from the AgeWell. A 6 × 4 grid: 12 leaves or 8 cigars. Every night, cured leaves inside get one night toward fermenting (**5 nights**), and cigars gain one extra day of age (like an AgeWell without modules). Green leaves just cure by themselves, as anywhere. Sold by the Retired Farmer and the Hydroponic Farmer. |

The idea came from a player's comment on the Workshop page.

### Cigarettes
| Item | Value | How it works |
|---|---|---|
| Rolling Papers (`tbx_rolling_papers`) | 20 | A booklet of 8 papers. Drag a cured leaf onto it (or select the booklet and click the leaf). |
| Hand-Rolled Cigarettes (`tbx_hand_rolled_cigarettes`) | 35 | Papers + cured leaf. Nicotine 2. |
| Cuban Cigarettes (`tbx_cuban_cigarettes`) | 55 | Papers + **fermented** leaf. Dark, filterless tobacco, nicotine 3. |
| Corn Seed (`tbx_corn_seed`) | 20 | Goes in the Hydroponic System. Grows in about 3 nights, tough (*Hardy* and *Bountiful* traits). A harvest gives about 3 ears, 3 bundles of husks and 1–2 seeds. |
| Dried Corn Husks (`tbx_corn_husks`) | 12 | A bundle of 4 husks. Drag a cured or fermented leaf onto it (or select the bundle and click the leaf). |
| Corn Husk Cigarettes (`tbx_husk_cigarettes`) | 45 | Husk + leaf. Nicotine 3. |

Cigarettes are `SUBSTANCE` items: the customers who buy substances (the same ones who buy the game's packs) buy them. You can smoke them from the item menu (*Consume*), but, as in the base game, only with the *Nicotine Addiction* perk. Smoking clears withdrawal for more nights the higher the nicotine (the game's Hemingway pack has 3).

### Corn and popcorn
| Item | Value | How it works |
|---|---|---|
| Ear of Corn (`tbx_corn_ear`) | 8 | Food with 180 kcal: animals eat it from their cage or the *Livestock Feed Dispenser*, and food customers buy it. **Activate** in its menu shells it. |
| Corn Kernels (`tbx_corn_kernels`) | 7 | Animal food too (160 kcal). Drag the kernels onto an empty bottle: the *Empty Beer Bottle* or a water bottle with no water left (*Micro*, *Small*, *Standard*, *Large* or *Spring Water*). |
| Bottle of Corn Kernels (`tbx_kernel_bottle`) | 12 | Put it in the container slot of a **Heating Plate** and turn the plate on: in about 20 s (low) or 7 s (high) the kernels pop and it becomes a bottle of popcorn, right there in the slot. Left on overnight, it's ready in the morning. Uses no power, like the game's plate. |
| Bottle of Popcorn (`tbx_popcorn_bottle`) | 26 | A snack (`TREAT` + `FOOD`, 300 kcal) to sell as it is, or **Activate** it to pour a box of popcorn and get the same bottle back. |
| Popcorn (`tbx_popcorn`) | 22 | The box that comes out of the bottle. `TREAT` + `FOOD`, 300 kcal. |

### Cigars
| Item | Value | How it works |
|---|---|---|
| Cigar Mold (`tbx_cigar_mold`) | 120 | Works like the game's wine bottle: opens a window with room for 3 cured leaves and a **Roll Cigar** button. Put the leaves in (or drag them onto the closed mold) and press the button: the 3 leaves become a cigar, which appears inside the mold. The mold's tooltip shows how many leaves it holds. |
| Hand-Rolled Cigar (`tbx_cigar`) | 110 | Any 3 leaves (at least one not fermented). Nicotine 4. Ages: **+3 value per day**. |
| Cuban Cigar (`tbx_cuban_cigar`) | 190 | 3 **fermented** leaves. Nicotine 5. Ages: **+5 value per day**. |

Cigars are `SUBSTANCE` and `LUXURY_ITEM`, so luxury buyers want them too. Aging is the game's wine system (`AgableHelper`): every cigar the player owns gains 1 day per night, and a powered AgeWell adds more. The tooltip shows *Age: N Days*.

### Counterfeiting
| Item | Value | How it works |
|---|---|---|
| Printed Hemingway Box (`tbx_counterfeit_box`) | 6 | An empty fake box. Drag a bundle of hand-rolled or Cuban cigarettes onto it (or select the box and click the bundle): the two become a *Pack of Hemingway Cigarettes (Counterfeit)*, the game's own counterfeit pack (the same one some sellers bring). It shows as counterfeit, is worth 50 and has a fake's visual flaws; since it doesn't pass as genuine, there's no risk of getting caught. |
| 3D Printer Chip (`tbx_printer_chip_box`) | 250 | A normal chip for the game's 3D Printer: prints 4 fake boxes per filament, in one night. |

### Nicotine pods (1.7.0)
Nicotine comes from your own tobacco, with the game's chemistry machines and the same steps as its coffee-to-caffeine chain:

1. **Blender**: tobacco leaves are blendable. Each leaf gives Tobacco Mush (green 0.9 mL, cured 1.5 mL, fermented 1.9 mL) plus some water, plant matter and dirt.
2. **Heating Plate**: with **alcohol** in the container, between **50 and 78 °C** (alcohol boils off above 78), the mush turns into **Nicotine** (60%) and plant matter. For the full yield the container needs about 0.75 mL of alcohol per mL of mush; with less, the yield drops. Hot water (80 °C or more) works too, but yields only 15%.
3. **Clean it**: filter the plant matter and dirt out (Kotton Fabric, Water Filter) and dry it in the **Evaporator**. Nicotine is fine-grained like caffeine and does not evaporate.
4. **Chem Finisher**: two new recipes, *Disposable Nicotine Pod* (1.5 mL, dry) and *Nicotine Refill* (3 mL, dry). As with the game's pills, the product gets a purity grade from what went in.

| Item | Value | How it works |
|---|---|---|
| Disposable Nicotine Pod (`tbx_nicotine_pod`) | 50 | 3 uses, then it's gone. The value follows the uses left and the purity grade: about 70 near-pharma, 92 pharma-grade, 117 lab pure. |
| Nicotine Refill (`tbx_nicotine_refill`) | 60 | Drag it onto an empty Luxury Pod Device (or select it and click the device): the device gets 6 uses of the refill's purity. |
| Luxury Pod Device (`tbx_pod_device`) | 140 empty | The refillable one, a luxury item. Durability 100, one point per use; at 0 it stops working. **Repair** it with *Electronic Parts (Common)*: drag them onto it, or select them and click it (+50 durability each). A **Screwdriver** takes it apart like a printed gun: 1 Electronic Parts and 2 filaments back, whatever its state (a charge left inside is lost). Value: 140 plus 15 per use left, times the purity grade, minus up to half for wear. Full and new: 230 (street standard) to 351 (lab pure). |
| 3D Printer Chip (Luxury Pod Device) (`tbx_printer_chip_pod_device`) | 300 | A normal chip for the game's 3D Printer: prints 1 empty device from 3 filaments and 2 *Electronic Parts (Common)* in 4 nights. |

Pods, refills and the device are `SUBSTANCE` items (the device is also `LUXURY_ITEM`). Using a pod or the device (*Consume*) needs the *Nicotine Addiction* perk, like every nicotine item in the game. Purity works like the game's narcotics: street standard keeps withdrawal away as long as a Hemingway pack, better grades longer (up to twice as long at lab pure), worse grades shorter, and below 30% it does nothing.

**Scavenging**: about 7% of finds at the Dumping Grounds are pods, in every state: disposable pods with 1–3 uses left, refills, and worn devices (8–90 durability, empty about half the time), mostly of low purity. Scavengers who come to the shop sell them too. A worn device bought cheap, repaired and refilled sells as a luxury again.

### Where to buy
Nothing is bought over the phone: the game's own sellers bring the mod's items along with their stock.

| Seller | When they show up | What they bring from the mod |
|---|---|---|
| **Retired Farmer** | Once a week (Farmer start, or the contact unlocked in the base game's Wild Network, Hydroponic) | Always: 2 tobacco seeds, 1 corn seed and 2 rolling papers. Sometimes (35%) a Humidor. While you own no Cigar Mold, half his visits (50%) bring one |
| **Hydroponic Farmer** | Only through the base game's Seller Referral Service, as one of the four sellers it sends | Chances: tobacco seeds (60%) and corn seeds (40%), papers (50%), corn husks (35%), 2–3 green leaves (35%), 2–3 ears of corn (35%), cigar mold (15%), humidor (25%) |
| **Farmer** from events, and the nutrifruit crate farmer | Random | Chances: green leaves, corn husks, ears of corn, tobacco seed |
| **Shady Farmer** | Chemist path, twice a week | Chances: fermented leaves (50%), cured leaves (30%), cigar mold (20%) |
| **Retired Gunsmith** | Once a week (Gunsmith start, or the contact unlocked) | Always: the 3D Printer chip for fake Hemingway boxes |
| **Lower Level Chemist** | Random seller | Chances: 1–2 disposable pods (60%, one more from day 20), a refill (30%), the device chip (20%), a new empty device (8%) |
| **Lower Level Chemist** (barter) | Random | 2 pods in the bundle he trades for food (35%) |
| **Upper Level Pharmacist** | Random seller; all his goods are stolen | Chances: a new, full Luxury Pod Device of near-pharma or pharma grade (30%), 1–2 premium refills (30%), stolen like the rest |
| **Retired Chemist** | Once a week (Chemist start, or the contact unlocked) | Only when his counter has room after his own stock: 2 pods, a refill (50%), the device chip (50%) |
| **Scavengers** (the general one and the suppliers) | Random | Chances: used pods, refills and devices in random states. The general Scavenger also brings a second-hand Cigar Mold (20%) |

The Retired Farmer's and Retired Gunsmith's counters are already full of base-game stock, so the mod's items go in first (5 cells for the farmer, up to 13 with a Humidor and a Cigar Mold, and 1 cell for the gunsmith) and are never thrown away for lack of room. The Retired Chemist's counter is full of machines; there the base game's stock comes first and the pods only show when there is room left. Seeds also come back from harvests (1–2 per plant).

Up to 1.3.0 the items came from Wild Network contacts; those were removed in 1.4.0. Saves that bought those contacts still work: the game ignores entries no mod defines.

## Install
- **Steam Workshop:** [subscribe](https://steamcommunity.com/sharedfiles/filedetails/?id=3848788388), then in the game open **Mods** → select *Nicotine Hustle* under INACTIVE → **Activate** → restart the game.
- **By hand:** download `NicotineHustle-<version>.zip` from [Releases](https://github.com/LuizAugustoBertiDalBello/NicotineHustle/releases) and extract it into `<game>\Mods` (you get `Mods\NicotineHustle`), then activate it the same way.

**Uninstalling:** before removing the mod for good, sell or use up its items. A save loaded without the mod gets placeholders instead, and saving then deletes them. If you turn the mod off only for a moment, don't save in that session. Nicotine and tobacco mush left in containers disappear without the mod. A Chem Finisher set to a pod recipe is safe: the mod saves that choice apart from the game's own, so without the mod the finisher just has no recipe selected.

**What it changes:** adds items, two crops, two liquids, two Chem Finisher recipes and a share of the Dumping Grounds loot (nothing is removed); a dozen of the game's sellers also bring the mod's goods; it extends the AgeWell and the Heating Plate, adds a heat reaction to the game's chemistry, lets Electronic Parts repair and the Screwdriver take apart the pod device, and draws the new crops in the Hydroponic System (Harmony patches, no capabilities). Mods that replace those machines, the chemistry heat reactions or those sellers' stock may not combine with it. More Device Upgrades, which replaces the AgeWell's shelf rule, is handled (see How it works); if another AgeWell mod still keeps tobacco out, the Humidor does the same job on its own.

## Quick test
1. Create an empty `dev.txt` next to `Probably Stolen.exe`. It turns on the game's own dev tools (F9 = panel, F8 = console).
2. In a save, press **F9** → **Spawn** tab (everything arrives on the back counter, already yours):
   - *Tobacco: starter kit*: 3 seeds + 2 papers
   - *Tobacco: 4 cured leaves*: to try the papers right away
   - *Tobacco: cure all leaves now*: skips the 2 curing nights
   - *Tobacco: counterfeit kit*: chip, 2 filaments, 2 fake boxes and 2 bundles of cigarettes
   - *Tobacco: cigar & corn kit*: mold, 3 cured leaves, 3 fermented, 1 papers, 3 corn seeds, 1 bundle of husks, 3 ears and 1 empty water bottle (for popcorn)
   - *Tobacco: ferment all cured leaves now*: ferments every cured leaf at once
   - *Tobacco: nicotine lab kit*: 4 cured and 2 fermented leaves, an empty 100 ml cylinder, 45 ml of alcohol and 10 ml of dry nicotine (to try the Chem Finisher right away)
   - *Tobacco: pod kit*: 2 pods, 2 refills, an empty Luxury Pod Device, its chip and the materials for one print
   - *Tobacco: scavenged pods*: 3 used pods, a used device and a used refill, from the same builders scavengers use
   - *Tobacco: humidor kit*: a Humidor, 4 cured leaves and a cigar
3. Delete `dev.txt` when you're done.

Log: `%USERPROFILE%\AppData\LocalLow\Questing Goose Studio\Probably Stolen\Player.log`. Look for `[Nicotine Hustle]` and `[ModLoader]`.

## Build
Needs the .NET SDK 6 or newer. In the project folder:

```
dotnet build -c Release
```

The project compiles against the game's DLLs and copies the finished mod to `<game>\Mods\NicotineHustle`. The default game path is `D:\SteamLibrary\steamapps\common\Probably Stolen`. If yours is different:

```
dotnet build -c Release -p:GamePath="E:\Games\Probably Stolen"
```

Close the game before building (it locks the DLL while it runs). To redraw the sprites and previews: `python art/make_sprites.py` (needs Pillow).

## Publishing to the Steam Workshop
The game has no uploader, and its mod scanner refuses mods that publish to the Workshop, so `tools/WorkshopUploader` is a small standalone uploader. It talks to the Steam app that is already open and signed in, through the game's own `steam_api64.dll`, so it never handles a password.

1. Build it: `dotnet build -c Release tools/WorkshopUploader` (output: `tools/WorkshopUploader/bin/NicotineHustleWorkshopUploader.exe`, .NET Framework 4.7.2, which ships with Windows 10 and 11).
2. Make a folder next to the game's `Mods` folder (for example `<game>\Nicotine Hustle Workshop`) with:
   - `NicotineHustleWorkshopUploader.exe` and its `.exe.config`
   - `steam_api64.dll`, copied from `<game>\Probably Stolen_Data\Plugins\x86_64`
   - everything in `workshop/`: `workshop.cfg`, `description.txt`, `description_ru.txt`, `description_ptbr.txt`, `changenote.txt`, `preview.png`, `READ ME.txt`
3. Run the exe with Steam open. The first run creates the item (private), saves its id in `published_id.txt` and uploads `..\Mods\NicotineHustle`. Later runs upload updates to the same item. Translated Workshop pages come from `title.<language>` and `description_file.<language>` in `workshop.cfg` (Steam API language codes, such as `russian` and `brazilian`); each one is sent as its own small update. See `workshop/READ ME.txt`.

## Project layout

```
manifest.xml                  ID, DLL and capabilities (none)
preview.png                   picture in the game's Mods screen (640x360)
NicotineHustle.csproj         the project (builds NicotineHustle.dll)
src/TobaccoMod.cs             entry point (IMod): registers everything in OnEnable
src/TobaccoIds.cs             every item, sprite and tag id
src/TobaccoPlant.cs           the tobacco plant (PlantRegistry) and its harvest
src/CornPlant.cs              the corn plant and its harvest
src/TobaccoItems.cs           factories for the 22 items (ModItemDirectory)
src/TobaccoCuring.cs          leaf stages: green, cured, fermented
src/TobaccoAgeWell.cs         curing, fermenting and aging inside the AgeWell
src/TobaccoHumidor.cs         the Humidor: fermenting and aging with no power
src/TobaccoRolling.cs         papers and corn husks used on a leaf
src/TobaccoCigars.cs          cigar mold (window with the button) and cigar aging
src/TobaccoPopcorn.cs         shelling, filling the bottle, popcorn on the Heating Plate
src/TobaccoCounterfeit.cs     3D Printer chip and fake Hemingway packing
src/TobaccoExtraction.cs      the two liquids, blendable leaves, the heat extraction
src/TobaccoPods.cs            pods, refills, the Luxury Pod Device, its chip, Chem Finisher recipes
src/TobaccoScavenging.cs      pods in the dumping-ground loot tables
src/TobaccoSellers.cs         what each game seller brings from the mod
src/TobaccoTooltips.cs        extra tooltip lines
src/TobaccoAssets.cs          access to the sprites loaded from Textures/Items
src/TobaccoDebug.cs           F9 panel buttons
src/Patches/AgeWellPatch.cs   hooks the AgeWell up to the mod
src/Patches/AgeWellShelfPatch.cs  puts the tobacco rule back on an AgeWell shelf when another mod replaced it
src/Patches/HydroponicPlantSpritePatch.cs   shows tobacco and corn growing in the Hydroponic System
src/Patches/SellerStockPatch.cs   hooks the game's sellers up to TobaccoSellers
src/Patches/HeatingPlatePatch.cs  hooks the Heating Plate up to TobaccoPopcorn
src/Patches/LegacySavePatch.cs    points items from saves made before the rename at the new mod ID
src/Patches/ExtractionPatch.cs    runs the nicotine extraction with the game's heat reactions
src/Patches/FinisherSavePatch.cs  keeps a pod recipe choice out of the game's own tag while saving
src/Patches/ElectronicPartsPatch.cs  lets Electronic Parts repair the Luxury Pod Device
src/Patches/ScrewdriverPatch.cs      lets the Screwdriver take the Luxury Pod Device apart
Textures/Items/*.png          sprites (16 px grid)
Localization/*.csv            text: English, Spanish, Russian, and Brazilian Portuguese (ptBR.csv: the game
                              lists the locale but has no Portuguese yet, so it waits for that)
art/make_sprites.py           draws the sprites and both previews
workshop/                     Workshop page (description, change note, preview, uploader settings)
tools/WorkshopUploader/       the Steam Workshop uploader
```

## How it works
What the official mod system offers (read from the 0.46D `Assembly-CSharp.dll`):

- **Loader**: loads the DLLs listed in the manifest, runs Harmony's `PatchAll` by itself (id `mod.<ID>`) and calls `Init` and `OnEnable` at the main menu, before loading `Textures/` and `Localization/`. You don't create the Harmony instance.
- **Plants** are just data: `PlantRegistry.Add(new PlantDefinition(...))`. The machine, the Plant Analyser and genetics read everything from there.
- **Items**: `ModHook.OnModItemDirectoryInit` → `directory.Add(id, factory)`. The factory also runs when the game loads a save (then it restores the saved tags, name, sprite and value). That's why the cured and fermented leaves are the same item with tags.
- **Sprites**: `Textures/Items/*.png` become `GameItem.SetSpriteAndShapeFromMod(modId, name)`. The inventory shape comes from the alpha at the center of each 16 px cell; "empty" pixels use alpha 3 (like the game's atlases) so the item fills its whole rectangle (a cigar takes 3×1).
- **Plants in the Hydroponic System**: the machine draws the plant by looking up `"<harvest id>_p"` in the fixed atlas `Items/items_hydroponic_plant`. A postfix on `RenderHandler.LoadFromAtlasRaw` returns our PNG when that lookup comes back empty.
- **Natural curing and aging**: `onCycleEndSlotItemFunc` runs for every item the player owns at the end of each night.
- **AgeWell**: a postfix on `MachineWineRack.AgeWell()` (the machine's factory, which also runs when a save loads) wraps three delegates of the new machine: the shelf filter (`mayInventoryAddItemFunc`), the nightly cycle (`onCycleEndSlotItemFunc`) and the shelf sprites (`getItemSpriteModifierForItemFunc`). The game's code runs first; the mod only adds the tobacco part. Days per night come from `MachineWineRack.GetAgingDays`, the same math as wine (1, plus 1 per 125% *Quality*). Other mods can replace the shelf filter later: More Device Upgrades installs its own when it builds the machine, on load and every night. A grid only reads that filter in `GameGridInventory.MayHaveValidInventorySlot`, so a postfix there checks a refused leaf or cigar against an AgeWell shelf: if the filter is no longer one the mod built, the mod chains its rule onto the current one (keeping the other mod's additions) and runs the check again. The panels are looked up again each night, in case one was rebuilt.
- **Humidor**: built like the Cigar Mold (`MachineHelper.CreateMachineryWindow` with one grid), with its own nightly callback. Fermentation counts in points shared with the AgeWell (an AgeWell day 5, a humidor night 3, 15 to ferment), so old saves keep their AgeWell days as they were.
- **Cigars** use the game's `AgableHelper` (the same as wine): an age tag and value per day. The age lines in the tooltip are the game's own.
- **Cigar mold**: a container like the game's wine bottle, built from the same pieces (`MachineHelper.CreateMachineryWindow`, a grid and a `MachineryButton`). The save keeps whatever is inside any item window, so leaves in the mold survive saving with no extra code.
- **Corn and popcorn**: the ear and the kernels are food (`FoodItemHelper.InitFoodItem`): just by having calories, animals eat them (in the cage or from the feed dispenser) and food customers buy them. Shelling and pouring use the item's "Activate" (`onActivateSlotItemFunc`). Filling the bottle is a "use on" from the kernels' side: the game's water bottles only have pouring rules when they are the item being used, so dropping kernels on them works without a patch. The original bottle is kept in a string tag and comes back when the popcorn is poured. Popcorn uses a postfix on `MachineHeatingPlate.HeatingPlate()`: the plate's slot also accepts the kernel bottle, and the plate's per-second tick (which the game also runs 360 times at night) pops it while the plate is on. Careful when saving progress: `GetTagReadonly` reads the validated copy of the tags, so `ModifyTag(..., skipValidate: true)` is never read back (that was the 1.5.0 bug).
- **Papers, husks and box** follow the game's "use on" pattern (`maySelect/canSelect/mayThisTarget/canThisTarget/onItemTarget`), like water rations. **Equip** in the menu keeps the item in hand after each use. Dragging works too: the game treats dropping an item on another as "the dragged item is used on the one below", so the box, papers, husks and mold also have the target-side checks (`mayItemTargetThis/canItemTargetThis/onItemTargetThis`), like the game's wine bottles.
- **Counterfeiting**: 3D Printer chips are just data (`PRINTER_CHIP_TAG`, required material and target item), so the mod's chip runs on the game's printer without a patch. Packing calls `PreBuiltItemHelper.CounterfeitCigarette()`, the game's function that creates the already-identified counterfeit Hemingway (name with "(Counterfeit)", value 50, visual flaws).
- **Sellers**: each seller is created by a game function (`StoreClientListSpec.CreateRetiredFarmer` and so on) and puts its stock on the counter in the final action of its greeting dialogue (`PlayerStore.AddDirectSellingItemToTable`). A postfix on each function wraps that final action to add the mod's items, before or after the game's stock.
- **Nicotine pods**: liquids are plain data. The game keeps them in `Liquid.Liquids` / `Liquid.LiquidDict`, and every machine, scanner and tooltip loops over that list, so the mod adds Tobacco Mush and Nicotine there (when the item directory is built, before any factory runs) and they work everywhere. Amounts live in item tags named `CURRENT_PART_<ID>`. Leaves get `BLENDABLE_TAG` and their content by curing stage, and again after loading (a save brings back only the tags it had). The extraction is a prefix on `ChemicalHelper.HandleTemperatureReaction`, which the game runs every second for each liquid container (and 360 times a night); the game then refreshes the container itself. Chem Finisher recipes are entries of the static `ChemFinisherRecipe.chemFinisherRecipes`; the finisher builds the product with `DirectoryMaster.Item(recipe id)` and grades it, so pods and refills are ordinary chemical products (`ChemicalProductHelper`). The device uses the game's durability (`DurabilityHelper`) and keeps its charge and purity in tags. Its chip is a normal 3D Printer chip with two required materials. Repairs use the game's Electronic Parts, whose own "use on" check (`ModuleHelper.CanElectronicPartTarget`) can veto any target: a postfix adds the worn device to what it accepts, and the device's own target handler does the repair (the parts' vanilla actions each check their own machine and skip it). The Screwdriver works the same way: a postfix on its factory (`ToolDirectory.CreateScrewdriver`, which also builds screwdrivers loaded from a save) chains a check for the device into its target delegates, which the game ORs, and the device's handler takes it apart. Two postfixes on `TooltipUseHelper` give it the game's red *Disassemble* hover line, as for guns.
- **Scavenged pods**: the game's `ItemSpawner.Spawn` first looks an id up in `PreBuiltItemHelper.preBuiltItems` (that's how its own `portable_water_purifier_used` works). The mod adds `tbx_nicotine_pod_used`, `tbx_pod_device_used` and `tbx_nicotine_refill_used` there, puts them in its own loot table and gives that table a share of the `dumpingGroundTG` and `dumpingGroundFreshTG` groups with the `ModHelper` loot calls. The saved items keep their normal ids.
- **Chem Finisher and saves**: the finisher's per-second update reads its selected recipe without a null check, and that update loop has no error handling, so a save holding a recipe the game can't find would break every item's update. A prefix and finalizer on `PlayerStore.SaveGame` move a pod recipe choice into a tag of the mod's own while the save is written, and `ModHook.OnGameLoadedLate` puts it back.
- **No capabilities**: the game's scanner only asks permission for files, network, reflection and the like. Harmony patches on game code don't need any.
- **Mod ID**: `nicotine_hustle` is final: players' activation and approval are keyed by it. Up to 1.5.1 the ID was `tobacco_expansion`. Saves store items by their `tbx_` ids, which never changed, but each saved item also names the mod its sprite and its "source mod" tooltip line come from. A patch on `SaveManager.DecodeNodes` (`src/Patches/LegacySavePatch.cs`) points the mod's items at the new ID while a save from before 1.6.0 loads. The sprite has to be fixed in the save data before the items are rebuilt: once the game has drawn an item with the "?" sprite, it doesn't redraw it by itself.

## Ideas for next versions
- Cedar cigar boxes to sell cigars in bulk, with aging happening inside.
- Flavored popcorn (butter, caramel) and a popcorn cart machine.
- Better fake boxes with quality modules on the printer (fewer visual flaws).
- Rope tobacco: fermented leaves twisted into a roll, sold by the piece.
- A "Tobacconist" starting scenario (`ModHelper.AddStartingScenario`).
- A nicotine trait for the DNA Manipulator.

## License
[MIT](LICENSE). Probably Stolen and its assets belong to Questing Goose Studio; this repository contains none of the game's files.
