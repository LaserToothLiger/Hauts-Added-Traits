using CombatExtended;
using HautsFramework;
using HautsTraits;
using RimWorld;
using UnityEngine;
using Verse;

namespace HautsTraits_CombatExtended
{
    [StaticConstructorOnStartup]
    public static class HautsTraits_CombatExtended
    {
    }
    //various unique transcendent Verbs work in CE
    public class Verb_Shoot_Bluejay_CE : Verb_ShootCE
    {
        public override bool TryCastShot()
        {
            Pawn p = this.CasterPawn;
            if (p != null)
            {
                if (!p.health.hediffSet.HasHediff(HVTDefOf.HVT_BluejayVisualFeedback))
                {
                    Hediff hediff = HediffMaker.MakeHediff(HVTDefOf.HVT_BluejayVisualFeedback, p, null);
                    p.health.AddHediff(hediff);
                } else {
                    p.health.hediffSet.GetFirstHediffOfDef(HVTDefOf.HVT_BluejayVisualFeedback).Severity = HVTDefOf.HVT_BluejayVisualFeedback.maxSeverity;
                }
                if (HVTDefOf.HVT_BluejayVisualFeedback.labelNoun != null)
                {
                    Vector3 loc = new Vector3((float)p.PositionHeld.x + 1f, (float)p.PositionHeld.y, (float)p.PositionHeld.z + 1f);
                    MoteMaker.ThrowText(loc, p.MapHeld, HVTDefOf.HVT_BluejayVisualFeedback.labelNoun, Color.white, -1f);
                }
            }
            return base.TryCastShot();
        }
    }
    public class Verb_AbilityShoot_PsySensRange_CE : Verb_AbilityShootCE
    {
        public override float EffectiveRange
        {
            get
            {
                float result = base.EffectiveRange;
                Pawn p = this.CasterPawn;
                if (p != null)
                {
                    result *= p.GetStatValue(StatDefOf.PsychicSensitivity);
                }
                return result;
            }
        }
    }
    public class Verb_Shoot_NeuralHeatAmmo_CE : Verb_ShootCE
    {
        public override float EffectiveRange
        {
            get
            {
                float result = base.EffectiveRange;
                Pawn p = this.CasterPawn;
                if (p != null)
                {
                    result *= p.GetStatValue(StatDefOf.PsychicSensitivity);
                }
                return result;
            }
        }
        public override bool Available()
        {
            if (this.CasterIsPawn && this.CasterPawn.psychicEntropy.EntropyValue < 1f)
            {
                return false;
            }
            return base.Available();
        }
        public override void WarmupComplete()
        {
            base.WarmupComplete();
            if (this.CasterIsPawn)
            {
                this.CasterPawn.psychicEntropy.TryAddEntropy(-0.5f);
            }
        }
    }
}
