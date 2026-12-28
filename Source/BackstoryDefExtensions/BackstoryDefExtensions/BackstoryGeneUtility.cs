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
        foreach (var entry in backstory.AllExtensions<BackstoryGeneExtension>().SelectMany(extension => extension.genes))
        {
            if (entry.addGeneDef != null)
                pawn.genes.AddGene(entry.addGeneDef, entry.geneType == GeneType.Xenogene);

            if (entry.removeGeneDef != null)
            {
                // Gene can be twice (Xeno + Endo)
                var genesOfDef = pawn.genes.GenesListForReading.Where(gene => gene.def == entry.removeGeneDef).ToList();
                foreach (var gene in genesOfDef)
                    pawn.genes.RemoveGene(gene);
            }
        }
    }
    
}