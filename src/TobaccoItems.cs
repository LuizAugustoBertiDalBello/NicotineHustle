using System;

namespace NicotineHustle
{
    /// <summary>
    /// Item factories. The game calls these through DirectoryMaster.Item(id) whenever it
    /// needs a fresh item, including when it rebuilds items from a save file (it then
    /// restores the saved tags, name, sprite and value on top), so every delegate set
    /// here also comes back after loading.
    /// </summary>
    internal static class TobaccoItems
    {
        public const int SeedValue = 30;
        public const int GreenLeafValue = 9;
        public const int CuredLeafValue = 16;
        public const int FermentedLeafValue = 24;
        public const int PapersValue = 20;
        public const int PapersUses = 8;
        public const int CigarettesValue = 35;
        public const int CigarettesNicotine = 2;
        public const int CounterfeitBoxValue = 6;
        public const int BoxPrinterChipValue = 250;
        // 1.3.0
        public const int CubanCigarettesValue = 55;
        public const int CubanCigarettesNicotine = 3;
        public const int CornSeedValue = 20;
        public const int HusksValue = 12;
        public const int HusksUses = 4;
        public const int HuskCigarettesValue = 45;
        public const int HuskCigarettesNicotine = 3;
        public const int CigarValue = 110;
        public const int CigarNicotine = 4;
        public const int CigarValuePerAgingDay = 3;      // the game's wine uses 3
        public const int CubanCigarValue = 190;
        public const int CubanCigarNicotine = 5;
        public const int CubanCigarValuePerAgingDay = 5;
        public const int CigarMoldValue = 120;
        // 1.5.0 (vanilla reference: nutrifruit is worth 12 with 240 kcal, the cat bar 15 with 210)
        public const int CornEarValue = 8;
        public const int CornEarCalories = 180;
        public const int PopcornValue = 22;
        public const int PopcornCalories = 300;
        // 1.5.1
        public const int CornKernelsValue = 7;
        public const int CornKernelsCalories = 160;
        public const int KernelBottleValue = 12;
        public const int PopcornBottleValue = 26;

        public static void Register(ModItemDirectory directory)
        {
            Add(directory, TobaccoIds.Seed, CreateSeed);
            Add(directory, TobaccoIds.Leaf, CreateLeaf);
            Add(directory, TobaccoIds.Papers, CreatePapers);
            Add(directory, TobaccoIds.Cigarettes, CreateCigarettes);
            Add(directory, TobaccoIds.CounterfeitBox, CreateCounterfeitBox);
            Add(directory, TobaccoIds.BoxPrinterChip, CreateBoxPrinterChip);
            Add(directory, TobaccoIds.CubanCigarettes, CreateCubanCigarettes);
            Add(directory, TobaccoIds.CornSeed, CreateCornSeed);
            Add(directory, TobaccoIds.CornHusks, CreateCornHusks);
            Add(directory, TobaccoIds.HuskCigarettes, CreateHuskCigarettes);
            Add(directory, TobaccoIds.Cigar, CreateCigar);
            Add(directory, TobaccoIds.CubanCigar, CreateCubanCigar);
            Add(directory, TobaccoIds.CigarMold, CreateCigarMold);
            Add(directory, TobaccoIds.CornEar, CreateCornEar);
            Add(directory, TobaccoIds.Popcorn, CreatePopcorn);
            Add(directory, TobaccoIds.CornKernels, CreateCornKernels);
            Add(directory, TobaccoIds.KernelBottle, CreateKernelBottle);
            Add(directory, TobaccoIds.PopcornBottle, CreatePopcornBottle);
        }

        private static void Add(ModItemDirectory directory, string id, Func<GameItem> factory)
        {
            directory.Add(id, () => WithLegacySpriteFix(factory()));
        }

        /// <summary>
        /// Saves made before 1.6.0, when the mod was called Tobacco Expansion, store each item's
        /// sprite under the old mod ID, and loading a save puts the stored sprite back after the
        /// factory runs. Once the save has loaded, point those items at this mod's sprites again.
        /// Added after the factory so nothing inside it can replace the handler.
        /// </summary>
        private static GameItem WithLegacySpriteFix(GameItem item)
        {
            item.onLoaded = (Action<GameItem>)Delegate.Combine(item.onLoaded, (Action<GameItem>)FixLegacySprite);
            return item;
        }

        private static void FixLegacySprite(GameItem item)
        {
            if (item.useSpriteFromMod && item.spriteAtlasPath == TobaccoMod.LegacyModId && TobaccoMod.ModId != TobaccoMod.LegacyModId)
            {
                item.SetSprite(TobaccoMod.ModId, item.spritePath);
            }
        }

