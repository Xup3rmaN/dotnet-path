Console.OutputEncoding = System.Text.Encoding.UTF8;
int max = 0;
int sum = 0;
int count = 0;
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
        Console.Write("Категория (1–4): ");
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
    Console.WriteLine($"День {i}: {sum*i} ₽");
}

bool IsValidCategory(int categoty)//проверяем, существует ли введенная категория
    {
        return GetLimit(categoty) != -1;
    }
    string GetCategoryName(int category)//получаем название категории по номеру категории
    {
        string name = category switch
        {
            1 => "Еда",
            2 => "Транспорт",
            3 => "Развлечения",
            4 => "Другое",
            _ => "Такой категории нет",
        };
        return name;
    }
    int GetLimit(int category)//получаем лимит по категории
    {
        int limit = category switch
        {
            1 => 800,
            2 => 300,
            3 => 500,
            4 => 400,
            _ => -1
        };
        return limit;
    }
void WriteResult(int limit, string categoryName, int amount)//выводим результат: уложились ли в лимит по категории с нашей суммой
{

    if (limit >= amount)
        Console.WriteLine($"{categoryName}: {amount} ₽ — в пределах лимита, осталось {limit - amount} ₽\n");
    else
        Console.WriteLine($"{categoryName}: {amount} ₽ — лимит {limit} ₽, превышение {amount - limit} ₽\n");

}
