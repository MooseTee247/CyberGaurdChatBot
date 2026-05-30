namespace CyberGaurdChatBot
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            chatHistory = new RichTextBox();
            userInput = new TextBox();
            sendButton = new Button();
            botPictureBox = new PictureBox();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)botPictureBox).BeginInit();
            SuspendLayout();
            // 
            // chatHistory
            // 
            chatHistory.BackColor = SystemColors.ActiveBorder;
            chatHistory.Location = new Point(204, 251);
            chatHistory.Name = "chatHistory";
            chatHistory.ReadOnly = true;
            chatHistory.Size = new Size(394, 96);
            chatHistory.TabIndex = 0;
            chatHistory.Text = "";
            // 
            // userInput
            // 
            userInput.BackColor = SystemColors.GradientInactiveCaption;
            userInput.Location = new Point(204, 353);
            userInput.Multiline = true;
            userInput.Name = "userInput";
            userInput.Size = new Size(313, 23);
            userInput.TabIndex = 1;
            // 
            // sendButton
            // 
            sendButton.BackColor = SystemColors.AppWorkspace;
            sendButton.Location = new Point(523, 353);
            sendButton.Name = "sendButton";
            sendButton.Size = new Size(75, 23);
            sendButton.TabIndex = 2;
            sendButton.Text = "Send";
            sendButton.UseVisualStyleBackColor = false;
            sendButton.Click += sendButton_Click;
            // 
            // botPictureBox
            // 
            botPictureBox.Image = Properties.Resources.new_logo_png;
            botPictureBox.Location = new Point(204, 54);
            botPictureBox.Name = "botPictureBox";
            botPictureBox.Size = new Size(394, 191);
            botPictureBox.SizeMode = PictureBoxSizeMode.CenterImage;
            botPictureBox.TabIndex = 3;
            botPictureBox.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.ActiveCaptionText;
            label1.Font = new Font("MV Boli", 24F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ActiveCaption;
            label1.Location = new Point(223, 9);
            label1.Name = "label1";
            label1.Size = new Size(340, 41);
            label1.TabIndex = 4;
            label1.Text = "THE CYBER GAURD";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(botPictureBox);
            Controls.Add(sendButton);
            Controls.Add(userInput);
            Controls.Add(chatHistory);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)botPictureBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RichTextBox chatHistory;
        private TextBox userInput;
        private Button sendButton;
        private PictureBox botPictureBox;
        private Label label1;
    }
}
