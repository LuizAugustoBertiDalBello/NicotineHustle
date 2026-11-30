using HarmonyLib;

namespace TobaccoExpansion.Patches
{
    /// <summary>
    /// MachineWineRack.AgeWell() builds every AgeWell item, including the ones rebuilt
    /// from a save. After it returns, we add tobacco curing to the new machine.
    /// </summary>
    [HarmonyPatch(typeof(MachineWineRack), nameof(MachineWineRack.AgeWell))]
    internal static class AgeWellPatch
    {
        [HarmonyPostfix]
        private static void Postfix(GameItem __result)
        {
            TobaccoAgeWell.Extend(__result);
        }
    }
}
