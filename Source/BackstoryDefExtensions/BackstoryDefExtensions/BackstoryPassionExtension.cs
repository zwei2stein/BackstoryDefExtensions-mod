using RimWorld;
using Verse;

namespace BackstoryDefExtensions;

public class BackstoryPassionExtension : BackstoryExtension
{
    public List<BackstorySkill> skills = new();

    public override IEnumerable<string> ConfigErrors()
    {
        for (var i = 0; i < skills.Count; i++)
        {
            if (skills[i].def == null)
                yield return $"skills[{i}] has no def (typo, or skill from a mod that is not loaded, MayRequire missing?)";
            if (skills[i].passionOffset.HasValue && skills[i].targetPassion != null)
                yield return $"skills[{i}] has both passionOffset and targetPassion, use only one of these values.";
        }
    }

    public override IEnumerable<string> DescriptionLines()
    {
        foreach (var entry in skills)
        {
            if (entry?.def == null)
                continue;

            var skill = entry.def.skillLabel.CapitalizeFirst();

            if (entry.targetPassion.HasValue)
                yield return "BackstoryDefExtensions_PassionTarget".Translate(skill.Named("SKILL"), PassionLabel(entry.targetPassion.Value).Named("PASSION"));
            if (entry.passionOffset.HasValue)
                yield return "BackstoryDefExtensions_PassionOffset".Translate(skill.Named("SKILL"), entry.passionOffset.Value.ToString("+0;-0").Named("OFFSET"));
        }
    }

    private static string PassionLabel(Passion passion)
    {
        return passion switch
        {
            Passion.None => "BackstoryDefExtensions_PassionNone".Translate(),
            Passion.Minor => "BackstoryDefExtensions_PassionMinor".Translate(),
            Passion.Major => "BackstoryDefExtensions_PassionMajor".Translate(),
            _ => passion.ToString()
        };
    }
}

public class BackstorySkill
{
    public SkillDef def;
    public Passion? targetPassion;
    public int? passionOffset;
}
