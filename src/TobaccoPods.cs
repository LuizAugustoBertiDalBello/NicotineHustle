using System;

namespace NicotineHustle
{
    /// <summary>
    /// Nicotine pods, made from the nicotine of TobaccoExtraction.
    ///
    ///  * Disposable Nicotine Pod: a Chem Finisher recipe (1.5 mL of dry nicotine). Three uses,
    ///    then it is gone. A chemical product like the game's caffeine pills: its purity grade
    ///    shows on it and moves its price.
    ///  * Nicotine Refill: a Chem Finisher recipe (3 mL). It cannot be used by itself: dragged
    ///    onto an empty Luxury Pod Device it fills it with six uses of its purity.
    ///  * Luxury Pod Device: the refillable one, a luxury item. Printed empty on the game's 3D
    ///    Printer from a chip (filament and electronic parts, four nights). It has durability,
    ///    the game's own "Durability" line: each use wears one point, a worn-out device stops
    ///    working, and a worn one is worth less. Electronic Parts (Common), the game's material
    ///    for restoring modules, repair it: dragged onto it (or selected and clicked on it),
    ///    each one gives back 50 points (ElectronicPartsPatch lets the parts target it). The
    ///    game's Screwdriver takes it apart, like a printed gun: one Electronic Parts and two
    ///    3D Printing Filaments back, whatever its state; a charge left inside is lost
    ///    (ScrewdriverPatch lets the screwdriver target it). Its price is the device plus its
    ///    charge.
    ///
    /// Using a pod or the device ("Consume", like cigarettes) needs the Nicotine Addiction perk,
    /// as with every nicotine item in the game. Purity sets how long the withdrawal stays away,
    /// on the scale the game uses for narcotics.
    ///
    /// Scavenged and second-hand pods come from the "used" builders below, registered as
    /// entries of the game's PreBuiltItemHelper.preBuiltItems so loot tables can name them.
    /// </summary>
    internal static class TobaccoPods
    {
        // Disposable pod
        public const int PodUses = 3;
        public const int PodValue = 50;             // full, street standard; the purity grade adds or takes off
        public const int PodVolume = 1500;          // microlitres of finished liquid (Chem Finisher)
        // Refill
        public const int RefillUses = 6;
        public const int RefillValue = 60;
        public const int RefillVolume = 3000;
        // Luxury Pod Device
        public const int DeviceValue = 140;         // empty, like new
        public const int DeviceDurability = 100;    // one point per use
        public const int RepairPerPart = 50;        // durability back per Electronic Parts (Common)
        public const int SalvageElectronics = 1;    // what a Screwdriver gets back from a device
        public const int SalvageFilament = 2;
        public const int ChargeValuePerUse = 15;    // street standard, times the purity grade
        // Its 3D Printer chip
        public const int ChipValue = 300;
        public const int ChipWork = 32;             // the 3D Printer does 8 work a night: 4 nights
        public const int ChipFilament = 3;
        public const int ChipElectronics = 2;
        // Withdrawal cover per use, on the game's scale (a Hemingway pack is 3), before the
        // purity bonus the game gives narcotics (+3 lab pure ... -2 junk).
        public const int NicotinePerUse = 3;

        private const string ChemFinisherId = "chem_finisher";
        private const string TagFinisherRecipe = "TBX_FINISHER_RECIPE";

        // ------------------------------------------------- Chem Finisher recipes --

        /// <summary>Adds the two recipes to the game's static list (once; later calls refresh names).</summary>
        public static void RegisterRecipes()
        {
            AddRecipe(TobaccoIds.Pod, "item_nicotine_pod_name", PodVolume);
            AddRecipe(TobaccoIds.Refill, "item_nicotine_refill_name", RefillVolume);
        }

        public static void UnregisterRecipes()
        {
            ChemFinisherRecipe.chemFinisherRecipes.RemoveAll((ChemFinisherRecipe r) => IsOurRecipe(r?.identifier));
        }

        private static void AddRecipe(string id, string nameKey, int volume)
        {
            ChemFinisherRecipe recipe = ChemFinisherRecipe.GetRecipeById(id);
            if (recipe != null)
            {
                recipe.displayName = TobaccoMod.L(nameKey);
                return;
            }
            ChemFinisherRecipe.chemFinisherRecipes.Add(new ChemFinisherRecipe
            {
                identifier = id,
                displayName = TobaccoMod.L(nameKey),
                requiredVolume = volume,
                isRequireDry = true,
                activeIngredientId = TobaccoIds.LiquidNicotine
            });
        }

