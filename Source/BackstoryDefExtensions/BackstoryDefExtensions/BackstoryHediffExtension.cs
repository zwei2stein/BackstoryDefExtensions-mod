using RimWorld;
using Verse;

namespace BackstoryDefExtensions;

public class BackstoryHediffExtension : BackstoryExtension
{
    public List<BackstoryHediff> hediffs = new();

    public override IEnumerable<string> ConfigErrors()
    {
        for (var i = 0; i < hediffs.Count; i++)
        {
            if (hediffs[i]?.def == null)
                yield return $"hediffs[{i}] has no def (typo, or hediff from a mod that is not loaded, MayRequire missing?)";
        }
    }

    public override IEnumerable<string> DescriptionLines()
    {
        foreach (var entry in hediffs)
        {
            if (entry.def == null)
                continue;

            var label = entry.def.label;
            if (entry.part != null)
                label = "BackstoryDefExtensions_HediffPart".Translate(label.Named("HEDIFF"), entry.part.label.Named("PART"));
            if (entry.chance is < 1f)
                label = "BackstoryDefExtensions_HediffChance".Translate(label.Named("HEDIFF"), entry.chance.Value.ToStringPercent().Named("CHANCE"));

            yield return "BackstoryDefExtensions_HediffAdded".Translate(label.Named("HEDIFF"));
        }
    }
}

// same fields as vanilla StartingHediff (from PawnKindDef), plus the part and a duplicate check
public class BackstoryHediff : StartingHediff
{
    public BodyPartDef part; // null: whole body
    public bool skipIfAlreadyExists = true;
}

// Implement this if you want a custom hediff to do something special before it is added to the pawn
public interface IBackstoryHediff
{
    void PreAddFromBackstory(Pawn pawn, BackstoryDef backstory);
}


