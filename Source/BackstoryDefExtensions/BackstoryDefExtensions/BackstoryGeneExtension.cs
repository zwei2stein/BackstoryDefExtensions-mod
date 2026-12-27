using RimWorld;
using Verse;

namespace BackstoryDefExtensions;

public class BackstoryGeneExtension : DefModExtension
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
}

public class BackstoryGene
{
    public GeneDef addGeneDef;
    public GeneDef removeGeneDef;
    
    // Only relevant when gene is being added.
    public GeneType geneType = GeneType.Endogene;
}