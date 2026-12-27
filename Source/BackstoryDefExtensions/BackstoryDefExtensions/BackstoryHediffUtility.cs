using RimWorld;
using Verse;

namespace BackstoryDefExtensions;

public static class BackstoryHediffUtility
{
    public static void Apply(Pawn pawn)
    {
        if (pawn.story == null || pawn.health == null)
            return;

        ApplyFrom(pawn, pawn.story.Childhood);
        ApplyFrom(pawn, pawn.story.Adulthood);
    }

    private static void ApplyFrom(Pawn pawn, BackstoryDef backstory)
    {
        foreach (var entry in backstory.AllExtensions<BackstoryHediffExtension>().SelectMany(extension => extension.hediffs))
        {
            if (entry?.def == null)
                continue;
            if (entry.chance.HasValue && !Rand.Chance(entry.chance.Value))
                continue;
            // no part: hediff must be unique on whole pawn. With part: checked per exact part below
            if (entry.part == null && entry.skipIfAlreadyExists && entry.HasHediff(pawn))
                continue;

            // a wanted part the pawn does not have, or all of them already have the hediff: nothing to put it on
            BodyPartRecord part = null;
            if (entry.part != null)
            {
                var hediffSet = pawn.health.hediffSet;
                var candidates = hediffSet.GetNotMissingParts()
                    .Where(p => p.def == entry.part
                                && (!entry.skipIfAlreadyExists || !hediffSet.HasHediff(entry.def, p)));

                if (!candidates.TryRandomElement(out part))
                    continue;
            }

            var hediff = HediffMaker.MakeHediff(entry.def, pawn, part);
            
            if (entry.severity.HasValue)
                hediff.Severity = entry.severity.Value;
            
            if (entry.durationTicksRange.HasValue)
            {
                var disappears = hediff.TryGetComp<HediffComp_Disappears>();
                if (disappears != null)
                    disappears.ticksToDisappear = entry.durationTicksRange.Value.RandomInRange;
                else if (Prefs.DevMode)
                    WarnAboutIgnoredDuration(backstory, entry.def);
            }
                
            (hediff as IBackstoryHediff)?.PreAddFromBackstory(pawn, backstory);
            pawn.health.AddHediff(hediff, part);
        }
    }

    private static void WarnAboutIgnoredDuration(BackstoryDef backstory, HediffDef hediffDef)
    {
        var warning = $"[BackstoryDefExtensions] Backstory {backstory.defName} sets durationTicksRange for {hediffDef.defName}, but it has no HediffComp_Disappears. Duration is ignored.";
        Log.WarningOnce(warning, warning.GetHashCode());
    }
    
}