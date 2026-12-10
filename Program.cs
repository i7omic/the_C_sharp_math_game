using System.Timers;

var date = DateTime.UtcNow;
string name = GetName();

string GetName()
{
    Console.WriteLine("Please type your name");
    var name = Console.ReadLine();
    return name;
}

Menu(name);
void Menu(string name)
{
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

    switch (gameSelected.Trim().ToLower())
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
}

void AdditionGame(string gameName)
{
    Console.WriteLine(gameName);

    var random = new Random();
    var score = 0;

    int firstNumber;
    int secondNumber;

    for(int i = 0; i < 5; i++)
    {
        firstNumber = random.Next(1, 9);
        secondNumber = random.Next(1, 9);

        Console.WriteLine($"{firstNumber} + {secondNumber}");
        var result = Console.ReadLine();

        if(int.Parse(result) == firstNumber + secondNumber)
        {
            Console.WriteLine("Your answer was correct! Type any key for the next question");
            score++;
            Console.ReadLine();
        }
        else
        {
            Console.WriteLine("Your answer was incorrect. Type any key for the next question");
            Console.ReadLine();
        }
        
        if(i == 4) Console.WriteLine($"Game over. Your final score is {score}");
    }
}
void SubtractionGame(string gameName)
{
    Console.WriteLine(gameName);
    
    var random = new Random();
    var score = 0;

    int firstNumber;
    int secondNumber;

    for(int i = 0; i < 5; i++)
    {
        firstNumber = random.Next(1, 9);
        secondNumber = random.Next(1, 9);

        Console.WriteLine($"{firstNumber} -  {secondNumber}");
        var result = Console.ReadLine();

        if(int.Parse(result) == firstNumber - secondNumber)
        {
            Console.WriteLine("Your answer was correct! Type any key for the next question");
            score++;
            Console.ReadLine();
        }
        else
        {
            Console.WriteLine("Your answer was incorrect. Type any key for the next question");
            Console.ReadLine();
        }
        
        if(i == 4) Console.WriteLine($"Game over. Your final score is {score}");
    }
}
void MultiplicationGame(string gameName)
{
    Console.WriteLine(gameName);
    
    var random = new Random();
    var score = 0;

    int firstNumber;
    int secondNumber;

    for(int i = 0; i < 5; i++)
    {
        firstNumber = random.Next(1, 9);
        secondNumber = random.Next(1, 9);

        Console.WriteLine($"{firstNumber} * {secondNumber}");
        var result = Console.ReadLine();

        if(int.Parse(result) == firstNumber * secondNumber)
        {
            Console.WriteLine("Your answer was correct! Type any key for the next question");
            score++;
            Console.ReadLine();
        }
        else
        {
            Console.WriteLine("Your answer was incorrect. Type any key for the next question");
            Console.ReadLine();
        }
        
        if(i == 4) Console.WriteLine($"Game over. Your final score is {score}");
    }
}
void DivisionGame(string gameName)
{
    var score = 0;

    for(int i = 0; i < 5; i++)
    {
        Console.Clear();
        Console.WriteLine(gameName);
         
        var divisionNumbers = GetDivisionNumbers();
        var firstNumber = divisionNumbers[0];
        var secondNumber = divisionNumbers[1];

        Console.WriteLine($"{firstNumber} / {secondNumber}");
        var result = Console.ReadLine();

        if(int.Parse(result) == firstNumber/secondNumber)
        {
            Console.WriteLine("Your answer was correct! Type any key for the next question");
            score++;
            Console.ReadLine();
        }
        else
        {
            Console.WriteLine("Your answer was incorrect. Type any key for the next question");
            Console.ReadLine();
        }

        if(i == 4) Console.WriteLine($"Game over. Your final score is {score}");
    }
}


int[] GetDivisionNumbers()
{
    var random = new Random();
    var firstNumber = random.Next(0, 99);
    var secondNumber = random.Next(0, 99);

    var result = new int[2];

    while(firstNumber % secondNumber !=0)
    {
        firstNumber = random.Next(0, 99);
        secondNumber = random.Next(0, 99);
    }

    result[0] = firstNumber;
    result[1] = secondNumber;

    return result;
}