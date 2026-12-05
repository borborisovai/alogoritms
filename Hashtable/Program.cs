Console.WriteLine("Hello, World!");
System.Collections.Hashtable hashtable = new();
string test = "aboba";
hashtable.Add(test.GetHashCode(), test);

foreach (var h in hashtable)
{
    Console.WriteLine(h);
}
