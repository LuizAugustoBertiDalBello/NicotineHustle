namespace NicotineHustle
{
    /// <summary>
    /// Pods turn up at the dumping grounds, in every state: through the game's loot tables
    /// (ModHelper loot edits, the documented way for mods). Our table names the "used" builders
    /// of TobaccoPods (PreBuiltItemHelper entries, which the game's ItemSpawner understands);
    /// the table group of dumping-ground scavenging, and of the "fresh dump" event, gets a
    /// share of it. Vanilla tables and groups add up to 1000, so a weight of 80 is about 7% of
    /// finds. F8 console: "loot-list tbx_scavenged_pods", "loot-list dumpingGroundTG".
    /// </summary>
    internal static class TobaccoScavenging
    {
        public const float GroupWeight = 80f;
        public const float UsedPodWeight = 700f;
        public const float UsedDeviceWeight = 200f;
        public const float UsedRefillWeight = 100f;

        private static readonly string[] Groups = { "dumpingGroundTG", "dumpingGroundFreshTG" };

        /// <summary>From OnEnable: the registry keeps edits and applies them whenever the tables load.</summary>
        public static void Register()
        {
            string modId = TobaccoMod.ModId;
            ModHelper.RegisterLootTable(modId, TobaccoIds.LootTablePods,
                (TobaccoIds.UsedPod, UsedPodWeight),
                (TobaccoIds.UsedPodDevice, UsedDeviceWeight),
                (TobaccoIds.UsedRefill, UsedRefillWeight));
            foreach (string group in Groups)
            {
                ModHelper.AddLootGroupEntry(modId, group, TobaccoIds.LootTablePods, GroupWeight);
            }
        }

        public static void Unregister()
        {
            string modId = TobaccoMod.ModId;
            foreach (string group in Groups)
            {
                ModHelper.RemoveLootGroupEntry(modId, group, TobaccoIds.LootTablePods);
            }
            ModHelper.ClearLootTable(modId, TobaccoIds.LootTablePods);
        }
    }
}
