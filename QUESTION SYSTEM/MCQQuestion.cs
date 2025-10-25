class MCQQuestion : Question
{
    public List<string> Options { get; set; }
    public int CorrectOption { get; set; }

    public MCQQuestion(string body, int mark, string difficulty, List<string> options, int correctOption)
        : base(body, mark, difficulty)
    {
        Options = options;
        CorrectOption = correctOption;
    }

    public override int AskQuestion()
    {
        for (int i = 0; i < Options.Count; i++)
            Console.WriteLine($"{i + 1}. {Options[i]}");

        Console.Write("Your answer: ");
        int answer = Convert.ToInt32(Console.ReadLine());
        return answer == CorrectOption ? Mark : 0;
    }
}
