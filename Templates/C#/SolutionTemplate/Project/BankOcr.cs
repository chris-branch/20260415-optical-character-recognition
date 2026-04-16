using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Project
{
    public class BankOcr
    {
        private const int DigitWidth = 3;
        private const int DigitHeight = 3;
        private const int AccountLength = 9;
        private const int TotalBits = DigitWidth * DigitHeight;

        private static readonly string[] DigitTemplate =
        {
            " _     _  _     _  _  _  _  _ ",
            "| |  | _| _||_||_ |_   ||_||_|",
            "|_|  ||_  _|  | _||_|  ||_| _|"
        };

        private static readonly IReadOnlyDictionary<int, char> MaskToDigit = BuildMaskMap();

        // Ordered by priority: lowest value = worst outcome.
        // ParseAccountInternal tracks the worst result across all digits using
        // a simple < comparison — do not reorder these values.
        private enum MatchResult
        {
            None,       // 0 candidates — ILL
            Ambiguous,  // 2+ candidates — AMB
            Match,      // exact match
            Corrected,  // exactly 1 candidate after single-bit flip
        }

        // ── Map building ──────────────────────────────────────────────────────

        private static Dictionary<int, char> BuildMaskMap()
        {
            Dictionary<int, char> map = new Dictionary<int, char>();
            for (int i = 0; i < 10; i++)
                map[GetMaskAt(DigitTemplate, i * DigitWidth)] = (char)('0' + i);
            return map;
        }

        // ── Low-level mask helpers ─────────────────────────────────────────────

        private static bool IsSegment(char c) => c == '|' || c == '_';

        private static int GetMaskAt(string[] source, int startCol)
        {
            int mask = 0;
            int bit = 0;
            for (int r = 0; r < DigitHeight; r++)
            {
                string line = source[r];
                for (int c = 0; c < DigitWidth; c++)
                {
                    int col = startCol + c;
                    char ch = col < line.Length ? line[col] : ' ';
                    if (IsSegment(ch))
                        mask |= (1 << bit);
                    bit++;
                }
            }
            return mask;
        }

        // ── Core digit parsing ─────────────────────────────────────────────────

        private static (char digit, MatchResult result) ParseDigit(int mask)
        {
            if (MaskToDigit.TryGetValue(mask, out char exact))
                return (exact, MatchResult.Match);

            List<char> candidates = Enumerable.Range(0, TotalBits)
                .Select(bit => mask ^ (1 << bit))
                .Where(MaskToDigit.ContainsKey)
                .Select(m => MaskToDigit[m])
                .Take(2)
                .ToList();

            return candidates.Count switch
            {
                1 => (candidates[0], MatchResult.Corrected),
                0 => ('?', MatchResult.None),
                _ => ('?', MatchResult.Ambiguous),
            };
        }

        // ── Checksum ───────────────────────────────────────────────────────────

        private static bool IsValidChecksum(string account)
        {
            if (account.Length != AccountLength || !account.All(char.IsDigit))
                return false;

            int sum = 0;
            for (int i = 0; i < AccountLength; i++)
                sum += (AccountLength - i) * (account[i] - '0');
            return sum % 11 == 0;
        }

        // ── Internal account parsing ───────────────────────────────────────────

        private static (string account, MatchResult worstResult) ParseAccountInternal(string[] lines)
        {
            StringBuilder sb = new StringBuilder(AccountLength);
            MatchResult worst = MatchResult.Match;

            for (int i = 0; i < AccountLength; i++)
            {
                int mask = GetMaskAt(lines, i * DigitWidth);
                (char digit, MatchResult result) = ParseDigit(mask);

                sb.Append(digit);

                if (result < worst)
                    worst = result;
            }

            return (sb.ToString(), worst);
        }

        // ── Public API ────────────────────────────────────────────────────────

        /// <summary>Parses a single 3×3 glyph.</summary>
        /// <param name="block">3-element array of strings (one per row)</param>
        /// <returns>"0"–"9" for a recognized glyph, "?" for unrecognized</returns>
        public string ParseDigit(string[] block)
        {
            (char digit, MatchResult _) = ParseDigit(GetMaskAt(block, 0));
            return digit.ToString();
        }

        /// <summary>Parses a full 9-digit account number from a 4-line block.</summary>
        /// <param name="lines">4-element array (3 digit rows + 1 blank)</param>
        /// <returns>9-character string; '?' for any unrecognized glyph</returns>
        public string ParseAccountNumber(string[] lines)
        {
            (string account, MatchResult _) = ParseAccountInternal(lines);
            return account;
        }

        /// <summary>Validates the checksum of a 9-digit account number.</summary>
        /// <param name="account">9-character string of digits</param>
        /// <returns>"valid" or "invalid"</returns>
        public string ValidateChecksum(string account) =>
            IsValidChecksum(account) ? "valid" : "invalid";

        /// <summary>
        /// Parses an account number and returns it with an optional status suffix.
        /// Suffix priority: ILL > AMB > ERR (checksum failure, no '?' present)
        /// </summary>
        /// <param name="lines">4-element array (3 digit rows + 1 blank)</param>
        /// <returns>Account number string, optionally suffixed with " ILL", " AMB", or " ERR"</returns>
        public string ParseAccountNumberWithStatus(string[] lines)
        {
            (string account, MatchResult worst) = ParseAccountInternal(lines);

            return worst switch
            {
                MatchResult.None      => $"{account} ILL",
                MatchResult.Ambiguous => $"{account} AMB",
                _                     => IsValidChecksum(account) ? account : $"{account} ERR",
            };
        }
    }
}
