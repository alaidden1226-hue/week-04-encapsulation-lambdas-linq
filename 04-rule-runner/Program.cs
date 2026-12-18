List<int> readings = new List<int> { 12, 88, 41, 93, 55, 7 };
Func<int, bool> IsHighReading2 =value=> value>=60;

Console.WriteLine();
Console.WriteLine($"The list: {String.Join(",",readings)}");

Console.WriteLine("Comapre with a function (value>=60):");

PrintMatching(readings, IsHighReading);
Console.WriteLine("Comapre with a Func (value>=60):");
PrintMatching(readings,IsHighReading2 );



static void PrintMatching(List<int> values, Func<int, bool> condition)
{
    // TODO: Skriv bare verdier der condition(value) er true.
//Console.WriteLine();
    foreach(int i in values)
    {
        if (condition(i))
        {
        Console.WriteLine(i);
        }
    }
}

static bool IsHighReading(int value)
{
    // TODO: Definer "high" som minst 60.
    return value>=60;
}
