using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CybersecurityChatbot
{
    public class ActivityLog
    {
        private List<string> log = new List<string>();

        public void AddEntry(string action)
        {
            string entry = "[" + DateTime.Now.ToString("HH:mm:ss") + "] " + action;
            log.Add(entry);
        }

        public string GetLog()
        {
            if (log.Count == 0)
                return "No activity recorded yet.";

            int start = Math.Max(0, log.Count - 10);
            string result = "Here's a summary of recent actions:\n";
            int number = 1;

            for (int i = start; i < log.Count; i++)
            {
                result += number + ". " + log[i] + "\n";
                number++;
            }

            return result;
        }

    }
}
