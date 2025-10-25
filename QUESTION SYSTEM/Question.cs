abstract class Question
{
    public string Body { get; set; }
    public int Mark { get; set; }
    public string Difficulty { get; set; }

    public Question(string body, int mark, string difficulty)
    {
        Body = body;
        Mark = mark;
        Difficulty = difficulty;
    }

    public abstract int AskQuestion();
}
