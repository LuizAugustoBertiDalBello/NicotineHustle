using System;

namespace TobaccoExpansion
{
    /// <summary>
    /// Rolling papers and dried corn husks work like the game's other "use on" items (water
    /// rations, the Plant Analyser): drag a cured tobacco leaf onto the booklet or the husk
    /// bundle, or select the wrapper and click the leaf. The leaf becomes a bundle of
    /// cigarettes and the wrapper loses one use.
    ///
    ///  * papers + cured leaf     -> Hand-Rolled Cigarettes
    ///  * papers + fermented leaf -> Cuban Cigarettes
    ///  * husks  + any cured leaf -> Corn Husk Cigarettes ("paieiros")
    /// </summary>
    internal static class TobaccoRolling
    {
        public static void Setup(GameItem wrapper)
        {
            wrapper.maySelectSlotItemFunc = (GameItem s, GameInventory _, SlotMarker __) => GeneralHelper.IsItemOwned(s);
            wrapper.canSelectSlotItemFunc = (GameItem s, GameInventory _, SlotMarker __) => GeneralHelper.IsItemOwned(s);
            wrapper.mayThisTargetItemFunc = (GameItem s, GameItem t) => CanRoll(s, t);
            wrapper.canThisTargetItemFunc = (GameItem s, GameItem t) => CanRoll(s, t);
            wrapper.onItemTargetItemFunc = delegate(GameItem s, GameItem t)
            {
                if (CanRoll(s, t))
                {
                    Roll(s, t);
                }
            };
            // Dragging the leaf onto the booklet or bundle works too (leaf = source, wrapper = target).
            wrapper.mayItemTargetThisFunc = (GameItem source, GameItem self) => CanRoll(self, source);
            wrapper.canItemTargetThisFunc = (GameItem source, GameItem self) => CanRoll(self, source);
            wrapper.onItemTargetThisFunc = delegate(GameItem source, GameItem self)
            {
                if (CanRoll(self, source))
                {
                    Roll(self, source);
                }
            };
        }

        public static bool IsPapers(GameItem item)
        {
            return item != null && item.identifier == TobaccoIds.Papers;
        }

        public static bool IsHusks(GameItem item)
        {
            return item != null && item.identifier == TobaccoIds.CornHusks;
        }

        public static int GetUsesLeft(GameItem wrapper)
        {
            string tag = UsesTag(wrapper);
            if (tag == null || !wrapper.IsTag(tag))
            {
                return 0;
            }
            return wrapper.GetTagReadonly(tag).GetInt();
        }

        public static void SetUsesLeft(GameItem wrapper, int left)
        {
            string tag = UsesTag(wrapper);
            if (tag == null)
            {
                return;
            }
            wrapper.ModifyTag(tag, delegate(TagState state)
            {
                state.Enable().SetInt(left);
            });
            // A half-used booklet or bundle is worth less.
            int full = IsHusks(wrapper) ? TobaccoItems.HusksUses : TobaccoItems.PapersUses;
            int value = IsHusks(wrapper) ? TobaccoItems.HusksValue : TobaccoItems.PapersValue;
            wrapper.unitValue = Math.Max(1, (value * left + full - 1) / full);
        }

        private static string UsesTag(GameItem wrapper)
        {
            if (IsPapers(wrapper))
            {
                return TobaccoIds.TagPapersLeft;
            }
            if (IsHusks(wrapper))
            {
                return TobaccoIds.TagHusksLeft;
            }
            return null;
        }

        private static bool CanRoll(GameItem wrapper, GameItem leaf)
        {
            return wrapper != null
                && leaf != null
                && wrapper != leaf
                && GetUsesLeft(wrapper) > 0
                && TobaccoCuring.IsCured(leaf)
                && leaf.parentInventory != null
                && GeneralHelper.IsItemOwned(wrapper, leaf);
        }

        private static string ProductFor(GameItem wrapper, GameItem leaf)
        {
            if (IsHusks(wrapper))
            {
                return TobaccoIds.HuskCigarettes;
            }
            return TobaccoCuring.IsFermented(leaf) ? TobaccoIds.CubanCigarettes : TobaccoIds.Cigarettes;
        }

        private static void Roll(GameItem wrapper, GameItem leaf)
        {
            string product = ProductFor(wrapper, leaf);
            GameInventory where = leaf.parentInventory;
            leaf.Destroy();

            // Try the leaf's own container first; EmporiumTryAdd falls back to the
            // counter, storage and display case the same way vanilla deliveries do.
            GraphUtils.EmporiumTryAdd(where, DirectoryMaster.Item(product));

            int left = GetUsesLeft(wrapper) - 1;
            if (left <= 0)
            {
                wrapper.Destroy();
            }
            else
            {
                SetUsesLeft(wrapper, left);
            }
        }
    }
}
