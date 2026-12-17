SpecimenVault vault = new SpecimenVault();
Console.WriteLine("Add 2 specimens");
vault.Add("Glass Fern");
vault.Add("Blue Spore");
vault.PrintAll();
Console.WriteLine("Delete 1 specimen");
vault.Remove("Glass Fern");
vault.PrintAll();
