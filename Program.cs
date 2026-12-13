class Program
{
    class Student
    {
        public string Name { get; set; }
        public int Score { get; set; }

        public override string ToString()
        {
            return $"Name:{Name},Score:{Score}";
        }
    }

    static double Calculate(List<Student> students)
    {
        int sum = 0;
        foreach (var student in students)
        {
            sum += student.Score;
        }
        double average = sum / (double)students.Count;
        return average;
    }

    static int CalculateMax(List<Student> students)
    {
        int max = students[0].Score;
        foreach (var student in students)
        {
            if (student.Score > max)
            {
                max = student.Score;
            }
        }
        return max;
    }

    static int CalculateMin(List<Student> students)
    {
        int min = students[0].Score;
        foreach (var student in students)
        {
            if (student.Score < min)
            {
                min = student.Score;
            }
        }
        return min;
    }

    static void Main(string[] args)
    {
        List<Student> students = new List<Student>()
        {
                new Student() { Name = "Əli" ,Score = 40},
                new Student() { Name = "Vəli" ,Score = 45},
                new Student() { Name = "Aysel" ,Score = 18},
                new Student() { Name = "Nigar" ,Score = 55},
                new Student() { Name = "Murad",Score = 60 },
                new Student() { Name = "Orxan",Score = 5 },
                new Student() { Name = "Leyla" ,Score = 100},
                new Student() { Name = "Tural" ,Score = 96},
                new Student() { Name = "Günel" ,Score = 12},
                new Student() { Name = "Elvin",Score = 78  }

        };


     

        double average = Calculate(students);
        int max = CalculateMax(students);
        int min = CalculateMin(students);
        Console.WriteLine($"Average Score: {average}");
        Console.WriteLine($"Max Score: {max}");
        Console.WriteLine($"Min Score: {min}");
    }

    
    

    //Functor yazasiz - cagrildiqda hem sinifin ortalmasinin qaytarsin,hem de ortalamasi en yuxari olan hemde ortalasmsi en asagi olani
}