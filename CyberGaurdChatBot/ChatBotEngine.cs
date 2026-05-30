
using System;
using System.Collections.Generic;

namespace CyberGaurdChatBot
{
    public delegate void DisplayHandler(string message);

    public class ChatBotEngine
    {
        private readonly Dictionary<string, List<string>> _knowledgeBase;
        private readonly Random _rng = new Random();

        public ChatBotEngine()
        {
            _knowledgeBase = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase)
            {

                { "cybersecurity", new List<string> { "Cybersecurity protects systems from digital attacks." } },
                { "phishing", new List<string> { "Phishing involves deceptive emails tricking you into clicking malicious links.", "Be wary of urgent emails asking for data; check the sender's address." } },
                { "scams", new List<string> { "Scams involve convincing individuals to provide sensitive information or transfer money." } },
                { "password", new List<string> { "Use complex combinations and MFA.", "Never reuse passwords across sites." } }
            };
        }

        public void GetResponse(string input, User user, DisplayHandler display)
        {
            string cleanInput = input.ToLower();

            if (cleanInput.Contains("worried") || cleanInput.Contains("frustrated"))
            {
                user.CurrentSentiment = "worried";
                display("It is understandable to feel that way. Let me share some tips to help you stay safe.");
                return;
            }

            if (cleanInput.Contains("more") || cleanInput.Contains("tell me"))
            {
                if (!string.IsNullOrEmpty(user.LastTopic) && _knowledgeBase.ContainsKey(user.LastTopic))
                {
                    display(_knowledgeBase[user.LastTopic][_rng.Next(_knowledgeBase[user.LastTopic].Count)]);
                    return;
                }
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

            display("I am specialized in Cybersecurity. Please ask about 'Cybersecurity', 'Malware', or 'Phishing'.");
        }
    }
}