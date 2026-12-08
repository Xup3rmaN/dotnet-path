Console.OutputEncoding = System.Text.Encoding.UTF8;
int[] freeSpots = { 10, 10, 10, 10, 10 };
freeSpots[1] = 4;
int costSpot = 350;
int revenue = 0;
int totalTickets = 0;
List<int> rowsList = [];
List<int> ticketsList = [];
while (true)
{
    bool rowIsInvalid = true;
    bool ticketIsInvalid = true;
    int row = 0;
    int tickets = 0;
    do
    {
        Console.Write("Ряд (1–5, 0 — конец): ");
        string? userRow = Console.ReadLine();
        if (!int.TryParse(userRow, out row))
        {
            

            Console.WriteLine("Ряд должен быть числом");
            continue;
        }
        else if (row == 0) break;
        else if (row < 0 || row > 5)
        {
            Console.WriteLine("Рядов всего 5 (1-5) ");
            continue;
        }
        else if (freeSpots[row - 1] == 0)
        {
            Console.WriteLine("В ряду нет свободных мест");
            continue;
        }
        rowIsInvalid = false;
        rowsList.Add(row);
    } while (rowIsInvalid == true);
    if (row == 0) break;
    do
    {
        Console.Write($"Билетов: (свободно {freeSpots[row - 1]}) ");
        string? userTick = Console.ReadLine();
        if (!int.TryParse(userTick, out tickets))
        {

            Console.WriteLine("Количество билетов должно быть числом");
            continue;
        }
        else if (tickets < 1)
        {
            Console.WriteLine("Выберите число больше 0");
            continue;
        }
        else if (tickets > freeSpots[row - 1])
        {
            Console.WriteLine("Свободных мест не хватает");
            continue;
        }
        freeSpots[row - 1] -= tickets;
        revenue += costSpot * tickets;
        ticketsList.Add(tickets);
        totalTickets += tickets;
        ticketIsInvalid = false;
    } while (ticketIsInvalid == true);
}
for (int i = 0; i < ticketsList.Count; i++)
{
    Console.WriteLine($"{i + 1}. Ряд {rowsList[i]} — {ticketsList[i]} билета — {ticketsList[i] * costSpot} ₽");

}
Console.WriteLine($"\nВсего билетов куплено: {totalTickets}\nВыручка: {revenue} ₽\n");
Console.WriteLine($"Свободные места по рядам: ");
for (int i = 0; i < freeSpots.Length; i++)
{
    Console.WriteLine($"Ряд: {i + 1} — свободных мест: {freeSpots[i]} ");
}
