using System;

namespace TobaccoExpansion
{
    /// <summary>
    /// From an ear of corn to popcorn, with the game's own Heating Plate:
    ///
    /// 1. Ear of Corn, "Activate" in its menu: the kernels come off the ear (Corn Kernels).
    /// 2. Drag the kernels onto an empty bottle (the Empty Beer Bottle, or a plastic water
    ///    bottle with no water left): it becomes a Bottle of Corn Kernels. The bottle's id is
    ///    kept in a tag so the same bottle can be given back later.
    /// 3. Put that bottle in the Heating Plate's container slot and turn the plate on: the
    ///    kernels pop and it becomes a Bottle of Popcorn, in the same slot. Low heat takes
    ///    about 20 seconds, high heat about 7; the game also runs 360 plate seconds at night,
    ///    so a bottle left on a lit plate is ready by the morning. Like the vanilla plate, no
    ///    power is needed.
    /// 4. Bottle of Popcorn, "Activate": the popcorn is poured into a box (Popcorn) and the
    ///    empty bottle comes back. Or sell the bottle as it is.
    ///
    /// Kernels and ears are food with calories, so animals eat them too.
    /// HeatingPlatePatch calls Extend on every Heating Plate the game creates (new ones and the
    /// ones rebuilt from a save); vanilla code still runs first.
    /// </summary>
    internal static class TobaccoPopcorn
    {
        public const int PopWork = 20;
        private const int LowHeatWork = 1;
        private const int HighHeatWork = 3;

        // Storage order in MachineHeatingPlate.CreateMachineInventoryWindow:
        // 0 module grid, 1 container slot (the temperature and control panels hold no items).
        private const int ContainerStorage = 1;

        // The plate's own tag: 0 off, 1 low, 2 high.
        private const string PlateStateTag = "HEATING_PLATE_STATE";

        // Vanilla bottles the kernels can go into. The beer bottle is junk and always empty;
        // the plastic water bottles must have no liquid left in them.
        private static readonly string[] Bottles =
        {
            "empty_beer_bottle", "mini_bottle", "small_bottled_water", "bottled_water", "large_bottled_water", "bottled_water_premium"
        };

        public static bool IsCornEar(GameItem item)
        {
            return item != null && item.identifier == TobaccoIds.CornEar;
        }

        public static bool IsKernels(GameItem item)
        {
            return item != null && item.identifier == TobaccoIds.CornKernels;
        }

        public static bool IsKernelBottle(GameItem item)
        {
            return item != null && item.identifier == TobaccoIds.KernelBottle;
        }

        public static bool IsPopcornBottle(GameItem item)
        {
            return item != null && item.identifier == TobaccoIds.PopcornBottle;
        }

        public static bool IsEmptyBottle(GameItem item)
        {
            if (item == null || Array.IndexOf(Bottles, item.identifier) < 0)
            {
                return false;
            }
            return !item.IsTag("LIQUID_CONTAINER_TAG") || WaterHelper.IsEmpty(item);
        }

        public static bool IsOnHeatingPlate(GameItem item)
        {
            GameItem parent = item?.parentInventory?.GetParentItem();
            return parent != null && parent.identifier == TobaccoIds.HeatingPlate;
        }

        public static int GetPopProgress(GameItem item)
        {
            if (item == null || !item.IsTag(TobaccoIds.TagPopProgress))
            {
                return 0;
            }
            return item.GetTagReadonly(TobaccoIds.TagPopProgress).GetInt();
        }

        // ------------------------------------------------------------ the items --

        /// <summary>Ear of Corn: "Activate" shells it into Corn Kernels.</summary>
        public static void SetupEar(GameItem ear)
        {
            ear.mayActivateSlotItemFunc = (GameItem s, GameInventory _, SlotMarker __) => GeneralHelper.IsItemOwned(s);
            ear.canActivateSlotItemFunc = (GameItem s, GameInventory _, SlotMarker __) => GeneralHelper.IsItemOwned(s);
            ear.onActivateSlotItemFunc = delegate(GameItem s, GameInventory _, SlotMarker __)
            {
                Replace(s, TobaccoIds.CornKernels, null);
            };
        }

        /// <summary>Corn Kernels: dragged onto an empty bottle (or selected, then the bottle clicked).</summary>
        public static void SetupKernels(GameItem kernels)
        {
            kernels.maySelectSlotItemFunc = (GameItem s, GameInventory _, SlotMarker __) => GeneralHelper.IsItemOwned(s);
            kernels.canSelectSlotItemFunc = (GameItem s, GameInventory _, SlotMarker __) => GeneralHelper.IsItemOwned(s);
            kernels.mayThisTargetItemFunc = (GameItem s, GameItem t) => CanFill(s, t);
            kernels.canThisTargetItemFunc = (GameItem s, GameItem t) => CanFill(s, t);
            kernels.onThisTargetItemFunc = delegate(GameItem s, GameItem t)
            {
                if (CanFill(s, t))
                {
                    Fill(s, t);
                }
            };
        }

