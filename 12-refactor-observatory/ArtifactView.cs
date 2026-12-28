using System;



public class ArtifactView
{
    ArtifactService _service;
    public ArtifactView(ArtifactService service)
    {
        _service=service;
    }
    public void ShowAll()
    {
    foreach (Artifact artifact in _service.Artifacts)
    {
        Console.WriteLine($"{artifact.Name} | {artifact.Origin} | {artifact.Risk}");
    }
    }

  public void FindHighRisk(Func<Artifact, bool> condition)
    {
        // TODO: Bruk condition til å filtrere og returner en ny liste.

        List<Artifact> result= _service.Artifacts.Where(condition).ToList<Artifact>();
        foreach (Artifact artifact in result)
    {
         Console.WriteLine($"{artifact.Name} | {artifact.Risk}");
    }
    }
public void FindOrigin(Func<Artifact, bool> condition)

    {
     List<Artifact> result= _service.Artifacts.Where(condition).ToList<Artifact>();
    foreach (Artifact artifact in result)
    {
         Console.WriteLine(artifact.Name);
    }
    }
}
