using HarmonyLib;

namespace NicotineHustle.Patches
{
    /// <summary>
    /// Electronic Parts (Common) are the game's "use on" material for restoring modules and
    /// upgrading a few machines; ModuleHelper.CanElectronicPartTarget says which items they
    /// work on. When the parts' own check says no, the game refuses the use whatever the target
    /// accepts, so the postfix also says yes for a worn Luxury Pod Device. The repair itself is
    /// the device's own target handler (TobaccoPods); the parts' list of vanilla upgrades skips
    /// the device, since each of those checks its own machine first.
    /// </summary>
    [HarmonyPatch(typeof(ModuleHelper), nameof(ModuleHelper.CanElectronicPartTarget))]
    internal static class ElectronicPartsPatch
    {
        [HarmonyPostfix]
        private static void Postfix(GameItem electronicPart, GameItem target, ref bool __result)
        {
            if (!__result && TobaccoPods.CanRepair(electronicPart, target))
            {
                __result = true;
            }
        }
    }
}
