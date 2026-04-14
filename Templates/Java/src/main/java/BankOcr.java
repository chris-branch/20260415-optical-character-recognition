public class BankOcr {
    /**
     * @param block 3-element array of strings (one per row of a single 3×3 glyph)
     * @return "0"–"9" for a recognized glyph, "?" for unrecognized
     */
    public String parseDigit(String[] block) {
        throw new UnsupportedOperationException("Not implemented");
    }

    /**
     * @param lines 4-element array of strings (3 digit rows + 1 blank); each digit row is 27 chars wide
     * @return 9-character string
     */
    public String parseAccountNumber(String[] lines) {
        throw new UnsupportedOperationException("Not implemented");
    }

    /**
     * @param accountNumber 9-character string
     * @return "valid" or "invalid"
     * Formula: (1*d1 + 2*d2 + ... + 9*d9) % 11 == 0, where d1 is the rightmost digit
     */
    public String validateChecksum(String accountNumber) {
        throw new UnsupportedOperationException("Not implemented");
    }

    /**
     * @param lines 4-element array of strings (3 digit rows + 1 blank)
     * @return account number string, optionally suffixed with " ERR", " ILL", or " AMB"
     * Suffix priority: ILL > AMB > ERR
     */
    public String parseAccountNumberWithStatus(String[] lines) {
        throw new UnsupportedOperationException("Not implemented");
    }
}
