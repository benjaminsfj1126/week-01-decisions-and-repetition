string transmission = "CLEAR";
int interferenceCount = 0;

foreach (char character in transmission)

{   
    if (character == '#')
    {
            Console.WriteLine (interferenceCount++);
    }
}

Console.WriteLine($"Interference markers: {interferenceCount}");