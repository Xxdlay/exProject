using System;
using System.Collections.Generic;

namespace QuizApp
{
    class Program
    {
        static QuizStorage storage = new QuizStorage();
        static List<User> users = new List<User>();
        static List<Question> questions = new List<Question>();
        static List<QuizResult> results = new List<QuizResult>();
        static User currentUser = null;

        static void Main(string[] args)
        {
            users = storage.LoadUsers();
            questions = storage.LoadQuestions();
            results = storage.LoadResults();

            bool running = true;
            while (running)
            {
                Console.WriteLine("\n=== QUIZ ===");
                Console.WriteLine("1. Login");
                Console.WriteLine("2. Register");
                Console.WriteLine("3. Quiz Editor");
                Console.WriteLine("0. Exit");
                Console.Write("Choose: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Login();
                        break;
                    case "2":
                        Register();
                        break;
                    case "3":
                        QuizEditor.Run(storage, questions);
                        break;
                    case "0":
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Error.");
                        break;
                }
            }
        }

        static void Register()
        {
            Console.Write("Login: ");
            string login = Console.ReadLine().Trim();
            if (login.Length == 0)
            {
                Console.WriteLine("Login cannot be empty.");
                return;
            }

            for (int i = 0; i < users.Count; i++)
            {
                if (users[i].Login == login)
                {
                    Console.WriteLine("Login already exists.");
                    return;
                }
            }

            Console.Write("Password: ");
            string password = Console.ReadLine();
            Console.Write("Birth date: ");
            string birthDate = Console.ReadLine();

            User u = new User();
            u.Login = login;
            u.Password = password;
            u.BirthDate = birthDate;

            users.Add(u);
            storage.SaveUsers(users);
            Console.WriteLine("Registered.");
        }

        static void Login()
        {
            Console.Write("Login: ");
            string login = Console.ReadLine();
            Console.Write("Password: ");
            string password = Console.ReadLine();

            for (int i = 0; i < users.Count; i++)
            {
                if (users[i].Login == login && users[i].Password == password)
                {
                    currentUser = users[i];
                    Console.WriteLine("Logged in.");
                    UserMenu();
                    currentUser = null;
                    return;
                }
            }

            Console.WriteLine("Wrong login or password.");
        }

        static void UserMenu()
        {
            bool menu = true;
            while (menu)
            {
                Console.WriteLine("\n1. Start quiz");
                Console.WriteLine("2. My past results");
                Console.WriteLine("3. Top-20");
                Console.WriteLine("4. Settings");
                Console.WriteLine("0. Logout");
                Console.Write("Choose: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        StartQuiz();
                        break;
                    case "2":
                        ShowMyResults();
                        break;
                    case "3":
                        ShowTop20();
                        break;
                    case "4":
                        Settings();
                        break;
                    case "0":
                        menu = false;
                        break;
                    default:
                        Console.WriteLine("Error.");
                        break;
                }
            }
        }

        static string PickCategory()
        {
            Console.WriteLine("\n1. History");
            Console.WriteLine("2. Geography");
            Console.WriteLine("3. Biology");
            Console.WriteLine("4. Mixed");
            Console.Write("Choose: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    return "History";
                case "2":
                    return "Geography";
                case "3":
                    return "Biology";
                case "4":
                    return "Mixed";
                default:
                    return "";
            }
        }

