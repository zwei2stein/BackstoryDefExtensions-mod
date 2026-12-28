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
        var extensions = backstory.AllExtensions<BackstoryPassionExtension>().ToList();
        if (Prefs.DevMode)
            WarnAboutRepeatedSkills(backstory, extensions);

        foreach (var extension in extensions)
        {
            foreach (var entry in extension.passions)
            {
                var skill = pawn.skills.GetSkill(entry.skill);
                if (skill != null)
                    skill.passion = entry.passion;
            }

            foreach (var entry in extension.passionOffsets)
            {
                var skill = pawn.skills.GetSkill(entry.skill);
                if (skill == null)
                    continue;

                var level = PassionToInt(skill.passion);
                if (level > -1)
                    skill.passion = IntToPassion(level + entry.amount);
            }
        }
    }

    // Possible mod conflict report.
    private static void WarnAboutRepeatedSkills(BackstoryDef backstory, List<BackstoryPassionExtension> extensions)
    {
        var repeatedSkills = extensions
            .SelectMany(extension => extension.passions.Select(entry => entry.skill).Concat(extension.passionOffsets.Select(entry => entry.skill)))
            .Where(skill => skill != null)
            .GroupBy(skill => skill)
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
    
    private static Passion IntToPassion(int level)
    {
        if (level <= 0)
            return Passion.None;
        
        if (level == 1)
            return Passion.Minor;
        
        return Passion.Major;
    }
    
}