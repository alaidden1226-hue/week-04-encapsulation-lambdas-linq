Archive archive = new Archive();

// TODO del A: Clear outsideList og observer archive.Count.

Console.WriteLine($"Del A:");
archive.Add("A-1");
archive.Add("A-2");
archive.Add("A-3");

Console.WriteLine($"Archive count: {archive.Count}");
List<string> outsideList = archive.oldGetEntries();
Console.WriteLine($"Clearing outsideList ...");
outsideList.Clear();
Console.WriteLine($"Archive count: {archive.Count}");



// TODO del B: Fiks GetEntries(), og prøv eksperimentet på nytt.
Console.WriteLine($"Del B:");
archive.Add("A-1");
archive.Add("A-2");
archive.Add("A-3");

Console.WriteLine($"Archive count: {archive.Count}");
 outsideList = archive.GetEntries();
Console.WriteLine($"Clearing outsideList ...");
outsideList.Clear();
Console.WriteLine($"Archive count: {archive.Count}");