        private static bool IsOurRecipe(string id)
        {
            return id == TobaccoIds.Pod || id == TobaccoIds.Refill;
        }

        /// <summary>
        /// Before each save (FinisherSavePatch): a Chem Finisher set to one of our recipes keeps
        /// that choice in a tag of ours, and the game's own selection tag is switched off while
        /// the game writes the save. Without this, a save opened after removing the mod would
        /// hold a recipe the game cannot find, and the finisher's every-second update would fail
        /// (and with it the update of every item after it). Restored right after saving and
        /// after loading.
        /// </summary>
        public static void HideRecipeSelections()
        {
            if (EmporiumEntry.Instance == null)
            {
                return;
            }
            foreach (GameItem item in EmporiumEntry.Instance.GetAllItems())
            {
                if (item == null || item.identifier != ChemFinisherId || !item.IsTag(MachineChemFinisher.SELECTED_CHEM_ID_TAG))
                {
                    continue;
                }
                string recipe = item.GetTagReadonly(MachineChemFinisher.SELECTED_CHEM_ID_TAG).GetString();
                if (!IsOurRecipe(recipe))
                {
                    continue;
                }
                item.ModifyTag(TagFinisherRecipe, delegate(TagState state)
                {
                    state.Enable().SetString(recipe);
                }, skipValidate: true);
                item.DisableTag(MachineChemFinisher.SELECTED_CHEM_ID_TAG, skipValidate: true);
            }
        }

        public static void RestoreRecipeSelections()
        {
            if (EmporiumEntry.Instance == null)
            {
                return;
            }
            foreach (GameItem item in EmporiumEntry.Instance.GetAllItems())
            {
                if (item == null || !item.IsTag(TagFinisherRecipe))
                {
                    continue;
                }
                string recipe = item.GetTagReadonly(TagFinisherRecipe).GetString();
                item.DisableTag(TagFinisherRecipe, skipValidate: true);
                if (IsOurRecipe(recipe) && ChemFinisherRecipe.GetRecipeById(recipe) != null)
                {
                    item.ModifyTag(MachineChemFinisher.SELECTED_CHEM_ID_TAG, delegate(TagState state)
                    {
                        state.Enable().SetString(recipe);
                    }, skipValidate: true);
                }
            }
        }

        // ------------------------------------------------------- used variants --

        public static void RegisterPrebuilt()
        {
            PreBuiltItemHelper.preBuiltItems[TobaccoIds.UsedPod] = CreateUsedPod;
            PreBuiltItemHelper.preBuiltItems[TobaccoIds.UsedRefill] = CreateUsedRefill;
            PreBuiltItemHelper.preBuiltItems[TobaccoIds.UsedPodDevice] = CreateUsedDevice;
        }

        public static void UnregisterPrebuilt()
        {
            PreBuiltItemHelper.preBuiltItems.Remove(TobaccoIds.UsedPod);
            PreBuiltItemHelper.preBuiltItems.Remove(TobaccoIds.UsedRefill);
            PreBuiltItemHelper.preBuiltItems.Remove(TobaccoIds.UsedPodDevice);
        }

        /// <summary>A pod someone else started: 1-3 uses left, mostly low purity.</summary>
        public static GameItem CreateUsedPod()
        {
            GameItem pod = DirectoryMaster.Item(TobaccoIds.Pod);
            int roll = RNG.GetRandomInt(0, 99);
            SetPodUses(pod, roll < 50 ? 1 : roll < 85 ? 2 : 3);
            SetPurity(pod, PodVolume, RandomUsedPurity());
            return pod;
        }

        public static GameItem CreateUsedRefill()
        {
            GameItem refill = DirectoryMaster.Item(TobaccoIds.Refill);
            SetPurity(refill, RefillVolume, RandomUsedPurity());
            return refill;
        }

