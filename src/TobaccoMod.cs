using UnityEngine;

namespace NicotineHustle
{
    /// <summary>
    /// Entry point. The game's ModLoader finds this class because it implements IMod,
    /// applies every [HarmonyPatch] in this DLL automatically (Harmony id "mod.&lt;ID&gt;"),
    /// then calls Init and OnEnable once, on the main menu, before mod assets load.
    /// </summary>
    public sealed class TobaccoMod : IMod
    {
        /// <summary>Replaced by the real &lt;ID&gt; from manifest.xml in Init.</summary>
        internal static string ModId = "nicotine_hustle";

        /// <summary>The ID up to 1.5.1, when the mod was called Tobacco Expansion.</summary>
        internal const string LegacyModId = "tobacco_expansion";

        internal static string ModName = "Nicotine Hustle";

        private static bool enabled;

        public void Init(ModManifest manifest)
        {
            if (manifest != null && !string.IsNullOrEmpty(manifest.ID))
            {
                ModId = manifest.ID;
            }
            if (manifest != null && !string.IsNullOrEmpty(manifest.Name))
            {
                ModName = manifest.Name;
            }
        }

        public void OnEnable()
        {
            if (enabled)
            {
                return;
            }
            enabled = true;

            // The plants must exist before any seed item is created (item factories run
            // when the game scene loads, long after this point).
            TobaccoPlant.Register();
            CornPlant.Register();

            ModHook.OnModItemDirectoryInit += TobaccoItems.Register;
            ModHook.OnModAssetsLoaded += TobaccoAssets.OnModAssetsLoaded;
            ModHook.OnCreateTooltipLate += TobaccoTooltips.OnCreateTooltipLate;
            // 1.7.0: a Chem Finisher set to a pod recipe gets its choice back after loading
            // (FinisherSavePatch keeps it out of the game's own tag in the save file).
            ModHook.OnGameLoadedLate += TobaccoPods.RestoreRecipeSelections;

            // Goods are sold by the game's own sellers (TobaccoSellers, SellerStockPatch),
            // not on the Wild Network: nothing to register for that here.

            // 1.7.0: pods in the dumping-ground loot.
            try
            {
                TobaccoScavenging.Register();
            }
            catch (System.Exception e)
            {
                Warn("scavenged pods not added to the loot tables: " + e);
            }

            try
            {
                TobaccoDebug.Register();
            }
            catch (System.Exception e)
            {
                Warn("debug panel buttons not added: " + e);
            }

            Log("enabled");
        }

        public void OnDisable()
        {
            if (!enabled)
            {
                return;
            }
            enabled = false;

            // The loader already removes our Harmony patches and ModHook subscriptions;
            // these are the registrations it does not know about.
            ModHook.OnModItemDirectoryInit -= TobaccoItems.Register;
            ModHook.OnModAssetsLoaded -= TobaccoAssets.OnModAssetsLoaded;
            ModHook.OnCreateTooltipLate -= TobaccoTooltips.OnCreateTooltipLate;
            ModHook.OnGameLoadedLate -= TobaccoPods.RestoreRecipeSelections;
            PlantRegistry.Remove(TobaccoIds.Seed);
            PlantRegistry.Remove(TobaccoIds.CornSeed);
            ModHelper.RemoveDebugFunctions(ModId);
            // 1.7.0: game data added at runtime. A Chem Finisher left on a pod recipe would
            // look up a recipe that no longer exists, so it goes back to "no recipe" first.
            // The two liquids stay: items still hold amounts of them, and an unknown liquid id
            // makes the game's chemistry calls fail, while two extra known ones harm nothing.
            try
            {
                TobaccoPods.HideRecipeSelections();
                TobaccoPods.UnregisterRecipes();
                TobaccoPods.UnregisterPrebuilt();
                TobaccoScavenging.Unregister();
            }
            catch (System.Exception e)
            {
                Warn("cleanup of the pod data failed: " + e);
            }
        }

        internal static string L(string key, params object[] args)
        {
            return ModHelper.GetLocalized(ModId, key, args);
        }

        internal static void Log(string message)
        {
            UnityEngine.Debug.Log("[" + ModName + "] " + message);
        }

        internal static void Warn(string message)
        {
            UnityEngine.Debug.LogWarning("[" + ModName + "] " + message);
        }
    }
}
