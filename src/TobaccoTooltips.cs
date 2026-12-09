namespace NicotineHustle
{
    /// <summary>
    /// Extra tooltip lines: curing and fermenting progress on leaves, uses left in papers and
    /// husk bundles, leaves inside a Cigar Mold, the game's own aging lines on cigars, each
    /// step from an ear of corn to popcorn, and (1.7.0) uses left in a pod and the charge of a
    /// Luxury Pod Device with the purity grade of what is inside.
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
            else if (TobaccoPods.IsPod(item))
            {
                builder.AddLine(TobaccoMod.L("tooltip_pod_uses", TobaccoPods.GetPodUses(item), TobaccoPods.PodUses),
                    ignoreEmpty: true, RenderHandler.ColorPalette.LightCyan);
            }
            else if (TobaccoPods.IsRefill(item))
            {
                Hint(builder, "tooltip_refill_hint");
            }
            else if (TobaccoPods.IsDevice(item))
            {
                AddDeviceLines(builder, item);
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
                    AgeWellRate(builder, item);
                }
                else if (TobaccoHumidor.IsInHumidor(item))
                {
                    Hint(builder, "tooltip_cigar_in_humidor");
                }
            }
        }

        private static void AddLeafLines(RichTextBuilder builder, GameItem leaf)
        {
            if (TobaccoCuring.IsFermented(leaf))
            {
                builder.AddLine(TobaccoMod.L("tooltip_leaf_fermented"), ignoreEmpty: true, RenderHandler.ColorPalette.LightOrange);
                Hint(builder, "tooltip_leaf_extract_hint");
                return;
            }
            if (TobaccoCuring.IsCured(leaf))
            {
                builder.AddLine(TobaccoMod.L("tooltip_leaf_cured"), ignoreEmpty: true, RenderHandler.ColorPalette.LightOrange);
                if (TobaccoAgeWell.IsInAgeWell(leaf))
                {
                    builder.AddLine(TobaccoMod.L("tooltip_leaf_fermenting", TobaccoCuring.GetFermentDaysDone(leaf), TobaccoCuring.FermentDays),
                        ignoreEmpty: true, RenderHandler.ColorPalette.LightGreen);
                    Hint(builder, "tooltip_leaf_fermenting_hint");
                    AgeWellRate(builder, leaf);
                }
                else if (TobaccoHumidor.IsInHumidor(leaf))
                {
                    builder.AddLine(TobaccoMod.L("tooltip_leaf_humidor", TobaccoCuring.GetHumidorNightsDone(leaf), TobaccoCuring.HumidorFermentNights),
                        ignoreEmpty: true, RenderHandler.ColorPalette.LightGreen);
                }
                else
                {
                    Hint(builder, "tooltip_leaf_ferment_hint");
                }
                Hint(builder, "tooltip_leaf_extract_hint");
                return;
            }
            builder.AddLine(TobaccoMod.L("tooltip_leaf_curing", TobaccoCuring.GetCuringNights(leaf), TobaccoCuring.NightsToCure),
                ignoreEmpty: true, RenderHandler.ColorPalette.LightGreen);
            Hint(builder, TobaccoAgeWell.IsInAgeWell(leaf) ? "tooltip_leaf_in_agewell" : "tooltip_leaf_agewell_hint");
        }

        /// <summary>How many aging days a powered night gives in the AgeWell the item sits in.</summary>
        private static void AgeWellRate(RichTextBuilder builder, GameItem item)
        {
            GameItem machine = TobaccoAgeWell.GetAgeWell(item);
            if (machine != null)
            {
                builder.AddLine(TobaccoMod.L("tooltip_agewell_rate", TobaccoAgeWell.GetAgingDays(machine)),
                    ignoreEmpty: true, RenderHandler.ColorPalette.LightGreen);
            }
        }

        private static void AddDeviceLines(RichTextBuilder builder, GameItem device)
        {
            int charge = TobaccoPods.GetCharge(device);
            if (charge > 0)
            {
                string grade = TobaccoPods.GradeFor(TobaccoPods.GetChargePurity(device)).display;
                builder.AddLine(TobaccoMod.L("tooltip_device_charge", charge, TobaccoPods.RefillUses, grade),
                    ignoreEmpty: true, RenderHandler.ColorPalette.LightCyan);
            }
            else
            {
                builder.AddLine(TobaccoMod.L("tooltip_device_empty"), ignoreEmpty: true, RenderHandler.ColorPalette.LightCyan);
            }
            if (TobaccoPods.IsWornOut(device))
            {
                builder.AddLine(TobaccoMod.L("tooltip_device_worn_out"), ignoreEmpty: true, RenderHandler.ColorPalette.LightRed);
            }
            else if (charge <= 0)
            {
                Hint(builder, "tooltip_device_refill_hint");
            }
            if (TobaccoPods.IsWorn(device))
            {
                builder.AddLine(TobaccoMod.L("tooltip_device_repair_hint", TobaccoPods.RepairPerPart),
                    ignoreEmpty: true, RenderHandler.ColorPalette.LightCyan, bold: false, italic: true);
            }
            if (TobaccoPods.IsWornOut(device))
            {
                builder.AddLine(TobaccoMod.L("tooltip_device_disassemble_hint", TobaccoPods.SalvageElectronics, TobaccoPods.SalvageFilament),
                    ignoreEmpty: true, RenderHandler.ColorPalette.LightCyan, bold: false, italic: true);
            }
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
