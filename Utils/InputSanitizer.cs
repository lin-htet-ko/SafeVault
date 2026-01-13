using System;
using System.Text.RegularExpressions;

public static class InputSanitizer
{
    public static string SanitizeString(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return string.Empty;

        string sanitized = input;

        // 1. Remove HTML tags (prevent XSS)
        sanitized = Regex.Replace(sanitized, "<.*?>", string.Empty);

        // 2. Remove SQL injection keywords (basic protection)
        string[] sqlKeywords = { "SELECT", "INSERT", "UPDATE", "DELETE", "DROP", "ALTER", "EXEC", "--", ";" };
        foreach (var keyword in sqlKeywords)
        {
            sanitized = Regex.Replace(sanitized, keyword, "", RegexOptions.IgnoreCase);
        }

        // 3. Allow only safe characters (letters, numbers, spaces, and basic punctuation)
        sanitized = Regex.Replace(sanitized, @"[^a-zA-Z0-9\s\.,@_-]", string.Empty);

        // 4. Trim whitespace
        return sanitized.Trim();
    }

    public static bool IsValidUsername(string username)
    {
        if (string.IsNullOrEmpty(username)) return false;
        return Regex.IsMatch(username, @"^[a-zA-Z0-9_]{3,20}$");
    }

    public static bool IsValidEmail(string email)
    {
        if (string.IsNullOrEmpty(email)) return false;
        return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
    }
}
