string[] fizzbuzzes = {
    "Fizz",
    "Buzz",
    "FizzBuzz",
    "чисел"
};
int[] accumulatedFizzBuzzes = new int[fizzbuzzes.Length];
const int Fizz = 3;
const int FirstCycle = 15;
const int Buzz = 5;
const int Min = 1;
const int Max = 1000;
for (int i = 1; i <= FirstCycle; i++)
{
    Console.WriteLine(GetFizzBuzz(i));
}
string GetFizzBuzz(int number)
{
    if (number % Fizz == 0 && number % Buzz == 0)
    {
        return fizzbuzzes[2];
    }
    else if (number % Fizz == 0)
    {
        return fizzbuzzes[0];
    }
    else if (number % Buzz == 0)
    {
        return fizzbuzzes[1];
    }
    return number.ToString();
}
int number = Input.ReadNumber("До какого числа: ", Min, Max);
for (int i = 1; i <= number; i++)
{
    string fizzBuzzResult = GetFizzBuzz(i);
    Console.WriteLine(fizzBuzzResult);
    int index = Array.IndexOf(fizzbuzzes, fizzBuzzResult);
    if (index == -1) accumulatedFizzBuzzes[3] += 1;
    else
        accumulatedFizzBuzzes[index] += 1;
}
for (int i = 0; i < accumulatedFizzBuzzes.Length; i++)
{
    Console.Write($"{fizzbuzzes[i]}: {accumulatedFizzBuzzes[i]}");
    if (i < accumulatedFizzBuzzes.Length - 1)
        Console.Write(", ");
}
Console.WriteLine();
static class Input
{
    public static int ReadNumber(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (!int.TryParse(input, out int number))
            {
                Console.WriteLine("Нужно число");
                continue;
            }
            if (number < min || number > max)
            {
                Console.WriteLine($"Нужно число от {min} до {max}");
                continue;
            }
            return number;
        }
    }

}