

//--------------------------------------------------------------------------------------------

List<string> names = new List<string> { "Tom", "Alexander", "John", "Matthew", "Steve" };

Predicate<string> isLongName = name => name.Length < 5;

FilterNames(names, isLongName);


void FilterNames(List<string> names, Predicate<string> condition)
{
    foreach (string name in names)
    {
        if (condition(name))
            Console.WriteLine(name);
    }
}

//--------------------------------------------------------------------------------------------

names = names.FindAll(n => n.Length > 5);
foreach(string n in names)
{
    Console.WriteLine(n);
}

//--------------------------------------------------------------------------------------------

names = names.FindAll(n => n[0] == 'A');
foreach (string n in names)
{
    Console.WriteLine(n);
}