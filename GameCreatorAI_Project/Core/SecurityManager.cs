using System;
using System.Collections.Generic;

namespace GameCreatorAI.Core
{
    public class SecurityManager
    {
        private readonly List<string> BlacklistedKeywords = new List<string>
        {
            "System.IO",
            "unsafe",
            "File",
            "Directory",
            "Process"
        };

        public bool ValidateScript(string script)
        {
            if (string.IsNullOrWhiteSpace(script))
            {
                return false;
            }

            foreach (var keyword in BlacklistedKeywords)
            {
                if (script.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return false;
                }
            }

            return true;
        }
    }
}
