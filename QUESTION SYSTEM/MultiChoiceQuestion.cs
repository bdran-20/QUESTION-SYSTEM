class MultiChoiceQuestion : Question
{
    public List<string> Options { get; set; }
    public List<int> CorrectOptions { get; set; }

    public MultiChoiceQuestion(string body, int mark, string difficulty, List<string> options, List<int> correctOptions)
        : base(body, mark, difficulty)
    {
        Options = options;
        CorrectOptions = correctOptions;
    }

    public override int AskQuestion()
    {
        for (int i = 0; i < Options.Count; i++)
            Console.WriteLine($"{i + 1}. {Options[i]}");

        Console.Write("Your answers : ");
        string[] input = Console.ReadLine().Split(' ');
        List<int> studentAnswers = new List<int>();
        foreach (var s in input)
            studentAnswers.Add(Convert.ToInt32(s));

        bool correct = studentAnswers.Count == CorrectOptions.Count && !studentAnswers.Except(CorrectOptions).Any();
        return correct ? Mark : 0;
    }
}
