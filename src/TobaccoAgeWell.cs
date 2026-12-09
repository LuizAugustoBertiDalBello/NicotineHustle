using System;
using System.Collections.Generic;
using UnityEngine;

namespace NicotineHustle
{
    /// <summary>
    /// Lets tobacco into the AgeWell (the wine aging machine). On a night when the machine
    /// has power:
    ///  * green leaves cure at once (one night instead of two);
    ///  * cured leaves ferment: each night adds the machine's aging days (1, plus 1 per 125
    ///    Quality from modules, the same rule as the wine) until they have 3;
    ///  * cigars get the machine's aging days on top of the day they age anywhere.
    /// It shares the wine's power cycle: a night with wine inside costs no extra power, a
    /// night with only tobacco draws one cycle. Fermented leaves need nothing and draw nothing.
    ///
    /// AgeWellPatch calls Extend on every AgeWell the game creates (new ones and the ones
    /// rebuilt from a save), and Extend wraps the machine's own delegates: vanilla code
    /// still runs first, we only add the tobacco part around it.
    ///
    /// Other mods may replace the shelf's add rule afterwards (More Device Upgrades swaps in
    /// its own filter when it builds the machine, on load and every night). The shelf's rule
    /// is only read in GameGridInventory.MayHaveValidInventorySlot, so AgeWellShelfPatch
    /// checks there: when tobacco is refused by an AgeWell shelf whose rule no longer includes
    /// ours, EnsureTobaccoRule chains ours onto whatever rule is there now (keeping it, so the
    /// other mod's own additions still work) and the check runs again.
    /// </summary>
    internal static class TobaccoAgeWell
    {
        // Panel order in MachineWineRack.CreateMachineInventoryWindow:
        // 0 battery, 1 modules, 2 wine shelf grid, 3 instructions.
        private const int ModulePanel = 1;
        private const int ShelfPanel = 2;

        // The shelf rules we built, to tell them from a rule another mod put in their place.
        private static readonly HashSet<Func<GameItem, GameInventory, bool>> OurRules = new HashSet<Func<GameItem, GameInventory, bool>>();

        public static void Extend(GameItem machine)
        {
            if (machine == null)
            {
                return;
            }
            GameGridInventory shelf = MachineHelper.GetBodyStorage(machine, ShelfPanel) as GameGridInventory;
            GameGridInventory modules = MachineHelper.GetBodyStorage(machine, ModulePanel) as GameGridInventory;
            GameSlotInventory battery = MachineHelper.GetBatterySlot(machine);
            if (shelf == null || modules == null || battery == null)
            {
                TobaccoMod.Warn("AgeWell layout changed in this game version; tobacco in the AgeWell is off.");
                return;
            }

            // 1) The shelf accepts the player's leaves and cigars besides finished wine.
            EnsureTobaccoRule(shelf);

            // 2) Each night: run the vanilla aging, then the tobacco.
            Action<GameItem, GameInventory, SlotMarker> vanillaCycle = machine.onCycleEndSlotItemFunc;
            machine.onCycleEndSlotItemFunc = delegate(GameItem self, GameInventory inventory, SlotMarker slot)
            {
                // The panels are looked up each night, in case another mod rebuilt one.
                GameGridInventory nightShelf = MachineHelper.GetBodyStorage(machine, ShelfPanel) as GameGridInventory ?? shelf;
                GameGridInventory nightModules = MachineHelper.GetBodyStorage(machine, ModulePanel) as GameGridInventory ?? modules;
                GameSlotInventory nightBattery = MachineHelper.GetBatterySlot(machine) ?? battery;
                bool hasWine = GraphUtils.FindAllChildrenType(nightShelf, (GameItem w) => MachineWineRack.CanAgeWine(w)).Count > 0;
                // Vanilla draws one power cycle when there is wine; check before it does.
                bool wineCyclePowered = hasWine && MachineHelper.CanPower(machine, nightBattery);
                vanillaCycle?.Invoke(self, inventory, slot);
                ProcessTobacco(machine, nightShelf, nightModules, nightBattery, hasWine, wineCyclePowered);
            };

            // 3) Draw leaves and cigars instead of a bottle end where they sit.
            Func<GameItem, List<ItemSpriteModifier>> vanillaSprites = machine.getItemSpriteModifierForItemFunc;
            machine.getItemSpriteModifierForItemFunc = (GameItem self) =>
                DrawTobacco(MachineHelper.GetBodyStorage(machine, ShelfPanel) as GameGridInventory ?? shelf, vanillaSprites?.Invoke(self));
        }

