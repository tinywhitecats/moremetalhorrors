using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Verse;

namespace moremetalhorrors
{
    public class TWC_Hediff_MetalhorrorImplant : Verse.Hediff_MetalhorrorImplant
    {
        //Wish there was a better way to do this then full override... comps don't have hooks for this. Maybe prepatcher could do it
        //Hopefully harmony patches on base methods will still apply here? in that case this is ok, just can't be done by two mods at once
        public override void Notify_PawnDamagedThing(Thing thing, DamageInfo dinfo, DamageWorker.DamageResult result)
        {
            if (!(thing is Pawn)) //attacking a building or whatever
                return;
            //if (!(dinfo.Def == DamageDefOf.Bite || dinfo.Def == DamageDefOf.Scratch || dinfo.Def == DamageDefOf.ScratchToxic)) //same vectors as scaria
            //    return; //in testing this never happened with humans. INSTEAD:
            if (dinfo.Weapon != null && dinfo.Weapon.race == null) //make sure there was no weapon used. seems like unarmed attacks set dinfo.Weapon == Human
                return;
            if (Rand.Value > MoreMetalHorrors.vectorsAttack) //5%
                return;
            MetalhorrorUtility.Infect(thing as Pawn, this.pawn, "TWC_AttackInfect");
        }
        public override string TipStringExtra //override this since base method returns the infection method (spoiler!!!)
        {
            get
            {
                return ""; //It's very rare you detect a metalhorror without it knowing.. I'm a little tempted to let this stay if it doesn't know. IDK.
            }
        }
    }
}
