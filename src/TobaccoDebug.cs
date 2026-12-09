namespace NicotineHustle
{
    /// <summary>
    /// Buttons in the game's F9 developer panel ("Spawn" tab) to test the mod quickly.
    /// The panel only opens when a file named dev.txt sits next to "Probably Stolen.exe".
    /// Everything spawned here arrives on the back counter, owned by the player.
    /// </summary>
    internal static class TobaccoDebug
    {
        public static void Register()
        {
            string modId = TobaccoMod.ModId;
            ModHelper.AddDebugFunction(modId, ModHelper.DEBUG_CATEGORY_SPAWN, "Tobacco: starter kit", GiveStarterKit);
            ModHelper.AddDebugFunction(modId, ModHelper.DEBUG_CATEGORY_SPAWN, "Tobacco: 4 cured leaves", GiveCuredLeaves);
            ModHelper.AddDebugFunction(modId, ModHelper.DEBUG_CATEGORY_SPAWN, "Tobacco: cure all leaves now", CureAllLeaves);
            ModHelper.AddDebugFunction(modId, ModHelper.DEBUG_CATEGORY_SPAWN, "Tobacco: counterfeit kit", GiveCounterfeitKit);
            ModHelper.AddDebugFunction(modId, ModHelper.DEBUG_CATEGORY_SPAWN, "Tobacco: cigar & corn kit", GiveCigarAndCornKit);
            ModHelper.AddDebugFunction(modId, ModHelper.DEBUG_CATEGORY_SPAWN, "Tobacco: ferment all cured leaves now", FermentAllLeaves);
            // 1.7.0
            ModHelper.AddDebugFunction(modId, ModHelper.DEBUG_CATEGORY_SPAWN, "Tobacco: nicotine lab kit", GiveLabKit);
            ModHelper.AddDebugFunction(modId, ModHelper.DEBUG_CATEGORY_SPAWN, "Tobacco: pod kit", GivePodKit);
            ModHelper.AddDebugFunction(modId, ModHelper.DEBUG_CATEGORY_SPAWN, "Tobacco: scavenged pods", GiveScavengedPods);
            ModHelper.AddDebugFunction(modId, ModHelper.DEBUG_CATEGORY_SPAWN, "Tobacco: humidor kit", GiveHumidorKit);
        }

        /// <summary>A Humidor, 4 cured leaves to ferment in it and a cigar to age.</summary>
        private static void GiveHumidorKit()
        {
            Deliver(TobaccoIds.Humidor, 1);
            GiveLeaves(4, fermented: false);
            Deliver(TobaccoIds.Cigar, 1);
        }

        /// <summary>
        /// 4 cured and 2 fermented leaves, an empty 100 ml cylinder for the Blender, a 50 ml
        /// cylinder of alcohol for the extraction, and a 25 ml cylinder holding 10 ml of dry
        /// nicotine to try the Chem Finisher recipes straight away.
        /// </summary>
        private static void GiveLabKit()
        {
            GiveLeaves(4, fermented: false);
            GiveLeaves(2, fermented: true);
            Deliver("100ml_cylinder", 1);
            Deliver(Filled("50ml_cylinder", "alcohol", 45000));
            Deliver(Filled("25ml_cylinder", TobaccoIds.LiquidNicotine, 10000));
        }

        /// <summary>2 pods, 2 refills, an empty Luxury Pod Device, its chip and one print's materials.</summary>
        private static void GivePodKit()
        {
            Deliver(TobaccoIds.Pod, 2);
            Deliver(TobaccoIds.Refill, 2);
            Deliver(TobaccoIds.PodDevice, 1);
            Deliver(TobaccoIds.PodDeviceChip, 1);
            Deliver(TobaccoIds.Filament, TobaccoPods.ChipFilament);
            Deliver(TobaccoIds.ElectronicParts, TobaccoPods.ChipElectronics);
        }

        /// <summary>What scavengers bring, through the same builders: 3 pods, a device, a refill.</summary>
        private static void GiveScavengedPods()
        {
            for (int i = 0; i < 3; i++)
            {
                Deliver(ItemSpawner.Spawn(TobaccoIds.UsedPod));
            }
            Deliver(ItemSpawner.Spawn(TobaccoIds.UsedPodDevice));
            Deliver(ItemSpawner.Spawn(TobaccoIds.UsedRefill));
        }

        private static GameItem Filled(string containerId, string liquidId, int microlitres)
        {
            GameItem container = DirectoryMaster.Item(containerId);
            if (container != null)
            {
                WaterHelper.AddLiquid(container, liquidId, microlitres);
                WaterFeatureHelper.UpdateWaterFeature(container, isExpose: true);
                SpriteHelper.UpdateWaterContainerSprite(container);
            }
            return container;
        }

        /// <summary>3 tobacco seeds and 2 booklets of rolling papers.</summary>
        private static void GiveStarterKit()
        {
            Deliver(TobaccoIds.Seed, 3);
            Deliver(TobaccoIds.Papers, 2);
        }

        /// <summary>The fake-box printer chip, 2 filament, 2 empty boxes and 2 cigarette bundles.</summary>
        private static void GiveCounterfeitKit()
        {
            Deliver(TobaccoIds.BoxPrinterChip, 1);
            Deliver(TobaccoIds.Filament, 2);
            Deliver(TobaccoIds.CounterfeitBox, 2);
            Deliver(TobaccoIds.Cigarettes, 2);
        }

        /// <summary>
        /// A Cigar Mold, 3 cured + 3 fermented leaves, 1 booklet of papers, 3 corn seeds, 1 husk
        /// bundle, 3 ears of corn and an empty micro water bottle (for the popcorn).
        /// </summary>
        private static void GiveCigarAndCornKit()
        {
            Deliver(TobaccoIds.CigarMold, 1);
            Deliver(TobaccoIds.CornSeed, 3);
            Deliver(TobaccoIds.CornHusks, 1);
            Deliver(TobaccoIds.CornEar, 3);
            Deliver("mini_bottle", 1);   // the game's factory makes it empty
            Deliver(TobaccoIds.Papers, 1);
            GiveLeaves(3, fermented: false);
            GiveLeaves(3, fermented: true);
        }

        private static void GiveCuredLeaves()
        {
            GiveLeaves(4, fermented: false);
        }

        private static void CureAllLeaves()
        {
            if (EmporiumEntry.Instance == null)
            {
                return;
            }
            foreach (GameItem item in EmporiumEntry.Instance.GetAllItems())
            {
                if (TobaccoCuring.IsLeaf(item) && !TobaccoCuring.IsCured(item))
                {
                    TobaccoCuring.MakeCured(item);
                }
            }
        }

        private static void FermentAllLeaves()
        {
            if (EmporiumEntry.Instance == null)
            {
                return;
            }
            foreach (GameItem item in EmporiumEntry.Instance.GetAllItems())
            {
                if (TobaccoCuring.CanFerment(item))
                {
                    TobaccoCuring.MakeFermented(item);
                }
            }
        }

        private static void GiveLeaves(int count, bool fermented)
        {
            for (int i = 0; i < count; i++)
            {
                GameItem leaf = DirectoryMaster.Item(TobaccoIds.Leaf);
                if (fermented)
                {
                    TobaccoCuring.MakeFermented(leaf);
                }
                else
                {
                    TobaccoCuring.MakeCured(leaf);
                }
                Deliver(leaf);
            }
        }

        private static void Deliver(string itemId, int count)
        {
            for (int i = 0; i < count; i++)
            {
                Deliver(DirectoryMaster.Item(itemId));
            }
        }

        private static void Deliver(GameItem item)
        {
            if (EmporiumEntry.Instance == null || item == null)
            {
                return;
            }
            GraphUtils.EmporiumTryAdd(EmporiumEntry.Instance.backInvinvElement, item);
        }
    }
}