        /// <summary>
        /// Makes the shelf's add rule also accept the player's leaves and cigars, keeping the
        /// rule that is there now. Returns true if it had to (the rule was not one of ours).
        /// </summary>
        public static bool EnsureTobaccoRule(GameGridInventory shelf)
        {
            if (shelf == null)
            {
                return false;
            }
            Func<GameItem, GameInventory, bool> current = shelf.mayInventoryAddItemFunc;
            if (current != null && OurRules.Contains(current))
            {
                return false;
            }
            Func<GameItem, GameInventory, bool> rule = (GameItem item, GameInventory inventory) =>
                (current != null && current.InvokeAllReduce(item, inventory, InvokeFuncExtensions.BoolReduceOR))
                || (IsTobacco(item) && GeneralHelper.IsItemOwned(item));
            if (OurRules.Count > 256)
            {
                OurRules.Clear();
            }
            OurRules.Add(rule);
            shelf.mayInventoryAddItemFunc = rule;
            return true;
        }

        /// <summary>The wine shelf of an AgeWell (not its module bay or battery slot).</summary>
        public static bool IsAgeWellShelf(GameInventory inventory)
        {
            GameItem machine = inventory?.GetParentItem();
            return machine != null
                && machine.identifier == TobaccoIds.AgeWell
                && MachineHelper.GetBodyStorage(machine, ShelfPanel) == inventory;
        }

        public static bool IsInAgeWell(GameItem item)
        {
            return GetAgeWell(item) != null;
        }

        /// <summary>The AgeWell an item sits in, or null.</summary>
        public static GameItem GetAgeWell(GameItem item)
        {
            GameItem parent = item?.parentInventory?.GetParentItem();
            return parent != null && parent.identifier == TobaccoIds.AgeWell ? parent : null;
        }

        /// <summary>Aging days a powered night gives, the wine's rule: 1, plus 1 per 125 Quality.</summary>
        public static int GetAgingDays(GameItem machine)
        {
            return Math.Max(1, MachineWineRack.GetAgingDays(machine));
        }

        public static bool IsTobacco(GameItem item)
        {
            return TobaccoCuring.IsLeaf(item) || TobaccoCigars.IsCigar(item);
        }

        /// <summary>Items the machine has work for tonight.</summary>
        private static bool NeedsMachine(GameItem item)
        {
            if (!GeneralHelper.IsItemOwned(item))
            {
                return false;
            }
            return TobaccoCigars.IsCigar(item) || (TobaccoCuring.IsLeaf(item) && !TobaccoCuring.IsFermented(item));
        }

        private static void ProcessTobacco(GameItem machine, GameGridInventory shelf, GameGridInventory modules,
            GameSlotInventory battery, bool hasWine, bool wineCyclePowered)
        {
            List<GameItem> items = GraphUtils.FindAllChildrenType(shelf, (GameItem i) => NeedsMachine(i));
            if (items.Count == 0)
            {
                return;
            }
            bool powered = hasWine ? wineCyclePowered : MachineHelper.TryDrawCyclePower(machine, battery);
            if (!powered)
            {
                return;   // no power: green leaves still cure the normal way, in two nights
            }
            int days = GetAgingDays(machine);
            foreach (GameItem item in items)
            {
                if (TobaccoCigars.IsCigar(item))
                {
                    for (int i = 0; i < days; i++)
                    {
                        AgableHelper.OnAge(item);
                    }
                }
                else if (!TobaccoCuring.IsCured(item))
                {
                    TobaccoCuring.MakeCured(item);
                }
                else
                {
                    TobaccoCuring.AddFermentDays(item, days);
                }
            }
            if (!hasWine)
            {
                MachineHelper.OnMachineActioned(machine, modules);
            }
            machine.Validate();
        }

        private static List<ItemSpriteModifier> DrawTobacco(GameGridInventory shelf, List<ItemSpriteModifier> sprites)
        {
            if (sprites == null || sprites.Count == 0)
            {
                return sprites;
            }
            // Vanilla adds one bottle end per shelf item, in shelf order, up to six.
            List<GameItem> items = shelf.childItems;
            for (int i = 0; i < items.Count && i < sprites.Count; i++)
            {
                string key = ShelfSprite(items[i]);
                if (key == null)
                {
                    continue;
                }
                Sprite picture = TobaccoAssets.GetSprite(key);
                if (picture == null)
                {
                    continue;
                }
                ItemSpriteModifier bottle = sprites[i];
                sprites[i] = new ItemSpriteModifier(picture, bottle.position, bottle.orientation, bottle.isFlipped, bottle.priority, bottle.haveMask, bottle.color);
            }
            return sprites;
        }

        private static string ShelfSprite(GameItem item)
        {
            if (TobaccoCigars.IsCigar(item))
            {
                return TobaccoIds.SpriteRackCigar;
            }
            if (!TobaccoCuring.IsLeaf(item))
            {
                return null;
            }
            if (TobaccoCuring.IsFermented(item))
            {
                return TobaccoIds.SpriteRackLeafFermented;
            }
            return TobaccoCuring.IsCured(item) ? TobaccoIds.SpriteRackLeafCured : TobaccoIds.SpriteRackLeaf;
        }
    }
}