        /// <summary>A second-hand device: worn (8-90 durability), empty about half the time.</summary>
        public static GameItem CreateUsedDevice()
        {
            GameItem device = DirectoryMaster.Item(TobaccoIds.PodDevice);
            DurabilityHelper.SetCurrentDurability(device, RNG.GetRandomInt(8, 90));
            if (RNG.Roll(55))
            {
                SetCharge(device, RNG.GetRandomInt(1, RefillUses), RNG.GetRandomDouble(35.0, 85.0));
            }
            return device;
        }

        /// <summary>What the Upper Level Pharmacist brings: new, full, near-pharma or pharma grade.</summary>
        public static GameItem CreateLuxuryDevice()
        {
            GameItem device = DirectoryMaster.Item(TobaccoIds.PodDevice);
            SetCharge(device, RefillUses, RNG.GetRandomDouble(85.0, 98.0));
            return device;
        }

        public static GameItem CreatePremiumRefill()
        {
            GameItem refill = DirectoryMaster.Item(TobaccoIds.Refill);
            SetPurity(refill, RefillVolume, new PurityRange(85, 97));
            return refill;
        }

        private struct PurityRange
        {
            public int min;
            public int max;

            public PurityRange(int min, int max)
            {
                this.min = min;
                this.max = max;
            }
        }

        /// <summary>Found and second-hand goods: junk to street standard, now and then better.</summary>
        private static PurityRange RandomUsedPurity()
        {
            int roll = RNG.GetRandomInt(0, 99);
            if (roll < 55)
            {
                return new PurityRange(30, 60);
            }
            if (roll < 92)
            {
                return new PurityRange(60, 80);
            }
            return new PurityRange(80, 90);
        }

        /// <summary>Replaces a pod's or refill's liquid with a random mix of the given purity.</summary>
        private static void SetPurity(GameItem item, int volume, PurityRange range)
        {
            ChemicalHelper.RemoveAllLiquid(item);
            ChemFinisherRecipe.SetCompositionByPurity(item, range.min, range.max, volume, TobaccoIds.LiquidNicotine);
            ChemicalProductHelper.GradeProduct(item);
        }

        // ------------------------------------------------------------ factories --

        public static GameItem CreatePod()
        {
            GameItem item = TobaccoItems.NewItem(TobaccoIds.Pod, TobaccoIds.SpritePod);
            item.name = TobaccoMod.L("item_nicotine_pod_name");
            item.shortDescription = TobaccoMod.L("item_nicotine_pod_desc", PodUses);
            item.flavorText = TobaccoMod.L("item_nicotine_pod_flavor");
            item.SetGameItemType("SUBSTANCE");
            AudioHelper.InitPlasticVial(item);
            InitNicotineProduct(item, PodVolume);
            SetPodUses(item, PodUses);
            item.mayActivateSlotItemFunc = (GameItem self, GameInventory _, SlotMarker __) => MayVape(self);
            item.canActivateSlotItemFunc = (GameItem self, GameInventory _, SlotMarker __) => MayVape(self) && GetPodUses(self) > 0;
            item.onActivateSlotItemFunc = (GameItem self, GameInventory _, SlotMarker __) => UsePod(self);
            return item;
        }

        public static GameItem CreateRefill()
        {
            GameItem item = TobaccoItems.NewItem(TobaccoIds.Refill, TobaccoIds.SpriteRefill);
            item.name = TobaccoMod.L("item_nicotine_refill_name");
            item.shortDescription = TobaccoMod.L("item_nicotine_refill_desc", RefillUses);
            item.flavorText = TobaccoMod.L("item_nicotine_refill_flavor");
            item.SetGameItemType("SUBSTANCE");
            item.unitValue = RefillValue;
            AudioHelper.InitPlasticVial(item);
            InitNicotineProduct(item, RefillVolume);
            // Select the refill and click the device, or drag the refill onto the device.
            item.maySelectSlotItemFunc = (GameItem s, GameInventory _, SlotMarker __) => GeneralHelper.IsItemOwned(s);
            item.canSelectSlotItemFunc = (GameItem s, GameInventory _, SlotMarker __) => GeneralHelper.IsItemOwned(s);
            item.mayThisTargetItemFunc = (GameItem s, GameItem t) => CanRefill(s, t);
            item.canThisTargetItemFunc = (GameItem s, GameItem t) => CanRefill(s, t);
            item.onItemTargetItemFunc = delegate(GameItem s, GameItem t)
            {
                if (CanRefill(s, t))
                {
                    Refill(s, t);
                }
            };
            return item;
        }

