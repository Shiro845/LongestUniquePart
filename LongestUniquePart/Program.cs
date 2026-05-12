string input = Console.ReadLine();
string current = "";
string max = "";

for (int i = 0; i < input.Length; i++)
{
    int index = current.IndexOf(input[i]);

    if (index != -1)
    {
        current = current.Substring(index + 1);
    }

    current += input[i];

    if (current.Length > max.Length)
    {
        max = current;
    }
}

Console.WriteLine(max);