using RimWorld;
using Verse;

namespace BackstoryDefExtensions;

public static class BackstoryPassionUtility
{
    public static void Apply(Pawn pawn)
    {
        if (pawn.story == null || pawn.skills == null)
            return;

        ApplyFrom(pawn, pawn.story.Childhood);
        ApplyFrom(pawn, pawn.story.Adulthood);
    }

    private static void ApplyFrom(Pawn pawn, BackstoryDef backstory)
    {
        var entries = backstory.AllExtensions<BackstoryPassionExtension>().SelectMany(extension => extension.skills).ToList();
        if (Prefs.DevMode)
            WarnAboutRepeatedSkills(backstory, entries);

        foreach (var entry in entries)
        {
            var skill = pawn.skills.GetSkill(entry.def);
            if (skill == null) 
                continue;

            if (entry.targetPassion != null)
            {
                skill.passion = (Passion)entry.targetPassion;
            }

            if (entry.passionOffset.HasValue)
            {
                var passion =PassionToInt(skill.passion);
                if (passion > -1)
                {
                    var level = PassionToInt(skill.passion) + entry.passionOffset;
                    skill.passion = IntToPassion(level);
                }
            }
        }
    }

    // Possible mod conflict report.
    private static void WarnAboutRepeatedSkills(BackstoryDef backstory, List<BackstorySkill> entries)
    {
        var repeatedSkills = entries
            .Where(entry => entry?.def != null)
            .GroupBy(entry => entry.def)
            .Where(group => group.Count() > 1);

        foreach (var repeated in repeatedSkills)
        {
            var warning = $"[BackstoryDefExtensions] Backstory {backstory.defName} changes passion of {repeated.Key.defName} {repeated.Count()} times, all changes are applied in order.";
            Log.WarningOnce(warning, warning.GetHashCode());
        }
    }

    private static int PassionToInt(Passion passion)
    {
        return passion switch
        {
            Passion.None => 0,
            Passion.Minor => 1,
            Passion.Major => 2,
            _ => -1
        };
    }
    
    private static Passion IntToPassion(int? level)
    {
        if (level is null or <= 0)
            return Passion.None;
        
        if (level == 1)
            return Passion.Minor;
        
        return Passion.Major;
    }
    
}