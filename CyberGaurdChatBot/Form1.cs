using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Drawing;
using System.Media;
using System.Speech.Synthesis;
using System.Windows.Forms;

namespace CyberGaurdChatBot
{
    public partial class Form1 : Form
    {
        private ChatBotEngine engine;
        private User currentUser;
        private SpeechSynthesizer synth;

        public Form1()
        {
            InitializeComponent();
            engine = new ChatBotEngine();
            currentUser = new User();
            synth = new SpeechSynthesizer();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            string welcome = "Hi! Wanna know more about Cybersecurity? Before We Start, Please Enter Your Name.";
            chatHistory.AppendText("Bot: " + welcome + "\n");
            synth.SpeakAsync(welcome);

            try
            {
                SoundPlayer player = new SoundPlayer("greeting.wav");
                player.Play();
            }
            catch { }
        }

        private void sendButton_Click(object sender, EventArgs e)
        {
            string input = userInput.Text;
            if (string.IsNullOrWhiteSpace(input)) return;

            chatHistory.AppendText("User: " + input + "\n");

            if (string.IsNullOrEmpty(currentUser.Name))
            {
                currentUser.Name = input;
                string greeting = $"Nice to meet you, {currentUser.Name}! I am Cyber Gaurd. How can I help you with Cybersecurity today?";
                chatHistory.AppendText("Bot: " + greeting + "\n");
                synth.SpeakAsync(greeting);
            }
            else
            {
                // Delegate implementation: This sends the response back to the UI
                engine.GetResponse(input, currentUser, (response) => {
                    chatHistory.AppendText("Bot: " + response + "\n");
                    synth.SpeakAsync(response);
                });
            }
            userInput.Clear();
        }
    }
}