        public static GameItem CreateDevice()
        {
            GameItem item = TobaccoItems.NewItem(TobaccoIds.PodDevice, TobaccoIds.SpritePodDeviceEmpty);
            item.name = TobaccoMod.L("item_pod_device_name");
            item.shortDescription = TobaccoMod.L("item_pod_device_desc", RefillUses);
            item.flavorText = TobaccoMod.L("item_pod_device_flavor");
            item.SetGameItemType("SUBSTANCE");
            item.SetGameItemType("LUXURY_ITEM");
            AudioHelper.InitTinyMetal(item);
            DurabilityHelper.InitItemWithDurability(item, DeviceDurability);
            SetCharge(item, 0, 0.0);
            item.mayActivateSlotItemFunc = (GameItem self, GameInventory _, SlotMarker __) => MayVape(self);
            item.canActivateSlotItemFunc = (GameItem self, GameInventory _, SlotMarker __) => MayVape(self) && GetCharge(self) > 0 && !IsWornOut(self);
            item.onActivateSlotItemFunc = (GameItem self, GameInventory _, SlotMarker __) => UseDevice(self);
            // A refill, Electronic Parts or a Screwdriver used on the device: they are the
            // source, the device the target. The game also runs the source's own handler first
            // (the refill's, or the parts' and the screwdriver's vanilla lists, which ignore the
            // device), and the checks below are false again once that handler has done the job.
            item.mayItemTargetThisFunc = (GameItem source, GameItem self) => CanRefill(source, self) || CanRepair(source, self) || CanDisassemble(source, self);
            item.canItemTargetThisFunc = (GameItem source, GameItem self) => CanRefill(source, self) || CanRepair(source, self) || CanDisassemble(source, self);
            item.onItemTargetThisFunc = delegate(GameItem source, GameItem self)
            {
                if (CanRefill(source, self))
                {
                    Refill(source, self);
                }
                else if (CanRepair(source, self))
                {
                    Repair(source, self);
                }
                else if (CanDisassemble(source, self))
                {
                    Disassemble(self);
                }
            };
            return item;
        }

        /// <summary>A normal 3D Printer chip (data only), with the game's advanced chip picture.</summary>
        public static GameItem CreateDeviceChip()
        {
            GameItem item = ItemDirectory.CreateEmptyItem(TobaccoIds.PodDeviceChip).SetSpriteAndShape("Items/items_tool", "printer_chip4");
            ModHelper.SetSource(item, TobaccoMod.ModId, TobaccoMod.ModName);
            item.name = TobaccoMod.L("item_pod_chip_name", 1);
            item.shortDescription = TobaccoMod.L("item_pod_chip_desc");
            item.unitValue = ChipValue;
            item.EnableTag("PRINTER_CHIP_TAG");
            MachineProgressHelper.SetDualAdditionalRequiredItem(item, (TobaccoIds.Filament, ChipFilament), (TobaccoIds.ElectronicParts, ChipElectronics));
            MachineProgressHelper.InitProgressSourceItem(item, ChipWork, TobaccoIds.PodDevice, useDefaultTooltip: true, 1);
            AudioHelper.InitSmallModule(item);
            return item;
        }

        /// <summary>Street-standard nicotine, like the game's own chemical products when they are sold.</summary>
        private static void InitNicotineProduct(GameItem item, int volume)
        {
            ChemicalHelper.InitChemItem(item);
            ChemFinisherRecipe.SetCompositionByPurity(item, ChemicalProductHelper.STREET_STANDARD_GRADE, 80, volume, TobaccoIds.LiquidNicotine);
            ChemicalProductHelper.InitChemicalProduct(item, TobaccoIds.LiquidNicotine);
        }

        // ---------------------------------------------------------------- state --

        public static bool IsPod(GameItem item)
        {
            return item != null && item.identifier == TobaccoIds.Pod;
        }

        public static bool IsRefill(GameItem item)
        {
            return item != null && item.identifier == TobaccoIds.Refill;
        }

        public static bool IsDevice(GameItem item)
        {
            return item != null && item.identifier == TobaccoIds.PodDevice;
        }

        public static int GetPodUses(GameItem pod)
        {
            return pod.IsTag(TobaccoIds.TagPodUses) ? pod.GetTagReadonly(TobaccoIds.TagPodUses).GetInt() : 0;
        }

