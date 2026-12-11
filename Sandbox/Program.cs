List <Student> studentList = [];
studentList.Add(new Student("Anya", 87));
studentList.Add(new Student("Boris", 45));
studentList.Add(new Student("Zhanna", 34));
Student best = studentList[0];
for (int i = 0; i < studentList.Count; i++)
{
    Console.WriteLine($"{i + 1}. {studentList[i].Name} — {studentList[i].Score}");
}
foreach (Student student in studentList) 
    if (student.Score > best.Score) 
    { 
        best = student; 
    }
Console.WriteLine($"Лучший: {best.Name} ({best.Score})");
class Student
{
    public string Name;
    public int Score;
    public Student(string name, int score)
    {
        Name = name;
        Score = score;
    }
}