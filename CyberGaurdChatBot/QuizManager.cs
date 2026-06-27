using System;
using System.Collections.Generic;

namespace CyberGaurdChatBot
{
    public class QuizManager
    {
        private List<Question> questions = new List<Question>
        {
            new Question("What is the best way to secure your account?", "Multi-Factor Authentication", "Password sharing", "Using simple passwords"),
            new Question("What is 'Phishing'?", "Deceptive emails", "A type of firewall", "A secure protocol"),
            new Question("Which of these is a strong password trait?", "Long with mixed characters", "Your pet's name", "12345678")
        };

        private int currentIndex = 0;
        public int Score { get; private set; }

        public string GetCurrentQuestion() => questions[currentIndex].Text;

        public bool CheckAnswer(string answer)
        {
            if (questions[currentIndex].Correct == answer)
            {
                Score++;
                currentIndex++;
                return true;
            }
            currentIndex++;
            return false;
        }

        public bool IsFinished() => currentIndex >= questions.Count;
    }

    public class Question
    {
        public string Text, Correct, Opt1, Opt2;
        public Question(string t, string c, string o1, string o2)
        { Text = t; Correct = c; Opt1 = o1; Opt2 = o2; }
    }
}