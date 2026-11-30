namespace TobaccoExpansion
{
    /// <summary>
    /// Every string id the mod uses, in one place. Item ids are what save files store,
    /// so do not rename them once people play with the mod.
    /// </summary>
    internal static class TobaccoIds
    {
        // Item ids (the "tbx_" prefix keeps them from colliding with vanilla or other mods).
        public const string Seed = "tbx_tobacco_seed";
        public const string Leaf = "tbx_tobacco_leaf";
        public const string Papers = "tbx_rolling_papers";
        public const string Cigarettes = "tbx_hand_rolled_cigarettes";
        public const string CounterfeitBox = "tbx_counterfeit_box";
        public const string BoxPrinterChip = "tbx_printer_chip_box";
        // 1.3.0
        public const string CubanCigarettes = "tbx_cuban_cigarettes";
        public const string CornSeed = "tbx_corn_seed";
        public const string CornHusks = "tbx_corn_husks";
        public const string HuskCigarettes = "tbx_husk_cigarettes";   // "paieiros" (palheiros)
        public const string Cigar = "tbx_cigar";
        public const string CubanCigar = "tbx_cuban_cigar";
        public const string CigarMold = "tbx_cigar_mold";
        // 1.5.0
        public const string CornEar = "tbx_corn_ear";
        public const string Popcorn = "tbx_popcorn";
        // 1.5.1
        public const string CornKernels = "tbx_corn_kernels";
        public const string KernelBottle = "tbx_kernel_bottle";
        public const string PopcornBottle = "tbx_popcorn_bottle";

        // Vanilla item ids the mod uses.
        public const string Filament = "printer_plastic";          // 3D Printing Filament
        public const string HemingwayPack = "packet_red_cigarette"; // Pack of Hemingway Cigarettes

        // Sprite keys = PNG file names in Textures/Items.
        public const string SpriteSeed = "tbx_tobacco_seed";
        public const string SpriteLeafGreen = "tbx_tobacco_leaf";
        public const string SpriteLeafCured = "tbx_tobacco_leaf_cured";
        public const string SpriteLeafFermented = "tbx_tobacco_leaf_fermented";
        public const string SpritePapers = "tbx_rolling_papers";
        public const string SpriteCigarettes = "tbx_hand_rolled_cigarettes";
        public const string SpriteIcon = "tbx_icon_tobacco";
        public const string SpriteCounterfeitBox = "tbx_counterfeit_box";
        public const string SpriteCubanCigarettes = "tbx_cuban_cigarettes";
        public const string SpriteCornSeed = "tbx_corn_seed";
        public const string SpriteCornHusks = "tbx_corn_husks";
        public const string SpriteHuskCigarettes = "tbx_husk_cigarettes";
        public const string SpriteCigar = "tbx_cigar";
        public const string SpriteCubanCigar = "tbx_cuban_cigar";
        public const string SpriteCigarMold = "tbx_cigar_mold";
        public const string SpriteCornEar = "tbx_corn_ear";
        public const string SpritePopcorn = "tbx_popcorn";
        public const string SpriteCornKernels = "tbx_corn_kernels";
        public const string SpriteKernelBottle = "tbx_kernel_bottle";
        public const string SpritePopcornBottle = "tbx_popcorn_bottle";
        public const string SpriteIconCorn = "tbx_icon_corn";
        public const string SpriteIconCigar = "tbx_icon_cigar";
        // The three tbx_icon_* pictures were the Wild Network icons; unused since 1.4.0,
        // kept for a Workshop page or a future use.

        // The hydroponic machine draws the growing crop by loading "<harvest item id>_p"
        // from its own atlas; HydroponicPlantSpritePatch answers that request with ours.
        public const string SpritePlantOverlay = Leaf + "_p";
        public const string SpriteCornOverlay = CornHusks + "_p";

        // Small pictures drawn on the AgeWell's shelves, in place of a wine bottle end.
        public const string SpriteRackLeaf = "tbx_rack_leaf";
        public const string SpriteRackLeafCured = "tbx_rack_leaf_cured";
        public const string SpriteRackLeafFermented = "tbx_rack_leaf_fermented";
        public const string SpriteRackCigar = "tbx_rack_cigar";

        // Vanilla item id of the AgeWell (MachineWineRack.AgeWell in the game code).
        public const string AgeWell = "wine_rack";

        // Vanilla item id of the Heating Plate (MachineHeatingPlate.HeatingPlate).
        public const string HeatingPlate = "heating_plate";

        // Item tags (saved with the item).
        public const string TagLeaf = "TBX_TOBACCO_LEAF";
        public const string TagCuringNights = "TBX_CURING_NIGHTS";
        public const string TagCured = "TBX_CURED";
        public const string TagPapersLeft = "TBX_PAPERS_LEFT";
        // 1.3.0
        public const string TagFermentDays = "TBX_FERMENT_DAYS";
        public const string TagFermented = "TBX_FERMENTED";
        public const string TagHusksLeft = "TBX_HUSKS_LEFT";
        public const string TagCigar = "TBX_CIGAR";
        // 1.3.0-1.4.0 molds counted loaded leaves in these two tags; 1.5.0 turns them back into leaves.
        public const string TagMoldLeaves = "TBX_MOLD_LEAVES";
        public const string TagMoldFermented = "TBX_MOLD_FERMENTED";
        // 1.5.0
        public const string TagPopProgress = "TBX_POP_PROGRESS";
        // 1.5.1: which vanilla bottle a bottle of kernels/popcorn was made from (string)
        public const string TagBottleId = "TBX_BOTTLE_ID";

        // Wild Network entries of 1.0-1.3 ("TBX_TOBACCO_GROWER", "TBX_TOBACCO_ORDER",
        // "TBX_PACKAGING_FORGER", "TBX_CORN_FARMER", "TBX_CIGAR_ROLLER") are gone since 1.4.0;
        // saves that bought them keep the entries, and the game ignores entries no mod defines.
    }
}
