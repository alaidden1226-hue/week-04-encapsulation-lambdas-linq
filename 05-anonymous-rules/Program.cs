List<int> readings = new List<int> { 12, 88, 41, 93, 55, 7, 24, 36 };

Console.WriteLine($"The list: {String.Join(",",readings)}");
Func<int,bool> condition1=value=>value>50;
Func <int,bool> condition2=value=>value%2==0;
Func <int,bool> condition3=value=>value>20&&value<40;
// TODO: Kall PrintMatching minst tre ganger med ulike lambdas.
Console.WriteLine();
Console.WriteLine("Numbers > 50 :");
PrintMatching(readings,condition1);
Console.WriteLine("Even numbers :");
PrintMatching(readings,condition2);
Console.WriteLine("numbers between 20 and 40");

PrintMatching(readings,condition3);

static void PrintMatching(List<int> values, Func<int, bool> condition)
{
    foreach (int value in values)
    {
        if (condition(value))
        {
            Console.WriteLine(value);
        }
    }
}
