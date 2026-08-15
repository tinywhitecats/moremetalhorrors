using HarmonyLib;
using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using Verse;
using static UnityEngine.GraphicsBuffer;

namespace moremetalhorrors
{

    static class EmergePatchUtility
    {
        public static IEnumerable<CodeInstruction> PatchEmerge(IEnumerable<CodeInstruction> instructions, String patchName, bool isComp = false)
        {
            bool found = false;
            MethodInfo Emerge = AccessTools.DeclaredMethod("Verse.Hediff_MetalhorrorImplant:Emerge");
            MethodInfo injectLetter = AccessTools.DeclaredMethod(isComp ? "moremetalhorrors.EmergePatchUtility:injectLetterFromComp"  : "moremetalhorrors.EmergePatchUtility:injectLetter");
            var codes = new List<CodeInstruction>(instructions);

            for (int i = 1; i < codes.Count; i++)
            {
                if (codes[i-1].opcode == OpCodes.Ldc_I4_0 && codes[i].Calls(Emerge))
                {
                    found = true;
                    codes[i-1] = new CodeInstruction(OpCodes.Ldc_I4_1);
                    codes.Insert(i-3, new CodeInstruction(OpCodes.Ldarg_0));
                    codes.Insert(i-2, new CodeInstruction(OpCodes.Call, injectLetter));
                    break;
                }
            }
            if (!found)
                Log.Error("[TWC-MoreMetalHorrors] Cannot find invokation of Emerge for " + patchName + " - detection will still cause mass emergence!");
            return codes;
        }

        //send the threat letter, since my sympathy hack stops it from going
        public static void injectLetter(Hediff_MetalhorrorImplant hediff)
        {
            if (hediff.Emerging)
                return; //letter was already sent
            TaggedString taggedString = "MetalhorrorEmergingDesc".Translate();
            taggedString += "\n\n" + string.Format("  - {0}", hediff.pawn.NameShortColored); //note unlike vanilla letter this has NO VECTORS, important!
            //taggedString += "\n" + hediff.emergeReason; grrrr, private
            //taggedString += "\n" + Traverse.Create(hediff).Property("emergeReason").GetValue(); //this value hasn't been set yet.
            // tbh. don't need reason for emergence. not important, it's all vanilla anyway so anyone using mod will know already
            taggedString += "\n\n" + "MetalhorrorEmergingDescAppended".Translate();
            Find.LetterStack.ReceiveLetter("MetalhorrorEmergingLabel".Translate(), taggedString.Resolve(), LetterDefOf.ThreatBig, hediff.pawn, null, null, null, null, 0, true);
            //one more concern. this leaks the biosignature if it's the last metalhorror
            //Find.AnalysisManager.RemoveAnalysisDetails(this.Biosignature); <- never called
            //problem is we let pawns with metalhorrors leave the map
            try
            {
                //instead we make lag generator :)
                bool foundBiosignature = false;
                foreach (var m in Find.Maps)
                {
                    foreach (var p in m?.mapPawns?.AllHumanlike)
                    {
                        Hediff h = p.health?.hediffSet?.GetFirstHediffOfDef(UtilityDefOf.MetalhorrorImplant);
                        if (h != null && (h as Hediff_MetalhorrorImplant).Biosignature == hediff.Biosignature)
                        {
                            foundBiosignature = true;
                            break;
                        }
                    }
                    if (foundBiosignature)
                        break;
                }
                if (!foundBiosignature)
                {
                    foreach (var p in Find.WorldPawns?.AllPawnsAlive)
                    {
                        Hediff h = p.health?.hediffSet?.GetFirstHediffOfDef(UtilityDefOf.MetalhorrorImplant);
                        if (h != null && (h as Hediff_MetalhorrorImplant).Biosignature == hediff.Biosignature)
                        {
                            foundBiosignature = true;
                            break;
                        }
                    }
                }
                if (!foundBiosignature)
                    Find.AnalysisManager.RemoveAnalysisDetails(hediff.Biosignature);
            } catch (NullReferenceException e)
            {   //is this thing not scary as hell
                Log.Error("[TWC-MoreMetalHorrors] threw NullReferenceException scanning for biosignatures left in world. Biosignature will probably be saved in the save file forever. This is okay, but not ideal since it produces file bloat.");
            }
        }
        public static void injectLetterFromComp(HediffComp_SurgeryInspectableMetalhorror comp)
        {
            injectLetter(comp.parent as Hediff_MetalhorrorImplant);
        }

