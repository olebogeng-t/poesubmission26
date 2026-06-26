using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CybersecurityChatbot
{
    public class QuizManager
    {
        private ActivityLog activityLog;
        private int currentQuestion = 0;
        private int score = 0;
        public bool QuizActive = false;
        private string pendingAnswer = "";

        public QuizManager(ActivityLog log)
        {
            activityLog = log;
        }

        private List<Dictionary<string, string>> questions = new List<Dictionary<string, string>>()
        {
            new Dictionary<string, string> { {"question", "What does 'phishing' mean?\nA) Catching fish online\nB) Tricking users into giving sensitive information\nC) A type of firewall\nD) Safe browsing"}, {"answer", "b"}, {"explanation", "Phishing tricks users into revealing passwords or personal info."} },
            new Dictionary<string, string> { {"question", "True or False: You should use the same password for all accounts."}, {"answer", "false"}, {"explanation", "Using the same password everywhere means one breach exposes all accounts."} },
            new Dictionary<string, string> { {"question", "What does 2FA stand for?\nA) Two File Access\nB) Two Factor Authentication\nC) Two Firewall Activation\nD) Two Frequency Alert"}, {"answer", "b"}, {"explanation", "2FA adds a second verification step beyond just a password."} },
            new Dictionary<string, string> { {"question", "True or False: HTTPS websites are always completely safe."}, {"answer", "false"}, {"explanation", "HTTPS means the connection is encrypted, but the site itself could still be malicious."} },
            new Dictionary<string, string> { {"question", "What should you do if you receive a suspicious email?\nA) Reply with your details\nB) Click the link to check\nC) Report it as phishing\nD) Forward it to friends"}, {"answer", "c"}, {"explanation", "Reporting phishing emails helps protect others and stops the attacker."} },
            new Dictionary<string, string> { {"question", "True or False: Public Wi-Fi is safe for online banking."}, {"answer", "false"}, {"explanation", "Public Wi-Fi can be intercepted. Always use a VPN or mobile data for banking."} },
            new Dictionary<string, string> { {"question", "What is a strong password?\nA) Your name and birthday\nB) 123456\nC) At least 12 characters with letters, numbers and symbols\nD) Your pet's name"}, {"answer", "c"}, {"explanation", "Strong passwords are long and complex, making them hard to guess or crack."} },
            new Dictionary<string, string> { {"question", "True or False: Antivirus software removes all cyber threats."}, {"answer", "false"}, {"explanation", "Antivirus helps but cannot catch every threat. Good habits are also essential."} },
            new Dictionary<string, string> { {"question", "What is social engineering?\nA) Building social media apps\nB) Manipulating people into revealing confidential information\nC) Engineering social networks\nD) A type of encryption"}, {"answer", "b"}, {"explanation", "Social engineering exploits human psychology rather than technical vulnerabilities."} },
            new Dictionary<string, string> { {"question", "True or False: You should update your software regularly."}, {"answer", "true"}, {"explanation", "Updates patch security vulnerabilities that attackers could exploit."} },
            new Dictionary<string, string> { {"question", "What does a VPN do?\nA) Speeds up your internet\nB) Encrypts your internet connection and hides your IP\nC) Blocks all ads\nD) Removes viruses"}, {"answer", "b"}, {"explanation", "A VPN encrypts traffic and masks your location, improving privacy."} },
        };

        public string StartQuiz()
        {
            currentQuestion = 0;
            score = 0;
            QuizActive = true;
            activityLog.AddEntry("Quiz started");
            return "🎮 Welcome to the Cybersecurity Quiz!\nYou will be asked " + questions.Count + " questions.\nType your answer (a, b, c, d or true/false) and press Send.\n\n" + GetCurrentQuestion();
        }

        public string GetCurrentQuestion()
        {
            return "Question " + (currentQuestion + 1) + " of " + questions.Count + ":\n" + questions[currentQuestion]["question"];
        }

        public string SubmitAnswer(string userAnswer)
        {
            string correct = questions[currentQuestion]["answer"].ToLower();
            string explanation = questions[currentQuestion]["explanation"];
            string result = "";

            if (userAnswer.ToLower().Trim() == correct)
            {
                score++;
                result = "✅ Correct! " + explanation;
            }
            else
            {
                result = "❌ Wrong! The correct answer was: " + correct.ToUpper() + ". " + explanation;
            }

            currentQuestion++;

            if (currentQuestion >= questions.Count)
            {
                QuizActive = false;
                activityLog.AddEntry("Quiz completed - Score: " + score + "/" + questions.Count);
                return result + "\n\n" + GetFinalScore();
            }

            return result + "\n\n" + GetCurrentQuestion();
        }

        private string GetFinalScore()
        {
            string feedback = "";
            if (score >= 9)
                feedback = "🏆 Great job! You're a cybersecurity pro!";
            else if (score >= 6)
                feedback = "👍 Good effort! Keep learning to stay safe online.";
            else
                feedback = "📚 Keep learning to stay safe online! Try the quiz again.";

            return "Quiz complete! Your score: " + score + "/" + questions.Count + "\n" + feedback;
        }

    }
}
