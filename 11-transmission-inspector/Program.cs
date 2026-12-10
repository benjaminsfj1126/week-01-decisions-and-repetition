
string transmission = "AB#CD##EF";
int interferenceCount = 0;

foreach (char character in transmission)

{
    Console.WriteLine(character);
}

if (character == '#')
{
    Console.WriteLine (interferenceCount++);
}

// TODO: Bruk foreach over transmission.

Console.WriteLine($"Interference markers: {interferenceCount}");

// Hovedfokus: foreach over tegn i string

// En radiosending inneholder # som markerer signalforstyrrelser.

// Bruk foreach til å iterere gjennom tegnene i en string og tell hvor mange # som finnes.

// Krav:

// Bruk foreach.
// Ikke bruk LINQ.
// Ikke bruk string.Count(...).
// Test med:

// "AB#CD##EF" → 3
// "CLEAR" → 0
// "###" → 3