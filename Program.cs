Student[] pupils = [
    new("Sophia", [90, 86, 87, 98, 100]),
    new("Andrew", [92, 89, 81, 96, 90]),
    new("Emma", [90, 85, 87, 98, 68]),
    new("Logan", [90, 95, 87, 88, 96])
];

Console.WriteLine($"\n{"Student", -18}{"Score", -8}Grade\n");
foreach (Student s in pupils)
{
    Console.WriteLine($"{s.Name + ':', -18}{s.Score, -8}{s.Grade}");
}
Console.Write('\n');
class Student
{
    public string Name { get; }
    public string Grade { get; private set; }
    public decimal Score { get; private set; }
    private readonly List<int> _examResults = [];
  

    public Student(string name, int[]? scores = null)
    {
        this.Name = name;
        this.Grade = "N/A";
        _examResults.AddRange(scores ?? []);
        UpdateScore();
    }

    // Getters
    public int ExamsTaken() { return _examResults.Count; }

    public int GetExamScore(int n)
    {
        if (n >= _examResults.Count)
        {
            throw new InvalidOperationException ($"Cannot get score. Student limited to {_examResults.Count} exams.");
        }

        return _examResults[n];
    } 


    // Setters
    public void AddScore(int n)
    {
        _examResults.Add(n);
        UpdateScore();
    }

    public void AddScore(params int[] arr)
    {
        if (arr.Length == 0) return;
        _examResults.AddRange(arr);
        UpdateScore();
    }

    private void UpdateGrade()
    {
        this.Grade = this.Score switch
        {
            > 97 => "A+",
            > 93 => "A",
            > 90 => "A-",
            > 87 => "B+",
            > 83 => "B",
            > 80 => "B-",
            > 77 => "C+",
            > 73 => "C",
            > 70 => "C-",
            > 67 => "D+",
            > 63 => "D",
            > 60 => "D-",
            _ => "F"
        };
    }

    private void UpdateScore()
    {
        this.Score = _examResults.Count == 0
            ? 0m
            : _examResults.Select(x => (decimal)x).Average();
        if (this.Score == 0m) return;
        UpdateGrade();
    }
}