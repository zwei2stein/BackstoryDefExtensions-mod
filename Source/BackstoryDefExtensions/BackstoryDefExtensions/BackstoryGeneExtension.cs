using Verse;

namespace BackstoryDefExtensions;

public class BackstoryGeneExtension : BackstoryExtension
{
    // Genes are removed first, then added
    public List<GeneDef> removedGenes = new();
    public List<GeneDef> endogenes = new();
    public List<GeneDef> xenogenes = new();

    public override IEnumerable<string> ConfigErrors()
    {
        return MissingDefErrors(removedGenes, nameof(removedGenes))
            .Concat(MissingDefErrors(endogenes, nameof(endogenes)))
            .Concat(MissingDefErrors(xenogenes, nameof(xenogenes)));
    }

    public override IEnumerable<string> DescriptionLines()
    {
        foreach (var gene in removedGenes.Where(gene => gene != null))
            yield return "BackstoryDefExtensions_GeneRemoved".Translate(gene.label.Named("GENE"));

        foreach (var gene in endogenes.Concat(xenogenes).Where(gene => gene != null))
            yield return "BackstoryDefExtensions_GeneAdded".Translate(gene.label.Named("GENE"));
    }
}
