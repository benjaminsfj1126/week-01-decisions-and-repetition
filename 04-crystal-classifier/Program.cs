int energy = 55;
string classification;

if (energy <20)
{
    classification = "dormant";
}
else if (energy <= 20 && energy >=49)
{
    classification = "stable";
}
else if (energy >= 50 && energy <= 79)
{
    classification = "unstable";
}
else
{
    classification = "Critical";
}

Console.WriteLine($"Classification: {classification}");


//! her også.. Har ikke hatt string interpolation i modul 1