import { beforeEach, expect, test } from '@jest/globals';
import { BankOcr } from "./BankOcr";

let bankOcr: BankOcr;

beforeEach(() => {
    bankOcr = new BankOcr();
});

// ─── Stage 1: Parse a single digit ───────────────────────────────────────────

test.skip('parseDigit returns "0" for zero glyph', () => {
    expect(bankOcr.parseDigit([" _ ", "| |", "|_|"])).toBe("0");
});

test.skip('parseDigit returns "1" for one glyph', () => {
    expect(bankOcr.parseDigit(["   ", "  |", "  |"])).toBe("1");
});

test.skip('parseDigit returns "8" for eight glyph', () => {
    expect(bankOcr.parseDigit([" _ ", "|_|", "|_|"])).toBe("8");
});

// ─── Stage 2: Parse a full account number ────────────────────────────────────

test.skip('parseAccountNumber returns "000000000" for all-zero block', () => {
    const lines = [
        " _  _  _  _  _  _  _  _  _ ",
        "| || || || || || || || || |",
        "|_||_||_||_||_||_||_||_||_|",
        ""
    ];
    expect(bankOcr.parseAccountNumber(lines)).toBe("000000000");
});

test.skip('parseAccountNumber returns "123456789" for sequential block', () => {
    const lines = [
        "    _  _     _  _  _  _  _ ",
        "  | _| _||_||_ |_   ||_||_|",
        "  ||_  _|  | _||_|  ||_| _|",
        ""
    ];
    expect(bankOcr.parseAccountNumber(lines)).toBe("123456789");
});

// ─── Stage 3: Checksum validation ────────────────────────────────────────────

test.skip('validateChecksum returns "valid" for 123456789', () => {
    expect(bankOcr.validateChecksum("123456789")).toBe("valid");
});

test.skip('validateChecksum returns "invalid" for 000000001', () => {
    expect(bankOcr.validateChecksum("000000001")).toBe("invalid");
});

// ─── Stage 4: Illegible digits ───────────────────────────────────────────────

test.skip('parseAccountNumberWithStatus returns "00000000? ILL" for block with one unrecognized digit', () => {
    // Last digit glyph: [" _ ", "|  ", "|_|"] — middle-row right pipe removed; no match in lookup
    const lines = [
        " _  _  _  _  _  _  _  _  _ ",
        "| || || || || || || || ||  ",
        "|_||_||_||_||_||_||_||_||_|",
        ""
    ];
    expect(bankOcr.parseAccountNumberWithStatus(lines)).toBe("00000000? ILL");
});

// ─── Stage 5: Ambiguous digits ───────────────────────────────────────────────

test.skip('parseAccountNumberWithStatus recovers unambiguous digit', () => {
    // 123456789 with first digit (1) bottom-row left pipe added — exactly one correction: 1
    const lines = [
        "    _  _     _  _  _  _  _ ",
        "  | _| _||_||_ |_   ||_||_|",
        "| ||_  _|  | _||_|  ||_| _|",
        ""
    ];
    expect(bankOcr.parseAccountNumberWithStatus(lines)).toBe("123456789");
});

test.skip('parseAccountNumberWithStatus returns "00000000? AMB" when multiple corrections exist', () => {
    // Same block as Stage 4 ILL test. Stage 5 tries recovery: 0 or 6 both valid → AMB.
    // After implementing Stage 5, update the Stage 4 test above to expect "00000000? AMB".
    const lines = [
        " _  _  _  _  _  _  _  _  _ ",
        "| || || || || || || || ||  ",
        "|_||_||_||_||_||_||_||_||_|",
        ""
    ];
    expect(bankOcr.parseAccountNumberWithStatus(lines)).toBe("00000000? AMB");
});
