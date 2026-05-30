using System;
using System.Windows.Forms;

namespace CyberGaurdChatBot
{
    
    static class ChatBotProgram
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}