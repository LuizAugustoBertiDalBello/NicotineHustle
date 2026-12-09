using System;

namespace NicotineHustle
{
    /// <summary>
    /// Nicotine from your own tobacco, with the game's chemistry machines and the same steps
    /// as its coffee-to-caffeine chain:
    ///
    ///  1. Blender: tobacco leaves are blendable (BLENDABLE_TAG). Each one pours water,
    ///     Tobacco Mush, plant matter and a little dirt into the container; cured and
    ///     fermented leaves carry more mush than green ones.
    ///  2. Heating Plate: heated with alcohol (50 °C or more, below its 78 °C boiling point)
    ///     the mush turns into Nicotine and plant matter. Hot water (80 °C or more) works too,
    ///     with a much smaller yield. Both need enough solvent for the mush being processed.
    ///  3. The game's own filters and Evaporator clean it: plant matter is coarse (Kotton
    ///     fabric catches it), nicotine is fine and does not evaporate.
    ///  4. Chem Finisher: two new recipes (TobaccoPods) turn dry nicotine into pods and refills.
    ///
    /// Liquids are plain data: the game keeps them in Liquid.Liquids / Liquid.LiquidDict and
    /// every machine, scanner and tooltip loops over that list, so adding ours there is all
    /// it takes. They are added when the item directory is built (a scene is loading), after
    /// the game's and our localization have loaded, and before any item factory runs.
    /// </summary>
    internal static class TobaccoExtraction
    {
        /// <summary>What one leaf pours into the Blender, in microlitres (the game's unit).</summary>
        private struct LeafContent
        {
            public int water;
            public int mush;
            public int plantMatter;
            public int dirt;

            public LeafContent(int water, int mush, int plantMatter, int dirt)
            {
                this.water = water;
                this.mush = mush;
                this.plantMatter = plantMatter;
                this.dirt = dirt;
            }
        }

        private static readonly LeafContent GreenLeaf = new LeafContent(2500, 900, 600, 100);
        private static readonly LeafContent CuredLeaf = new LeafContent(300, 1500, 500, 100);
        private static readonly LeafContent FermentedLeaf = new LeafContent(300, 1900, 400, 100);

        // Extraction, modelled on ChemicalHelper.HandleCoffeeBeanExtractionSolvent/Water:
        // each second a share of the mush is processed; the yield is the part of it that
        // becomes nicotine (the rest is plant matter) and drops when the solvent runs short.
        public const double AlcoholMinTemp = 50.0;
        public const double WaterMinTemp = 80.0;
        private const double AlcoholRate = 0.15;
        private const double AlcoholYield = 0.6;
        private const double WaterRate = 0.05;
        private const double WaterYield = 0.15;
        private const double SolventRatioForFullYield = 5.0;

        private const string TempTag = "CONTAINER_TEMP_TAG";
        private const string PartWater = "CURRENT_PART_WATER";
        private const string PartAlcohol = "CURRENT_PART_ALCOHOL";
        private const string PartPlantMatter = "CURRENT_PART_PLANT_MATTER";
        private const string PartPhysicalContaminant = "CURRENT_PART_PHYSICAL_CONTAMINANT";

        // ------------------------------------------------------------- liquids --

        /// <summary>Adds our two liquids to the game's list (once; later calls refresh the names).</summary>
        public static void RegisterLiquids()
        {
            Register(TobaccoIds.LiquidMush, TobaccoIds.PartMush, "liquid_tobacco_mush", particleSize: 200, color: "5c4a2e");
            Register(TobaccoIds.LiquidNicotine, TobaccoIds.PartNicotine, "liquid_nicotine", particleSize: 5, color: "c9a646");
        }

