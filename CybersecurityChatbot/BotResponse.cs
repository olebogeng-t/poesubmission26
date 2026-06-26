using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Controls;


namespace CybersecurityChatbot
{
    public class BotResponse
    {
        private string userName;
        private RichTextBox chatBox;
        private string favouriteTopic = "";
        private ActivityLog activityLog;

        private Dictionary<string, string> responses = new Dictionary<string, string>()
        {
            {"how are you","I'm just a bot but I've never been better, how are you?"},
            {"purpose","My purpose is to educate users about cybersecurity risks and promote safe digital behaviour."},
            {"help topics","You can ask me about cybersecurity topics, including emails, links, passwords and scams. You can also type 'start quiz' to test your knowledge, 'add task' to manage tasks, or 'show activity log' to see recent actions."},
            {"suspicious message","If you receive a suspicious message, be careful and always verify before responding."},
            {"what is cybersecurity","Cybersecurity is the practice of protecting systems and data from attacks."},
            {"how can i stay safe online","Use strong passwords, enable two-factor authentication, and avoid suspicious links."},
            {"email scams","Email scams are messages designed to trick you into giving personal information."},
            {"fake link","Fake links can steal your data. Always check URLs carefully."},
            {"what is phishing","Phishing is when attackers trick you into giving sensitive information."},
            {"safe browsing","Safe browsing means avoiding suspicious websites and unsafe downloads."},
            {"how do i create a strong password","Use at least 12 characters with a mix of letters, numbers, and symbols."},
            {"what is two-factor authentication","2FA adds an extra layer of security using a second verification step."},
            {"hello","Hello! How can I help you with cybersecurity today?"},
            {"hi","Hi there! Ready to learn how to stay safe online?"},
            {"thank you","You're welcome! Stay safe out there."},
            {"thanks","No problem at all!"}
        };

        private List<string> phishingTips = new List<string>()
        {
            "Always hover over links before clicking them.",
            "Never enter personal information on pop-up windows.",
            "Check if the website URL starts with https://",
            "Be suspicious of urgent requests asking for your details."
        };

        private List<string> passwordTips = new List<string>()
        {
            "Use a password manager to generate and store strong passwords.",
            "Never share your passwords with anyone.",
            "Change your passwords regularly."
        };

        private List<string> passwordKeywords = new List<string> { "password", "strong password", "create password", "passwd" };
        private List<string> scamKeywords = new List<string> { "scam", "scams", "fraud" };
        private List<string> phishingKeywords = new List<string> { "phishing", "fake link", "suspicious link" };
        private List<string> privacyKeywords = new List<string> { "privacy", "private", "personal information" };

        public BotResponse(string name, RichTextBox chatHistoryBox, ActivityLog log)
        {
            userName = name;
            chatBox = chatHistoryBox;
            activityLog = log;
        }

        public void TypeEffect(string text, int speed = 15)
        {
            foreach (char c in text)
            {
                chatBox.AppendText(c.ToString());
                chatBox.ScrollToEnd();
                Thread.Sleep(speed);
            }
        }

        public string GetResponse(string userInput)
        {
            if (string.IsNullOrWhiteSpace(userInput))
                return "Please enter something, " + userName + ".";

            string input = userInput.ToLower().Trim();

            if (input.Contains("bye") || input.Contains("exit") || input.Contains("quit"))
                return "Goodbye! Stay safe online!";

            string sentimentResponse = DetectSentiment(input);
            if (!string.IsNullOrEmpty(sentimentResponse))
                return sentimentResponse;

            if (input.Contains("interested in") || input.Contains("like") || input.Contains("favourite") || input.Contains("best"))
            {
                if (input.Contains("password")) favouriteTopic = "passwords";
                else if (input.Contains("phishing")) favouriteTopic = "phishing";
                else if (input.Contains("privacy")) favouriteTopic = "privacy";
                else if (input.Contains("scam")) favouriteTopic = "scams";
            }

            if (responses.ContainsKey(input))
                return responses[input];

            if (ContainsAnyKeyword(input, phishingKeywords))
            {
                Random rand = new Random();
                return "Here's a useful phishing tip: " + phishingTips[rand.Next(phishingTips.Count)];
            }
            else if (ContainsAnyKeyword(input, passwordKeywords))
            {
                Random rand = new Random();
                return "Password advice: " + passwordTips[rand.Next(passwordTips.Count)];
            }
            else if (ContainsAnyKeyword(input, scamKeywords))
            {
                return "Scams are very dangerous. Always think twice before clicking or sharing information.";
            }
            else if (ContainsAnyKeyword(input, privacyKeywords))
            {
                return "Protecting your privacy is one of the smartest things you can do online.";
            }

            if (!string.IsNullOrEmpty(favouriteTopic) && (input.Contains("more") || input.Contains("again") || input.Contains("tell me")))
                return "Since you're interested in " + favouriteTopic + ", let me remind you to stay very careful with it.";

            activityLog.AddEntry("NLP fallback triggered for input: " + userInput);
            return "I'm sorry, I don't quite understand that. Could you rephrase? Try asking about passwords, phishing, scams, privacy, or type 'help topics'.";
        }

        private string DetectSentiment(string input)
        {
            if (input.Contains("worried") || input.Contains("scared") || input.Contains("afraid") || input.Contains("nervous"))
                return "I understand you're worried. That's completely normal. Let me help you with some practical tips to stay safe.";
            else if (input.Contains("confused") || input.Contains("don't understand") || input.Contains("lost"))
                return "No problem at all! Let me explain it more simply. What exactly are you confused about?";
            else if (input.Contains("frustrated") || input.Contains("angry"))
                return "I see you're frustrated. Cybersecurity can be overwhelming sometimes. Take it one step at a time.";
            else if (input.Contains("curious") || input.Contains("interested"))
                return "Great! I'm happy you're curious about this. What would you like to know more about?";

            return null;
        }

        private bool ContainsAnyKeyword(string input, List<string> keywords)
        {
            foreach (string keyword in keywords)
            {
                if (input.Contains(keyword))
                    return true;
            }
            return false;
        }

    }
}