        private static GameItem NewItem(string id, string sprite)
        {
            GameItem item = ItemDirectory.CreateEmptyItem(id);
            item.SetSpriteAndShapeFromMod(TobaccoMod.ModId, sprite);
            ModHelper.SetSource(item, TobaccoMod.ModId, TobaccoMod.ModName);
            return item;
        }

        // ------------------------------------------------------------- tobacco --

        private static GameItem CreateSeed()
        {
            GameItem item = NewItem(TobaccoIds.Seed, TobaccoIds.SpriteSeed);
            item.name = TobaccoMod.L("item_tobacco_seed_name");
            item.shortDescription = TobaccoMod.L("item_tobacco_seed_desc");
            // Same order as the vanilla seeds: stamps the plant's stats, genetics and
            // progress tags; the "SEED" type is what the hydroponic seed slot accepts.
            HydroponicHelper.InitSeedItem(item, TobaccoIds.Seed);
            item.SetGameItemType("SEED");
            item.unitValue = SeedValue;
            return item;
        }

        private static GameItem CreateLeaf()
        {
            GameItem item = NewItem(TobaccoIds.Leaf, TobaccoIds.SpriteLeafGreen);
            item.name = TobaccoMod.L("item_tobacco_leaf_name");
            item.shortDescription = TobaccoMod.L("item_tobacco_leaf_desc");
            item.SetGameItemType("MATERIAL");
            item.EnableTag(TobaccoIds.TagLeaf);
            item.unitValue = GreenLeafValue;
            AudioHelper.InitLeafy(item);
            // Runs for every owned item at the end of each night.
            item.onCycleEndSlotItemFunc = (GameItem self, GameInventory _, SlotMarker __) => TobaccoCuring.OnNight(self);
            return item;
        }

        // ----------------------------------------------------------- cigarettes --

        private static GameItem CreatePapers()
        {
            GameItem item = NewItem(TobaccoIds.Papers, TobaccoIds.SpritePapers);
            item.name = TobaccoMod.L("item_rolling_papers_name");
            item.shortDescription = TobaccoMod.L("item_rolling_papers_desc");
            item.flavorText = TobaccoMod.L("item_rolling_papers_flavor");
            item.SetGameItemType("HOUSEHOLD_GOOD");
            TobaccoRolling.SetUsesLeft(item, PapersUses);
            AudioHelper.InitPaperSheet(item);
            TobaccoRolling.Setup(item);
            return item;
        }

        private static GameItem CreateCigarettes()
        {
            GameItem item = NewItem(TobaccoIds.Cigarettes, TobaccoIds.SpriteCigarettes);
            item.name = TobaccoMod.L("item_hand_rolled_cigarettes_name");
            item.shortDescription = TobaccoMod.L("item_hand_rolled_cigarettes_desc");
            item.flavorText = TobaccoMod.L("item_hand_rolled_cigarettes_flavor");
            InitSmokable(item, CigarettesValue, CigarettesNicotine);
            AudioHelper.InitPaperSheet(item);
            return item;
        }

        private static GameItem CreateCubanCigarettes()
        {
            GameItem item = NewItem(TobaccoIds.CubanCigarettes, TobaccoIds.SpriteCubanCigarettes);
            item.name = TobaccoMod.L("item_cuban_cigarettes_name");
            item.shortDescription = TobaccoMod.L("item_cuban_cigarettes_desc");
            item.flavorText = TobaccoMod.L("item_cuban_cigarettes_flavor");
            InitSmokable(item, CubanCigarettesValue, CubanCigarettesNicotine);
            AudioHelper.InitPaperSheet(item);
            return item;
        }

        /// <summary>
        /// Customers who buy "SUBSTANCE" (like the vanilla cigarette packs) want these. Same
        /// as the vanilla packs: smokable from the item menu ("Consume"), which the game only
        /// allows for characters with the Nicotine Addiction perk.
        /// </summary>
        private static void InitSmokable(GameItem item, int value, int nicotine)
        {
            item.SetGameItemType("SUBSTANCE");
            item.unitValue = value;
            ConsumableHelper.InitNicotine(item, nicotine);
        }

        // ---------------------------------------------- corn / husk cigarettes --

