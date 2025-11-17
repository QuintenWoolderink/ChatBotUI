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
            richTextBoxChat.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            richTextBoxChat.Location = new Point(0, 0);
            richTextBoxChat.Margin = new Padding(5, 6, 5, 6);
            richTextBoxChat.Name = "richTextBoxChat";
            richTextBoxChat.ReadOnly = true;
            richTextBoxChat.ScrollBars = RichTextBoxScrollBars.Vertical;
            richTextBoxChat.Size = new Size(1371, 720);
            richTextBoxChat.TabIndex = 0;
            richTextBoxChat.Text = "";
            // 
            // panelInput
            // 
            panelInput.Controls.Add(buttonSend);
            panelInput.Controls.Add(textBoxInput);
            panelInput.Dock = DockStyle.Bottom;
            panelInput.Location = new Point(0, 732);
            panelInput.Margin = new Padding(5, 6, 5, 6);
            panelInput.Name = "panelInput";
            panelInput.Size = new Size(1371, 168);
            panelInput.TabIndex = 1;
            // 
            // buttonSend
            // 
            buttonSend.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            buttonSend.Location = new Point(1242, 0);
            buttonSend.Margin = new Padding(5, 6, 5, 6);
            buttonSend.Name = "buttonSend";
            buttonSend.Size = new Size(129, 168);
            buttonSend.TabIndex = 1;
            buttonSend.Text = "Send";
            buttonSend.UseVisualStyleBackColor = true;
            buttonSend.Click += buttonSend_Click_1;
            // 
            // textBoxInput
            // 
            textBoxInput.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            textBoxInput.Location = new Point(0, 0);
            textBoxInput.Margin = new Padding(5, 6, 5, 6);
            textBoxInput.Multiline = true;
            textBoxInput.Name = "textBoxInput";
            textBoxInput.ScrollBars = ScrollBars.Both;
            textBoxInput.Size = new Size(1230, 168);
            textBoxInput.TabIndex = 0;
            textBoxInput.KeyDown += textBoxInput_KeyDown_1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1371, 900);
            Controls.Add(panelInput);
            Controls.Add(richTextBoxChat);
            Margin = new Padding(5, 6, 5, 6);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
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
