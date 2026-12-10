int signalStrength = 69;
string status = "";

if (signalStrength >= 70)
{
    status = "STRONG";
}
else
{
    status = "WEAK";
}

Console.WriteLine(status);
Console.WriteLine($"Signal status: {status}");

//! Har ikke hatt om variable scope i modul 1!