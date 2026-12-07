using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace AnimalApparelAutoEquip
{
    /// <summary>
    /// With the "only visible" setting, an animal scores apparel the framework would draw invisible on it as unwanted, so
    /// it never picks it up on its own (a colonist can still dress it).
    /// </summary>
    [HarmonyPatch(typeof(JobGiver_OptimizeApparel), nameof(JobGiver_OptimizeApparel.ApparelScoreRaw))]
    static class JobGiver_OptimizeApparel_ApparelScoreRaw_Patch
    {
        static void Postfix(Pawn pawn, Apparel ap, ref float __result)
        {
            if (pawn != null && ap != null && pawn.RaceProps.Animal && AutoEquipMod.Settings.onlyVisible && InvisibleOn(ap.def, pawn.def))
                __result = -10f;
        }

        static readonly Dictionary<(ThingDef apparel, ThingDef race), bool> cache = new Dictionary<(ThingDef, ThingDef), bool>();

        /// <summary>
        /// Same lookup as the framework (AnimalGear.Graphics.RenderHelpers.TryGetGraphicApparelForAnimal): with a defName
        /// requirement or AnimalFallbackInvisible tag, it tries "wornGraphicPath/DefName/DefName", then wornGraphicPath,
        /// and draws nothing when both are missing and AnimalFallbackInvisible is set.
        /// </summary>
        static bool InvisibleOn(ThingDef apparel, ThingDef race)
        {
            if (cache.TryGetValue((apparel, race), out bool invisible))
                return invisible;
            List<string> tags = apparel.apparel?.tags;
            string path = apparel.apparel?.wornGraphicPath;
            invisible = false;
            if (tags != null && tags.Contains("AnimalFallbackInvisible") && !path.NullOrEmpty())
            {
                string name = race.defName.CapitalizeFirst();
                invisible = ContentFinder<Texture2D>.Get($"{path}/{name}/{name}_east", reportFailure: false) == null
                    && ContentFinder<Texture2D>.Get(path + "_east", reportFailure: false) == null;
            }
            cache[(apparel, race)] = invisible;
            return invisible;
        }
    }
}
