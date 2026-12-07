using System.Linq;
using HarmonyLib;
using RimWorld;
using Verse;

namespace AnimalApparelAutoEquip
{
    /// <summary>
    /// Creates two apparel policies once per game ("Animal gear" and "Animal: nothing") and remembers them, so animals
    /// can start on "Animal gear" instead of the colony's default policy. Deleted or renamed policies are left alone.
    /// </summary>
    public class AnimalPolicies : GameComponent
    {
        bool created;
        ApparelPolicy animalGear;
        ApparelPolicy animalNothing;

        public AnimalPolicies(Game game) { }

        public static AnimalPolicies Instance => Current.Game?.GetComponent<AnimalPolicies>();

        /// <summary>The policy new animals start on, or null when it was deleted.</summary>
        public ApparelPolicy DefaultForAnimals =>
            animalGear != null && Current.Game.outfitDatabase.AllOutfits.Contains(animalGear) ? animalGear : null;

        public override void FinalizeInit()
        {
            if (created)
                return;
            created = true;
            OutfitDatabase db = Current.Game.outfitDatabase;

            animalGear = db.MakeNewOutfit();
            animalGear.label = "AAAE_PolicyAnimalGear".Translate();
            animalGear.filter.SetDisallowAll();
            foreach (ThingDef def in DefDatabase<ThingDef>.AllDefsListForReading.Where(IsAnimalApparel))
                animalGear.filter.SetAllow(def, true);
            animalGear.filter.AllowedHitPointsPercents = new FloatRange(0.5f, 1f);

            animalNothing = db.MakeNewOutfit();
            animalNothing.label = "AAAE_PolicyAnimalNothing".Translate();
            animalNothing.filter.SetDisallowAll();
        }

        /// <summary>Apparel the framework lets animals wear: tagged AnimalApparel (animals and colonists) or AnimalOnly.</summary>
        static bool IsAnimalApparel(ThingDef def) =>
            def.apparel?.tags != null && (def.apparel.tags.Contains("AnimalApparel") || def.apparel.tags.Contains("AnimalOnly"));

        public override void ExposeData()
        {
            Scribe_Values.Look(ref created, "created");
            Scribe_References.Look(ref animalGear, "animalGear");
            Scribe_References.Look(ref animalNothing, "animalNothing");
        }
    }

    /// <summary>
    /// An outfit tracker without a policy yet falls back to the colony default; for animals use "Animal gear" instead.
    /// Animals that already have a policy (e.g. from an older save) keep it.
    /// </summary>
    [HarmonyPatch(typeof(Pawn_OutfitTracker), nameof(Pawn_OutfitTracker.CurrentApparelPolicy), MethodType.Getter)]
    static class Pawn_OutfitTracker_CurrentApparelPolicy_Patch
    {
        static void Prefix(Pawn_OutfitTracker __instance, ref ApparelPolicy ___curApparelPolicy)
        {
            if (___curApparelPolicy == null && (__instance.pawn?.RaceProps?.Animal ?? false))
                ___curApparelPolicy = AnimalPolicies.Instance?.DefaultForAnimals;
        }
    }
}
