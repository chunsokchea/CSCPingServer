using System;
using System.Net;

public static class IpAddressHelper
{
    public static bool TryNormalizeIp(string rawInput, out string cleanIp, out string errorMessage)
    {
        cleanIp = string.Empty;
        errorMessage = null;

        if (string.IsNullOrWhiteSpace(rawInput))
        {
            return true; // Allow empty when optional (like SQLIPAddress)
        }

        string[] parts = rawInput.Split('.');
        if (parts.Length != 4)
        {
            errorMessage = "IP address must have 4 parts (e.g., 192.168.106.27).";
            return false;
        }

        string[] cleanedParts = new string[4];
        for (int i = 0; i < 4; i++)
        {
            string digitsOnly = ExtractDigits(parts[i]);
            if (string.IsNullOrEmpty(digitsOnly))
            {
                errorMessage = "Octet " + (i + 1) + " is missing digits.";
                return false;
            }

            int octetValue;
            if (!int.TryParse(digitsOnly, out octetValue) || octetValue < 0 || octetValue > 255)
            {
                errorMessage = "Invalid IP octet '" + digitsOnly + "' (must be 0-255).";
                return false;
            }

            // Use octetValue.ToString() to strip leading spaces/zeros like "097" -> "97"
            cleanedParts[i] = octetValue.ToString();
        }

        string candidate = string.Join(".", cleanedParts);
        IPAddress parsed;
        if (!IPAddress.TryParse(candidate, out parsed))
        {
            errorMessage = "Invalid IP address format.";
            return false;
        }

        cleanIp = candidate;
        return true;
    }

    private static string ExtractDigits(string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return string.Empty;
        }

        char[] buffer = new char[text.Length];
        int count = 0;

        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];
            if (c >= '0' && c <= '9')
            {
                buffer[count] = c;
                count++;
            }
        }

        return new string(buffer, 0, count);
    }
}