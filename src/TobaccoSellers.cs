using System;

namespace NicotineHustle
{
    /// <summary>
    /// The mod's goods are sold by the game's own sellers, not on the Wild Network. A seller
    /// puts their goods on the front counter in the end action of their greeting dialogue
    /// (PlayerStore.AddDirectSellingItemToTable); SellerStockPatch wraps that action on each
    /// seller below so our goods come with theirs.
    ///
    ///  * Retired Farmer (weekly, sells seeds and hydroponic gear): tobacco seeds, a corn
    ///    seed and rolling papers, every visit, sometimes a Humidor (1.7.0), and (1.7.1) the
    ///    Cigar Mold on half his visits while the player owns none. His counter is already full
    ///    of vanilla stock, so ours goes on first: added last, it would be thrown away for lack
    ///    of room.
    ///  * Hydroponic Farmer and the small farmers (nearly empty counter): chances of seeds,
    ///    papers, corn husks, ears of corn, green leaves, the Cigar Mold and (Hydroponic Farmer,
    ///    1.7.0) a Humidor. The Hydroponic Farmer is no random visitor: in 0.46D he only comes
    ///    through the Seller Referral Service, as one of the four sellers it sends.
    ///  * Shady Farmer (chemist path): cured and fermented leaves, sometimes the mold.
    ///  * The general Scavenger (1.7.1): sometimes a second-hand Cigar Mold, so a store off the
    ///    chemist path without the Retired Farmer can still find one.
    ///  * Retired Gunsmith (weekly, sells the 3D Printer and its chips): the fake-box chip.
    ///
    /// 1.7.0, nicotine pods (TobaccoPods):
    ///  * Lower Level Chemist (random visitor, sells caffeine pills): disposable pods, refills,
    ///    the Luxury Pod Device chip, now and then a new device. His barter variant may add two
    ///    pods to the bundle he trades for food.
    ///  * Upper Level Pharmacist (random visitor, everything he brings is stolen): a new,
    ///    full Luxury Pod Device and premium refills, stolen like the rest of his goods.
    ///  * Retired Chemist (weekly, sells the chemistry machines): pods, a refill and the chip,
    ///    but only when his counter has room left after his own stock. It is usually full of
    ///    machines, and the base game's goods come first.
    ///  * Scavengers (the general one and the supplier ones): second-hand pods, refills and
    ///    devices in random states: few uses left, worn devices, low purity.
    /// </summary>
    internal static class TobaccoSellers
    {
        private enum LeafStage
        {
            Green,
            Cured,
            Fermented
        }

        /// <summary>Chance that the Retired Farmer brings a Cigar Mold, while the player owns none.</summary>
        public const int RetiredFarmerMoldChance = 50;

        /// <summary>Chance that the general Scavenger brings a second-hand Cigar Mold.</summary>
        public const int ScavengerMoldChance = 20;

        /// <summary>
        /// Retired Farmer: a small, sure supply (5 cells of counter, 9 with a humidor, 4 more
        /// with a mold).
        /// </summary>
        public static void RetiredFarmerStock()
        {
            Offer(TobaccoIds.Seed, 2);
            Offer(TobaccoIds.CornSeed, 1);
            Offer(TobaccoIds.Papers, 2);
            if (RNG.Roll(35))
            {
                Offer(TobaccoIds.Humidor, 1);
            }
            // The one tobacco seller any store can unlock (Wild Network, Hydroponic): until the
            // player has a mold, he brings one now and then. Once they own one he stops, so his
            // hydroponic gear keeps its room on the counter.
            if (RNG.Roll(RetiredFarmerMoldChance) && !PlayerOwns(TobaccoIds.CigarMold))
            {
                Offer(TobaccoIds.CigarMold, 1);
            }
        }

        /// <summary>Hydroponic Farmer ("farmer_standard"): sells his produce, plus some of ours.</summary>
        public static void HydroponicFarmerStock()
        {
            if (RNG.Roll(60))
            {
                Offer(TobaccoIds.Seed, RNG.GetRandomInt(1, 2));
            }
            if (RNG.Roll(40))
            {
                Offer(TobaccoIds.CornSeed, RNG.GetRandomInt(1, 2));
            }
            if (RNG.Roll(50))
            {
                Offer(TobaccoIds.Papers, 1);
            }
            if (RNG.Roll(35))
            {
                Offer(TobaccoIds.CornHusks, 1);
            }
            if (RNG.Roll(35))
            {
                OfferLeaves(RNG.GetRandomInt(2, 3), LeafStage.Green);
            }
            if (RNG.Roll(35))
            {
                Offer(TobaccoIds.CornEar, RNG.GetRandomInt(2, 3));
            }
            if (RNG.Roll(15))
            {
                Offer(TobaccoIds.CigarMold, 1);
            }
            if (RNG.Roll(25))
            {
                Offer(TobaccoIds.Humidor, 1);
            }
        }

