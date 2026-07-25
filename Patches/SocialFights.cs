using HarmonyLib;
using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Verse;

namespace moremetalhorrors.Patches
{
    [HarmonyPatch(typeof(Pawn_InteractionsTracker), nameof(Pawn_InteractionsTracker.SocialFightChance))]
    static class SocialFights
    {
        static void Postfix(ref float __result, ref Pawn initiator)
        {
            //we could make the hediff increase socialFightChanceFactor, but I think that would be visible on stats screen
            //this is more discrete
            if (__result > 0 && MetalhorrorUtility.IsInfected(initiator))
                __result *= MoreMetalHorrors.vectorsSocialFights; //150%
            if (__result > 1f)
                __result = 1f;
        }
    }
}
