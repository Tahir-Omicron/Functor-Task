namespace FunctorTask;

class Student
{
    public string Name { get; set; }
    public int Score { get; set; }

    public Student(string name, int score)
    {
        Name = name;
        Score = score;
    }

    public override string ToString()
    {
        return $"Name: {Name}, Score: {Score}";
    }
}

class ClassResult
{
    public double Average { get; set; }
    public Student Highest { get; set; }
    public Student Lowest { get; set; }

    public ClassResult(double average, Student highest, Student lowest)
    {
        Average = average;
        Highest = highest;
        Lowest = lowest;
    }

    public override string ToString()
    {
        return $"Sinifin ortalamasi: {Average:F2}\nEn yuxari: {Highest}\nEn asagi: {Lowest}";
    }
}

class Program
{
    static ClassResult GetClassResult(List<Student> students)
    {
        double sum = 0;
        Student max = students[0];
        Student min = students[0];

        foreach (Student student in students)
        {
            sum += student.Score;

            if (student.Score > max.Score)
                max = student;

            if (student.Score < min.Score)
                min = student;
        }

        double average = sum / students.Count;
        return new ClassResult(average, max, min);
    }

    static void Main(string[] args)
    {
        List<Student> students = new List<Student>()
        {
            new Student("Tahir", 88),
            new Student("Kamran", 74),
            new Student("Sevinc", 95),
            new Student("Rauf", 42),
            new Student("Lale", 81),
            new Student("Farid", 63),
            new Student("Aynur", 91),
            new Student("Samir", 55)
        };

        if (students.Count == 0)
        {
            Console.WriteLine("Telebe siyahisi bosdur.");
            return;
        }

        Func<List<Student>, ClassResult> functor = GetClassResult;
        ClassResult result = functor(students);

        Console.WriteLine(result);
    }
}
