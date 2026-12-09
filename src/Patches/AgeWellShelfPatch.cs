using HarmonyLib;

namespace NicotineHustle.Patches
{
    /// <summary>
    /// GameGridInventory.MayHaveValidInventorySlot is where a grid reads its add rule (after
    /// the lock, ownership and size checks). When an AgeWell shelf refuses the player's leaf or
    /// cigar, and another mod has replaced the shelf's rule since the machine was built (More
    /// Device Upgrades does), TobaccoAgeWell.EnsureTobaccoRule chains ours back onto it and the
    /// check runs once more, with every vanilla check still in place. Cheap for everything
    /// else: it stops at the first test for any item that is not tobacco.
    /// </summary>
    [HarmonyPatch(typeof(GameGridInventory), nameof(GameGridInventory.MayHaveValidInventorySlot))]
    internal static class AgeWellShelfPatch
    {
        [HarmonyPostfix]
        private static void Postfix(GameGridInventory __instance, GameItem item, ref bool __result)
        {
            if (__result || item == null || !TobaccoAgeWell.IsTobacco(item))
            {
                return;
            }
            try
            {
                if (TobaccoAgeWell.IsAgeWellShelf(__instance) && TobaccoAgeWell.EnsureTobaccoRule(__instance))
                {
                    __result = __instance.MayHaveValidInventorySlot(item);
                }
            }
            catch (System.Exception e)
            {
                ReportOnce(e);
            }
        }

        private static bool reported;

        private static void ReportOnce(System.Exception e)
        {
            if (!reported)
            {
                reported = true;
                TobaccoMod.Warn("AgeWell shelf check failed (reported once): " + e);
            }
        }
    }
}
