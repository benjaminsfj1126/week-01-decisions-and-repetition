
string signal = "AMBER";
string instruction = "";

switch (signal)
{
case "RED":
case "CRIMSON": 
case "SCARLET":
    instruction = "Evacuate deck";
    break;

case "AMBER":
case "YELLOW":
    instruction = "Prepare crew";
    break;

case "GREEN":
    instruction = "No emergency";
    break;

default:
    instruction = "Unknown signal";
    break;
}
Console.WriteLine(instruction);

// TODO: Lag switch med kombinerte case-labels.

// Hovedfokus: flere case-labels med samme handling

// Et nødpanel bruker signalene RED, CRIMSON og SCARLET for samme alarmtype.

// Bruk en switch der flere case-labels deler samme kodeblokk.

// Regler:

// RED, CRIMSON, SCARLET → Evacuate deck
// AMBER, YELLOW → Prepare crew
// GREEN → No emergency
// andre verdier → Unknown signal
// Ikke dupliser samme Console.WriteLine tre ganger for de røde kodene.