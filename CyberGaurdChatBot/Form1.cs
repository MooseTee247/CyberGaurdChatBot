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
            if (this.DesignMode) return;

            // Initialize the database table structure
            DatabaseHelper.InitializeDatabase();

            RefreshTaskList();

            string welcome = "Hi! Wanna know more about Cybersecurity? Before We Start, Please Enter Your Name.";
            chatHistory.AppendText("Bot: " + welcome + "\n");
            synth.SpeakAsync(welcome);

            try { new SoundPlayer("greeting.wav").Play(); } catch { }
        }

        private void sendButton_Click(object sender, EventArgs e)
        {
            string input = userInput.Text;
            if (string.IsNullOrWhiteSpace(input)) return;

            chatHistory.AppendText("User: " + input + "\n");

            engine.GetResponse(input, currentUser, (response) =>
            {
                chatHistory.AppendText("Bot: " + response + "\n");
                synth.SpeakAsync(response);
            });

            userInput.Clear();
        }

        // Logic for saving tasks
        private void btnSaveTask_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTaskTitle.Text))
            {
                MessageBox.Show("Please enter a task title.");
                return;
            }

            try
            {
                TaskManager manager = new TaskManager();
                manager.AddTask(txtTaskTitle.Text, "No description", dateTimePicker1.Value.ToShortDateString());

                MessageBox.Show("Task added successfully!");
                RefreshTaskList();
                txtTaskTitle.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving task: " + ex.Message);
            }
        }

        private void RefreshTaskList()
        {
            listBox1.Items.Clear();
            try
            {
                TaskManager manager = new TaskManager();
                var tasks = manager.GetPendingTasks();
                foreach (var task in tasks)
                {
                    listBox1.Items.Add(task);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error loading tasks: " + ex.Message);
            }
        }
    }
}