List<Artifact> artifacts = new List<Artifact>
{
    new Artifact("Echo Stone", "Moon", 73),
    new Artifact("Broken Compass", "Earth",12),
    new Artifact("Glass Seed", "Mars", 48),
    new Artifact("Signal Cube", "Moon", 91),
    new Artifact("Dust Crown", "Mars", 65),
    new Artifact("Cold Lens", "Europa", 28)
};

Console.WriteLine();

// TODO: Bruk Any og Count til å svare på spørsmålene.
//1
bool query1=(from artifact in artifacts select artifact).Any((x)=>x.Risk>90);
Console.Write("Finnes minst ett artifact med Risk > 90? ");
Console.WriteLine($"{(query1?"Yes":"No")}");
//2
Func<Artifact,bool> condtion=(x)=>x.Origin.Contains("Mars");
int query2=(from artifact in artifacts where condtion(artifact)  select artifact).Count();
Console.WriteLine($"Hvor mange kommer fra Mars? {query2}");
//3
Console.WriteLine($"Hvor mange artifacts finnes totalt? {artifacts.Count}");
Console.WriteLine("jeg bruker collectionens Count fordi det er en property som bare trenger å lese fra så det kan være raskere ");
//4
bool query4=artifacts.Any(x=>x.Origin.Contains("Venus"));
Console.Write("Finnes minst ett artifact fra Venus? ");
Console.WriteLine($"{(query4?"Yes":"No")}");

//int query4=(from artifact in artifacts where artifact.Origin=="Venus" select artifact).Any();
