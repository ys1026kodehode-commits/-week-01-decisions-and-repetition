using System.Runtime.CompilerServices;

for (int cycle = 1; cycle <= 30; cycle++)
{
    // TODO: Skriv riktig resultat for cycle.

    if(cycle % 4 == 0 && cycle % 6 == 0)
    {
        Console.WriteLine("FULL SERVICE");
    }

    else if (cycle % 4 == 0)
    {
        Console.WriteLine("FILTER CHECK");
    }

    else if (cycle % 6 == 0)
    {
        Console.WriteLine("THRUSTER CHECK");
    }

    else
    {
        Console.WriteLine(cycle);
    }
}



//delelig med både 4 og 6 → FULL SERVICE
//ellers delelig med 4 → FILTER CHECK
//ellers delelig med 6 → THRUSTER CHECK
//ellers → selve syklusnummeret
//Krav:

//Bruk én løkke fra 1 til 30.
//Bruk % for divisibilitet.
//Sjekk den mest spesifikke regelen først.