class BankOcr {
    /**
     * Parses a single 3×3 glyph.
     * @param block 3-element array of strings (one per row)
     * @return "0"–"9" for a recognized glyph, "?" for unrecognized
     */
    fun parseDigit(block: Array<String>): String {
        throw UnsupportedOperationException("Not implemented")
    }

    /**
     * Parses a full 9-digit account number from a 4-line block.
     * @param lines 4-element array (3 digit rows + 1 blank); each digit row is 27 chars wide
     * @return 9-character string
     */
    fun parseAccountNumber(lines: Array<String>): String {
        throw UnsupportedOperationException("Not implemented")
    }

    /**
     * Validates the checksum of a 9-digit account number.
     * Formula: (1*d1 + 2*d2 + ... + 9*d9) % 11 == 0, where d1 is the rightmost digit.
     * @param accountNumber 9-character string
     * @return "valid" or "invalid"
     */
    fun validateChecksum(accountNumber: String): String {
        throw UnsupportedOperationException("Not implemented")
    }

    /**
     * Parses an account number and returns it with an optional status suffix.
     * Suffix priority: ILL > AMB > ERR
     * @param lines 4-element array (3 digit rows + 1 blank)
     * @return account number string, optionally suffixed with " ERR", " ILL", or " AMB"
     */
    fun parseAccountNumberWithStatus(lines: Array<String>): String {
        throw UnsupportedOperationException("Not implemented")
    }
}
