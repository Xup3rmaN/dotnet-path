string[] trainingNames = { "Бег", "Велосипед", "Плаванье" };
int[] accumulatedTrainings = new int[trainingNames.Length];
List<int> minutes = [];
List<int> types = [];
double total = 0;
int max = 0;
while (true)
{
    bool isMinutesInvalid = true;
    bool isTypeInvalid = true;
    int result = 0;
    int typeResult = 0;
    do
    {
        Console.Write("Минут (0 — конец): ");
        string? inputNum = Console.ReadLine();
        if (!int.TryParse(inputNum, out result))
        {
            Console.WriteLine("Нужно число");
            continue;
        }
        if (result == 0) break;
        else if (result < 0)
        {
            Console.WriteLine("Не может быть отрицательным ");
            continue;
        }
        else if (result > 300)
        {
            Console.WriteLine("Слишком долго ");
            continue;
        }
        minutes.Add(result);
        isMinutesInvalid = false;
    } while (isMinutesInvalid);
    if (result == 0) break;
    do
    {
        Console.Write("Вид (1-3): ");
        string? inputType = Console.ReadLine();
        if (!int.TryParse(inputType, out typeResult))
        {
            Console.WriteLine("Такого вида нет.");
            continue;
        }
        else if (typeResult < 1 || typeResult > trainingNames.Length)
        {
            Console.WriteLine("Такого вида нет.");
            continue;
        }
        accumulatedTrainings[typeResult - 1] += result;
        if (result > max) max = result;
        total += result;
        types.Add(typeResult);
        isTypeInvalid = false;

    } while (isTypeInvalid);
}
if (minutes.Count == 0)
{
    Console.WriteLine("Тренировок нет");
    return;
}
Console.WriteLine("\nТренировки: ");
for (int i = 0; i < minutes.Count; i++)
{
    Console.WriteLine($"{i + 1}. {GetTrainingName(types[i])} — {minutes[i]} мин");
}
Console.WriteLine("\nПо видам: ");
for (int i = 0; i < accumulatedTrainings.Length; i++)
{
    Console.WriteLine($"{i + 1}. {GetTrainingName(i + 1)}: {accumulatedTrainings[i]} мин");
}
Console.WriteLine($"\nВсего: {total}\nСамая длинная: {max}\nСреднее: {total / (minutes.Count)}");
string GetTrainingName(int trainingNum)
{
    string trainingName = trainingNames[trainingNum - 1];
    return trainingName;
}
