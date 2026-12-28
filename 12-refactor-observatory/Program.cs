//MVC
ArtifactService _service=new ArtifactService();
ArtifactView _view=new ArtifactView(_service);

while (true)
{
    ShowMenu();

    string? choice = Console.ReadLine();

    if (choice == "1")
    {
        _view.ShowAll();
    }
    else if (choice == "2")
    {
        _view.FindHighRisk(a => a.Risk >= 60);


    }
    else if (choice == "3")
    {
        Console.Write("Origin: ");
        string? origin = Console.ReadLine();

        if (!string.IsNullOrWhiteSpace(origin))
        {
             _view.FindOrigin(a => a.Origin.Equals(origin, StringComparison.OrdinalIgnoreCase));
        }
    }
    else if (choice == "4")
    {
        break;
    }
    else
    {
        Console.WriteLine("Unknown choice.");
    }
}

static void ShowMenu()
{
    Console.WriteLine();
    Console.WriteLine("1 - Show all");
    Console.WriteLine("2 - Show high risk");
    Console.WriteLine("3 - Search origin");
    Console.WriteLine("4 - Quit");
    Console.Write("Choice: ");
}


// TODO: Refaktorer den fungerende monolitten til tydelige ansvar/layers.