        /// <summary>Uses left; a half-used pod is worth less (the purity grade applies on top).</summary>
        public static void SetPodUses(GameItem pod, int uses)
        {
            pod.ModifyTag(TobaccoIds.TagPodUses, delegate(TagState state)
            {
                state.Enable().SetInt(uses);
            });
            pod.unitValue = Math.Max(1, (int)Math.Round((double)PodValue * uses / PodUses));
        }

        public static int GetCharge(GameItem device)
        {
            return device.IsTag(TobaccoIds.TagDeviceCharge) ? device.GetTagReadonly(TobaccoIds.TagDeviceCharge).GetInt() : 0;
        }

        public static double GetChargePurity(GameItem device)
        {
            return device.IsTag(TobaccoIds.TagDeviceChargePurity) ? device.GetTagReadonly(TobaccoIds.TagDeviceChargePurity).GetDouble() : 0.0;
        }

        public static bool IsWornOut(GameItem device)
        {
            return DurabilityHelper.GetRealDurability(device) <= 0;
        }

        /// <summary>
        /// Uses left in a device and their purity. Its value is the device plus the charge
        /// (the durability line then takes off up to half for wear), and the picture shows
        /// whether it holds anything.
        /// </summary>
        public static void SetCharge(GameItem device, int uses, double purity)
        {
            uses = Math.Max(0, uses);
            device.ModifyTag(TobaccoIds.TagDeviceCharge, delegate(TagState state)
            {
                state.Enable().SetInt(uses);
            });
            device.ModifyTag(TobaccoIds.TagDeviceChargePurity, delegate(TagState state)
            {
                state.Enable().SetDouble(uses > 0 ? purity : 0.0);
            });
            int charge = 0;
            if (uses > 0)
            {
                double grade = 1.0 + GradeFor(purity).modValue / 100.0;
                charge = Math.Max(0, (int)Math.Round(ChargeValuePerUse * uses * grade));
            }
            device.unitValue = DeviceValue + charge;
            device.SetSpriteAndShapeFromMod(TobaccoMod.ModId, uses > 0 ? TobaccoIds.SpritePodDevice : TobaccoIds.SpritePodDeviceEmpty);
        }

        /// <summary>The game's own purity grades (thresholds of ChemicalProductHelper.GradeProduct).</summary>
        public static ItemCondition GradeFor(double purity)
        {
            if (purity >= 99.0)
            {
                return ItemConditionList.CreateLabPure();
            }
            if (purity >= 90.0)
            {
                return ItemConditionList.CreatePharmaGrade();
            }
            if (purity >= 80.0)
            {
                return ItemConditionList.CreateNearPharma();
            }
            if (purity >= 60.0)
            {
                return ItemConditionList.CreateStreetStandard();
            }
            if (purity >= 45.0)
            {
                return ItemConditionList.CreateCutProduct();
            }
            if (purity >= 30.0)
            {
                return ItemConditionList.CreateJunkGrade();
            }
            return ItemConditionList.CreateStarchGrade();
        }

        // ------------------------------------------------------------------ use --

        private static bool MayVape(GameItem item)
        {
            return GeneralHelper.IsItemOwned(item) && HealthData.CanUseNicotine();
        }

        private static void UsePod(GameItem pod)
        {
            if (!MayVape(pod) || GetPodUses(pod) <= 0)
            {
                return;
            }
            Vape(ChemicalProductHelper.GetPurity(pod));
            int left = GetPodUses(pod) - 1;
            if (left <= 0)
            {
                pod.Destroy();
            }
            else
            {
                SetPodUses(pod, left);
            }
        }

        private static void UseDevice(GameItem device)
        {
            if (!MayVape(device) || GetCharge(device) <= 0 || IsWornOut(device))
            {
                return;
            }
            double purity = GetChargePurity(device);
            Vape(purity);
            SetCharge(device, GetCharge(device) - 1, purity);
            DurabilityHelper.ChangeDurability(device, -1);
        }

