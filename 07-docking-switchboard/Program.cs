using System.Collections;
using System.Runtime.CompilerServices;

Console.WriteLine("Bruke Code: ");
string dockingCode = Console.ReadLine()??"";
string instruction = "";
// TODO: Bruk switch statement til å sette instruction.
switch (dockingCode)
{
    case "NORTH":
        instruction ="Dock at gate 1";
        break;
    
    case "EAST":
        instruction ="Dock at gate 2";
        break;

    case "SERVICE":
        instruction ="Dock at maintenance bay";
        break;
    
    case "CLOSED":
        instruction ="Hold position";
        break;
    
    default:
        instruction ="Unknown docking code";
        break;
}

Console.WriteLine(instruction);
//NORTH → Dock at gate 1
//EAST → Dock at gate 2
//SERVICE → Dock at maintenance bay
//CLOSED → Hold position
//alt annet → Unknown docking code
