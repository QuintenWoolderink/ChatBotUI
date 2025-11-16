namespace ChatbotAI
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
            richTextBoxChat = new RichTextBox();
            panelInput = new Panel();
            buttonSend = new Button();
            textBoxInput = new TextBox();
            panelInput.SuspendLayout();
            SuspendLayout();
            // 
            // richTextBoxChat
            // 
            richTextBoxChat.Dock = DockStyle.Top;
            richTextBoxChat.Location = new Point(0, 0);
            richTextBoxChat.Name = "richTextBoxChat";
            richTextBoxChat.ReadOnly = true;
            richTextBoxChat.ScrollBars = RichTextBoxScrollBars.Vertical;
            richTextBoxChat.Size = new Size(800, 396);
            richTextBoxChat.TabIndex = 0;
            richTextBoxChat.Text = "";
            // 
            // panelInput
            // 
            panelInput.Controls.Add(buttonSend);
            panelInput.Controls.Add(textBoxInput);
            panelInput.Dock = DockStyle.Bottom;
            panelInput.Location = new Point(0, 400);
            panelInput.Name = "panelInput";
            panelInput.Size = new Size(800, 50);
            panelInput.TabIndex = 1;
            // 
            // buttonSend
            // 
            buttonSend.Dock = DockStyle.Right;
            buttonSend.Location = new Point(725, 0);
            buttonSend.Name = "buttonSend";
            buttonSend.Size = new Size(75, 50);
            buttonSend.TabIndex = 1;
            buttonSend.Text = "Send";
            buttonSend.UseVisualStyleBackColor = true;
            buttonSend.Click += buttonSend_Click_1;
            // 
            // textBoxInput
            // 
            textBoxInput.Dock = DockStyle.Left;
            textBoxInput.Location = new Point(0, 0);
            textBoxInput.Name = "textBoxInput";
            textBoxInput.Size = new Size(719, 23);
            textBoxInput.TabIndex = 0;
            textBoxInput.KeyDown += textBoxInput_KeyDown_1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panelInput);
            Controls.Add(richTextBoxChat);
            Name = "Form1";
            Text = "Form1";
            panelInput.ResumeLayout(false);
            panelInput.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private RichTextBox richTextBoxChat;
        private Panel panelInput;
        private Button buttonSend;
        private TextBox textBoxInput;
    }
}
