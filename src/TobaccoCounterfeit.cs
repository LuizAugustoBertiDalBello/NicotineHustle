namespace TobaccoExpansion
{
    /// <summary>
    /// Counterfeit Hemingway packs from your own tobacco.
    ///
    /// 1. A 3D Printer chip (a normal vanilla-style chip, so the game's own 3D Printer
    ///    runs it) prints empty fake Hemingway boxes from 3D Printing Filament.
    /// 2. Drag a bundle of paper-rolled cigarettes (Hand-Rolled or Cuban) onto an empty box,
    ///    or select the box and click the bundle: both turn into the game's own known
    ///    counterfeit pack, made by
    ///    PreBuiltItemHelper.CounterfeitCigarette(): "Pack of Hemingway Cigarettes
    ///    (Counterfeit)", shown as counterfeit, worth 50, with the visual flaws of a fake.
    ///    You made it, so it does not pretend to be genuine; it is sold openly as a fake,
    ///    like the counterfeit packs some sellers bring in.
    /// </summary>
    internal static class TobaccoCounterfeit
    {
        public const int BoxesPerPrint = 4;
        public const int FilamentPerPrint = 1;
        public const int PrintWork = 8;   // the 3D Printer does 8 work per night: one night per print

        public static void SetupBox(GameItem box)
        {
            box.maySelectSlotItemFunc = (GameItem s, GameInventory _, SlotMarker __) => GeneralHelper.IsItemOwned(s);
            box.canSelectSlotItemFunc = (GameItem s, GameInventory _, SlotMarker __) => GeneralHelper.IsItemOwned(s);
            box.mayThisTargetItemFunc = (GameItem s, GameItem t) => CanPack(s, t);
            box.canThisTargetItemFunc = (GameItem s, GameItem t) => CanPack(s, t);
            box.onItemTargetItemFunc = delegate(GameItem s, GameItem t)
            {
                if (CanPack(s, t))
                {
                    Pack(s, t);
                }
            };
            // Dragging a bundle onto the box works too. The game handles a drop as "the dragged
            // item targets the item under it", so here the bundle is the source and the box the
            // target; these are the box's target-side checks (like the vanilla wine bottles).
            box.mayItemTargetThisFunc = (GameItem source, GameItem self) => CanPack(self, source);
            box.canItemTargetThisFunc = (GameItem source, GameItem self) => CanPack(self, source);
            box.onItemTargetThisFunc = delegate(GameItem source, GameItem self)
            {
                if (CanPack(self, source))
                {
                    Pack(self, source);
                }
            };
        }

        /// <summary>Turns a chip item into a 3D Printer blueprint for empty fake boxes.</summary>
        public static void SetupPrinterChip(GameItem chip)
        {
            chip.EnableTag("PRINTER_CHIP_TAG");
            MachineProgressHelper.SetSingleAdditionalRequiredItem(chip, TobaccoIds.Filament, FilamentPerPrint);
            MachineProgressHelper.InitProgressSourceItem(chip, PrintWork, TobaccoIds.CounterfeitBox, useDefaultTooltip: true, BoxesPerPrint);
        }

        private static bool CanPack(GameItem box, GameItem cigarettes)
        {
            return box != null
                && cigarettes != null
                && box != cigarettes
                && box.identifier == TobaccoIds.CounterfeitBox
                && IsPackable(cigarettes)
                && cigarettes.parentInventory != null
                && GeneralHelper.IsItemOwned(box, cigarettes);
        }

        /// <summary>Paper-rolled bundles fit a cigarette box; corn husk ones and cigars do not.</summary>
        private static bool IsPackable(GameItem item)
        {
            return item.identifier == TobaccoIds.Cigarettes || item.identifier == TobaccoIds.CubanCigarettes;
        }

        private static void Pack(GameItem box, GameItem cigarettes)
        {
            GameInventory where = cigarettes.parentInventory;
            cigarettes.Destroy();
            box.Destroy();
            // The game's own known fake: shown as counterfeit, with random visual flaws.
            GameItem pack = PreBuiltItemHelper.CounterfeitCigarette();
            GraphUtils.EmporiumTryAdd(where, pack);
        }
    }
}