        private static GameItem CreateCornSeed()
        {
            GameItem item = NewItem(TobaccoIds.CornSeed, TobaccoIds.SpriteCornSeed);
            item.name = TobaccoMod.L("item_corn_seed_name");
            item.shortDescription = TobaccoMod.L("item_corn_seed_desc");
            HydroponicHelper.InitSeedItem(item, TobaccoIds.CornSeed);
            item.SetGameItemType("SEED");
            item.unitValue = CornSeedValue;
            return item;
        }

        private static GameItem CreateCornHusks()
        {
            GameItem item = NewItem(TobaccoIds.CornHusks, TobaccoIds.SpriteCornHusks);
            item.name = TobaccoMod.L("item_corn_husks_name");
            item.shortDescription = TobaccoMod.L("item_corn_husks_desc");
            item.flavorText = TobaccoMod.L("item_corn_husks_flavor");
            item.SetGameItemType("MATERIAL");
            TobaccoRolling.SetUsesLeft(item, HusksUses);
            AudioHelper.InitLeafy(item);
            TobaccoRolling.Setup(item);
            return item;
        }

        private static GameItem CreateHuskCigarettes()
        {
            GameItem item = NewItem(TobaccoIds.HuskCigarettes, TobaccoIds.SpriteHuskCigarettes);
            item.name = TobaccoMod.L("item_husk_cigarettes_name");
            item.shortDescription = TobaccoMod.L("item_husk_cigarettes_desc");
            item.flavorText = TobaccoMod.L("item_husk_cigarettes_flavor");
            InitSmokable(item, HuskCigarettesValue, HuskCigarettesNicotine);
            AudioHelper.InitLeafy(item);
            return item;
        }

        /// <summary>
        /// Food with calories. That alone makes animals eat it (from their cage or a feed
        /// dispenser) and food buyers want it. "Activate" shells it into Corn Kernels.
        /// </summary>
        private static GameItem CreateCornEar()
        {
            GameItem item = NewItem(TobaccoIds.CornEar, TobaccoIds.SpriteCornEar);
            item.name = TobaccoMod.L("item_corn_ear_name");
            item.shortDescription = TobaccoMod.L("item_corn_ear_desc");
            item.flavorText = TobaccoMod.L("item_corn_ear_flavor");
            item.SetGameItemType("FOOD");
            item.unitValue = CornEarValue;
            FoodItemHelper.InitFoodItem(item, CornEarCalories, isCanned: false);
            AudioHelper.InitProduce(item);
            TobaccoPopcorn.SetupEar(item);
            return item;
        }

        /// <summary>Food too (animals eat it); dragged onto an empty bottle for popcorn.</summary>
        private static GameItem CreateCornKernels()
        {
            GameItem item = NewItem(TobaccoIds.CornKernels, TobaccoIds.SpriteCornKernels);
            item.name = TobaccoMod.L("item_corn_kernels_name");
            item.shortDescription = TobaccoMod.L("item_corn_kernels_desc");
            item.flavorText = TobaccoMod.L("item_corn_kernels_flavor");
            item.SetGameItemType("FOOD");
            item.unitValue = CornKernelsValue;
            FoodItemHelper.InitFoodItem(item, CornKernelsCalories, isCanned: false);
            AudioHelper.InitProduce(item);
            TobaccoPopcorn.SetupKernels(item);
            return item;
        }

        /// <summary>Goes on a Heating Plate to pop. Not food: the kernels are still raw.</summary>
        private static GameItem CreateKernelBottle()
        {
            GameItem item = NewItem(TobaccoIds.KernelBottle, TobaccoIds.SpriteKernelBottle);
            item.name = TobaccoMod.L("item_kernel_bottle_name");
            item.shortDescription = TobaccoMod.L("item_kernel_bottle_desc");
            item.flavorText = TobaccoMod.L("item_kernel_bottle_flavor");
            item.SetGameItemType("MATERIAL");
            item.unitValue = KernelBottleValue;
            AudioHelper.InitPlasticBottle(item);
            return item;
        }

        /// <summary>The popped bottle: a snack as it is, or poured into a box (Activate).</summary>
        private static GameItem CreatePopcornBottle()
        {
            GameItem item = NewItem(TobaccoIds.PopcornBottle, TobaccoIds.SpritePopcornBottle);
            item.name = TobaccoMod.L("item_popcorn_bottle_name");
            item.shortDescription = TobaccoMod.L("item_popcorn_bottle_desc");
            item.flavorText = TobaccoMod.L("item_popcorn_bottle_flavor");
            item.SetGameItemType("TREAT");
            item.SetGameItemType("FOOD");
            item.unitValue = PopcornBottleValue;
            FoodItemHelper.InitFoodItem(item, PopcornCalories, isCanned: false);
            AudioHelper.InitPlasticBottle(item);
            TobaccoPopcorn.SetupPopcornBottle(item);
            return item;
        }

