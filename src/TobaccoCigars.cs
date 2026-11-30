using System.Collections.Generic;

namespace TobaccoExpansion
{
    /// <summary>
    /// Cigars. The Cigar Mold works like the game's wine bottle: it opens a small window with
    /// a grid for 3 cured tobacco leaves and a "Roll" button. Leaves go in by dragging them
    /// into the window or onto the closed mold. Pressing Roll turns the 3 leaves into a cigar,
    /// which appears in the same grid; 3 fermented leaves make a Cuban cigar. The game saves
    /// whatever sits in the grid, like any container.
    ///
    /// Cigars age like the game's wine (AgableHelper, the same system): every night in the
    /// shop adds one day of age and a little value, and a powered AgeWell adds more
    /// (TobaccoAgeWell). The game's own aging tooltip lines show the age.
    /// </summary>
    internal static class TobaccoCigars
    {
        public const int LeavesPerCigar = 3;

        // Storage order in the mold's window: 0 = the leaf grid (the button holds no items).
        private const int LeafGridStorage = 0;

        public static bool IsMold(GameItem item)
        {
            return item != null && item.identifier == TobaccoIds.CigarMold;
        }

        public static bool IsCigar(GameItem item)
        {
            return item != null && item.IsTag(TobaccoIds.TagCigar);
        }

        public static void SetupMold(GameItem mold)
        {
            // 3 x 2 cells: exactly three 1 x 2 leaves, and the finished 3 x 1 cigar fits too.
            GameGridInventory grid = new GameGridInventory(3, 2);
            grid.mayInventoryAddItemFunc = (GameItem item, GameInventory _) =>
                GeneralHelper.IsItemOwned(item) && (TobaccoCuring.IsCured(item) || IsCigar(item));

            MachineryButton roll = new MachineryButton(TobaccoMod.L("mold_button_roll"));
            roll.SetCallback(delegate
            {
                TryRoll(mold, grid);
            });

            PixelWindow window = MachineHelper.CreateMachineryWindow(true,
                MachineHelper.Panel(TobaccoMod.L("mold_panel_leaves"), grid, "leaves"),
                MachineHelper.Panel(LocHelper.GetLocalizedMechanic("mech_blender_label_control"), roll, "control"));
            mold.SetContentWindow(window);

            // Molds from 1.4.0 kept loaded leaves as two counters: give those leaves back.
            mold.onLoaded = MigrateCounters;
        }

        /// <summary>The leaf grid of a mold, or null.</summary>
        public static GameGridInventory GetGrid(GameItem mold)
        {
            return MachineHelper.GetBodyStorage(mold, LeafGridStorage) as GameGridInventory;
        }

        /// <summary>Cured leaves (any kind) and fermented leaves sitting in the mold.</summary>
        public static void CountLeaves(GameItem mold, out int leaves, out int fermented)
        {
            leaves = 0;
            fermented = 0;
            GameGridInventory grid = GetGrid(mold);
            if (grid == null)
            {
                return;
            }
            foreach (GameItem item in grid.childItems)
            {
                if (TobaccoCuring.IsCured(item))
                {
                    leaves++;
                    if (TobaccoCuring.IsFermented(item))
                    {
                        fermented++;
                    }
                }
            }
        }

        public static void SetupCigar(GameItem cigar, int valuePerAgingDay)
        {
            cigar.EnableTag(TobaccoIds.TagCigar);
            AgableHelper.InitAgable(cigar, valuePerAgingDay);
            // One day of age per night in the shop, like a bottle of wine.
            cigar.onCycleEndSlotItemFunc = delegate(GameItem self, GameInventory _, SlotMarker __)
            {
                if (GeneralHelper.IsItemOwned(self))
                {
                    AgableHelper.OnAge(self);
                }
            };
        }

        private static void TryRoll(GameItem mold, GameGridInventory grid)
        {
            if (!GeneralHelper.IsItemOwned(mold))
            {
                return;
            }
            List<GameItem> leaves = GraphUtils.FindAllChildrenType(grid,
                (GameItem item) => TobaccoCuring.IsCured(item) && GeneralHelper.IsItemOwned(item));
            if (leaves.Count < LeavesPerCigar)
            {
                StoreUIManager.Instance?.Notify(TobaccoMod.L("mold_need_leaves", LeavesPerCigar));
                return;
            }
            int fermented = 0;
            for (int i = 0; i < LeavesPerCigar; i++)
            {
                if (TobaccoCuring.IsFermented(leaves[i]))
                {
                    fermented++;
                }
                leaves[i].Destroy();
            }
            GameItem cigar = DirectoryMaster.Item(fermented >= LeavesPerCigar ? TobaccoIds.CubanCigar : TobaccoIds.Cigar);
            if (cigar == null)
            {
                return;
            }
            // The grid only takes owned items; then into the mold's own grid (now free),
            // or the shop if that fails.
            GeneralHelper.SetItemOwned(cigar, true);
            GraphUtils.EmporiumTryAdd(grid, cigar);
            mold.Validate();
        }

        private static void MigrateCounters(GameItem mold)
        {
            int leaves = GetInt(mold, TobaccoIds.TagMoldLeaves);
            if (leaves <= 0)
            {
                return;
            }
            int fermented = GetInt(mold, TobaccoIds.TagMoldFermented);
            SetInt(mold, TobaccoIds.TagMoldLeaves, 0);
            SetInt(mold, TobaccoIds.TagMoldFermented, 0);
            GameGridInventory grid = GetGrid(mold);
            for (int i = 0; i < leaves; i++)
            {
                GameItem leaf = DirectoryMaster.Item(TobaccoIds.Leaf);
                if (leaf == null)
                {
                    return;
                }
                if (i < fermented)
                {
                    TobaccoCuring.MakeFermented(leaf);
                }
                else
                {
                    TobaccoCuring.MakeCured(leaf);
                }
                GeneralHelper.SetItemOwned(leaf, true);
                if (grid != null && GraphUtils.CanAccept(grid, leaf))
                {
                    GraphUtils.EmporiumTryAdd(grid, leaf);
                }
                else if (EmporiumEntry.Instance != null)
                {
                    GraphUtils.EmporiumTryAdd(EmporiumEntry.Instance.backInvinvElement, leaf);
                }
            }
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
