Console.WriteLine("Hvor mange charges har du ?: ");
int charge = Convert.ToInt32(Console.ReadLine()??"");
int drainPerCycle = 5;

// TODO: Bruk while til å simulere utladingen.

while(charge > 0)
{
    Console.WriteLine($"Charge: {charge}");
    charge = charge - drainPerCycle;
}

Console.WriteLine("Power cell offline.");

//skriver gjeldende charge
//reduserer charge
//stopper når charge er 0 eller lavere