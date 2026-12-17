using System;
using System.Text.RegularExpressions;

namespace Nove.Helpers
{
    /// <summary>Input rules from the requirements chapter (checked in C# before anything reaches SQL).</summary>
    public static class Validator
    {
        private static readonly Regex EmailRx = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);
        private static readonly Regex PhoneRx = new Regex(@"^(\+?88)?01[3-9]\d{8}$", RegexOptions.Compiled);

        public static bool IsEmail(string s) { return !string.IsNullOrWhiteSpace(s) && s.Length <= 100 && EmailRx.IsMatch(s.Trim()); }
        public static bool IsPhone(string s) { return !string.IsNullOrWhiteSpace(s) && PhoneRx.IsMatch(s.Trim()); }
        public static bool IsPassword(string s) { return s != null && s.Length >= 6; }
        public static bool HasText(string s, int max) { return !string.IsNullOrWhiteSpace(s) && s.Trim().Length <= max; }

        public static bool IsDigitsOnly(string s, int minLen, int maxLen)
        {
            if (string.IsNullOrEmpty(s)) return false;
            string t = s.Replace(" ", "").Replace("-", "");
            if (t.Length < minLen || t.Length > maxLen) return false;
            foreach (char c in t) if (c < '0' || c > '9') return false;
            return true;
        }

        /// <summary>Luhn check for card numbers (the number is validated and then thrown away, never stored).</summary>
        public static bool PassesLuhn(string number)
        {
            string t = (number ?? "").Replace(" ", "").Replace("-", "");
            if (!IsDigitsOnly(t, 13, 19)) return false;
            int sum = 0; bool dbl = false;
            for (int i = t.Length - 1; i >= 0; i--)
            {
                int d = t[i] - '0';
                if (dbl) { d *= 2; if (d > 9) d -= 9; }
                sum += d; dbl = !dbl;
            }
            return sum % 10 == 0;
        }

        public static bool IsFutureExpiry(string mmYY)
        {
            var m = Regex.Match((mmYY ?? "").Trim(), @"^(0[1-9]|1[0-2])\s*/\s*(\d{2})$");
            if (!m.Success) return false;
            int mm = int.Parse(m.Groups[1].Value), yy = 2000 + int.Parse(m.Groups[2].Value);
            var last = new DateTime(yy, mm, 1).AddMonths(1).AddDays(-1);
            return last >= DateTime.Today;
        }
    }
}