        /// <summary>A box of popcorn (poured from a bottle), typed like the game's cat bar (TREAT + FOOD).</summary>
        private static GameItem CreatePopcorn()
        {
            GameItem item = NewItem(TobaccoIds.Popcorn, TobaccoIds.SpritePopcorn);
            item.name = TobaccoMod.L("item_popcorn_name");
            item.shortDescription = TobaccoMod.L("item_popcorn_desc");
            item.flavorText = TobaccoMod.L("item_popcorn_flavor");
            item.SetGameItemType("TREAT");
            item.SetGameItemType("FOOD");
            item.unitValue = PopcornValue;
            FoodItemHelper.InitFoodItem(item, PopcornCalories, isCanned: false);
            AudioHelper.InitCartonBox(item);
            return item;
        }

        // --------------------------------------------------------------- cigars --

        private static GameItem CreateCigar()
        {
            GameItem item = NewItem(TobaccoIds.Cigar, TobaccoIds.SpriteCigar);
            item.name = TobaccoMod.L("item_cigar_name");
            item.shortDescription = TobaccoMod.L("item_cigar_desc");
            item.flavorText = TobaccoMod.L("item_cigar_flavor");
            InitSmokable(item, CigarValue, CigarNicotine);
            item.SetGameItemType("LUXURY_ITEM");
            TobaccoCigars.SetupCigar(item, CigarValuePerAgingDay);
            AudioHelper.InitLeafy(item);
            return item;
        }

        private static GameItem CreateCubanCigar()
        {
            GameItem item = NewItem(TobaccoIds.CubanCigar, TobaccoIds.SpriteCubanCigar);
            item.name = TobaccoMod.L("item_cuban_cigar_name");
            item.shortDescription = TobaccoMod.L("item_cuban_cigar_desc");
            item.flavorText = TobaccoMod.L("item_cuban_cigar_flavor");
            InitSmokable(item, CubanCigarValue, CubanCigarNicotine);
            item.SetGameItemType("LUXURY_ITEM");
            TobaccoCigars.SetupCigar(item, CubanCigarValuePerAgingDay);
            AudioHelper.InitLeafy(item);
            return item;
        }

        private static GameItem CreateCigarMold()
        {
            GameItem item = NewItem(TobaccoIds.CigarMold, TobaccoIds.SpriteCigarMold);
            item.name = TobaccoMod.L("item_cigar_mold_name");
            item.shortDescription = TobaccoMod.L("item_cigar_mold_desc", TobaccoCigars.LeavesPerCigar);
            // A container (its window holds the leaves), so dragging leaves onto it puts them inside.
            item.flavorText = TobaccoMod.L("item_cigar_mold_flavor");
            item.SetGameItemType("TOOL");
            item.unitValue = CigarMoldValue;
            AudioHelper.InitBook(item);
            TobaccoCigars.SetupMold(item);
            return item;
        }

        // -------------------------------------------------------- counterfeits --

        private static GameItem CreateCounterfeitBox()
        {
            GameItem item = NewItem(TobaccoIds.CounterfeitBox, TobaccoIds.SpriteCounterfeitBox);
            item.name = TobaccoMod.L("item_counterfeit_box_name");
            item.shortDescription = TobaccoMod.L("item_counterfeit_box_desc");
            item.flavorText = TobaccoMod.L("item_counterfeit_box_flavor");
            item.SetGameItemType("MATERIAL");
            item.unitValue = CounterfeitBoxValue;
            AudioHelper.InitCartonBox(item);
            TobaccoCounterfeit.SetupBox(item);
            return item;
        }

        private static GameItem CreateBoxPrinterChip()
        {
            // Uses the game's own chip picture so it looks like every other 3D Printer chip.
            GameItem item = ItemDirectory.CreateEmptyItem(TobaccoIds.BoxPrinterChip).SetSpriteAndShape("Items/items_tool", "printer_chip2");
            ModHelper.SetSource(item, TobaccoMod.ModId, TobaccoMod.ModName);
            item.name = TobaccoMod.L("item_box_chip_name", TobaccoCounterfeit.BoxesPerPrint);
            item.shortDescription = TobaccoMod.L("item_box_chip_desc");
            item.unitValue = BoxPrinterChipValue;
            TobaccoCounterfeit.SetupPrinterChip(item);
            AudioHelper.InitSmallModule(item);
            return item;
        }
    }
}
