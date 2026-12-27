using RimWorld;
using Verse;

namespace BackstoryDefExtensions;

public class BackstoryGeneExtension : BackstoryExtension
{
    public List<BackstoryGene> genes = new();

    public override IEnumerable<string> ConfigErrors()
    {
        for (var i = 0; i < genes.Count; i++)
        {
            if (genes[i]?.addGeneDef == null && genes[i]?.removeGeneDef == null)
                yield return $"genes[{i}] has no addGeneDef or removeGeneDef (typo, or gene from a mod that is not loaded, MayRequire missing?)";
            if (genes[i]?.addGeneDef != null && genes[i]?.removeGeneDef != null)
                yield return $"genes[{i}] has both addGeneDef and removeGeneDef, only one per entry";
        }
    }

    public override IEnumerable<string> DescriptionLines()
    {
        foreach (var entry in genes)
        {
            if (entry?.addGeneDef != null)
                yield return "BackstoryDefExtensions_GeneAdded".Translate(entry.addGeneDef.label.Named("GENE"));
            if (entry?.removeGeneDef != null)
                yield return "BackstoryDefExtensions_GeneRemoved".Translate(entry.removeGeneDef.label.Named("GENE"));
        }
    }
}

public class BackstoryGene
{
    public GeneDef addGeneDef;
    public GeneDef removeGeneDef;
    
    // Only relevant when gene is being added.
    public GeneType geneType = GeneType.Endogene;
}