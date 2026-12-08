static List<T> Flatten<T>(List<object> items)
{
    var result = new List<T>();

    foreach (object item in items)
    {
        if (item is List<object> nested)
        {
            result.AddRange(Flatten<T>(nested));
        }
        else if (item is T value)
        {
            result.Add(value);
        }
    }

    return result;
}


var mixed = new List<object> { 1, "two", 3.5, new List<object> { 'x', true } };

Console.WriteLine(string.Join(", ", Flatten<object>(mixed)));  // 1, two, 3.5, x, True
Console.WriteLine(string.Join(", ", Flatten<int>(mixed)));     // 1
