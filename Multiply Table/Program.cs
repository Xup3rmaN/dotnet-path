Console.Write("Введите число (1-9): ");
string? inputNum = Console.ReadLine();

if (!int.TryParse(inputNum, out int multNum))
{
    Console.WriteLine("Введено не число");
    return;
}
else if (multNum < 1 || multNum > 9)
{
    Console.WriteLine("Число вне предела (1-9)");
    return;
}
for (int i = 1; i <= 10; i++)
{
    Console.WriteLine($"{multNum} x {i} = {i * multNum}");
}
Console.WriteLine($"Только четные результаты: ");
for (int i = 1; i <= 10; i++)
{
    if ((i * multNum) % 2 != 0)
        continue;
    Console.WriteLine($"{multNum} x {i} = {i * multNum}");
}
