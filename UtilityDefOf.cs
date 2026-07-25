using HarmonyLib;
using RimWorld;
using Verse;

namespace moremetalhorrors
{
    [DefOf]
    public static class UtilityDefOf
    {
        static UtilityDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(UtilityDefOf));
        }
        //this seems questionable to hardcode so many defs but eh, idc
        public static InfectionPathwayDef TWC_PrearrivalMetalhorror;
        public static InfectionPathwayDef TWC_AteTwistedMeat;
        public static InfectionPathwayDef TWC_FleshmassMutation;
        public static ThoughtDef AteTwistedMeat;
        public static InfectionPathwayDef EntityAttacked;
        public static InfectionPathwayDef RevenantHypnotized;
        public static HediffDef MetalhorrorImplant;
    }
}