using System;
using System.Collections.Generic;

namespace QuizApp
{
    class QuizEditor
    {
        public static void Run(QuizStorage storage, List<Question> questions)
        {
            Console.WriteLine("\n=== Editor Login ===");
            Console.Write("Login: ");
            string login = Console.ReadLine();
            Console.Write("Password: ");
            string pass = Console.ReadLine();

            if (login != "admin" || pass != "admin123")
            {
                Console.WriteLine("Access denied.");
                return;
            }

            bool active = true;
            while (active)
            {
                Console.WriteLine("\n1. Add question");
                Console.WriteLine("2. Edit question");
                Console.WriteLine("3. Show questions");
                Console.WriteLine("0. Back");
                Console.Write("Choose: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddQuestion(storage, questions);
                        break;
                    case "2":
                        EditQuestion(storage, questions);
                        break;
                    case "3":
                        ShowQuestions(questions);
                        break;
                    case "0":
                        active = false;
                        break;
                    default:
                        Console.WriteLine("Error.");
                        break;
                }
            }
        }

        private static void AddQuestion(QuizStorage storage, List<Question> questions)
        {
            Question q = new Question();
            Console.Write("Category: ");
            q.Category = Console.ReadLine();

            Console.Write("Question: ");
            q.Text = Console.ReadLine();

            Console.Write("Answers (separated by ';'): ");
            string[] parts = Console.ReadLine().Split(';');
            for (int i = 0; i < parts.Length; i++)
            {
                string item = parts[i].Trim();
                if (item.Length > 0)
                {
                    q.Answers.Add(item);
                }
            }

            Console.Write("Correct answer numbers (separated by ','): ");
            string[] cParts = Console.ReadLine().Split(',');
            for (int i = 0; i < cParts.Length; i++)
            {
                int num;
                if (int.TryParse(cParts[i].Trim(), out num))
                {
                    q.CorrectAnswers.Add(num);
                }
            }

            questions.Add(q);
            storage.SaveQuestions(questions);
            Console.WriteLine("Saved.");
        }

        private static void EditQuestion(QuizStorage storage, List<Question> questions)
        {
            ShowQuestions(questions);
            if (questions.Count == 0)
            {
                return;
            }

            Console.Write("Question number: ");
            int idx;
            if (!int.TryParse(Console.ReadLine(), out idx) || idx < 1 || idx > questions.Count)
            {
                Console.WriteLine("Error.");
                return;
            }

            Question q = questions[idx - 1];
            Console.Write("New category (empty - keep): ");
            string cat = Console.ReadLine();
            if (cat.Trim().Length > 0)
            {
                q.Category = cat.Trim();
            }

            Console.Write("New question (empty - keep): ");
            string txt = Console.ReadLine();
            if (txt.Trim().Length > 0)
            {
                q.Text = txt.Trim();
            }

            Console.Write("New answers separated by ';' (empty - keep): ");
            string rawAns = Console.ReadLine();
            if (rawAns.Trim().Length > 0)
            {
                q.Answers = new List<string>();
                string[] parts = rawAns.Split(';');
                for (int i = 0; i < parts.Length; i++)
                {
                    string item = parts[i].Trim();
                    if (item.Length > 0)
                    {
                        q.Answers.Add(item);
                    }
                }
            }

            Console.Write("New correct numbers separated by ',' (empty - keep): ");
            string rawCor = Console.ReadLine();
            if (rawCor.Trim().Length > 0)
            {
                q.CorrectAnswers = new List<int>();
                string[] cParts = rawCor.Split(',');
                for (int i = 0; i < cParts.Length; i++)
                {
                    int num;
                    if (int.TryParse(cParts[i].Trim(), out num))
                    {
                        q.CorrectAnswers.Add(num);
                    }
                }
            }

            storage.SaveQuestions(questions);
            Console.WriteLine("Updated.");
        }

        private static void ShowQuestions(List<Question> questions)
        {
            for (int i = 0; i < questions.Count; i++)
            {
                Console.WriteLine((i + 1) + ". [" + questions[i].Category + "] " + questions[i].Text);
            }
        }
    }
}