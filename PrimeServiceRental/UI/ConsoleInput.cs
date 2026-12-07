using System;
using System.Collections.Generic;
using System.Globalization;

namespace PrimeServiceNepal.UI
{
    // Helper methods for reading and checking what the user types.
    // Each Read method keeps asking until the input is valid.
    // Pressing Enter uses the default value shown in [brackets].
    public static class ConsoleInput
    {
        private static readonly string[] DateFormats = { "d.M.yyyy", "yyyy-MM-dd" };

        public static int ReadInt(string prompt, int min, int max, int? defaultValue = null)
        {
            while (true)
            {
                string? text = Ask(prompt, defaultValue?.ToString());
                if (text == null)
                {
                    return defaultValue ?? min; // input closed
                }
                if (text.Length == 0 && defaultValue.HasValue)
                {
                    return defaultValue.Value;
                }
                if (int.TryParse(text, out int value) && value >= min && value <= max)
                {
                    return value;
                }
                Error($"Enter a whole number from {min} to {max}.");
            }
        }

        public static decimal ReadDecimal(string prompt, decimal min, decimal max, decimal? defaultValue = null)
        {
            while (true)
            {
                string? text = Ask(prompt, defaultValue?.ToString("0.##", CultureInfo.InvariantCulture));
                if (text == null)
                {
                    return defaultValue ?? min;
                }
                if (text.Length == 0 && defaultValue.HasValue)
                {
                    return defaultValue.Value;
                }

                text = text.Replace(" ", "").Replace(',', '.'); // accept 16 000 and 7,5
                if (decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal value)
                    && value >= min && value <= max)
                {
                    return value;
                }
                Error($"Enter a number from {min:0.##} to {max:0.##}.");
            }
        }

        public static string ReadText(string prompt, string? defaultValue = null)
        {
            while (true)
            {
                string? text = Ask(prompt, defaultValue);
                if (text == null)
                {
                    return defaultValue ?? "";
                }
                if (text.Length == 0 && defaultValue != null)
                {
                    return defaultValue;
                }
                if (text.Length > 0)
                {
                    return text;
                }
                Error("This can't be empty.");
            }
        }

        public static bool ReadYesNo(string prompt, bool defaultValue)
        {
            while (true)
            {
                string? text = Ask(prompt + " (y/n)", defaultValue ? "y" : "n");
                if (text == null || text.Length == 0)
                {
                    return defaultValue;
                }

                switch (text.ToLowerInvariant())
                {
                    case "y":
                    case "yes":
                        return true;
                    case "n":
                    case "no":
                        return false;
                }
                Error("Answer y or n.");
            }
        }

        // Accepts 24.12.2026 or 2026-12-24
        public static DateOnly ReadDate(string prompt, DateOnly? defaultValue = null)
        {
            while (true)
            {
                string? text = Ask(prompt + " (dd.mm.yyyy)", defaultValue?.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture));
                if (text == null)
                {
                    return defaultValue ?? DateOnly.FromDateTime(DateTime.Today);
                }
                if (text.Length == 0 && defaultValue.HasValue)
                {
                    return defaultValue.Value;
                }
                if (DateOnly.TryParseExact(text, DateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly date))
                {
                    return date;
                }
                Error("Enter a date like 24.12.2026.");
            }
        }

        // Shows a numbered list and returns the chosen item, or null for "0. Cancel"
        public static T? Choose<T>(string title, IReadOnlyList<T> items, Func<T, string> describe) where T : class
        {
            if (items.Count == 0)
            {
                Error("Nothing to choose from.");
                return null;
            }

            Console.WriteLine(title);
            for (int i = 0; i < items.Count; i++)
            {
                Console.WriteLine($"  {i + 1}. {describe(items[i])}");
            }
            Console.WriteLine("  0. Cancel");

            int choice = ReadInt("Choose", 0, items.Count);
            return choice == 0 ? null : items[choice - 1];
        }

        // ---------- Coloured messages ----------

        public static void Error(string message) => WriteInColor(message, ConsoleColor.Red);

        public static void Success(string message) => WriteInColor(message, ConsoleColor.Green);

        public static void Title(string message) => WriteInColor(message, ConsoleColor.Yellow);

        private static void WriteInColor(string message, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(message);
            Console.ResetColor();
        }

        // Prints the question and returns the trimmed answer (null if input is closed)
        private static string? Ask(string prompt, string? defaultText)
        {
            Console.Write(defaultText != null ? $"{prompt} [{defaultText}]: " : $"{prompt}: ");
            return Console.ReadLine()?.Trim();
        }
    }
}
