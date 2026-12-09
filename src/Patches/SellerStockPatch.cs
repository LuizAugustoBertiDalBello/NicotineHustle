using System;
using HarmonyLib;

namespace NicotineHustle.Patches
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

    // ------------------------------------------------------------- 1.7.0 pods --

    /// <summary>
    /// CreateLowerLevelChemist() only calls CreateLowerLevelChemist(bool), which builds the
    /// seller, so the overload with the bool is the one patched (each visit gets our goods once).
    /// </summary>
    [HarmonyPatch(typeof(StoreClientList), nameof(StoreClientList.CreateLowerLevelChemist), new Type[] { typeof(bool) })]
    internal static class LowerLevelChemistStockPatch
    {
        [HarmonyPostfix]
        private static void Postfix(StoreClient __result)
        {
            TobaccoSellers.Attach(__result, TobaccoSellers.LowerLevelChemistStock, beforeVanilla: false);
        }
    }

    [HarmonyPatch(typeof(StoreClientListBarter), nameof(StoreClientListBarter.CreateLowerLevelChemistBarter), new Type[] { typeof(bool) })]
    internal static class ChemistBarterStockPatch
    {
        [HarmonyPostfix]
        private static void Postfix(StoreClient __result)
        {
            TobaccoSellers.AttachBarter(__result, TobaccoSellers.ChemistBarterStock);
        }
    }

    /// <summary>The "Upper Level Pharmacist" (the game's CreateShadyPharmacist).</summary>
    [HarmonyPatch(typeof(StoreClientList), nameof(StoreClientList.CreateShadyPharmacist))]
    internal static class UpperLevelPharmacistStockPatch
    {
        [HarmonyPostfix]
        private static void Postfix(StoreClient __result)
        {
            TobaccoSellers.Attach(__result, TobaccoSellers.UpperLevelPharmacistStock, beforeVanilla: false);
        }
    }

    [HarmonyPatch(typeof(StoreClientListSpec), nameof(StoreClientListSpec.CreateRetiredChemist))]
    internal static class RetiredChemistStockPatch
    {
        [HarmonyPostfix]
        private static void Postfix(StoreClient __result)
        {
            // After his own stock: ours only shows when his machines leave room on the counter.
            TobaccoSellers.Attach(__result, TobaccoSellers.RetiredChemistStock, beforeVanilla: false);
        }
    }

    [HarmonyPatch(typeof(StoreClientList), nameof(StoreClientList.CreateScavGeneral))]
    internal static class ScavengerStockPatch
    {
        [HarmonyPostfix]
        private static void Postfix(StoreClient __result)
        {
            TobaccoSellers.Attach(__result, TobaccoSellers.ScavengerStock, beforeVanilla: false);
        }
    }

    /// <summary>The supplier scavengers: one factory for the food, household, material and medical ones.</summary>
    [HarmonyPatch(typeof(StoreClientListSupplier), nameof(StoreClientListSupplier.CreateScavGenericSeller))]
    internal static class ScavengerSupplierStockPatch
    {
        [HarmonyPostfix]
        private static void Postfix(StoreClient __result)
        {
            TobaccoSellers.Attach(__result, TobaccoSellers.ScavengerSupplierStock, beforeVanilla: false);
        }
    }
}
