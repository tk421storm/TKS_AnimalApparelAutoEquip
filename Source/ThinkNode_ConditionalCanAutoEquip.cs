using RimWorld;
using Verse;
using Verse.AI;
using Verse.AI.Group;

namespace AnimalApparelAutoEquip
{
    /// <summary>
    /// Gate in front of JobGiver_OptimizeApparel in the animal think tree: a tame animal with apparel trackers (given by
    /// the framework), free to walk to a stockpile, and trained in Obedience if the setting asks for it.
    /// </summary>
    public class ThinkNode_ConditionalCanAutoEquip : ThinkNode_Conditional
    {
        protected override bool Satisfied(Pawn pawn)
        {
            if (pawn.Faction != Faction.OfPlayer || !pawn.RaceProps.Animal)
                return false;
            if (pawn.outfits == null || pawn.apparel == null)
                return false;
            if (pawn.InMentalState || (pawn.roping?.IsRoped ?? false) || pawn.GetLord() != null)
                return false;
            if (AutoEquipMod.Settings.requireObedience && !(pawn.training?.HasLearned(TrainableDefOf.Obedience) ?? false))
                return false;
            return true;
        }
    }
}
