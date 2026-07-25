using HarmonyLib;
using RimWorld;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using Verse;

namespace moremetalhorrors
{
    [HarmonyPatch(typeof(Pawn_InfectionVectorTracker), nameof(Pawn_InfectionVectorTracker.NotifySpawned))]
    static class PathwaysPrearrival
    {
        static void Postfix(ref Pawn_InfectionVectorTracker __instance)
        {
            //we follow vanilla logic for if a pawn can have prearrival metalhorror by checking for vanilla pathway
            InfectionPathway preArrivalPath;
            if (!__instance.TryGetPathway(RimWorld.InfectionPathwayDefOf.PrearrivalGeneric, out preArrivalPath))
                return;
            if (Rand.Value > MoreMetalHorrors.pathwaysArrival) //10%
                return;
            __instance.AddInfectionVector(UtilityDefOf.TWC_PrearrivalMetalhorror, null);
        }
    }

    [HarmonyPatch(typeof(FoodUtility), "TryAddIngestThought")]
    static class PathwaysTwistedMeat
    {
        static void Postfix(ref Pawn ingester, ref ThoughtDef def)
        {
            //kinda twisted (gettit) logic. bypass all the ingredient nonsense by just looking for the thought it adds
            if (def != UtilityDefOf.AteTwistedMeat)
                return;
            if (ingester?.infectionVectors == null) //dunno if all pawns have these
                return;
            if (Rand.Value > MoreMetalHorrors.pathwaysAteTwistedMeat) //5%
                return;
            ingester.infectionVectors.AddInfectionVector(UtilityDefOf.TWC_AteTwistedMeat, null);
        }
    }

    [HarmonyPatch(typeof(Pawn_InfectionVectorTracker), nameof(Pawn_InfectionVectorTracker.AddInfectionVector), new System.Type[] {typeof(Verse.InfectionPathway) })]
    static class PathwaysEntityAttack
    {
        static bool Prefix(ref InfectionPathway pathway)
        {
            //prevent pathway for these methods unless rng check succeeds
            if (pathway.Def == UtilityDefOf.EntityAttacked && Rand.Value > MoreMetalHorrors.pathwaysEntityAttacked) //5%
                return false;
            if (pathway.Def == UtilityDefOf.RevenantHypnotized && Rand.Value > MoreMetalHorrors.pathwaysRevenantHypnotized) //50%
                return false;
            return true;
        }
    }

    [HarmonyPatch(typeof(FleshbeastUtility), nameof(FleshbeastUtility.TryGiveMutation))]
    static class PathwaysFleshmassMutation
    {
        static void Postfix(ref Pawn pawn, ref bool __result)
        {
            //fleshmass mutation pathway
            if (!__result) //mutation failed
                return;
            if (Rand.Value > MoreMetalHorrors.pathwaysFleshmassMutation) //25%
                return;
            if (pawn?.infectionVectors == null) //dunno if all pawns have these
                return;
            pawn.infectionVectors.AddInfectionVector(UtilityDefOf.TWC_FleshmassMutation, null);
        }
    }

    [HarmonyPatch(typeof(Hediff_MetalhorrorImplant), "DoEmergingEffects")]
    static class EmergeClearPathways
    {
        static void Postfix(ref Hediff_MetalhorrorImplant __instance)
        {
            foreach (var path in __instance?.pawn?.infectionVectors?.GetPathwaysForHediff(__instance?.def))
                path.TickInterval(99999999); //silly I know. but it avoids doing any reflections. and what modder is going to make this do something new
        }
    }

    [HarmonyPatch(typeof(GameComponent_Anomaly), nameof(GameComponent_Anomaly.CanNewMetalhorrorBiosignatureImplantOccur), MethodType.Getter)]
    static class UnlimitedMetalHorrors
    {
        static bool Prefix(ref bool __result)
        {
            __result = true;
            return false;
        }
    }
    
    [HarmonyPatch(typeof(CompMetalhorror), nameof(CompMetalhorror.CompInspectStringExtra))]
    static class NoMetalhorrorInfo //CompInspectString contains the implantation method. looks like a PITA to remove just that, so remove the whole thing
    {
        static bool Prefix(ref string __result)
        {
            __result = "";
            return false;
        }
    }
}