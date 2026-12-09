string[] drinkNames = ["Expresso", "Capuccino", "Latte"];
int[] prices = [150, 220, 250];
int[] accumultaedDrinks = new int[3];
List<int> drinksList = [];
List<int> quantityList = [];
int sum = 0;
int expencive = 0;

while (true)
{
    bool isDrinkInvalid = true;
    bool isQuantityInvalid = true;
    int result = 0;
    int quantity = 0;
    do
    {
        Console.Write("Напиток (1–3, 0 — конец): ");
        string? inputPosition = Console.ReadLine();
        if(!int.TryParse(inputPosition, out result))
        {
            Console.WriteLine("Нет такого напитка");
            continue;
        }
        else if(result == 0) break;
        else if(result < 0 || result > 3)
        {
            Console.WriteLine("Нет такого напитка");
            continue;
        }
        isDrinkInvalid = false;
    } while (isDrinkInvalid);
    if (result == 0) break;
    do
    {
        Console.Write("Введите количество (максимум 10): ");
        string? inputPosition = Console.ReadLine();
        if(!int.TryParse(inputPosition, out quantity))
        {
            Console.WriteLine("Нужно число");
            continue;
        }
        else if(quantity < 1)
        {
            Console.WriteLine("Минимум 1");
            continue;
        }
        else if (quantity > 10)
        {
            Console.WriteLine("Максимум 10");
            continue;
        }
        if (quantity * prices[result - 1] > expencive) expencive = quantity * prices[result - 1];
        drinksList.Add(result);
        quantityList.Add(quantity);
        sum += quantity * prices[result - 1];
        accumultaedDrinks[result - 1] += quantity;
        isQuantityInvalid = false;
    } while (isQuantityInvalid);
}
if(drinksList.Count == 0)
{
    Console.Write("Заказов нет");
    return;
}
Console.WriteLine("\nЗаказ: ");
for (int i = 0; i < drinksList.Count; i++)
{
    Console.WriteLine($"{i+1}. {GetDrinkName(drinksList[i])} — {quantityList[i]} шт. — {prices[drinksList[i]-1]*quantityList[i]} Р");
}
Console.WriteLine("\nЧашек по напиткам: ");
for (int i = 0; i < accumultaedDrinks.Length; i++)
{
    Console.WriteLine($"{GetDrinkName(i+1)}: {accumultaedDrinks[i]}");

}
Console.WriteLine($"\nИтого: {sum} Р\nСамая дорогая позиция: {expencive} Р\nСредняя позиция: {sum / (double)drinksList.Count} Р");
string GetDrinkName(int drinkNum)
{
    string drinkName = drinkNames[drinkNum - 1];
    return drinkName;
}