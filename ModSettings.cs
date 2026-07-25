using Verse;
using UnityEngine;
using Verse.Noise;

namespace moremetalhorrors
{
    public class MoreMetalHorrors : ModSettings
    {
        public static float pathwaysArrival = 0.1f;
        public static float pathwaysAteTwistedMeat = 0.05f;
        public static float pathwaysEntityAttacked = 0.05f;
        public static float pathwaysRevenantHypnotized = 0.4f;
        public static float pathwaysFleshmassMutation = 0.25f;
        public static float vectorsAttack = 0.05f;
        public static float vectorsSocialFights = 3f;

        public static float emerganceDaysBelow20 = 120f; //vanilla = 120
        public static float emerganceDays20 = 45f; //vanilla = 30
        public static float emerganceDays40 = 20f; //vanilla = 4
        public static float emerganceDays50 = 7f; //vanilla = 0.03
        public static float emerganceDays75 = 2f; //vanilla = 0.03
        public override void ExposeData()
        {
            Scribe_Values.Look(ref pathwaysArrival, "pathwaysArrival");
            Scribe_Values.Look(ref pathwaysAteTwistedMeat, "pathwaysAteTwistedMeat");
            Scribe_Values.Look(ref pathwaysEntityAttacked, "pathwaysEntityAttacked");
            Scribe_Values.Look(ref pathwaysRevenantHypnotized, "pathwaysRevenantHypnotized");
            Scribe_Values.Look(ref pathwaysFleshmassMutation, "pathwaysFleshmassMutation");
            Scribe_Values.Look(ref vectorsAttack, "vectorsAttack");
            Scribe_Values.Look(ref vectorsSocialFights, "vectorsSocialFights");
            Scribe_Values.Look(ref emerganceDaysBelow20, "emerganceDaysBelow20");
            Scribe_Values.Look(ref emerganceDays20, "emerganceDays20");
            Scribe_Values.Look(ref emerganceDays40, "emerganceDays40");
            Scribe_Values.Look(ref emerganceDays50, "emerganceDays50");
            Scribe_Values.Look(ref emerganceDays75, "emerganceDays75");
            base.ExposeData();
        }
    }