        /// <summary>The small farmer who brings a crate of nutrifruit.</summary>
        public static void FarmerMinorStock()
        {
            if (RNG.Roll(40))
            {
                OfferLeaves(2, LeafStage.Green);
            }
            if (RNG.Roll(30))
            {
                Offer(TobaccoIds.CornHusks, 1);
            }
            if (RNG.Roll(30))
            {
                Offer(TobaccoIds.CornEar, 2);
            }
        }

        /// <summary>The farmer of the seed-buying event.</summary>
        public static void FarmerSeedClientStock()
        {
            if (RNG.Roll(40))
            {
                OfferLeaves(RNG.GetRandomInt(1, 2), LeafStage.Green);
            }
            if (RNG.Roll(25))
            {
                Offer(TobaccoIds.Seed, 1);
            }
        }

        /// <summary>Shady Farmer: dark tobacco for whoever has no AgeWell.</summary>
        public static void ShadyFarmerStock()
        {
            if (RNG.Roll(50))
            {
                OfferLeaves(RNG.GetRandomInt(1, 2), LeafStage.Fermented);
            }
            if (RNG.Roll(30))
            {
                OfferLeaves(2, LeafStage.Cured);
            }
            if (RNG.Roll(20))
            {
                Offer(TobaccoIds.CigarMold, 1);
            }
        }

        /// <summary>Retired Gunsmith: the fake Hemingway box chip, next to his other chips.</summary>
        public static void RetiredGunsmithStock()
        {
            Offer(TobaccoIds.BoxPrinterChip, 1);
        }

        // ------------------------------------------------------------ 1.7.0 pods --

        /// <summary>Lower Level Chemist: street-grade pods next to his caffeine pills.</summary>
        public static void LowerLevelChemistStock()
        {
            if (RNG.Roll(60))
            {
                Offer(TobaccoIds.Pod, RNG.GetRandomInt(1, 2) + (StoreStation.GetDayCounter() >= 20 ? 1 : 0));
            }
            if (RNG.Roll(30))
            {
                Offer(TobaccoIds.Refill, 1);
            }
            if (RNG.Roll(20))
            {
                Offer(TobaccoIds.PodDeviceChip, 1);
            }
            if (RNG.Roll(8))
            {
                Offer(TobaccoIds.PodDevice, 1);
            }
        }

        /// <summary>The Lower Level Chemist's barter: sometimes two pods in the bundle.</summary>
        public static void ChemistBarterStock()
        {
            if (RNG.Roll(35))
            {
                Offer(TobaccoIds.Pod, 2);
            }
        }

        /// <summary>Upper Level Pharmacist: luxury goods, stolen like everything he sells.</summary>
        public static void UpperLevelPharmacistStock()
        {
            if (RNG.Roll(30))
            {
                OfferStolen(TobaccoPods.CreateLuxuryDevice());
            }
            if (RNG.Roll(30))
            {
                int count = RNG.GetRandomInt(1, 2);
                for (int i = 0; i < count; i++)
                {
                    OfferStolen(TobaccoPods.CreatePremiumRefill());
                }
            }
        }

        /// <summary>Retired Chemist: added after his own stock, so it only shows if there is room.</summary>
        public static void RetiredChemistStock()
        {
            if (RNG.Roll(50))
            {
                Offer(TobaccoIds.PodDeviceChip, 1);
            }
            Offer(TobaccoIds.Pod, 2);
            if (RNG.Roll(50))
            {
                Offer(TobaccoIds.Refill, 1);
            }
        }

        /// <summary>
        /// The general scavenger: whatever pods turned up, in whatever state, and now and then a
        /// Cigar Mold, second-hand as its flavor text says. He visits every store, so he is how
        /// a player off the chemist path finds one without the Retired Farmer.
        /// </summary>
        public static void ScavengerStock()
        {
            // First, so a full hand of pods never leaves the mold without room on the counter.
            if (RNG.Roll(ScavengerMoldChance))
            {
                Offer(TobaccoIds.CigarMold, 1);
            }
            if (RNG.Roll(35))
            {
                OfferBuilt(TobaccoPods.CreateUsedPod, RNG.GetRandomInt(1, 2));
            }
            if (RNG.Roll(15))
            {
                OfferBuilt(TobaccoPods.CreateUsedDevice, 1);
            }
            if (RNG.Roll(10))
            {
                OfferBuilt(TobaccoPods.CreateUsedRefill, 1);
            }
        }

