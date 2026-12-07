Console.OutputEncoding = System.Text.Encoding.UTF8;
int max = 0;
int sum = 0;
int count = 0;
string[] arr_categoryName = { "Еда", "Транспорт", "Развлечения", "Другое" };
int[] arr_limits = { 800, 300, 500, 400 };
List<int> user_amount = [];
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
            isAmountInvalid = false;
    } while (isAmountInvalid);
    if (amount == 0) break;
    do//делаем пока категория неправильная
    {
        Console.Write($"Категория (1–{arr_categoryName.Length}): ");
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
        }

    } while (isCategoryInvalid);

    string categoryName = GetCategoryName(category);

    int limit = GetLimit(category);

    WriteResult(limit, categoryName, amount);


    if (amount > max)
    {
        max = amount;
    }
    count += 1;
    sum += amount;
}
Console.WriteLine($"=== Итог дня ===\nПокупок: {count}\nВсего: {sum} ₽\nСамая большая покупка: {max} ₽\n");
int days = 7;
Console.WriteLine($"=== Прогноз на неделю ===");
for (int i = 1; i <= days; i++)
{
    Console.WriteLine($"День {i}: {sum * i} ₽");
}

bool IsValidCategory(int category)//проверяем, существует ли введенная категория
{
    return category <= arr_categoryName.Length && category > 0;
}
string GetCategoryName(int category)//получаем название категории по номеру категории
{
    string categoryName = arr_categoryName[category - 1];
    return categoryName;
}
int GetLimit(int category)//получаем лимит по категории
{
    int limit = arr_limits[category - 1];
    return limit;
}
void WriteResult(int limit, string categoryName, int amount)//выводим результат: уложились ли в лимит по категории с нашей суммой
{

    if (limit >= amount)
        Console.WriteLine($"{categoryName}: {amount} ₽ — в пределах лимита, осталось {limit - amount} ₽\n");
    else
        Console.WriteLine($"{categoryName}: {amount} ₽ — лимит {limit} ₽, превышение {amount - limit} ₽\n");

}
