class BankOcr {
    parseDigit(block) {
        // block: [row0, row1, row2] — each string is 3 characters wide
        // Returns: "0"–"9" for a recognized glyph, "?" for unrecognized
        throw new Error("Not implemented");
    }

    parseAccountNumber(lines) {
        // lines: [row0, row1, row2, ""] — each of the 3 digit rows is 27 chars wide
        // Returns: 9-character string ("0"–"9" and/or "?" for unrecognized digits)
        throw new Error("Not implemented");
    }

    validateChecksum(accountNumber) {
        // accountNumber: 9-character string
        // Returns: "valid" or "invalid"
        // Formula: (1*d1 + 2*d2 + ... + 9*d9) % 11 == 0, where d1 is the rightmost digit
        throw new Error("Not implemented");
    }

    parseAccountNumberWithStatus(lines) {
        // lines: [row0, row1, row2, ""] — same input as parseAccountNumber
        // Returns: account number string, optionally suffixed with " ERR", " ILL", or " AMB"
        // Suffix priority: ILL > AMB > ERR
        throw new Error("Not implemented");
    }
}

module.exports = BankOcr;
