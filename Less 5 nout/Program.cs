Console.OutputEncoding = System.Text.Encoding.UTF8;
string[] categoryNames = { "Еда", "Транспорт", "Развлечения", "Другое" };
int[] limits = { 800, 300, 500, 400 };
List<int> amounts = [];
List<int> categories = [];
int[] spentByCategory = new int[categoryNames.Length];
while (true)
{

    int amount = 0;
    int category = 0;
    bool isAmountInvalid = true;
    bool isCategoryInvalid = true;
    do
    {//делаем пока сумма некорректная: ввод, проверки

        Console.Write("Сумма (0 — конец дня): ");
        string? amountInput = Console.ReadLine();
        if (!int.TryParse(amountInput, out amount))
        {
            Console.WriteLine("Сумма должна быть числом");
            continue;
        }
        else if (amount < 0)
        {
            Console.WriteLine("Сумма не может быть отрицательной");
            continue;
        }
        else
        {
            isAmountInvalid = false;

        }
    } while (isAmountInvalid);
    if (amount == 0) break;
    do//делаем пока категория неправильная
    {
        Console.Write($"Категория (1–{categoryNames.Length}): ");
        string? categoryInput = Console.ReadLine();
        if (!int.TryParse(categoryInput, out category))
        {
            Console.WriteLine("Категория должна быть числом");
            continue;
        }
        else if (!IsValidCategory(category))
        {
            Console.WriteLine("Такой категории не существует");
            continue;
        }
        else
        {
            isCategoryInvalid = false;
            categories.Add(category);
            amounts.Add(amount);
            spentByCategory[category - 1] += amount;
        }

    } while (isCategoryInvalid);
}
Console.WriteLine($"Покупки за день: ");
for (int i = 0; i < amounts.Count; i++)//выводим все покупки за день
{
    Console.WriteLine($"{i + 1}. {GetCategoryName(categories[i])} — {amounts[i]} ₽");
}
Console.WriteLine($"\nПо категориям: ");
for (int i = 0; i < categoryNames.Length; i++)
{
    WriteResult(spentByCategory[i], GetLimit(categories[i]), categoryNames[i]);//выводим покупки по категориям
}
int total = 0;//накопитель общей суммы
for (int i = 0; i < spentByCategory.Length; i++)
    total += spentByCategory[i];
Console.WriteLine($"\nВсего: {total} ₽, покупок: {amounts.Count}");

bool IsValidCategory(int category)//проверяем, существует ли введенная категория
{
    return category <= categoryNames.Length && category > 0;
}
string GetCategoryName(int category)//получаем название категории по номеру категории
{
    string categoryName = categoryNames[category - 1];
    return categoryName;
}
int GetLimit(int category)//получаем лимит по категории
{
    int limit = limits[category - 1];
    return limit;
}
void WriteResult(int spent, int limit, string name)//выводим результат: уложились ли в лимит по категории с нашей суммой
{

    if (limit >= spent)
        Console.WriteLine($"{name}: {spent} ₽ из {limit} ₽ — осталось {limit - spent} ₽");
    else
        Console.WriteLine($"{name}: {spent} ₽ из {limit} ₽ — превышение {spent - limit} ₽");
}
