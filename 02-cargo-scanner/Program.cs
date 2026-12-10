int cargoWeight = 800;
int maxWeight = 800;
int containerCount = 4;
int expectedContainers = 5;

// TODO: Erstatt false med riktige sammenligningsuttrykk.
bool isOverweight = cargoWeight >800;
bool isExactlyAtLimit = cargoWeight == maxWeight;
bool hasContainers = containerCount >0;
bool countDiffersFromExpected = containerCount == expectedContainers;

Console.WriteLine($"Overweight: {isOverweight}");
Console.WriteLine($"Exactly at limit: {isExactlyAtLimit}");
Console.WriteLine($"Has containers: {hasContainers}");
Console.WriteLine($"Unexpected count: {countDiffersFromExpected}");

//! Har fremdeles ikke hatt om string interpolation i modul 1
