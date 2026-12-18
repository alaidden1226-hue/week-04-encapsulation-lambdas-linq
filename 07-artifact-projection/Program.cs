using Microsoft.VisualBasic;

List<Artifact> artifacts = new List<Artifact>
{
    new Artifact("Echo Stone", "Moon", 73),
    new Artifact("Broken Compass", "Earth", 12),
    new Artifact("Glass Seed", "Mars", 48),
    new Artifact("Signal Cube", "Moon", 91),
    new Artifact("Dust Crown", "Mars", 65),
    new Artifact("Cold Lens", "Europa", 28)
};

//var q1=artifacts.Select((x)=>x.Name);

var query1=from artifact  in artifacts select artifact.Name;
var query2=from artifact  in artifacts select artifact.Risk.ToString();
var query3=from artifact  in artifacts select artifact.Name+"("+artifact.Origin+")";


Console.WriteLine();
PrrintList(query1.ToList<string>(),"======The names of artifacts:");
PrrintList(query2.ToList<string>(),"======The risk values of artifacts:");
PrrintList(query3.ToList<string>(),"======The formated text foreach artifact:");


static void PrrintList(List<string> list,string title)
{
    Console.WriteLine(title);
    
    foreach(var item in list)
    {
        Console.WriteLine(item);

    }
}

// TODO: Bruk Select til tre ulike projeksjoner.
