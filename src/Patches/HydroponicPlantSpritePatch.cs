using HarmonyLib;
using UnityEngine;

namespace TobaccoExpansion.Patches
{
    /// <summary>
    /// While a seed grows, MachineHydroponic draws the crop
    /// on top of the machine with RenderHandler.LoadFromAtlas("Items/items_hydroponic_plant",
    /// harvestItemId + "_p"). That atlas is baked into the game and has no tobacco or corn,
    /// so when the lookup for one of our crops comes back empty we hand back the PNG from
    /// Textures/Items instead. Every other lookup passes through untouched.
    /// The ModLoader applies this automatically; no capability is needed to patch game code.
    /// </summary>
    [HarmonyPatch(typeof(RenderHandler), "LoadFromAtlasRaw")]
    internal static class HydroponicPlantSpritePatch
    {
        private const string HydroponicAtlas = "Items/items_hydroponic_plant";

        [HarmonyPostfix]
        private static void Postfix(string atlasPath, string name, ref Sprite __result)
        {
            // Hot path: every sprite lookup in the game goes through here.
            if ((object)__result != null || atlasPath != HydroponicAtlas)
            {
                return;
            }
            if (name == TobaccoIds.SpritePlantOverlay || name == TobaccoIds.SpriteCornOverlay)
            {
                __result = TobaccoAssets.GetSprite(name);
            }
        }
    }
}
