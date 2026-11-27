Console.OutputEncoding = System.Text.Encoding.UTF8;
int budget = 1000;
int cost = 1200;
if (budget > cost)
    Console.WriteLine($"Осталось {budget - cost} ₽");
else if (budget == cost)
    Console.WriteLine($"Остаток {budget - cost} ₽");
else
    Console.WriteLine($"Не хватает {cost - budget} ₽");