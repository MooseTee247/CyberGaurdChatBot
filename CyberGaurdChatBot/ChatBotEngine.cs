using System;
using System.Collections.Generic;

namespace CyberGaurdChatBot
{
    public delegate void DisplayHandler(string message);

    public class ChatBotEngine
    {
        private readonly Dictionary<string, List<string>> _knowledgeBase;
        private readonly Random _rng = new Random();

        // State management for Quiz
        private QuizManager _quiz;
        private bool _isQuizActive = false;

        public ChatBotEngine()
        {
            _knowledgeBase = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase)
            {
                { "cybersecurity", new List<string> { "Cybersecurity protects systems from digital attacks." } },
                { "phishing", new List<string> { "Phishing involves deceptive emails tricking you into clicking malicious links." } },
                { "scams", new List<string> { "Scams involve convincing individuals to provide sensitive information." } },
                { "password", new List<string> { "Use complex combinations and MFA." } }
            };
        }

        public void GetResponse(string input, User user, DisplayHandler display)
        {
            if (!user.HasBeenWelcomed)
            {
                if (string.IsNullOrEmpty(user.Name))
                {
                    user.Name = input;
                    user.HasBeenWelcomed = true;
                    ActivityLogger.LogAction($"User started session: {user.Name}");
                    display($"Nice to meet you, {user.Name}! I am your Cyber Guard assistant.");
                }
                else
                {
                    display("Welcome to Cyber Guard! May I have your name, please?");
                }
                return;
            }

            string cleanInput = input.ToLower();

            if (cleanInput.Contains("start quiz"))
            {
                _isQuizActive = true;
                _quiz = new QuizManager();
                ActivityLogger.LogAction("Quiz started.");
                display("Quiz Started! " + _quiz.GetCurrentQuestion());
                return;
            }

            if (_isQuizActive)
            {
                bool correct = _quiz.CheckAnswer(input);
                string feedback = correct ? "Correct!" : "Wrong!";

                if (_quiz.IsFinished())
                {
                    _isQuizActive = false;
                    display($"{feedback} Quiz Finished! Your total score: {_quiz.Score}");
                    ActivityLogger.LogAction($"Quiz finished. Score: {_quiz.Score}");
                }
                else
                {
                    display($"{feedback} Next question: {_quiz.GetCurrentQuestion()}");
                }
                return;
            }

            if (cleanInput.Contains("show activity log"))
            {
                var logs = ActivityLogger.GetLogs();
                display("Recent actions:\n" + string.Join("\n", logs));
                return;
            }

            if (cleanInput.Contains("show tasks") || cleanInput.Contains("my tasks"))
            {
                var tasks = new TaskManager().GetPendingTasks();
                string msg = tasks.Count > 0 ? "Tasks: " + string.Join(", ", tasks) : "No pending tasks.";
                display(msg);
                return;
            }

            foreach (var key in _knowledgeBase.Keys)
            {
                if (cleanInput.Contains(key))
                {
                    user.LastTopic = key;
                    display(_knowledgeBase[key][_rng.Next(_knowledgeBase[key].Count)]);
                    return;
                }
            }

            display("I specialize in Cybersecurity. You can ask about 'Cybersecurity', 'Phishing', or try the 'start quiz' mode!");
        }
    }
}