using RimWorld;
using Verse;

namespace BackstoryDefExtensions;

public static class BackstoryGeneUtility
{
    public static void Apply(Pawn pawn)
    {
        if (pawn.story == null || pawn.genes == null)
            return;

        ApplyFrom(pawn, pawn.story.Childhood);
        ApplyFrom(pawn, pawn.story.Adulthood);
    }

    private static void ApplyFrom(Pawn pawn, BackstoryDef backstory)
    {
        var extension = backstory?.GetModExtension<BackstoryGeneExtension>();
        if (extension == null)
            return;

        foreach (var entry in extension.genes)
        {
            switch (entry.geneType)
            {
                case GeneType.Endogene:
                {
                    if (entry.addGeneDef != null)
                        pawn.genes.AddGene(entry.addGeneDef, false);

                    break;
                }
                case GeneType.Xenogene:
                {
                    if (entry.addGeneDef != null)
                        pawn.genes.AddGene(entry.addGeneDef, true);

                    break;
                }
                default:
                    throw new ArgumentOutOfRangeException();
            }

            if (entry.removeGeneDef != null)
            {
                var gene = pawn.genes.GetGene(entry.removeGeneDef);
                if (gene != null)
                    pawn.genes.RemoveGene(gene);
            }
        }
    }
    
}