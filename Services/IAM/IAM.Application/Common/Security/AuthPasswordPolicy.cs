using System.Text.RegularExpressions;

namespace IAM.Application.Common.Security;

public static class AuthPasswordPolicy
{
    public static bool IsValid(string password)
    {
        return !string.IsNullOrWhiteSpace(password)
               && password.Length >= 8
               && Regex.IsMatch(password, "[A-Z]")
               && Regex.IsMatch(password, "[0-9]");
    }
}