        private static void Register(string id, string currentPart, string nameKey, int particleSize, string color)
        {
            Liquid liquid;
            if (Liquid.LiquidDict.TryGetValue(id, out liquid))
            {
                liquid.displayName = TobaccoMod.L(nameKey);
                return;
            }
            // The same base values as the game's coffee mush (coarse, particle 200) and
            // caffeine (fine, particle 5). Neither boils, so the Evaporator leaves them.
            liquid = new Liquid
            {
                identifier = id,
                part = "PART_" + id.ToUpperInvariant(),
                currentPart = currentPart,
                displayName = TobaccoMod.L(nameKey),
                baseMaxPurityFromMachine = 12,
                basePurifierRemoveAmount = 4000,
                particleSize = particleSize,
                color = color
            };
            Liquid.Liquids.Add(liquid);
            Liquid.LiquidDict[id] = liquid;
        }

        // -------------------------------------------------------------- leaves --

        /// <summary>
        /// Makes a leaf blendable and fills in its content for its curing stage. Called by the
        /// leaf factory, when the stage changes, and after loading (leaves saved by older
        /// versions have none of these tags: a save keeps the tags it had, not the factory's).
        /// </summary>
        public static void SetupLeaf(GameItem leaf)
        {
            if (!TobaccoCuring.IsLeaf(leaf))
            {
                return;
            }
            leaf.EnableTag(ChemicalHelper.CHEM_ITEM_TAG, skipValidate: true);
            leaf.EnableTag(ChemicalHelper.BLENDABLE_TAG, skipValidate: true);
            LeafContent content = TobaccoCuring.IsFermented(leaf) ? FermentedLeaf
                : TobaccoCuring.IsCured(leaf) ? CuredLeaf
                : GreenLeaf;
            SetPart(leaf, PartWater, content.water);
            SetPart(leaf, TobaccoIds.PartMush, content.mush);
            SetPart(leaf, PartPlantMatter, content.plantMatter);
            SetPart(leaf, PartPhysicalContaminant, content.dirt);
        }

        // ---------------------------------------------------------- extraction --

        /// <summary>
        /// Runs before the game's ChemicalHelper.HandleTemperatureReaction (ExtractionPatch),
        /// every second for each liquid container and 360 times a night. The game then sees the
        /// container still holds liquid and refreshes its tooltip and sprite itself.
        /// </summary>
        public static void React(GameItem container)
        {
            if (container == null || GetPart(container, TobaccoIds.PartMush) <= 0)
            {
                return;
            }
            double temperature = container.GetTagReadonly(TempTag).GetDouble();
            if (temperature >= AlcoholMinTemp)
            {
                Extract(container, PartAlcohol, AlcoholRate, AlcoholYield);
            }
            if (temperature >= WaterMinTemp)
            {
                Extract(container, PartWater, WaterRate, WaterYield);
            }
        }

        private static void Extract(GameItem container, string solventPart, double rate, double maxYield)
        {
            int mush = GetPart(container, TobaccoIds.PartMush);
            int solvent = GetPart(container, solventPart);
            if (mush <= 0 || solvent <= 0)
            {
                return;
            }
            int processed = Math.Min(mush, Math.Max(1, (int)Math.Round(mush * rate)));
            double ratio = (double)solvent / processed;
            double yield = ratio >= SolventRatioForFullYield ? maxYield : Math.Max(0.0, maxYield * ratio / SolventRatioForFullYield);
            int nicotine = (int)Math.Round(processed * yield);
            SetPart(container, TobaccoIds.PartMush, mush - processed);
            AddPart(container, TobaccoIds.PartNicotine, nicotine);
            AddPart(container, PartPlantMatter, processed - nicotine);
        }

        // ------------------------------------------------------------- helpers --

        private static int GetPart(GameItem item, string part)
        {
            return item.GetTagReadonly(part).GetInt();
        }

        private static void SetPart(GameItem item, string part, int amount)
        {
            item.ModifyTag(part, delegate(TagState state)
            {
                state.Enable().SetInt(Math.Max(0, amount));
            }, skipValidate: true);
        }

        private static void AddPart(GameItem item, string part, int amount)
        {
            if (amount != 0)
            {
                SetPart(item, part, GetPart(item, part) + amount);
            }
        }
    }
}