        /// <summary>The supplier scavengers (food, household, material, medical).</summary>
        public static void ScavengerSupplierStock()
        {
            if (RNG.Roll(25))
            {
                OfferBuilt(TobaccoPods.CreateUsedPod, 1);
            }
            if (RNG.Roll(8))
            {
                OfferBuilt(TobaccoPods.CreateUsedDevice, 1);
            }
        }

        /// <summary>
        /// Wraps the end action of a seller's greeting so <paramref name="stock"/> runs with it,
        /// before or after the seller's own goods. Our part can never break the vanilla visit.
        /// </summary>
        public static void Attach(StoreClient client, Action stock, bool beforeVanilla)
        {
            Dialogue dialogue = FindEndActionDialogue(client?.mainDialogue);
            if (dialogue == null)
            {
                TobaccoMod.Warn("seller '" + client?.identifier + "' has no greeting end action; tobacco goods not added.");
                return;
            }
            Action vanilla = dialogue.endAction;
            dialogue.endAction = delegate
            {
                if (beforeVanilla)
                {
                    Run(stock, client);
                    vanilla?.Invoke();
                }
                else
                {
                    vanilla?.Invoke();
                    Run(stock, client);
                }
            };
        }

        /// <summary>
        /// Barter sellers put their goods on the counter in their offer's onInstance action
        /// (BarterOffer.InstanciateOffer), and the deal covers what is there: ours goes in
        /// right after theirs.
        /// </summary>
        public static void AttachBarter(StoreClient client, Action stock)
        {
            BarterOffer offer = client?.barterOffer;
            if (offer == null)
            {
                TobaccoMod.Warn("barter seller '" + client?.identifier + "' has no offer; pods not added.");
                return;
            }
            Action vanilla = offer.onInstance;
            offer.onInstance = delegate
            {
                vanilla?.Invoke();
                Run(stock, client);
            };
        }

        /// <summary>The last dialogue of the greeting chain that has an end action.</summary>
        private static Dialogue FindEndActionDialogue(Dialogue start)
        {
            Dialogue found = null;
            Dialogue dialogue = start;
            for (int i = 0; dialogue != null && i < 64; i++)
            {
                if (dialogue.endAction != null)
                {
                    found = dialogue;
                }
                dialogue = dialogue.nextDialogue;
            }
            return found;
        }

        private static void Run(Action stock, StoreClient client)
        {
            try
            {
                stock();
            }
            catch (Exception e)
            {
                TobaccoMod.Warn("could not add tobacco goods for '" + client?.identifier + "': " + e);
            }
        }

        /// <summary>
        /// Whether the player owns an item anywhere in the store (counters, shelves, storage,
        /// inside containers): the game's own check, PlayerStore.IsPlayerOwnThisItem.
        /// </summary>
        private static bool PlayerOwns(string itemId)
        {
            return PlayerStore.Instance != null && PlayerStore.Instance.IsPlayerOwnThisItem(itemId);
        }

        private static void Offer(string itemId, int count)
        {
            if (PlayerStore.Instance == null)
            {
                return;
            }
            for (int i = 0; i < count; i++)
            {
                // The game's own call: skips the offer quietly when the counter is full.
                PlayerStore.Instance.AddDirectSellingItemToTable(itemId);
            }
        }

        /// <summary>Items with a random state (TobaccoPods' "used" builders).</summary>
        private static void OfferBuilt(Func<GameItem> build, int count)
        {
            if (PlayerStore.Instance == null)
            {
                return;
            }
            for (int i = 0; i < count; i++)
            {
                GameItem item = build();
                if (item != null)
                {
                    PlayerStore.Instance.AddDirectSellingItemToTable(item);
                }
            }
        }

        /// <summary>Like the Upper Level Pharmacist's own goods: not yours, and stolen.</summary>
        private static void OfferStolen(GameItem item)
        {
            if (PlayerStore.Instance == null || item == null)
            {
                return;
            }
            PlayerStore.Instance.AddDirectSellingItemToTable(item, isOwend: false, isStolen: true);
        }

        private static void OfferLeaves(int count, LeafStage stage)
        {
            if (PlayerStore.Instance == null)
            {
                return;
            }
            for (int i = 0; i < count; i++)
            {
                GameItem leaf = DirectoryMaster.Item(TobaccoIds.Leaf);
                if (leaf == null)
                {
                    return;
                }
                if (stage == LeafStage.Cured)
                {
                    TobaccoCuring.MakeCured(leaf);
                }
                else if (stage == LeafStage.Fermented)
                {
                    TobaccoCuring.MakeFermented(leaf);
                }
                PlayerStore.Instance.AddDirectSellingItemToTable(leaf);
            }
        }
    }
}