        /// <summary>
        /// HealthData.ConsumeNicotine, with the purity rules the game applies to narcotics
        /// (HealthData.ConsumeNarcotic): below 30% nothing happens, better grades last longer,
        /// and the message says so. The same two lines as ConsumeNicotine, with our message.
        /// </summary>
        private static void Vape(double purity)
        {
            HealthData health = PlayerStore.Instance != null ? PlayerStore.Instance.healthData : null;
            if (health == null)
            {
                return;
            }
            if (purity < 30.0)
            {
                Notify("health_addiction_suppressed_none");
                return;
            }
            int bonus = PurityBonus(purity);
            health.daysSinceNicotineConsumption = -(NicotinePerUse + bonus);
            health.RefreshAddictionPenaltyFeatures();
            Notify(bonus > 0 ? "health_addiction_suppressed_strong"
                : bonus < 0 ? "health_addiction_suppressed_weak"
                : "health_addiction_suppressed");
        }

        /// <summary>The same steps as the game's HealthData.GetNarcoticPurityBonus.</summary>
        private static int PurityBonus(double purity)
        {
            if (purity >= 99.0)
            {
                return 3;
            }
            if (purity >= 90.0)
            {
                return 2;
            }
            if (purity >= 80.0)
            {
                return 1;
            }
            if (purity >= 60.0)
            {
                return 0;
            }
            if (purity >= 45.0)
            {
                return -1;
            }
            return -2;
        }

        private static void Notify(string mechanicKey)
        {
            if (StoreUIManager.Instance != null)
            {
                StoreUIManager.Instance.Notify(LocHelper.GetLocalizedMechanic(mechanicKey));
            }
        }

        // -------------------------------------------------------------- refills --

        private static bool CanRefill(GameItem refill, GameItem device)
        {
            return refill != null
                && device != null
                && refill != device
                && IsRefill(refill)
                && IsDevice(device)
                && GetCharge(device) <= 0
                && !IsWornOut(device)
                && GeneralHelper.IsItemOwned(refill, device);
        }

        private static void Refill(GameItem refill, GameItem device)
        {
            double purity = ChemicalProductHelper.GetPurity(refill);
            refill.Destroy();
            SetCharge(device, RefillUses, purity);
        }

        // -------------------------------------------------------------- repairs --

        public static bool IsWorn(GameItem device)
        {
            return DurabilityHelper.GetRealDurability(device) < DurabilityHelper.GetMaxDurability(device);
        }

        /// <summary>Electronic Parts (Common) on a device that has lost durability, both yours.</summary>
        public static bool CanRepair(GameItem part, GameItem device)
        {
            return part != null
                && device != null
                && part != device
                && part.identifier == TobaccoIds.ElectronicParts
                && IsDevice(device)
                && IsWorn(device)
                && GeneralHelper.IsItemOwned(part, device);
        }

        /// <summary>One part (one unit of a stack) gives back RepairPerPart durability, up to the maximum.</summary>
        private static void Repair(GameItem part, GameItem device)
        {
            if (part.unitCount > 1)
            {
                part.SetAmount(part.unitCount - 1);
            }
            else
            {
                part.Destroy();
            }
            DurabilityHelper.ChangeDurability(device, RepairPerPart);
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.Play2(AudioHelper.MODDING1);
            }
        }

        // -------------------------------------------------------- disassembling --

        /// <summary>A Screwdriver on a device, both yours (the parts need somewhere to go).</summary>
        public static bool CanDisassemble(GameItem tool, GameItem device)
        {
            return tool != null
                && device != null
                && tool != device
                && tool.identifier == TobaccoIds.Screwdriver
                && IsDevice(device)
                && device.parentInventory != null
                && GeneralHelper.IsItemOwned(tool, device);
        }

        /// <summary>Like the game's GunHelper.DisassembleWeapon: the parts go where the device was.</summary>
        private static void Disassemble(GameItem device)
        {
            GameInventory inventory = device.parentInventory;
            if (inventory == null)
            {
                return;
            }
            device.Destroy();
            for (int i = 0; i < SalvageElectronics; i++)
            {
                GraphUtils.EmporiumTryAdd(inventory, DirectoryMaster.Item(TobaccoIds.ElectronicParts));
            }
            for (int i = 0; i < SalvageFilament; i++)
            {
                GraphUtils.EmporiumTryAdd(inventory, DirectoryMaster.Item(TobaccoIds.Filament));
            }
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.Play2(AudioHelper.MODDING_PLASTIC1);
            }
        }
    }
}
