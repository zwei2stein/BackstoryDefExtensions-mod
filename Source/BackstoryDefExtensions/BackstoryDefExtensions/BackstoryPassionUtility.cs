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
        var extension = backstory?.GetModExtension<BackstoryPassionExtension>();
        if (extension == null)
            return;

        foreach (var entry in extension.skills)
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