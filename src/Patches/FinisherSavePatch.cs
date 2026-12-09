using HarmonyLib;

namespace NicotineHustle.Patches
{
    /// <summary>
    /// PlayerStore.SaveGame writes every item to the save. While it runs, a Chem Finisher set
    /// to one of our recipes keeps that choice in a tag of ours instead of the game's own
    /// (TobaccoPods.HideRecipeSelections), so a save opened without the mod shows the finisher
    /// with no recipe instead of one the game cannot find. The finalizer puts the choice back
    /// even if the save fails; loading puts it back too (TobaccoMod, OnGameLoadedLate).
    /// </summary>
    [HarmonyPatch(typeof(PlayerStore), nameof(PlayerStore.SaveGame))]
    internal static class FinisherSavePatch
    {
        [HarmonyPrefix]
        private static void Prefix()
        {
            try
            {
                TobaccoPods.HideRecipeSelections();
            }
            catch (System.Exception e)
            {
                TobaccoMod.Warn("could not prepare Chem Finishers for saving: " + e);
            }
        }

        [HarmonyFinalizer]
        private static void Finalizer()
        {
            try
            {
                TobaccoPods.RestoreRecipeSelections();
            }
            catch (System.Exception e)
            {
                TobaccoMod.Warn("could not restore Chem Finisher recipes after saving: " + e);
            }
        }
    }
}
