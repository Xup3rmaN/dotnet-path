int secret = 42;
bool isGuessed = false;
int countGuess = 0;
do
{
    Console.Write("Твоё число (1–100): ");
    string? inputNum = Console.ReadLine();
    if (!int.TryParse(inputNum, out int number))
    {
        Console.WriteLine("Введите именно число");
        continue;
    }
    else if (number < 1 || number > 100)
    {
        Console.WriteLine("Число должно быть от 1 до 100");
        continue;
    }
    else if (number < secret)
    {
        Console.WriteLine("Больше");

    }
    else if (number > secret)
    {
        Console.WriteLine("Меньше");
    }
    else
    {
        isGuessed = true;
    }
    countGuess += 1;
} while (isGuessed == false);
Console.WriteLine($"Угадал!\nПопыток: {countGuess}");