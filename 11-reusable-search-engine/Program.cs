Func<Artifact, bool> cHighRisk=(x)=>x.Risk>=50;
   

ArtifactArchive archive = new ArtifactArchive();
archive.Add(new Artifact("Echo Stone", "Moon", 73));
archive.Add(new Artifact("Broken Compass", "Earth", 12));
archive.Add(new Artifact("Glass Seed", "Mars", 48));
archive.Add(new Artifact("Signal Cube", "Moon", 91));

// TODO: Kall FindArtifacts med minst tre forskjellige lambdas.

PrintArtifacts(archive.FindArtifacts(cHighRisk),"Artifacts med høy risiko");
PrintArtifacts(archive.FindArtifacts((x)=>x.Origin=="Moon"),"Artifacts med bestemt origin");
PrintArtifacts(archive.FindArtifacts((x)=>x.Name.Contains("Glass")),"Artifacts med navn som inneholder en tekstbit");






void PrintArtifacts(List<Artifact> artifacts,string Title)
{
    Console.WriteLine($"=== {Title} ===");
    foreach(Artifact item in artifacts)
    {
        Console.WriteLine($"Name:{item.Name},Origin:{item.Origin},Risk:{item.Risk}");
    }

}