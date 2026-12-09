using HarmonyLib;

namespace NicotineHustle.Patches
{
    /// <summary>
    /// ChemicalHelper.HandleTemperatureReaction runs every second for each liquid container
    /// (and 360 times a night): it adds up the game's heat reactions, then refreshes the
    /// container's water feature. The prefix runs our tobacco extraction first, so that
    /// refresh already shows the new nicotine. It never skips the game's own reactions.
    /// </summary>
    [HarmonyPatch(typeof(ChemicalHelper), nameof(ChemicalHelper.HandleTemperatureReaction))]
    internal static class ExtractionPatch
    {
        [HarmonyPrefix]
        private static void Prefix(GameItem container)
        {
            try
            {
                TobaccoExtraction.React(container);
            }
            catch (System.Exception e)
            {
                ReportOnce(e);
            }
        }

        private static bool reported;

        private static void ReportOnce(System.Exception e)
        {
            if (!reported)
            {
                reported = true;
                TobaccoMod.Warn("nicotine extraction failed (reported once): " + e);
            }
        }
    }
}