        public static void updateMetalhorrorCurve()
        {
            MetalhorrorEmergeCurve = new SimpleCurve
            {
                {
                    new CurvePoint(0.19f, MoreMetalHorrors.emerganceDaysBelow20 * 60000),
                    true
                },
                {
                    new CurvePoint(0.2f, MoreMetalHorrors.emerganceDays20 * 60000),
                    true
                },
                {
                    new CurvePoint(0.4f, MoreMetalHorrors.emerganceDays40 * 60000),
                    true
                },
                {
                    new CurvePoint(0.5f, MoreMetalHorrors.emerganceDays50 * 60000),
                    true
                },
                {
                    new CurvePoint(0.75f, MoreMetalHorrors.emerganceDays75 * 60000),
                    true
                }
            };
        }
        public static SimpleCurve MetalhorrorEmergeCurve = new SimpleCurve
        {
            {
                new CurvePoint(0.19f, MoreMetalHorrors.emerganceDaysBelow20 * 60000),
                true
            },
            {
                new CurvePoint(0.2f, MoreMetalHorrors.emerganceDays20 * 60000),
                true
            },
            {
                new CurvePoint(0.4f, MoreMetalHorrors.emerganceDays40 * 60000),
                true
            },
            {
                new CurvePoint(0.5f, MoreMetalHorrors.emerganceDays50 * 60000),
                true
            },
            {
                new CurvePoint(0.75f, MoreMetalHorrors.emerganceDays75 * 60000),
                true
            }
        };
    }

    [HarmonyPatch(typeof(Hediff_MetalhorrorImplant), nameof(Hediff_MetalhorrorImplant.Detect))]
    static class EmergeDetect
    {
        static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            return EmergePatchUtility.PatchEmerge(instructions, "Detect");
        }
    }

    [HarmonyPatch(typeof(HediffComp_SurgeryInspectableMetalhorror), "Emerge")]
    static class EmergeSurgery
    {
        static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            return EmergePatchUtility.PatchEmerge(instructions, "Surgery", true);
        }
    }

    [HarmonyPatch(typeof(Hediff_MetalhorrorImplant), nameof(Hediff_MetalhorrorImplant.Notify_PawnDied))]
    static class EmergeDeath
    {
        static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            return EmergePatchUtility.PatchEmerge(instructions, "Death");
        }
    }
    [HarmonyPatch(typeof(Hediff_MetalhorrorImplant), nameof(Hediff_MetalhorrorImplant.PostTickInterval))] 
    //this actually has two calls but we only want to hit 1st one
    static class EmergeKnowsDetected
    {
        static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            return EmergePatchUtility.PatchEmerge(instructions, "KnowsDetected");
        }
    }
    //DelayedMetalhorrorEmerger seems to only be used for dev mode? leaving it

    [HarmonyPatch(typeof(MetalhorrorUtility), nameof(MetalhorrorUtility.TryPawnExitMap))]
    static class TryPawnExitMapIsCringe
    {
        static bool Prefix(ref bool __result)
        {
            __result = true;
            return false;
        }
    }

    [HarmonyPatch(typeof(MetalhorrorUtility), nameof(MetalhorrorUtility.ShouldRandomEmerge))]
    static class EmergeRandom
        //replace metalhorror emergence curve with ours so we can mess with it easily
    {
        static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            FieldInfo emergenceCurve = AccessTools.DeclaredField(typeof(RimWorld.MetalhorrorUtility),"NaturalEmergenceMTBCurve");
            bool found = false;
            foreach (var instruction in instructions)
            {
                if (!found && instruction.LoadsField(emergenceCurve)) {
                    found = true;
                    yield return instruction.Clone(AccessTools.DeclaredField(typeof(EmergePatchUtility), nameof(EmergePatchUtility.MetalhorrorEmergeCurve)));
                } else
                    yield return instruction;
            }
            if (!found)
                Log.Error("[TWC-MoreMetalHorrors] Cannot find access of emergenceCurve in MetalhorrorUtility.MetalhorrorUtility.ShouldRandomEmerge - longer emergence times will not work!");
        }
    }

    [HarmonyPatch(typeof(Hediff_MetalhorrorImplant), nameof(Hediff_MetalhorrorImplant.Emerge))]
    static class EmergePostgame
    //banish metalhorrors to the shadow realm when they try to emerge in postgame
    {
        static bool Prefix(ref Hediff_MetalhorrorImplant __instance)
        {
            if (Find.Anomaly.LevelDef?.anomalyThreatTier < 1 && !Find.Anomaly.AmbientHorrorMode) //ambient horror keeps monolith level at 0, surprisingly
            {
                __instance.pawn.health.RemoveHediff(__instance);
                return false;
            }
            return true;
        }
    }
}