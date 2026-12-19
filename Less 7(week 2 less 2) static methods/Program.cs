Console.OutputEncoding = System.Text.Encoding.UTF8;
Drink[] drinks = {
    new Drink("Эспрессо", 150),
    new Drink("Капучино", 220),
    new Drink("Латте", 250)
};

List<OrderItem> orderItems = [];
int totalCost = 0;
int mostExpensiveCost = 0;

while (true)
{
    int drinkNumber = Input.ReadNumber($"Напиток ({OrderItem.MinQuantity}—{drinks.Length}, {OrderItem.ExitCode} — конец): ", OrderItem.ExitCode, drinks.Length);
    if (drinkNumber == OrderItem.ExitCode) break;
    int quantity = Input.ReadNumber("Количество: ", OrderItem.MinQuantity, OrderItem.MaxQuantity);
    OrderItem position = new OrderItem(drinks[drinkNumber - 1], quantity);
    int positionCost = position.GetCost();
    orderItems.Add(position);
    if (positionCost > mostExpensiveCost) mostExpensiveCost = positionCost;
    totalCost += positionCost;
}
if (orderItems.Count == 0)
{
    Console.WriteLine("Заказов нет");
    return;
}
Console.WriteLine("\nЗаказ:");
for (int i = 0; i < orderItems.Count; i++)
{
    orderItems[i].Print(i + 1);
}
Console.WriteLine("\nЧашек по напиткам:");
for (int i = 0; i < drinks.Length; i++)
{
    int cupCount = 0;
    for (int j = 0; j < orderItems.Count; j++)
    {
        if (orderItems[j].GetDrink() == drinks[i])
        {
            cupCount += orderItems[j].GetQuantity();
        }
    }
    Console.WriteLine($"{drinks[i].GetName()}: {cupCount}");
}
Console.WriteLine($"\nИтого: {totalCost} ₽\nСамая дорогая позиция: {mostExpensiveCost} ₽\nСредняя позиция: {totalCost / (double)orderItems.Count} ₽");
Console.WriteLine($"Создано позиций: {OrderItem.GetCreatedCount()}");
static class Input
{
    public static int ReadNumber(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (!int.TryParse(input, out int userNum))
            {
                Console.WriteLine("Нужно число");
                continue;
            }
            if (userNum < min || userNum > max)
            {
                Console.WriteLine($"Нужно число от {min} до {max}");
                continue;
            }
            return userNum;
        }
    }

}
class OrderItem
{
    public const int MaxQuantity = 10;
    public const int MinQuantity = 1;
    public const int ExitCode = 0;
    private Drink _drink;
    private int _quantity;
    private static int _createdCount;
    public OrderItem(Drink drink, int quantity)
    {
        _drink = drink;
        _quantity = quantity;
        _createdCount++;
    }
    public void Print(int number)
    {
        Console.WriteLine($"{number}. {_drink.GetName()} — {_quantity} шт. — {GetCost()} ₽");
    }
    public int GetCost()
    {
        return _quantity * _drink.GetPrice();
    }
    public int GetQuantity()
    {
        return _quantity;
    }
    public Drink GetDrink()
    {
        return _drink;
    }
    public static int GetCreatedCount()
    {
        return _createdCount;
    }
}
class Drink
{
    private string _name;
    private int _price;

    public Drink(string name, int price)
    {
        _name = name;
        _price = price;
    }
    public string GetName()
    {
        return _name;
    }
    public int GetPrice()
    {
        return _price;
    }
}