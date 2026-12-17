Console.WriteLine("");
DroneVault vault = new DroneVault();
vault.Add(new Drone("Delta"));
vault.Add(new Drone("Echo"));
Console.WriteLine("Drones inside vault:");
vault.PrintAll();

//othe names:Delta,Mirage,
// TODO: Eksperimenter med RemoveAt og deretter endring av Name.
Console.WriteLine("Drones inside copy 1:");
List<Drone> copy1 = vault.GetDronesByReference();
List<Drone> copy2 = vault.GetDronesByCopy();

PrintDrones(copy1);

Console.WriteLine("changing the name of the first drone and delete the second one:");
copy1[0].Name="CHANGED";
copy1.RemoveAt(1);
Console.WriteLine("Drones inside vault after data change in copy 1:");
vault.PrintAll();
Console.WriteLine($"Vault count: {vault.Count}");

Console.WriteLine("Drones inside copy 2:");
PrintDrones(copy2);





 void PrintDrones(List<Drone> drones)
    {
        
        foreach (Drone drone in drones)
        {Console.Write("-");
            Console.WriteLine(drone.Name);
        }
    }
