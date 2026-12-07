Console.WriteLine("Bruke SINGNAL typpe: ");
string signal = Console.ReadLine()?? "";

// TODO: Lag switch med kombinerte case-labels.



switch (signal)
{
    case "RED":
    case "CRIMSON":
    case "SCARLET":
        Console.WriteLine("Evacuate deck");
        break;

    case "AMBER":
    case "YELLOW":
        Console.WriteLine("Prepare crew");
        break;

    case "GREEN":
        Console.WriteLine("No emergency");
        break;

    default:
    Console.WriteLine("Unknown signal");
    break;

}





//RED, CRIMSON, SCARLET → Evacuate deck
//AMBER, YELLOW → Prepare crew
//GREEN → No emergency
//andre verdier → Unknown signal