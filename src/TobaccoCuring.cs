namespace TobaccoExpansion
{
    /// <summary>
    /// A tobacco leaf goes green -> cured -> fermented. The leaf keeps its item id the whole
    /// way; tags mark the stage and its name, sprite and value change. The game saves all of
    /// those, so a leaf stays at its stage after loading.
    ///
    ///  * Green leaves cure by themselves after 2 nights in the shop (1 night in an AgeWell).
    ///  * Cured leaves only ferment inside a powered AgeWell: 3 aging days, and the AgeWell
    ///    gives 1 aging day per night, more with Quality modules (TobaccoAgeWell).
    ///    Fermented ("dark") tobacco rolls into Cuban cigarettes and Cuban cigars.
    /// </summary>
    internal static class TobaccoCuring
    {
        public const int NightsToCure = 2;

        public const int FermentDays = 3;

        public static bool IsLeaf(GameItem item)
        {
            return item != null && item.IsTag(TobaccoIds.TagLeaf);
        }

        /// <summary>True for cured and for fermented leaves (both can be rolled).</summary>
        public static bool IsCured(GameItem item)
        {
            return IsLeaf(item) && item.IsTag(TobaccoIds.TagCured);
        }

        public static bool IsFermented(GameItem item)
        {
            return IsLeaf(item) && item.IsTag(TobaccoIds.TagFermented);
        }

        /// <summary>Cured but not fermented yet.</summary>
        public static bool CanFerment(GameItem item)
        {
            return IsCured(item) && !item.IsTag(TobaccoIds.TagFermented);
        }

        public static int GetCuringNights(GameItem item)
        {
            return GetInt(item, TobaccoIds.TagCuringNights);
        }

        public static int GetFermentDays(GameItem item)
        {
            return GetInt(item, TobaccoIds.TagFermentDays);
        }

        /// <summary>Nightly callback of every leaf (TobaccoItems): natural curing.</summary>
        public static void OnNight(GameItem leaf)
        {
            if (!IsLeaf(leaf) || IsCured(leaf) || !GeneralHelper.IsItemOwned(leaf))
            {
                return;
            }
            int nights = GetCuringNights(leaf) + 1;
            if (nights >= NightsToCure)
            {
                MakeCured(leaf);
                return;
            }
            SetInt(leaf, TobaccoIds.TagCuringNights, nights);
        }

        public static void MakeCured(GameItem leaf)
        {
            if (!IsLeaf(leaf) || IsCured(leaf))
            {
                return;
            }
            SetInt(leaf, TobaccoIds.TagCuringNights, NightsToCure);
            leaf.EnableTag(TobaccoIds.TagCured);
            leaf.name = TobaccoMod.L("item_tobacco_leaf_cured_name");
            leaf.shortDescription = TobaccoMod.L("item_tobacco_leaf_cured_desc");
            leaf.unitValue = TobaccoItems.CuredLeafValue;
            leaf.SetSpriteAndShapeFromMod(TobaccoMod.ModId, TobaccoIds.SpriteLeafCured);
            leaf.Validate();
        }

        /// <summary>Adds AgeWell aging days to a cured leaf; ferments it when it has enough.</summary>
        public static void AddFermentDays(GameItem leaf, int days)
        {
            if (!CanFerment(leaf) || days <= 0)
            {
                return;
            }
            int total = GetFermentDays(leaf) + days;
            if (total >= FermentDays)
            {
                MakeFermented(leaf);
                return;
            }
            SetInt(leaf, TobaccoIds.TagFermentDays, total);
        }

        public static void MakeFermented(GameItem leaf)
        {
            if (!IsLeaf(leaf) || IsFermented(leaf))
            {
                return;
            }
            MakeCured(leaf);
            SetInt(leaf, TobaccoIds.TagFermentDays, FermentDays);
            leaf.EnableTag(TobaccoIds.TagFermented);
            leaf.name = TobaccoMod.L("item_tobacco_leaf_fermented_name");
            leaf.shortDescription = TobaccoMod.L("item_tobacco_leaf_fermented_desc");
            leaf.unitValue = TobaccoItems.FermentedLeafValue;
            leaf.SetSpriteAndShapeFromMod(TobaccoMod.ModId, TobaccoIds.SpriteLeafFermented);
            leaf.Validate();
        }

        private static int GetInt(GameItem item, string tag)
        {
            if (item == null || !item.IsTag(tag))
            {
                return 0;
            }
            return item.GetTagReadonly(tag).GetInt();
        }

        private static void SetInt(GameItem item, string tag, int value)
        {
            item.ModifyTag(tag, delegate(TagState state)
            {
                state.Enable().SetInt(value);
            });
        }
    }
}
