int bestGrade = 0;
int sum = 0;
List<int> grades = [];
int[] gradeCounts = new int[4];

while (true)
{
    Console.Write("Оценка (2–5, 0 — конец): ");
    string? inputGrade = Console.ReadLine();
    if (!int.TryParse(inputGrade, out int grade))
    {
        Console.WriteLine("Оценка должна быть числом");
        continue;
    }
    else if (grade == 0)
    {
        break;
    }
    else if (grade < 2 || grade > 5)
    {
        Console.WriteLine("Оценка должна быть от 2 до 5");
        continue;
    }
    grades.Add(grade);
    gradeCounts[grade - 2] += 1;
    if (grade > bestGrade)
    {
        bestGrade = grade;
    }
    sum += grade;


}
if (grades.Count == 0)
{
    Console.WriteLine("Оценок нет");
    return;
}
Console.WriteLine();
for (int i = 0; i < grades.Count; i++)
{
    Console.WriteLine($"{i + 1}. {grades[i]}");
}
Console.WriteLine($"\nОценок: {grades.Count}\nСредний балл: {Average(sum, grades.Count)}\nЛучшая: {bestGrade}\n");
for (int i = 0; i < gradeCounts.Length; i++)
{
    Console.WriteLine($"Оценка {i + 2}: {gradeCounts[i]} раз");
}
static double Average(int sum, double count)
{
    return (sum / count);
}