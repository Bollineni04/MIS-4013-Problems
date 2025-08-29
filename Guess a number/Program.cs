// data type variable name = value;
Random r = new Random();
// int, bool, char, string, float, double
int rando = r.Next(1, 6);//Could either be 5 + 1 or 6
int userguess;
do
{
    Console.WriteLine("Please guess a number between 1 and 5!");
    string guess = Console.ReadLine();
    userguess = Convert.ToInt32(guess);
    Console.WriteLine($"You guessed {guess}");

    if (rando == userguess)
    {
        Console.WriteLine("You guessed correctly!");
    }
    else
    {
        Console.WriteLine($"You guessed incorrectly! The correct number was {rando}");
    }
} while (userguess != rando);

Console.WriteLine($"Generated a random number with the value {rando}");
//Console.WriteLine("Generated a random number with the value" + rando + "");
