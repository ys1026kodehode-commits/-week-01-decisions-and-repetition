Console.WriteLine("Input transmission: ");
string transmission = Console.ReadLine()??"";
int interferenceCount = 0;

// TODO: Bruk foreach over transmission.


foreach (char search in transmission)
{
    if (search == '#')
    {
        interferenceCount++;
    }

}

Console.WriteLine($"Interference markers: {interferenceCount}");

//Krav:

//Bruk foreach.
//Ikke bruk LINQ.
//Ikke bruk string.Count(...).
//Test med:

//"AB#CD##EF" → 3
//"CLEAR" → 0
//"###" → 3