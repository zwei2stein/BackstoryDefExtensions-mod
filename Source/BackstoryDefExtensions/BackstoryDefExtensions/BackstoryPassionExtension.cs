using System.Xml;
using RimWorld;
using Verse;

namespace BackstoryDefExtensions;

public class BackstoryPassionExtension : BackstoryExtension
{
    // Passions are set first, then offsets are applied
    public List<BackstoryPassion> passions = new();
    public List<SkillGain> passionOffsets = new();

    public override IEnumerable<string> ConfigErrors()
    {
        return MissingDefErrors(passions.Select(entry => entry.skill).ToList(), nameof(passions))
            .Concat(MissingDefErrors(passionOffsets.Select(entry => entry.skill).ToList(), nameof(passionOffsets)));
    }

    public override IEnumerable<string> DescriptionLines()
    {
        foreach (var entry in passions.Where(entry => entry.skill != null))
            yield return "BackstoryDefExtensions_PassionTarget".Translate(SkillLabel(entry.skill).Named("SKILL"), PassionLabel(entry.passion).Named("PASSION"));

        foreach (var entry in passionOffsets.Where(entry => entry.skill != null))
            yield return "BackstoryDefExtensions_PassionOffset".Translate(SkillLabel(entry.skill).Named("SKILL"), entry.amount.ToString("+0;-0").Named("OFFSET"));
    }

    private static string SkillLabel(SkillDef skill)
    {
        return skill.skillLabel.CapitalizeFirst();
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

// Like vanilla SkillGain: <Animals>Major</Animals>
public class BackstoryPassion
{
    public SkillDef skill;
    public Passion passion;

    public void LoadDataFromXmlCustom(XmlNode xmlRoot)
    {
        DirectXmlCrossRefLoader.RegisterObjectWantsCrossRef(this, nameof(skill), xmlRoot.Name);

        if (!Enum.TryParse(xmlRoot.InnerText.Trim(), out passion))
            Log.Error($"[BackstoryDefExtensions] \"{xmlRoot.InnerText}\" is not a valid passion for {xmlRoot.Name}, use None, Minor or Major.");
    }
}
