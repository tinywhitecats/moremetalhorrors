using HarmonyLib;
using Verse;

namespace moremetalhorrors
{
    [StaticConstructorOnStartup]
    public static class Main
    {
        static Main()
        {
            var harmony = new Harmony("rimworld.twc.moremetalhorrors");
            harmony.PatchAll();
        }
    }
}
