class TrueFalseQuestion : Question
{
    public bool CorrectAnswer { get; set; }

    public TrueFalseQuestion(string body, int mark, string difficulty, bool correctAnswer)
        : base(body, mark, difficulty)
    {
        CorrectAnswer = correctAnswer;
    }

    public override int AskQuestion()
    {
        Console.Write("Your answer (true/false): ");
        bool answer = Convert.ToBoolean(Console.ReadLine());
        return answer == CorrectAnswer ? Mark : 0;
    }
}
