using System.Collections.Generic;
using UnityEngine;

namespace TobaccoExpansion
{
    /// <summary>
    /// Keeps a handle on the sprites the game loaded from our Textures/Items folder.
    /// Mod assets load right after every mod's Init/OnEnable, so the hook below always
    /// fires after we subscribe.
    /// </summary>
    internal static class TobaccoAssets
    {
        private static Dictionary<string, Sprite> sprites;

        public static void OnModAssetsLoaded(LoadedMod mod)
        {
            if (mod == null || mod.Manifest == null || mod.Manifest.ID != TobaccoMod.ModId)
            {
                return;
            }
            sprites = mod.Sprites;
            TobaccoPlant.Relabel();
            CornPlant.Relabel();
            TobaccoMod.Log((sprites?.Count ?? 0) + " sprite(s) ready");
        }

        public static Sprite GetSprite(string key)
        {
            Sprite sprite;
            if (sprites != null && sprites.TryGetValue(key, out sprite))
            {
                return sprite;
            }
            // Fallback in case the hook above was missed: the game's own lookup of mod sprites.
            if (CustomUIManager.Instance != null)
            {
                return CustomUIManager.Instance.GetModSprite(TobaccoMod.ModId, key, quiet: true);
            }
            return null;
        }
    }
}
