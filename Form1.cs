using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;
using dotenv.net;
using OpenAI.Chat;

namespace ChatbotAI
{
    public partial class Form1 : Form
    {
        private ChatClient client;
        private List<ChatMessage> messages = new List<ChatMessage>();

        public Form1()
        {
            InitializeComponent();

            if (!DesignMode)
            {
                InitializeOpenAI();
            }
        }

        private void InitializeOpenAI()
        {
            // Laad .env bestand
            DotEnv.Load();

            // Haal API key op
            var apiKey = Environment.GetEnvironmentVariable("OpenAI_API_Key");

            if (string.IsNullOrEmpty(apiKey))
            {
                // Geen exception meer, alleen een waarschuwing
                MessageBox.Show("Warning: Missing OpenAI_API_Key. ChatGPT client will not work.");
                return;
            }

            // Initialiseer OpenAI client
            client = new ChatClient("gpt-5-nano", apiKey);

            // Eerste assistant bericht
            var firstMessage = "Hello! What do you want to do today?";
            messages.Add(new AssistantChatMessage(firstMessage));
            AppendMessage("Assistant", firstMessage);
        }

        private void AppendMessage(string sender, string message)
        {
            if (richTextBoxChat.InvokeRequired)
            {
                richTextBoxChat.Invoke(new Action(() => AppendMessage(sender, message)));
                return;
            }

            richTextBoxChat.SelectionColor = sender == "Assistant" ? System.Drawing.Color.Green :
                                             sender == "You" ? System.Drawing.Color.Blue :
                                             System.Drawing.Color.Red;

            richTextBoxChat.AppendText($"{sender}: {message}\n\n");
            richTextBoxChat.ScrollToCaret();
        }

        private async Task SendMessageAsync()
        {
            var input = textBoxInput.Text.Trim();
            if (string.IsNullOrEmpty(input)) return;

            AppendMessage("You", input);
            messages.Add(new UserChatMessage(input));
            textBoxInput.Clear();

            try
            {
                ChatCompletion completion = await client.CompleteChatAsync(messages);
                var response = completion.Content[0].Text;

                messages.Add(new AssistantChatMessage(response));
                AppendMessage("Assistant", response);
            }
            catch (Exception ex)
            {
                AppendMessage("System", $"Error: {ex.Message}");
            }
        }

        private async void buttonSend_Click_1(object sender, EventArgs e)
        {
            await SendMessageAsync();
        }

        private async void textBoxInput_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (e.Shift)
                {
                    int selectionStart = textBoxInput.SelectionStart;
                    textBoxInput.Text = textBoxInput.Text.Insert(selectionStart, Environment.NewLine);
                    textBoxInput.SelectionStart = selectionStart + Environment.NewLine.Length;
                }
                else
                {
                    e.SuppressKeyPress = true;
                    await SendMessageAsync();
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
