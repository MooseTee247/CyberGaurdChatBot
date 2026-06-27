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
            listBox1 = new ListBox();
            txtTaskTitle = new TextBox();
            dateTimePicker1 = new DateTimePicker();
            btnSaveTask = new Button();
            btnComplete = new Button();
            btnDelete = new Button();
            ((System.ComponentModel.ISupportInitialize)botPictureBox).BeginInit();
            SuspendLayout();
            // 
            // chatHistory
            // 
            chatHistory.BackColor = SystemColors.ActiveBorder;
            chatHistory.Location = new Point(204, 298);
            chatHistory.Name = "chatHistory";
            chatHistory.ReadOnly = true;
            chatHistory.Size = new Size(394, 96);
            chatHistory.TabIndex = 0;
            chatHistory.Text = "";
            // 
            // userInput
            // 
            userInput.BackColor = SystemColors.GradientInactiveCaption;
            userInput.Location = new Point(204, 415);
            userInput.Multiline = true;
            userInput.Name = "userInput";
            userInput.Size = new Size(313, 23);
            userInput.TabIndex = 1;
            // 
            // sendButton
            // 
            sendButton.BackColor = SystemColors.AppWorkspace;
            sendButton.Location = new Point(523, 414);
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
            botPictureBox.Location = new Point(204, 98);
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
            // listBox1
            // 
            listBox1.BackColor = Color.Gainsboro;
            listBox1.BorderStyle = BorderStyle.FixedSingle;
            listBox1.ForeColor = SystemColors.MenuText;
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 15;
            listBox1.Location = new Point(619, 98);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(146, 182);
            listBox1.TabIndex = 5;
            // 
            // txtTaskTitle
            // 
            txtTaskTitle.BackColor = SystemColors.GradientInactiveCaption;
            txtTaskTitle.Location = new Point(619, 288);
            txtTaskTitle.Name = "txtTaskTitle";
            txtTaskTitle.Size = new Size(146, 23);
            txtTaskTitle.TabIndex = 6;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.CalendarForeColor = SystemColors.ActiveCaptionText;
            dateTimePicker1.CalendarMonthBackground = SystemColors.Menu;
            dateTimePicker1.CalendarTitleBackColor = SystemColors.ActiveCaptionText;
            dateTimePicker1.CalendarTitleForeColor = SystemColors.AppWorkspace;
            dateTimePicker1.CalendarTrailingForeColor = SystemColors.ControlLightLight;
            dateTimePicker1.Format = DateTimePickerFormat.Short;
            dateTimePicker1.Location = new Point(619, 69);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(97, 23);
            dateTimePicker1.TabIndex = 7;
            // 
            // btnSaveTask
            // 
            btnSaveTask.Location = new Point(669, 316);
            btnSaveTask.Name = "btnSaveTask";
            btnSaveTask.Size = new Size(47, 20);
            btnSaveTask.TabIndex = 8;
            btnSaveTask.Text = "Add";
            btnSaveTask.UseVisualStyleBackColor = true;
            btnSaveTask.Click += btnSaveTask_Click;
            // 
            // btnComplete
            // 
            btnComplete.Location = new Point(619, 316);
            btnComplete.Name = "btnComplete";
            btnComplete.Size = new Size(47, 20);
            btnComplete.TabIndex = 9;
            btnComplete.Text = "Complete";
            btnComplete.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(718, 316);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(47, 20);
            btnDelete.TabIndex = 10;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(791, 450);
            Controls.Add(btnDelete);
            Controls.Add(btnComplete);
            Controls.Add(btnSaveTask);
            Controls.Add(dateTimePicker1);
            Controls.Add(txtTaskTitle);
            Controls.Add(listBox1);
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
        private ListBox listBox1;
        private TextBox txtTaskTitle;
        private DateTimePicker dateTimePicker1;
        private Button btnSaveTask;
        private Button btnComplete;
        private Button btnDelete;
    }
}
