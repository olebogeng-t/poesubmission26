using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace CybersecurityChatbot
{

    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    /// 
    
        public partial class MainWindow : Window
        {
            private BotResponse botResponse;
            private TaskManager taskManager;
            private QuizManager quizManager;
            private ActivityLog activityLog;
            private string userName = "Friend";

            public MainWindow()
            {
                InitializeComponent();
                StartBot();
            }

            private void StartBot()
            {
                AudioPlayer audio = new AudioPlayer();
                audio.PlaySound("chatbot.wav");

                activityLog = new ActivityLog();
                taskManager = new TaskManager(activityLog);
                quizManager = new QuizManager(activityLog);

                userName = GetUserName();
                botResponse = new BotResponse(userName, chatHistory, activityLog);

                DisplayWelcomeLogo();
            }

            private void DisplayWelcomeLogo()
            {
                chatHistory.AppendText("🔒 CYBERSECURITY AWARENESS SYSTEM 🔒\n");
                chatHistory.AppendText("==================================================\n");
                chatHistory.AppendText("     ███████╗██╗   ██╗██████╗ ███████╗\n");
                chatHistory.AppendText("     ██╔════╝╚██╗ ██╔╝██╔══██╗██╔════╝\n");
                chatHistory.AppendText("     ███████╗ ╚████╔╝ ██████╔╝█████╗\n");
                chatHistory.AppendText("     ╚════██║  ╚██╔╝  ██╔═══╝ ██╔══╝\n");
                chatHistory.AppendText("     ███████║   ██║   ██║     ███████╗\n");
                chatHistory.AppendText("     ╚══════╝   ╚═╝   ╚═╝     ╚══════╝\n");
                chatHistory.AppendText("==================================================\n\n");
                chatHistory.AppendText("BOT: Welcome, " + userName + "! Let's enhance your cybersecurity awareness.\n");
                chatHistory.AppendText("BOT: Type 'help topics' to see what I can do!\n\n");
            }

            private string GetUserName()
            {
                string name = Microsoft.VisualBasic.Interaction.InputBox(
                    "Please enter your name:",
                    "Cybersecurity Awareness Bot",
                    "Student");

                return string.IsNullOrWhiteSpace(name) ? "Friend" : name.Trim();
            }

            private void SendMessage()
            {
                string input = txtUserInput.Text.Trim();
                if (string.IsNullOrEmpty(input)) return;

                chatHistory.AppendText("YOU: " + input + "\n\n");
                txtUserInput.Clear();

                string response = HandleInput(input);
                chatHistory.AppendText("BOT: ");
                botResponse.TypeEffect(response);
                chatHistory.AppendText("\n\n");
            }

            private string HandleInput(string input)
            {
                string lower = input.ToLower().Trim();

                // Quiz is active - send answer to quiz
                if (quizManager.QuizActive)
                {
                    return quizManager.SubmitAnswer(lower);
                }

                // Activity log commands
                if (lower.Contains("show activity log") || lower.Contains("what have you done for me"))
                {
                    return activityLog.GetLog();
                }

                // Quiz commands
                if (lower.Contains("start quiz") || lower.Contains("quiz"))
                {
                    return quizManager.StartQuiz();
                }

                // View tasks commands
                if (lower.Contains("view tasks") || lower.Contains("show tasks") || lower.Contains("my tasks") || lower.Contains("list tasks"))
                {
                    return taskManager.ViewTasks();
                }

                // Add task commands - NLP simulation
                if (lower.Contains("add task") || lower.Contains("new task") || lower.Contains("create task") || lower.Contains("remind me to") || lower.Contains("add a task"))
                {
                    return HandleAddTask(input);
                }

                // Complete task commands
                if (lower.Contains("complete task") || lower.Contains("finished task") || lower.Contains("done with task") || lower.Contains("mark task"))
                {
                    string title = input.Replace("complete task", "").Replace("finished task", "").Replace("done with task", "").Replace("mark task", "").Trim();
                    return taskManager.CompleteTask(title);
                }

                // Delete task commands
                if (lower.Contains("delete task") || lower.Contains("remove task"))
                {
                    string title = input.Replace("delete task", "").Replace("remove task", "").Trim();
                    return taskManager.DeleteTask(title);
                }

                // Regular chatbot response
                return botResponse.GetResponse(input);
            }

            private string HandleAddTask(string input)
            {
                string lower = input.ToLower();
                string title = "";
                string description = "";
                string reminder = "";

                // Extract reminder if mentioned
                if (lower.Contains("remind me in") || lower.Contains("remind me on") || lower.Contains("reminder"))
                {
                    int reminderIndex = lower.IndexOf("remind");
                    reminder = input.Substring(reminderIndex).Trim();
                    input = input.Substring(0, reminderIndex).Trim();
                }

                // Clean up the title
                title = input.Replace("add task", "")
                             .Replace("new task", "")
                             .Replace("create task", "")
                             .Replace("remind me to", "")
                             .Replace("add a task", "")
                             .Replace("-", "")
                             .Trim();

                if (string.IsNullOrWhiteSpace(title))
                    return "Please provide a task title. For example: 'Add task - Enable two-factor authentication'";

                // Generate a description based on the title
                description = "Remember to: " + title;

                activityLog.AddEntry("NLP detected add task intent: " + title);
                return taskManager.AddTask(title, description, reminder);
            }

            private void btnSend_Click(object sender, RoutedEventArgs e)
            {
                SendMessage();
            }

            private void txtUserInput_KeyDown(object sender, KeyEventArgs e)
            {
                if (e.Key == Key.Enter)
                    SendMessage();
            }

            private void btnClear_Click(object sender, RoutedEventArgs e)
            {
                chatHistory.Document.Blocks.Clear();
                DisplayWelcomeLogo();
            }

            private void btnViewTasks_Click(object sender, RoutedEventArgs e)
            {
                chatHistory.AppendText("YOU: View Tasks\n\n");
                string response = taskManager.ViewTasks();
                chatHistory.AppendText("BOT: ");
                botResponse.TypeEffect(response);
                chatHistory.AppendText("\n\n");
            }

            private void btnStartQuiz_Click(object sender, RoutedEventArgs e)
            {
                chatHistory.AppendText("YOU: Start Quiz\n\n");
                string response = quizManager.StartQuiz();
                chatHistory.AppendText("BOT: ");
                botResponse.TypeEffect(response);
                chatHistory.AppendText("\n\n");
            }

            private void btnActivityLog_Click(object sender, RoutedEventArgs e)
            {
                chatHistory.AppendText("YOU: Show Activity Log\n\n");
                string response = activityLog.GetLog();
                chatHistory.AppendText("BOT: ");
                botResponse.TypeEffect(response);
                chatHistory.AppendText("\n\n");
            }
        }
    }
    
        
    

