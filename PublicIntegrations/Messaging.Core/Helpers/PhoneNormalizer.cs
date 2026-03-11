using System.Text.RegularExpressions;

namespace Messaging.Core.Helpers;

public static class PhoneNormalizer
{
    public static string Normalize(string phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(phoneNumber))
            return string.Empty;

        // Remove all non-digit characters
        var digitsOnly = Regex.Replace(phoneNumber, @"\D", "");

        // If it's a 10-digit number, assume it's Indian
        if (digitsOnly.Length == 10)
        {
            return "+91" + digitsOnly;
        }

        return "+" + digitsOnly;
    }
}
