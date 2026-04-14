using System;

namespace Project
{
    public class BankOcr
    {
        /// <summary>Parses a single 3×3 glyph.</summary>
        /// <param name="block">3-element array of strings (one per row)</param>
        /// <returns>"0"–"9" for a recognized glyph, "?" for unrecognized</returns>
        public string ParseDigit(string[] block)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Parses a full 9-digit account number from a 4-line block.
        /// </summary>
        /// <param name="lines">4-element array (3 digit rows + 1 blank); each digit row is 27 chars wide</param>
        /// <returns>9-character string</returns>
        public string ParseAccountNumber(string[] lines)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Validates the checksum of a 9-digit account number.
        /// Formula: (1*d1 + 2*d2 + ... + 9*d9) % 11 == 0, where d1 is the rightmost digit.
        /// </summary>
        /// <param name="accountNumber">9-character string</param>
        /// <returns>"valid" or "invalid"</returns>
        public string ValidateChecksum(string accountNumber)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Parses an account number and returns it with an optional status suffix.
        /// Suffix priority: ILL > AMB > ERR
        /// </summary>
        /// <param name="lines">4-element array (3 digit rows + 1 blank)</param>
        /// <returns>Account number string, optionally suffixed with " ERR", " ILL", or " AMB"</returns>
        public string ParseAccountNumberWithStatus(string[] lines)
        {
            throw new NotImplementedException();
        }
    }
}
