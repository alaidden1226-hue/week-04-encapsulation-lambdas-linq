List<Artifact> artifacts = new List<Artifact>
{
    new Artifact("Echo Stone", "Moon", 73),
    new Artifact("Broken Compass", "Earth", 12),
    new Artifact("Glass Seed", "Mars", 48),
    new Artifact("Signal Cube", "Moon", 91),
    new Artifact("Dust Crown", "Mars", 65),
    new Artifact("Cold Lens", "Europa", 28)
};


// TODO: Where -> OrderBy -> Select.
// TODO: Lag også en egen OrderBy på Risk.
//Diskuter for deg selv hva slags data hvert trinn produserer: Artifact-objekter eller strings?

var query1 =from artifact in artifacts where artifact.Risk>=30  orderby  artifact.Name  select $"{artifact.Name}:{artifact.Risk}";
List<string> artifactsList =query1.ToList<string>();
PrintStringList(artifactsList,"List av artifacts,hvor Risk er >= 30 og sorteret på Name ");

var query2=artifacts.Where((x)=>x.Risk>=30).OrderBy((x)=>x.Risk).Select((x)=>$"{x.Name}:{x.Risk}").ToList<string>();
PrintStringList(query2.ToList<string>(),"List av artifacts,hvor Risk er >= 30 og sorteret på Risk ");




void PrintStringList(List<string> ar,string Title)
{
    Console.WriteLine(Title);
    foreach (string item in ar)
    {
        Console.WriteLine(item);
    }

}