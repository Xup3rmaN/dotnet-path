Console.OutputEncoding = System.Text.Encoding.UTF8;
Drink[] drinks = {
    new Drink("Эспрессо", 150),
    new Drink("Капучино", 220),
    new Drink("Латте", 250)
};
List<OrderItem> orderItems = [];
int sum = 0;
int expencive = 0;

while (true)
{
    bool isDrinkInvalid = true;
    int quantity = 0;
    int drinkNumber = 0;
    bool isQuantityInvalid = true;
    do
    {
        Console.Write("Напиток (1–3, 0 — конец): ");
        string? inputPosition = Console.ReadLine();
        if (!int.TryParse(inputPosition, out drinkNumber))
        {
            Console.WriteLine("Нет такого напитка");
            continue;
        }
        else if (drinkNumber == 0) break;
        else if (drinkNumber < 0 || drinkNumber > drinks.Length)
        {
            Console.WriteLine("Нет такого напитка");
            continue;
        }
        isDrinkInvalid = false;
    } while (isDrinkInvalid);
    if (drinkNumber == 0) break;
    do
    {
        Console.Write("Количество: ");
        string? inputPosition = Console.ReadLine();
        if (!int.TryParse(inputPosition, out quantity))
        {
            Console.WriteLine("Нужно число");
            continue;
        }
        else if (quantity < 1)
        {
            Console.WriteLine("Минимум 1");
            continue;
        }
        else if (quantity > 10)
        {
            Console.WriteLine("Не больше 10");
            continue;
        }
        OrderItem position = new OrderItem(drinks[drinkNumber - 1], quantity);
        orderItems.Add(position);
        if (position.GetCost() > expencive) expencive = position.GetCost();
        sum += position.GetCost();
        isQuantityInvalid = false;
    } while (isQuantityInvalid);
}
if (orderItems.Count == 0)
{
    Console.WriteLine("Заказов нет");
    return;
}
Console.WriteLine("\nЗаказ: ");
for (int i = 0; i < orderItems.Count; i++)
{
    orderItems[i].Print(i);
}
Console.WriteLine("\nЧашек по напиткам: ");
for (int i = 0; i < drinks.Length; i++)
{
    int cupCount = 0;
    for (int j = 0; j < orderItems.Count; j++)
    {
        if (orderItems[j].Drink == drinks[i])
        {
            cupCount += orderItems[j].Quantity;
        }
    }
    Console.WriteLine($"{drinks[i].Name}: {cupCount}");
}
Console.WriteLine($"\nИтого: {sum} ₽\nСамая дорогая позиция: {expencive} ₽\nСредняя позиция: {sum / (double)orderItems.Count} ₽");
class OrderItem
{
    public Drink Drink;
    public int Quantity;
    public OrderItem(Drink drink, int quantity)
    {
        Drink = drink;
        Quantity = quantity;
    }
    public int GetCost()
    {
        return Quantity * Drink.Price;
    }
    public void Print(int number)
    {
        Console.WriteLine($"{number + 1}. {Drink.Name} — {Quantity} шт. — {GetCost()} ₽");
    }
}
class Drink
{
    public string Name;
    public int Price;

    public Drink(string name, int price)
    {
        Name = name;
        Price = price;
    }
}