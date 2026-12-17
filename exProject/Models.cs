using System.Collections.Generic;

namespace QuizApp
{
    class User
    {
        public string Login { get; set; }
        public string Password { get; set; }
        public string BirthDate { get; set; }
    }

    class Question
    {
        public string Category { get; set; }
        public string Text { get; set; }
        public List<string> Answers { get; set; }
        public List<int> CorrectAnswers { get; set; }

        public Question()
        {
            Answers = new List<string>();
            CorrectAnswers = new List<int>();
        }
    }

    class QuizResult
    {
        public string Login { get; set; }
        public string Category { get; set; }
        public int Score { get; set; }
    }
}