        static void StartQuiz()
        {
            string category = PickCategory();
            if (category == "")
            {
                Console.WriteLine("Error.");
                return;
            }

            List<Question> pool = new List<Question>();
            for (int i = 0; i < questions.Count; i++)
            {
                if (category == "Mixed" || questions[i].Category == category)
                {
                    pool.Add(questions[i]);
                }
            }

            if (pool.Count < 20)
            {
                Console.WriteLine("Need at least 20 questions (have " + pool.Count + ").");
                return;
            }

            Random rnd = new Random();
            for (int i = 0; i < pool.Count; i++)
            {
                int r = rnd.Next(i, pool.Count);
                Question temp = pool[i];
                pool[i] = pool[r];
                pool[r] = temp;
            }

            int score = 0;
            for (int qIndex = 0; qIndex < 20; qIndex++)
            {
                Question q = pool[qIndex];
                Console.WriteLine("\n" + (qIndex + 1) + "/20: " + q.Text);
                for (int a = 0; a < q.Answers.Count; a++)
                {
                    Console.WriteLine("  " + (a + 1) + ". " + q.Answers[a]);
                }

                Console.Write("Answers (e.g. 1 or 1,2): ");
                string[] parts = Console.ReadLine().Split(',');

                List<int> userAns = new List<int>();
                for (int p = 0; p < parts.Length; p++)
                {
                    int num;
                    if (int.TryParse(parts[p].Trim(), out num))
                    {
                        if (!userAns.Contains(num))
                        {
                            userAns.Add(num);
                        }
                    }
                }

                userAns.Sort();
                List<int> correctSorted = new List<int>(q.CorrectAnswers);
                correctSorted.Sort();

                if (SameList(userAns, correctSorted))
                {
                    score++;
                }
            }

            QuizResult rec = new QuizResult();
            rec.Login = currentUser.Login;
            rec.Category = category;
            rec.Score = score;

            results.Add(rec);
            storage.SaveResults(results);

            int place = GetPlace(category, rec);
            Console.WriteLine("\nScore: " + score + "/20");
            Console.WriteLine("Place in Top-20: #" + place);
        }

        static bool SameList(List<int> a, List<int> b)
        {
            if (a.Count != b.Count)
            {
                return false;
            }
            for (int i = 0; i < a.Count; i++)
            {
                if (a[i] != b[i])
                {
                    return false;
                }
            }
            return true;
        }

        static int GetPlace(string category, QuizResult target)
        {
            List<QuizResult> filtered = new List<QuizResult>();
            for (int i = 0; i < results.Count; i++)
            {
                if (results[i].Category == category)
                {
                    filtered.Add(results[i]);
                }
            }

            for (int i = 0; i < filtered.Count - 1; i++)
            {
                for (int j = i + 1; j < filtered.Count; j++)
                {
                    if (filtered[j].Score > filtered[i].Score)
                    {
                        QuizResult tmp = filtered[i];
                        filtered[i] = filtered[j];
                        filtered[j] = tmp;
                    }
                }
            }

            for (int i = 0; i < filtered.Count; i++)
            {
                if (filtered[i] == target)
                {
                    return i + 1;
                }
            }
            return filtered.Count;
        }

        static void ShowMyResults()
        {
            Console.WriteLine("\n=== MY RESULTS ===");
            bool found = false;
            for (int i = 0; i < results.Count; i++)
            {
                if (results[i].Login == currentUser.Login)
                {
                    Console.WriteLine(results[i].Category + " - " + results[i].Score + "/20");
                    found = true;
                }
            }
            if (!found)
            {
                Console.WriteLine("No results.");
            }
        }

        static void ShowTop20()
        {
            string category = PickCategory();
            if (category == "")
            {
                Console.WriteLine("Error.");
                return;
            }

            List<QuizResult> filtered = new List<QuizResult>();
            for (int i = 0; i < results.Count; i++)
            {
                if (results[i].Category == category)
                {
                    filtered.Add(results[i]);
                }
            }

            for (int i = 0; i < filtered.Count - 1; i++)
            {
                for (int j = i + 1; j < filtered.Count; j++)
                {
                    if (filtered[j].Score > filtered[i].Score)
                    {
                        QuizResult tmp = filtered[i];
                        filtered[i] = filtered[j];
                        filtered[j] = tmp;
                    }
                }
            }

            Console.WriteLine("\n=== TOP 20 (" + category + ") ===");
            int limit = filtered.Count < 20 ? filtered.Count : 20;
            for (int i = 0; i < limit; i++)
            {
                Console.WriteLine((i + 1) + ". " + filtered[i].Login + " - " + filtered[i].Score + "/20");
            }
        }

        static void Settings()
        {
            Console.WriteLine("\n1. Change password");
            Console.WriteLine("2. Change birth date");
            Console.Write("Choose: ");
            string choice = Console.ReadLine();

            if (choice == "1")
            {
                Console.Write("New password: ");
                currentUser.Password = Console.ReadLine();
                storage.SaveUsers(users);
                Console.WriteLine("Saved.");
            }
            else if (choice == "2")
            {
                Console.Write("New birth date: ");
                currentUser.BirthDate = Console.ReadLine();
                storage.SaveUsers(users);
                Console.WriteLine("Saved.");
            }
            else
            {
                Console.WriteLine("Error.");
            }
        }
    }
}