        /// <summary>Bottle of Popcorn: "Activate" pours it into a box and gives the bottle back.</summary>
        public static void SetupPopcornBottle(GameItem bottle)
        {
            bottle.mayActivateSlotItemFunc = (GameItem s, GameInventory _, SlotMarker __) => GeneralHelper.IsItemOwned(s);
            bottle.canActivateSlotItemFunc = (GameItem s, GameInventory _, SlotMarker __) => GeneralHelper.IsItemOwned(s);
            bottle.onActivateSlotItemFunc = delegate(GameItem s, GameInventory _, SlotMarker __)
            {
                string bottleId = GetBottleId(s);
                GameInventory where = s.parentInventory;
                Replace(s, TobaccoIds.Popcorn, null);
                if (Array.IndexOf(Bottles, bottleId) >= 0)
                {
                    // Bottles come out of the game's factory empty.
                    GraphUtils.EmporiumTryAdd(where, DirectoryMaster.Item(bottleId));
                }
            };
        }

        private static bool CanFill(GameItem kernels, GameItem bottle)
        {
            return kernels != null
                && bottle != null
                && kernels != bottle
                && IsKernels(kernels)
                && IsEmptyBottle(bottle)
                && bottle.parentInventory != null
                && GeneralHelper.IsItemOwned(kernels, bottle);
        }

        private static void Fill(GameItem kernels, GameItem bottle)
        {
            string bottleId = bottle.identifier;
            kernels.Destroy();
            Replace(bottle, TobaccoIds.KernelBottle, bottleId);
        }

        /// <summary>Destroys an item and puts a new one where it was (or wherever the shop has room).</summary>
        private static GameItem Replace(GameItem old, string newId, string bottleId)
        {
            if (old == null)
            {
                return null;
            }
            GameInventory where = old.parentInventory;
            old.Destroy();
            GameItem item = DirectoryMaster.Item(newId);
            if (item == null)
            {
                return null;
            }
            if (bottleId != null)
            {
                SetBottleId(item, bottleId);
            }
            GraphUtils.EmporiumTryAdd(where, item);
            return item;
        }

        private static string GetBottleId(GameItem item)
        {
            if (item == null || !item.IsTag(TobaccoIds.TagBottleId))
            {
                return null;
            }
            return item.GetTagReadonly(TobaccoIds.TagBottleId).GetString();
        }

        private static void SetBottleId(GameItem item, string bottleId)
        {
            item.ModifyTag(TobaccoIds.TagBottleId, delegate(TagState state)
            {
                state.Enable().SetString(bottleId);
            });
        }

        // ------------------------------------------------------ the Heating Plate --

        public static void Extend(GameItem plate)
        {
            if (plate == null)
            {
                return;
            }
            GameSlotInventory slot = MachineHelper.GetBodyStorage(plate, ContainerStorage) as GameSlotInventory;
            if (slot == null)
            {
                TobaccoMod.Warn("Heating Plate layout changed in this game version; popcorn is off.");
                return;
            }

            // 1) The container slot also takes the player's bottles of kernels (and keeps the popcorn).
            Func<GameItem, GameInventory, bool> vanillaMayAdd = slot.mayInventoryAddItemFunc;
            slot.mayInventoryAddItemFunc = (GameItem item, GameInventory inventory) =>
                (vanillaMayAdd != null && vanillaMayAdd(item, inventory))
                || ((IsKernelBottle(item) || IsPopcornBottle(item)) && GeneralHelper.IsItemOwned(item));

            // 2) Every second: the vanilla heating first, then the popping.
            Action<GameItem, GameInventory, SlotMarker> vanillaTick = plate.onOneSecondItemFunc;
            plate.onOneSecondItemFunc = delegate(GameItem self, GameInventory inventory, SlotMarker marker)
            {
                vanillaTick?.Invoke(self, inventory, marker);
                Tick(plate, slot);
            };
        }

        private static void Tick(GameItem plate, GameSlotInventory slot)
        {
            GameItem bottle = slot.childItem;
            if (!IsKernelBottle(bottle) || !GeneralHelper.IsItemOwned(bottle))
            {
                return;
            }
            int heat = plate.GetTagReadonly(PlateStateTag).GetInt();
            if (heat <= 0)
            {
                return;
            }
            int progress = GetPopProgress(bottle) + (heat >= 2 ? HighHeatWork : LowHeatWork);
            if (progress < PopWork)
            {
                // Not skipValidate: GetTagReadonly reads the validated copy of the tags, so a
                // write that skips validation would never be read back (1.5.0 stayed at 0%).
                bottle.ModifyTag(TobaccoIds.TagPopProgress, delegate(TagState state)
                {
                    state.Enable().SetInt(progress);
                });
                return;
            }
            Replace(bottle, TobaccoIds.PopcornBottle, GetBottleId(bottle));
        }
    }
}
