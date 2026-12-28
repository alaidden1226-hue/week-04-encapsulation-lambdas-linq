using System;


public class ArtifactService
{

    private List<Artifact> artifacts = new List<Artifact>
{
    new Artifact("Echo Stone", "Moon", 73),
    new Artifact("Broken Compass", "Earth", 12),
    new Artifact("Glass Seed", "Mars", 48),
    new Artifact("Signal Cube", "Moon", 91),
    new Artifact("Cold Lens", "Europa", 28)
};

    public List<Artifact> Artifacts { 
        get { return artifacts;} 
        set { artifacts = value;}
         }

   
}

