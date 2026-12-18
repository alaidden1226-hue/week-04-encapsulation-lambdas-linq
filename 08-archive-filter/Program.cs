List<Artifact> artifacts = new List<Artifact>
{
    new Artifact("Echo Stone", "Moon", 73),
    new Artifact("Broken Compass", "Earth", 12),
    new Artifact("Glass Seed", "Mars", 48),
    new Artifact("Signal Cube", "Moon", 91),
    new Artifact("Dust Crown", "Mars", 65),
    new Artifact("Cold Lens", "Europa", 28)
};


// TODO: Lag tre separate Where-queries.
var query1=from artifact in artifacts where  artifact.Risk>=60 select artifact;
var query2=from artifact in artifacts where  artifact.Origin == "Moon" select artifact;
var query3=from artifact in artifacts where  artifact.Name.ToUpper().Contains("E") select artifact;

//alle artifacts med Risk >= 60
//alle fra "Moon"
//alle med navn som inneholder "e" case-insensitive

PrintList(query1.ToList<Artifact>(),"======Alle artifacts med Risk >= 60");
PrintList(query2.ToList<Artifact>(),"======Alle fra Moon ");
PrintList(query3.ToList<Artifact>(),"======Alle med navn som inneholder 'e' case-insensitive");

static void PrintList(List<Artifact> list,string title)
{
    Console.WriteLine();
    Console.WriteLine(title);
    
    foreach(var item in list)
    {
        Console.WriteLine($"Name:{item.Name}, Origin:{item.Origin}, Risk={item.Risk}");

    }
}
