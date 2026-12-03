using System;
using System.Collections.Generic;
using HarmonyLib;

namespace NicotineHustle.Patches
{
    /// <summary>
    /// Saves made before 1.6.0, when the mod was called Tobacco Expansion, still name the old mod
    /// ID (tobacco_expansion) on every item of the mod: as the source of its sprite, and in the
    /// "source mod" tags that tooltips show. Points them at the current ID while the save loads.
    /// Only items with a tbx_ id are touched, in case another mod still uses the old ID.
    /// </summary>
    [HarmonyPatch(typeof(SaveManager), nameof(SaveManager.DecodeNodes))]
    internal static class LegacySavePatch
    {
        private const string ModIdTag = "MOD_ID_TAG";

        /// <summary>
        /// Before the game rebuilds the items. Fixing the sprite afterwards is too late: the game
        /// has already drawn the item with a "?" sprite and does not redraw it by itself.
        /// </summary>
        private static void Prefix(List<SaveItemNode> savedItems)
        {
            if (savedItems == null || TobaccoMod.ModId == TobaccoMod.LegacyModId) return;
            foreach (SaveItemNode node in savedItems)
            {
                if (node != null && IsMine(node.identifier) && node.spriteAtlasPath == TobaccoMod.LegacyModId)
                {
                    node.spriteAtlasPath = TobaccoMod.ModId;
                }
            }
        }

        /// <summary>After: the saved tags replace the ones the item factory set, so set the source again.</summary>
        private static void Postfix(List<SaveItemNode> savedItems)
        {
            if (savedItems == null || TobaccoMod.ModId == TobaccoMod.LegacyModId) return;
            foreach (SaveItemNode node in savedItems)
            {
                GameItem item = node?.tempLink;
                if (item == null || !IsMine(node.identifier) || !item.IsTag(ModIdTag)) continue;
                if (item.GetTagReadonly(ModIdTag).GetString() == TobaccoMod.LegacyModId)
                {
                    ModHelper.SetSource(item, TobaccoMod.ModId, TobaccoMod.ModName);
                }
            }
        }

        private static bool IsMine(string identifier) =>
            identifier != null && identifier.StartsWith("tbx_", StringComparison.Ordinal);
    }
}
