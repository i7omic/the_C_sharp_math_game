Console.WriteLine("Please type your name");

var name = Console.ReadLine();
var date = DateTime.UtcNow;

Console.WriteLine("------------------------------------------------");
Console.WriteLine($"Hello {name.ToUpper()}. It's {date.DayOfWeek}. This is your math's game. That's great that you're working on improving yourself\n");
Console.WriteLine(@$"What game would you like to play today? Choose from the options below: 
A - Addition
S - Subtraction
M - Multiplication
D - Division
Q - Quit the program");
Console.WriteLine("------------------------------------------------");

var gameSelected = Console.ReadLine();

switch(gameSelected.Trim().ToLower())
{
    case "a":
        AdditionGame("Addition game selected");
        break;

    case "s":
        SubtractionGame("Subtraction game selected");
        break;
    
    case "m":
        MultiplicationGame("Multiplcation game selected");
        break;

    case "d":
        DivisionGame("Division game selected");
        break;

    case "q":
        Console.WriteLine("Goodbye");
        Environment.Exit(1);
        break;

    default:
        Console.WriteLine("Invalid Input");
        break;
}


void AdditionGame(string gameName)
{
    Console.WriteLine(gameName);
}
void SubtractionGame(string gameName)
{
    Console.WriteLine(gameName);   
}
void MultiplicationGame(string gameName)
{
    Console.WriteLine(gameName);
}
void DivisionGame(string gameName)
{
    Console.WriteLine(gameName);
}