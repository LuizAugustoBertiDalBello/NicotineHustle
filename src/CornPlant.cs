using System;

namespace TobaccoExpansion
{
    /// <summary>
    /// Corn. A harvest gives ears of corn (food: animals eat them, and they pop into popcorn on
    /// a Heating Plate) and bundles of dried husks for rolling corn husk cigarettes
    /// ("paieiros"). Plain data in PlantRegistry, like the tobacco crop.
    /// </summary>
    internal static class CornPlant
    {
        // 8 work per night at base speed: 24 work is about 3 nights.
        public const int RequiredProgress = 24;

        // Ears (and as many husk bundles) per harvest, before health and traits.
        public const int HarvestQuantity = 3;

        public static void Register()
        {
            PlantRegistry.Add(new PlantDefinition(TobaccoIds.CornSeed, "Corn", TobaccoIds.CornHusks, RequiredProgress, HarvestQuantity)
                .Nutriment(200, 100, 50)
                .Contaminant(1.0)
                .Water(120)
                .ReturnsSeeds()
                .Innate("hardy")
                .Innate("bountiful")
                .OnHarvest(Harvest));
        }

        /// <summary>Called once our localization is loaded, to show a translated name.</summary>
        public static void Relabel()
        {
            PlantDefinition plant = PlantRegistry.Get(TobaccoIds.CornSeed);
            if (plant != null)
            {
                plant.displayName = TobaccoMod.L("plant_corn_name");
            }
        }

        private static void Harvest(PlantHarvestContext ctx)
        {
            PlantHarvest.SizeSplit split = PlantHarvest.SplitByHealth(ctx.harvestCount, ctx.health, reduceCount: true, allowHuge: false);
            int ears = Math.Max(1, split.Total);
            ctx.OutputById(TobaccoIds.CornEar, ears);
            ctx.OutputById(TobaccoIds.CornHusks, ears);
            ctx.OutputById(TobaccoIds.CornSeed, TobaccoPlant.SeedReturn(ctx.health));
        }
    }
}
