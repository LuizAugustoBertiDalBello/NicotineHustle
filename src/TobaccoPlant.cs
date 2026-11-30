using System;

namespace TobaccoExpansion
{
    /// <summary>
    /// The tobacco crop. Hydroponic plants are plain data in PlantRegistry, so no patch
    /// is needed: the machine, the Plant Analyser and the genetics all read it from there.
    /// </summary>
    internal static class TobaccoPlant
    {
        // The machine adds 8 work per night at base speed: 30 work is about 4 nights.
        public const int RequiredProgress = 30;

        public const int HarvestQuantity = 8;

        public static void Register()
        {
            PlantRegistry.Add(new PlantDefinition(TobaccoIds.Seed, "Tobacco", TobaccoIds.Leaf, RequiredProgress, HarvestQuantity)
                .Nutriment(250, 100, 60)
                .Contaminant(1.1)
                .Water(150)
                .ReturnsSeeds()
                .Innate("thirsty")
                .Innate("fertile")
                .OnHarvest(Harvest));
        }

        /// <summary>Called once our localization is loaded, to show a translated name.</summary>
        public static void Relabel()
        {
            PlantDefinition plant = PlantRegistry.Get(TobaccoIds.Seed);
            if (plant != null)
            {
                plant.displayName = TobaccoMod.L("plant_tobacco_name");
            }
        }

        private static void Harvest(PlantHarvestContext ctx)
        {
            // Low health means fewer leaves, like Kotton.
            PlantHarvest.SizeSplit split = PlantHarvest.SplitByHealth(ctx.harvestCount, ctx.health, reduceCount: true, allowHuge: false);
            ctx.OutputById(TobaccoIds.Leaf, Math.Max(1, split.Total));
            ctx.OutputById(TobaccoIds.Seed, SeedReturn(ctx.health));
        }

        /// <summary>Seeds given back by a harvest (tobacco and corn): 1 or 2, by plant health.</summary>
        internal static int SeedReturn(int health)
        {
            if (health <= 50)
            {
                return 1;
            }
            if (health <= 80)
            {
                return RNG.Roll(50) ? 2 : 1;
            }
            return 2;
        }
    }
}
