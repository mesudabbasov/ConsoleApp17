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

    class StatsResult
    {
        public double Average { get; set; }
        public Student MaxStudent { get; set; }
        public Student MinStudent { get; set; }
    }

    static void Main(string[] args)
    {
        List<Student> students = new List<Student>()
        {
            new Student() { Name = "Əli", Score = 40 },
            new Student() { Name = "Vəli", Score = 45 },
            new Student() { Name = "Aysel", Score = 18 },
            new Student() { Name = "Nigar", Score = 55 },
            new Student() { Name = "Murad", Score = 60 },
            new Student() { Name = "Orxan", Score = 5 },
            new Student() { Name = "Leyla", Score = 100 },
            new Student() { Name = "Tural", Score = 96 },
            new Student() { Name = "Günel", Score = 12 },
            new Student() { Name = "Elvin", Score = 78 }
        };

        Func<List<Student>, StatsResult> getStats = (list) =>
        {
            int sum = 0;
            Student max = list[0];
            Student min = list[0];

            foreach (var student in list)
            {
                sum += student.Score;

                if (student.Score > max.Score)
                    max = student;

                if (student.Score < min.Score)
                    min = student;
            }

            return new StatsResult
            {
                Average = (double)sum / list.Count,
                MaxStudent = max,
                MinStudent = min
            };
        };

        StatsResult result = getStats(students);

        Console.WriteLine($"Average: {result.Average}");
        Console.WriteLine($"Max: {result.MaxStudent}");
        Console.WriteLine($"Min: {result.MinStudent}");
    }
}

