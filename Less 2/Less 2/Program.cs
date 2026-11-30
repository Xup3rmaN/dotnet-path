Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("Введите сумму");
string? amountInput = Console.ReadLine();
if (!int.TryParse(amountInput, out int amount))
{
    Console.WriteLine("Сумма должна быть числом");
    return;
}
if (amount < 0)
{
    Console.WriteLine("Сумма не может быть отрицательной");
    return;
}
Console.WriteLine("Введите категорию");
string? categoryInput = Console.ReadLine();
if (!int.TryParse(categoryInput, out int category))
{
    Console.WriteLine("Категория должна быть числом");
    return;
}


string name = category switch
{
    1 => "Еда",
    2 => "Транспорт",
    3 => "Развлечения",
    4 => "Другое",
    _ => "Такой категории нет"
};
int limit = category switch
{
    1 => 800,
    2 => 300,
    3 => 500,
    4 => 400,
    _ => -1
};
if (limit == -1)
{
    Console.WriteLine("Нет такой категории");
    return;
}
if (limit >= amount)
    Console.WriteLine($"{name}: {amount} ₽ — в пределах лимита, осталось {limit - amount} ₽");
else
    Console.WriteLine($"{name}: {amount} ₽ — лимит {limit}, превышение {amount - limit} ₽");
