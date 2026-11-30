using HarmonyLib;

namespace TobaccoExpansion.Patches
{
    /// <summary>
    /// One postfix per seller factory. Each factory builds a fresh StoreClient for a visit;
    /// the postfix hands it to TobaccoSellers.Attach, which adds our goods to the end action
    /// of the seller's greeting (that is when sellers put their goods on the counter).
    /// The factories are also reached through the game's client dictionaries and lists, and
    /// a Harmony patch changes the method itself, so every way a seller is created is covered.
    /// </summary>
    [HarmonyPatch(typeof(StoreClientListSpec), nameof(StoreClientListSpec.CreateRetiredFarmer))]
    internal static class RetiredFarmerStockPatch
    {
        [HarmonyPostfix]
        private static void Postfix(StoreClient __result)
        {
            TobaccoSellers.Attach(__result, TobaccoSellers.RetiredFarmerStock, beforeVanilla: true);
        }
    }

    [HarmonyPatch(typeof(StoreClientList), nameof(StoreClientList.CreateFarmerClientStandard))]
    internal static class HydroponicFarmerStockPatch
    {
        [HarmonyPostfix]
        private static void Postfix(StoreClient __result)
        {
            TobaccoSellers.Attach(__result, TobaccoSellers.HydroponicFarmerStock, beforeVanilla: false);
        }
    }

    [HarmonyPatch(typeof(StoreClientListMinor), nameof(StoreClientListMinor.CreateFarmerMinor))]
    internal static class FarmerMinorStockPatch
    {
        [HarmonyPostfix]
        private static void Postfix(StoreClient __result)
        {
            TobaccoSellers.Attach(__result, TobaccoSellers.FarmerMinorStock, beforeVanilla: false);
        }
    }

    [HarmonyPatch(typeof(StoreClientListEvent), nameof(StoreClientListEvent.CreateFarmerSeedClient))]
    internal static class FarmerSeedClientStockPatch
    {
        [HarmonyPostfix]
        private static void Postfix(StoreClient __result)
        {
            TobaccoSellers.Attach(__result, TobaccoSellers.FarmerSeedClientStock, beforeVanilla: false);
        }
    }

    [HarmonyPatch(typeof(StoreClientListCartel), nameof(StoreClientListCartel.CreateShadyFarmer))]
    internal static class ShadyFarmerStockPatch
    {
        [HarmonyPostfix]
        private static void Postfix(StoreClient __result)
        {
            TobaccoSellers.Attach(__result, TobaccoSellers.ShadyFarmerStock, beforeVanilla: false);
        }
    }

    [HarmonyPatch(typeof(StoreClientListSpec), nameof(StoreClientListSpec.CreateRetiredGunsmith))]
    internal static class RetiredGunsmithStockPatch
    {
        [HarmonyPostfix]
        private static void Postfix(StoreClient __result)
        {
            // His counter fills up too; the chip takes a single cell, so it goes first.
            TobaccoSellers.Attach(__result, TobaccoSellers.RetiredGunsmithStock, beforeVanilla: true);
        }
    }
}
