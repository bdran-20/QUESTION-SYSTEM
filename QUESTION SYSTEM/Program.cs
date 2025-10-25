using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.WriteLine("Choose mode: 1- Doctor  2- Student");
        string mode = Console.ReadLine();

        List<Question> QuestionBank = new List<Question>();

        if (mode == "1")
        {
            Console.Write("How many questions do you want to add? ");
            int count = Convert.ToInt32(Console.ReadLine());

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"\nQuestion {i + 1}:");
                Console.WriteLine("Select type: 1-MCQ  2-True/False  3-Multi Choice");
                string type = Console.ReadLine();

                Console.Write("Enter question body: ");
                string body = Console.ReadLine();

                Console.Write("Enter mark: ");
                int mark = Convert.ToInt32(Console.ReadLine());

                Console.Write("Enter difficulty: ");
                string difficulty = Console.ReadLine();

                if (type == "1")
                {
                    List<string> options = new List<string>();
                    for (int j = 1; j <= 4; j++)
                    {
                        Console.Write($"Option {j}: ");
                        options.Add(Console.ReadLine());
                    }

                    Console.Write("Enter correct option number: ");
                    int correct = Convert.ToInt32(Console.ReadLine());

                    QuestionBank.Add(new MCQQuestion(body, mark, difficulty, options, correct));
                }
                else if (type == "2")
                {
                    Console.Write("Enter correct answer (true/false): ");
                    bool correct = Convert.ToBoolean(Console.ReadLine());
                    QuestionBank.Add(new TrueFalseQuestion(body, mark, difficulty, correct));
                }
                else if (type == "3")
                {
                    List<string> options = new List<string>();
                    for (int j = 1; j <= 4; j++)
                    {
                        Console.Write($"Option {j}: ");
                        options.Add(Console.ReadLine());
                    }

                    Console.Write("Enter correct options separated by spaces (e.g. 1 3): ");
                    string[] correctInput = Console.ReadLine().Split(' ');
                    List<int> correctOptions = new List<int>();
                    foreach (var item in correctInput)
                        correctOptions.Add(Convert.ToInt32(item));

                    QuestionBank.Add(new MultiChoiceQuestion(body, mark, difficulty, options, correctOptions));
                }
            }

            Console.WriteLine("\nAll questions saved successfully!");
            Console.WriteLine("\n========== Start Exam ==========");
            Console.WriteLine("Time of the exam: " + DateTime.Now);
            Console.WriteLine("Number of questions: " + QuestionBank.Count + "\n");
        }

        int totalScore = 0;
        foreach (var q in QuestionBank)
        {
            Console.WriteLine(q.Body);
            int score = q.AskQuestion();
            totalScore += score;
            Console.WriteLine("----------------------------------\n");
        }

        Console.WriteLine($"Exam finished. Your total score: {totalScore}");
    }
}









//------------------------------------------  ملحوظة هامة   ---------------------------------------

//انا استخدمت شات علشان يساعدني في بعض الحاجات علشان اكتب CLEAN CODE 
//بس اللوجيك كله انا اللي عامله انما انا خلصت وحطيت الكود علي شات علشان يعمله فورمات ويعدل الاسماء 
// لو في اي فيد باك ممكن جضرتك تسيبهالي 
// شكرااااا