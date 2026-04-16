using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Project
{
    public class BankOcr
    {
        protected string[] Template = {
            " _     _  _     _  _  _  _  _ ",
            "| |  | _| _||_||_ |_   ||_||_|",
            "|_|  ||_  _|  | _||_|  ||_| _|"
        };

        protected Dictionary<int, int> _map;

        public enum MatchResult
        {
            None,
            Match,
            MatchCorrected,
            Ambiguous
        }

        public BankOcr()
        {
            _map = new Dictionary<int, int>();
            for (int i = 0; i < 10; ++i)
            {
                string[] digit =
                {
                    Template[0].Substring(i * 3, 3),
                    Template[1].Substring(i * 3, 3),
                    Template[2].Substring(i * 3, 3)
                };
                int mask = GetMask(digit);
                _map[mask] = i;
            }
        }

        /// <summary>Parses a single 3×3 glyph.</summary>
        /// <param name="block">3-element array of strings (one per row)</param>
        /// <returns>"0"–"9" for a recognized glyph, "?" for unrecognized</returns>
        public string ParseDigit(string[] block)
        {
            int mask = GetMask(block);
            return _map.TryGetValue(mask, out var value) ? value.ToString() : "?";
        }

        public (string, MatchResult) ParseDigitEx(string[] block)
        {
            int mask = GetMask(block);
            if (_map.TryGetValue(mask, out var value)) {
                return (value.ToString(), MatchResult.Match);
            }

            int numMatches = 0;
            int match = 0;
            for (int bit = 0; bit < 10; ++bit)
            {
                int candidateMask = mask ^ (1 << bit);
                if (_map.TryGetValue(candidateMask, out var value2))
                {
                    ++numMatches;
                    match = value2;
                    if (numMatches > 1)
                    {
                        return ("?", MatchResult.Ambiguous);
                    }
                }
            }

            return numMatches == 1 ? (match.ToString(), MatchResult.MatchCorrected) : ("?", MatchResult.None);
        }

        protected int GetMask(string[] block)
        {
            int mask = 0;
            int bit = 0;
            for (int r = 0; r < 3; ++r)
            {
                for (int c = 0; c < 3; ++c)
                {
                    char ch = block[r][c];
                    if (ch == '|' || ch == '_')
                    {
                        mask |= (1 << bit);
                    }
                    ++bit;
                }
            }

            return mask;
        }

        /// <summary>
        /// Parses a full 9-digit account number from a 4-line block.
        /// </summary>
        /// <param name="lines">4-element array (3 digit rows + 1 blank); each digit row is 27 chars wide</param>
        /// <returns>9-character string</returns>
        public string ParseAccountNumber(string[] lines)
        {
            StringBuilder sb = new StringBuilder();

            int numDigits = lines[0].Length / 3;
            for (int i = 0; i < numDigits; ++i)
            {
                string[] digit =
                {
                    lines[0].Substring(i * 3, 3),
                    lines[1].Substring(i * 3, 3),
                    lines[2].Substring(i * 3, 3)
                };
                sb.Append(ParseDigit(digit));
            }

            return sb.ToString();
        }

        /// <summary>
        /// Validates the checksum of a 9-digit account number.
        /// Formula: (1*d1 + 2*d2 + ... + 9*d9) % 11 == 0, where d1 is the rightmost digit.
        /// </summary>
        /// <param name="accountNumber">9-character string</param>
        /// <returns>"valid" or "invalid"</returns>
        public string ValidateChecksum(string accountNumber)
        {
            string reversed = string.Concat(accountNumber.Reverse());

            int sum = 0;
            for (int i = 0; i < reversed.Length; ++i)
            {
                if (!char.IsDigit(reversed[i]))
                {
                    return "invalid";
                }

                sum += (int)char.GetNumericValue(reversed[i]) * (i + 1);
            }
            return sum % 11 == 0 ? "valid" : "invalid";
        }

        /// <summary>
        /// Parses an account number and returns it with an optional status suffix.
        /// Suffix priority: ILL > AMB > ERR
        /// </summary>
        /// <param name="lines">4-element array (3 digit rows + 1 blank)</param>
        /// <returns>Account number string, optionally suffixed with " ERR", " ILL", or " AMB"</returns>
        public string ParseAccountNumberWithStatus(string[] lines)
        {
            StringBuilder sb = new StringBuilder();
            MatchResult matchResult = MatchResult.Match;

            int numDigits = lines[0].Length / 3;
            for (int i = 0; i < numDigits; ++i)
            {
                string[] digit =
                {
                    lines[0].Substring(i * 3, 3),
                    lines[1].Substring(i * 3, 3),
                    lines[2].Substring(i * 3, 3)
                };
                (string digitString, MatchResult digitResult) = ParseDigitEx(digit);
                switch(digitResult)
                {
                    case MatchResult.None:
                        matchResult = MatchResult.None;
                        break;
                    case MatchResult.Ambiguous:
                        if (matchResult != MatchResult.None)
                        {
                            matchResult = MatchResult.Ambiguous;
                        }
                        break;
                }

                sb.Append(digitString);
            }

            string accountNumber = sb.ToString();
            switch(matchResult)
            {
                case MatchResult.None:
                    return $"{accountNumber} ILL";
                case MatchResult.Ambiguous:
                    return $"{accountNumber} AMB";
                default:
                    if (ValidateChecksum(accountNumber) == "invalid")
                    {
                        return $"{accountNumber} ERR";
                    }
                    break;
            }

            return $"{accountNumber}";
        }
    }
}
