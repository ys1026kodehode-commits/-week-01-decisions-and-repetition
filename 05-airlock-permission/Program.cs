bool hasSuit = true;
int oxygenPercent = 21;
int pressure = 101;
bool alarmActive = false;

// TODO: Kombiner alle kravene i ett logisk uttrykk.
bool canOpenAirlock = hasSuit && oxygenPercent < 30 && pressure >= 90 && pressure <= 130 && !alarmActive;


if (canOpenAirlock)
{
    Console.WriteLine("ACCESS GRANTED");
}
else
{
    Console.WriteLine("ACCESS DENIED");
}
