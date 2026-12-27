using RimWorld;
using Verse;

namespace BackstoryDefExtensions;

public class BackstoryPassionExtension : DefModExtension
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
}

public class BackstorySkill
{
    public SkillDef def;
    public Passion? targetPassion;
    public int? passionOffset;
}
