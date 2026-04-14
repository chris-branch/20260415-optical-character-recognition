export class BankOcr {
    /**
     * Parses a single 3×3 glyph.
     * @param block 3-element array of strings (one per row)
     * @returns "0"–"9" for a recognized glyph, "?" for unrecognized
     */
    parseDigit(block: string[]): string {
        throw new Error("Not implemented");
    }

    /**
     * Parses a full 9-digit account number from a 4-line block.
     * @param lines 4-element array (3 digit rows + 1 blank); each digit row is 27 chars wide
     * @returns 9-character string
     */
    parseAccountNumber(lines: string[]): string {
        throw new Error("Not implemented");
    }

    /**
     * Validates the checksum of a 9-digit account number.
     * Formula: (1*d1 + 2*d2 + ... + 9*d9) % 11 == 0, where d1 is the rightmost digit.
     * @param accountNumber 9-character string
     * @returns "valid" or "invalid"
     */
    validateChecksum(accountNumber: string): string {
        throw new Error("Not implemented");
    }

    /**
     * Parses an account number and returns it with an optional status suffix.
     * Suffix priority: ILL > AMB > ERR
     * @param lines 4-element array (3 digit rows + 1 blank)
     * @returns Account number string, optionally suffixed with " ERR", " ILL", or " AMB"
     */
    parseAccountNumberWithStatus(lines: string[]): string {
        throw new Error("Not implemented");
    }
}
