using System;
using HarmonyLib;

namespace NicotineHustle.Patches
{
    /// <summary>
    /// The game's Screwdriver says itself which items it works on (broken machines, ruined
    /// modules, guns), with checks it chains into its "target" delegates; the game ORs every
    /// check in a chain, but a "no" from the tool vetoes the use whatever the target accepts.
    /// The postfix on its factory (which also runs for screwdrivers loaded from a save) chains
    /// one more check: a Luxury Pod Device. The disassembly itself is the device's own target
    /// handler (TobaccoPods), so it runs once; the screwdriver's vanilla handler skips the device.
    /// </summary>
    [HarmonyPatch(typeof(ToolDirectory), "CreateScrewdriver")]
    internal static class ScrewdriverPatch
    {
        [HarmonyPostfix]
        private static void Postfix(GameItem __result)
        {
            if (__result == null)
            {
                return;
            }
            Func<GameItem, GameItem, bool> check = TobaccoPods.CanDisassemble;
            __result.mayThisTargetItemFunc = (Func<GameItem, GameItem, bool>)Delegate.Combine(__result.mayThisTargetItemFunc, check);
            __result.canThisTargetItemFunc = (Func<GameItem, GameItem, bool>)Delegate.Combine(__result.canThisTargetItemFunc, check);
        }
    }

    /// <summary>
    /// The hint shown while a tool hovers over an item (TooltipUseHelper), which the game only
    /// has for a Screwdriver or Gun Parts over a gun: the same red "Disassemble" line, in the
    /// game's own words, for a Screwdriver over a Luxury Pod Device.
    /// </summary>
    [HarmonyPatch(typeof(TooltipUseHelper), nameof(TooltipUseHelper.HasUseTooltip))]
    internal static class ScrewdriverUseTooltipCheckPatch
    {
        [HarmonyPostfix]
        private static void Postfix(GameItem sourceItem, GameItem targetItem, ref bool __result)
        {
            if (!__result && IsScrewdriverOnDevice(sourceItem, targetItem))
            {
                __result = true;
            }
        }

        internal static bool IsScrewdriverOnDevice(GameItem sourceItem, GameItem targetItem)
        {
            return sourceItem != null && sourceItem.identifier == TobaccoIds.Screwdriver && TobaccoPods.IsDevice(targetItem);
        }
    }

    [HarmonyPatch(typeof(TooltipUseHelper), nameof(TooltipUseHelper.HandleUseTooltip))]
    internal static class ScrewdriverUseTooltipPatch
    {
        [HarmonyPostfix]
        private static void Postfix(GameItem sourceItem, GameItem targetItem, RichTextBuilder customBuilder)
        {
            if (customBuilder == null || !ScrewdriverUseTooltipCheckPatch.IsScrewdriverOnDevice(sourceItem, targetItem))
            {
                return;
            }
            string name = "<u>" + targetItem.GetDisplayName(preferCustomName: true) + "</u>";
            customBuilder.Add(LocHelper.GetLocalizedMechanic("mech_drag_disassemble", name), RenderHandler.ColorPalette.LightRed);
        }
    }
}
