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

            // Laad .env bestand (automatisch of met pad)
            // DotEnv zoekt standaard in de map van de executable (bin/Debug/net7.0-windows)
            DotEnv.Load();
            // Of specifiek pad: DotEnv.Load(path: @"C:\pad\naar\.env");

            // Haal API key op
            var apiKey = Environment.GetEnvironmentVariable("OpenAI_API_Key");

            // Fallback: VS Debug env
            if (string.IsNullOrEmpty(apiKey))
                apiKey = Environment.GetEnvironmentVariable("OpenAI_API_Key", EnvironmentVariableTarget.Process);

            if (string.IsNullOrEmpty(apiKey))
                throw new InvalidOperationException("Missing OpenAI_API_Key in environment variables.");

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
                e.SuppressKeyPress = true;
                await SendMessageAsync();
            }
        }
    }
}
