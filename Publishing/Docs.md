# BackstoryDef Extensions manual

Effects are applied once, at pawn generation. Childhood first, then Adulthood.

Backstories gained later, for example by a baby growing up, have no effect. *Please do not patch them to do something*

If several mods patch the same extension onto one backstory, all of them are applied in order. *Please do not do that if you can help it*

See sample backstories for live examples: [Mod_Samples](https://github.com/zwei2stein/BackstoryDefExtensions-mod/tree/main/Mod_Samples/1.7/Defs)

```xml
<modExtensions>
 
    <!-- HEDIFF -->
    
    <li Class="BackstoryDefExtensions.BackstoryHediffExtension">
        <hediffs>
            <li>
                <def>Flu</def>
                <!-- optional, same as in vanilla startingHediffs, default is 1 (always) -->
                <chance>0.5</chance>
                <severity>0.2</severity>
                <durationTicksRange>60000~120000</durationTicksRange>
                <!-- default true: skip if pawn already has this hediff anywhere -->
                <skipIfAlreadyExists>false</skipIfAlreadyExists>
            </li>
            <li>
                <def>MissingBodyPart</def>
                <!-- random eye that is not missing. Two entries: both eyes -->
                <!-- with part, skipIfAlreadyExists only excludes parts that already have this hediff -->
                <part>Eye</part>
            </li>
        </hediffs>
    </li>

    <!-- PASSION -->
 
    <li Class="BackstoryDefExtensions.BackstoryPassionExtension">
        <!-- set first: None, Minor or Major -->
        <passions>
            <Animals>Major</Animals>
        </passions>
        <!-- then moved by levels. Passions from other mods are not changed -->
        <!-- and yes, +2 offset is same as setting Major, -2 is same as setting Minor -->
        <passionOffsets>
            <Intellectual>1</Intellectual>
            <Melee>-1</Melee>
        </passionOffsets>
    </li>

    <!-- GENE -->
 
    <li Class="BackstoryDefExtensions.BackstoryGeneExtension" MayRequire="Ludeon.RimWorld.Biotech">
        <!-- removed first, both endogene and xenogene -->
        <removedGenes>
            <li>Beauty_Pretty</li>
        </removedGenes>
        <!-- then added, xenotype stays the same -->
        <endogenes>
            <li>Brow_Heavy</li>
        </endogenes>
        <xenogenes>
            <li>Nose_Pig</li>
        </xenogenes>
    </li>

    <!-- MEME -->
    
    <!-- Best effort: picks the existing ideoligion that matches most memes of both backstories, player ideoligions win ties -->
    <!-- Pawn keeps its ideoligion if none matches better, or if it was generated with a fixed one -->
    <li Class="BackstoryDefExtensions.BackstoryIdeoExtension" MayRequire="Ludeon.RimWorld.Ideology">
        <preferredMemes>
            <li>Raider</li>
        </preferredMemes>
        <avoidedMemes>
            <li>Transhumanist</li>
        </avoidedMemes>
    </li>
 
</modExtensions>
```

## C#

Implement `BackstoryDefExtensions.IBackstoryHediff` on a custom hediff class to run code right before a backstory adds it. Part, severity and duration are already set.
 
