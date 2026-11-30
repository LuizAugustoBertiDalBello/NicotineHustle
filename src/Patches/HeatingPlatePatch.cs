using HarmonyLib;

namespace TobaccoExpansion.Patches
{
    /// <summary>
    /// MachineHeatingPlate.HeatingPlate() builds every Heating Plate (new ones and the ones the
    /// game rebuilds from a save). The postfix lets the plate pop corn (TobaccoPopcorn).
    /// </summary>
    [HarmonyPatch(typeof(MachineHeatingPlate), nameof(MachineHeatingPlate.HeatingPlate))]
    internal static class HeatingPlatePatch
    {
        [HarmonyPostfix]
        private static void Postfix(GameItem __result)
        {
            TobaccoPopcorn.Extend(__result);
        }
    }
}
