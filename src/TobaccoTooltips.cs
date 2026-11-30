namespace TobaccoExpansion
{
    /// <summary>
    /// Extra tooltip lines: curing and fermenting progress on leaves, uses left in papers and
    /// husk bundles, leaves inside a Cigar Mold, the game's own aging lines on cigars, and each
    /// step from an ear of corn to popcorn.
    /// </summary>
    internal static class TobaccoTooltips
    {
        public static void OnCreateTooltipLate(RichTextBuilder builder, GameItem item)
        {
            if (builder == null || item == null)
            {
                return;
            }
            if (TobaccoCuring.IsLeaf(item))
            {
                AddLeafLines(builder, item);
            }
            else if (TobaccoRolling.IsPapers(item))
            {
                builder.AddLine(TobaccoMod.L("tooltip_papers_left", TobaccoRolling.GetUsesLeft(item)),
                    ignoreEmpty: true, RenderHandler.ColorPalette.LightCyan);
            }
            else if (TobaccoRolling.IsHusks(item))
            {
                builder.AddLine(TobaccoMod.L("tooltip_husks_left", TobaccoRolling.GetUsesLeft(item)),
                    ignoreEmpty: true, RenderHandler.ColorPalette.LightCyan);
            }
            else if (TobaccoCigars.IsMold(item))
            {
                AddMoldLines(builder, item);
            }
            else if (TobaccoPopcorn.IsCornEar(item))
            {
                Hint(builder, "tooltip_corn_shell_hint");
            }
            else if (TobaccoPopcorn.IsKernels(item))
            {
                Hint(builder, "tooltip_kernels_hint");
            }
            else if (TobaccoPopcorn.IsKernelBottle(item))
            {
                if (TobaccoPopcorn.IsOnHeatingPlate(item))
                {
                    int percent = 100 * TobaccoPopcorn.GetPopProgress(item) / TobaccoPopcorn.PopWork;
                    builder.AddLine(TobaccoMod.L("tooltip_corn_popping", percent), ignoreEmpty: true, RenderHandler.ColorPalette.LightOrange);
                }
                else
                {
                    Hint(builder, "tooltip_corn_popcorn_hint");
                }
            }
            else if (TobaccoPopcorn.IsPopcornBottle(item))
            {
                Hint(builder, "tooltip_popcorn_bottle_hint");
            }
            else if (TobaccoCigars.IsCigar(item))
            {
                // The same lines the game shows on wine: "gains value as it ages", "Age: N Days".
                AgableHelper.AddAgingInfoTooltipLine(builder);
                if (AgableHelper.HasAged(item))
                {
                    AgableHelper.AddAgeTooltipLine(builder, item);
                }
                if (TobaccoAgeWell.IsInAgeWell(item))
                {
                    Hint(builder, "tooltip_cigar_in_agewell");
                }
            }
        }

        private static void AddLeafLines(RichTextBuilder builder, GameItem leaf)
        {
            if (TobaccoCuring.IsFermented(leaf))
            {
                builder.AddLine(TobaccoMod.L("tooltip_leaf_fermented"), ignoreEmpty: true, RenderHandler.ColorPalette.LightOrange);
                return;
            }
            if (TobaccoCuring.IsCured(leaf))
            {
                builder.AddLine(TobaccoMod.L("tooltip_leaf_cured"), ignoreEmpty: true, RenderHandler.ColorPalette.LightOrange);
                if (TobaccoAgeWell.IsInAgeWell(leaf))
                {
                    builder.AddLine(TobaccoMod.L("tooltip_leaf_fermenting", TobaccoCuring.GetFermentDays(leaf), TobaccoCuring.FermentDays),
                        ignoreEmpty: true, RenderHandler.ColorPalette.LightGreen);
                    Hint(builder, "tooltip_leaf_fermenting_hint");
                }
                else
                {
                    Hint(builder, "tooltip_leaf_ferment_hint");
                }
                return;
            }
            builder.AddLine(TobaccoMod.L("tooltip_leaf_curing", TobaccoCuring.GetCuringNights(leaf), TobaccoCuring.NightsToCure),
                ignoreEmpty: true, RenderHandler.ColorPalette.LightGreen);
            Hint(builder, TobaccoAgeWell.IsInAgeWell(leaf) ? "tooltip_leaf_in_agewell" : "tooltip_leaf_agewell_hint");
        }

        private static void AddMoldLines(RichTextBuilder builder, GameItem mold)
        {
            TobaccoCigars.CountLeaves(mold, out int leaves, out int fermented);
            builder.AddLine(TobaccoMod.L("tooltip_mold_leaves", leaves, TobaccoCigars.LeavesPerCigar),
                ignoreEmpty: true, RenderHandler.ColorPalette.LightCyan);
            if (fermented > 0)
            {
                builder.AddLine(TobaccoMod.L("tooltip_mold_fermented", fermented), ignoreEmpty: true, RenderHandler.ColorPalette.LightOrange);
            }
        }

        private static void Hint(RichTextBuilder builder, string key)
        {
            builder.AddLine(TobaccoMod.L(key), ignoreEmpty: true, RenderHandler.ColorPalette.LightCyan, bold: false, italic: true);
        }
    }
}