    public class MoreMetalHorrorsMod : Mod
    {
        MoreMetalHorrors settings;
        public MoreMetalHorrorsMod(ModContentPack content) : base(content)
        {
            this.settings = GetSettings<MoreMetalHorrors>();
        }
        public override void DoSettingsWindowContents(Rect inRect)
        {
            Listing_Standard listingStandard = new Listing_Standard();
            listingStandard.Begin(inRect);
            listingStandard.Label("TWC_pathwaysExplain".Translate());
            MoreMetalHorrors.pathwaysArrival = listingStandard.SliderLabeled("TWC_pathwaysArrival".Translate(MoreMetalHorrors.pathwaysArrival.ToString("P2")), MoreMetalHorrors.pathwaysArrival, 0, 1);
            MoreMetalHorrors.pathwaysAteTwistedMeat = listingStandard.SliderLabeled("TWC_pathwaysAteTwistedMeat".Translate(MoreMetalHorrors.pathwaysAteTwistedMeat.ToString("P2")), MoreMetalHorrors.pathwaysAteTwistedMeat, 0, 1);
            MoreMetalHorrors.pathwaysEntityAttacked = listingStandard.SliderLabeled("TWC_pathwaysEntityAttacked".Translate(MoreMetalHorrors.pathwaysEntityAttacked.ToString("P2")), MoreMetalHorrors.pathwaysEntityAttacked, 0, 1);
            MoreMetalHorrors.pathwaysRevenantHypnotized = listingStandard.SliderLabeled("TWC_pathwaysRevenantHypnotized".Translate(MoreMetalHorrors.pathwaysRevenantHypnotized.ToString("P2")), MoreMetalHorrors.pathwaysRevenantHypnotized, 0, 1);
            MoreMetalHorrors.pathwaysFleshmassMutation = listingStandard.SliderLabeled("TWC_pathwaysFleshmassMutation".Translate(MoreMetalHorrors.pathwaysFleshmassMutation.ToString("P2")), MoreMetalHorrors.pathwaysFleshmassMutation, 0, 1); 
            MoreMetalHorrors.vectorsAttack = listingStandard.SliderLabeled("TWC_vectorsAttack".Translate(MoreMetalHorrors.vectorsAttack.ToString("P2")), MoreMetalHorrors.vectorsAttack, 0, 1);
            MoreMetalHorrors.vectorsSocialFights = listingStandard.SliderLabeled("TWC_vectorsSocialFights".Translate(MoreMetalHorrors.vectorsSocialFights.ToString("P2")), MoreMetalHorrors.vectorsSocialFights, 1, 10);
            listingStandard.GapLine();
            MoreMetalHorrors.emerganceDaysBelow20 = listingStandard.SliderLabeled("TWC_emerganceDaysBelow20".Translate(MoreMetalHorrors.emerganceDaysBelow20), MoreMetalHorrors.emerganceDaysBelow20, 0.03f, 240);
            MoreMetalHorrors.emerganceDays20 = listingStandard.SliderLabeled("TWC_emerganceDays20".Translate(MoreMetalHorrors.emerganceDays20), MoreMetalHorrors.emerganceDays20, 0.03f, 240);
            MoreMetalHorrors.emerganceDays40 = listingStandard.SliderLabeled("TWC_emerganceDays40".Translate(MoreMetalHorrors.emerganceDays40), MoreMetalHorrors.emerganceDays40, 0.03f, 240);
            MoreMetalHorrors.emerganceDays50 = listingStandard.SliderLabeled("TWC_emerganceDays50".Translate(MoreMetalHorrors.emerganceDays50), MoreMetalHorrors.emerganceDays50, 0.03f, 240);
            MoreMetalHorrors.emerganceDays75 = listingStandard.SliderLabeled("TWC_emerganceDays75".Translate(MoreMetalHorrors.emerganceDays75), MoreMetalHorrors.emerganceDays75, 0.03f, 240);

            listingStandard.GapLine();

            if (listingStandard.ButtonText("TWC_MetalhorrorDefaults".Translate(), null, 0.5f))
                setDefaults();
            if (listingStandard.ButtonText("TWC_MetalhorrorVanilla".Translate(), null, 0.5f))
                setVanilla();

            listingStandard.End();
            base.DoSettingsWindowContents(inRect);
        }
        public override string SettingsCategory()
        {
            return "TWC_MetalhorrorOptions".Translate();
        }
        public override void WriteSettings() //is this how this is done usually?
        {
            base.WriteSettings();
            EmergePatchUtility.updateMetalhorrorCurve();
        }
        private void setDefaults()
        {
            MoreMetalHorrors.pathwaysArrival = 0.1f;
            MoreMetalHorrors.pathwaysAteTwistedMeat = 0.05f;
            MoreMetalHorrors.pathwaysEntityAttacked = 0.05f;
            MoreMetalHorrors.pathwaysRevenantHypnotized = 0.4f;
            MoreMetalHorrors.pathwaysFleshmassMutation = 0.25f;
            MoreMetalHorrors.vectorsAttack = 0.05f;
            MoreMetalHorrors.vectorsSocialFights = 3f;

            MoreMetalHorrors.emerganceDaysBelow20 = 120f; //vanilla = 120
            MoreMetalHorrors.emerganceDays20 = 45f; //vanilla = 30
            MoreMetalHorrors.emerganceDays40 = 20f; //vanilla = 4
            MoreMetalHorrors.emerganceDays50 = 7f; //vanilla = 0.03
            MoreMetalHorrors.emerganceDays75 = 2f; //vanilla = 0.03
        }
        private void setVanilla()
        {
            MoreMetalHorrors.pathwaysArrival = 0.02f; //because pathways changed mechanics this isn't really "vanilla", just a guesstimate
            MoreMetalHorrors.pathwaysAteTwistedMeat = 0.00f;
            MoreMetalHorrors.pathwaysEntityAttacked = 0.01f;
            MoreMetalHorrors.pathwaysRevenantHypnotized = 0.05f;
            MoreMetalHorrors.pathwaysFleshmassMutation = 0f;
            MoreMetalHorrors.vectorsAttack = 0f;
            MoreMetalHorrors.vectorsSocialFights = 1f;

            MoreMetalHorrors.emerganceDaysBelow20 = 120f;
            MoreMetalHorrors.emerganceDays20 = 30f;
            MoreMetalHorrors.emerganceDays40 = 4f;
            MoreMetalHorrors.emerganceDays50 = 0.03f;
            MoreMetalHorrors.emerganceDays75 = 0.03f;
        }
    }

}
