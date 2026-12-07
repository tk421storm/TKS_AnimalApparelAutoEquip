using HarmonyLib;
using RimWorld;
using Verse;

namespace AnimalApparelAutoEquip
{
    /// <summary>
    /// Vanilla's apparel scoring (JobGiver_OptimizeApparel.ApparelScoreRaw) asks CanGetThought whether the wearer minds
    /// tainted or human leather apparel, and CanGetThought reads pawn.story.traits. Animals have no story, so an animal
    /// weighing such a piece threw and lost its whole apparel search. A pawn with no story gets no thought: animals don't
    /// mind, so that apparel scores as normal for them. Any other caller with a story-less pawn would have thrown at the
    /// same line, so nothing else changes.
    /// </summary>
    [HarmonyPatch(typeof(ThoughtUtility), nameof(ThoughtUtility.CanGetThought))]
    static class ThoughtUtility_CanGetThought_Patch
    {
        static bool Prefix(Pawn pawn, ref bool __result)
        {
            if (pawn != null && pawn.story == null)
            {
                __result = false;
                return false;
            }
            return true;
        }
    }
}
