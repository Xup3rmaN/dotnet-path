for (int i = 1; i <= 7; i++)
{
    PrintDay(i);
}
PrintDay(9);
void PrintDay(int day)
{
    string dayName = GetDayName(day);
    if (dayName == "Нет такого дня")
    {
        Console.WriteLine($"{day}. {dayName}");
        return;
    }
    string weekday = IsWeekend(day) ? "выходной" : "будний";

    Console.WriteLine($"{day}. {dayName} ({weekday})");
}
bool IsWeekend(int day)
{
    return day == 6 || day == 7;
}
string GetDayName(int day)
{
    string dayName = day switch
    {
        1 => "Понедельник",
        2 => "Вторник",
        3 => "Среда",
        4 => "Четверг",
        5 => "Пятница",
        6 => "Суббота",
        7 => "Воскресенье",
        _ => "Нет такого дня"
    };
    return dayName;
}