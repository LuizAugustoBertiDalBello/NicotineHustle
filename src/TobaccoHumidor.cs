using System.Collections.Generic;

namespace NicotineHustle
{
    /// <summary>
    /// The Humidor (1.7.0): a box that ages tobacco on its own, without the AgeWell, so it works
    /// whatever other mods do to the AgeWell. It opens a window with a 6 x 4 grid (twelve
    /// 1 x 2 leaves, or eight 3 x 1 cigars), like the Cigar Mold's; leaves and cigars go in by
    /// dragging them into the window or onto the closed box. Every night it is in the shop:
    ///  * cured leaves get a humidor night toward fermenting (5 nights; it counts together with
    ///    AgeWell days, see TobaccoCuring);
    ///  * cigars get one extra day of age, on top of the day they age anywhere (the same as an
    ///    AgeWell without Quality modules, but slower for leaves and with no power).
    /// Green leaves inside just cure by themselves, as anywhere. The game saves what sits in
    /// the grid, like any container.
    /// </summary>
    internal static class TobaccoHumidor
    {
        public const int Columns = 6;
        public const int Rows = 4;
        public const int Value = 150;

        // Storage order in the humidor's window: 0 = the grid.
        private const int GridStorage = 0;

        public static bool IsHumidor(GameItem item)
        {
            return item != null && item.identifier == TobaccoIds.Humidor;
        }

        public static bool IsInHumidor(GameItem item)
        {
            return IsHumidor(item?.parentInventory?.GetParentItem());
        }

        public static GameItem Create()
        {
            GameItem humidor = TobaccoItems.NewItem(TobaccoIds.Humidor, TobaccoIds.SpriteHumidor);
            humidor.name = TobaccoMod.L("item_humidor_name");
            humidor.shortDescription = TobaccoMod.L("item_humidor_desc", TobaccoCuring.HumidorFermentNights);
            humidor.flavorText = TobaccoMod.L("item_humidor_flavor");
            humidor.unitValue = Value;
            humidor.SetGameItemType("HOUSEHOLD_GOOD");
            AudioHelper.InitCase(humidor);

            GameGridInventory grid = new GameGridInventory(Columns, Rows);
            grid.mayInventoryAddItemFunc = (GameItem item, GameInventory _) =>
                GeneralHelper.IsItemOwned(item) && (TobaccoCuring.IsLeaf(item) || TobaccoCigars.IsCigar(item));
            PixelWindow window = MachineHelper.CreateMachineryWindow(true,
                MachineHelper.Panel(TobaccoMod.L("humidor_panel"), grid, "humidor"));
            humidor.SetContentWindow(window);

            // Runs for every owned item at the end of each night.
            humidor.onCycleEndSlotItemFunc = (GameItem self, GameInventory _, SlotMarker __) => OnNight(self);
            return humidor;
        }

        public static GameGridInventory GetGrid(GameItem humidor)
        {
            return MachineHelper.GetBodyStorage(humidor, GridStorage) as GameGridInventory;
        }

        private static void OnNight(GameItem humidor)
        {
            if (!GeneralHelper.IsItemOwned(humidor))
            {
                return;
            }
            GameGridInventory grid = GetGrid(humidor);
            if (grid == null)
            {
                return;
            }
            foreach (GameItem item in new List<GameItem>(grid.childItems))
            {
                if (!GeneralHelper.IsItemOwned(item))
                {
                    continue;
                }
                if (TobaccoCigars.IsCigar(item))
                {
                    AgableHelper.OnAge(item);
                }
                else if (TobaccoCuring.CanFerment(item))
                {
                    TobaccoCuring.AddHumidorNight(item);
                }
            }
            humidor.Validate();
        }
    }
}
