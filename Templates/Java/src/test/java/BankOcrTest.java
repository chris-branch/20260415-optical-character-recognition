import org.junit.jupiter.api.BeforeEach;
import org.junit.jupiter.api.Disabled;
import org.junit.jupiter.api.Test;

import static org.junit.jupiter.api.Assertions.assertEquals;

public class BankOcrTest {
    private BankOcr bankOcr;

    @BeforeEach
    public void setUp() {
        bankOcr = new BankOcr();
    }

    // ── Stage 1: Parse a single digit ──────────────────────────────────────────

    @Test
    @Disabled("Stage 1: start here — un-skip, watch it fail, then implement")
    public void parseDigitReturns0ForZeroGlyph() {
        assertEquals("0", bankOcr.parseDigit(new String[]{" _ ", "| |", "|_|"}));
    }

    @Test
    @Disabled("Stage 1")
    public void parseDigitReturns1ForOneGlyph() {
        assertEquals("1", bankOcr.parseDigit(new String[]{"   ", "  |", "  |"}));
    }

    @Test
    @Disabled("Stage 1")
    public void parseDigitReturns8ForEightGlyph() {
        assertEquals("8", bankOcr.parseDigit(new String[]{" _ ", "|_|", "|_|"}));
    }

    // ── Stage 2: Parse a full account number ───────────────────────────────────

    @Test
    @Disabled("Stage 2: start when all Stage 1 tests pass")
    public void parseAccountNumberReturns000000000ForAllZeroBlock() {
        String[] lines = {
            " _  _  _  _  _  _  _  _  _ ",
            "| || || || || || || || || |",
            "|_||_||_||_||_||_||_||_||_|",
            ""
        };
        assertEquals("000000000", bankOcr.parseAccountNumber(lines));
    }

    @Test
    @Disabled("Stage 2")
    public void parseAccountNumberReturns123456789ForSequentialBlock() {
        String[] lines = {
            "    _  _     _  _  _  _  _ ",
            "  | _| _||_||_ |_   ||_||_|",
            "  ||_  _|  | _||_|  ||_| _|",
            ""
        };
        assertEquals("123456789", bankOcr.parseAccountNumber(lines));
    }

    // ── Stage 3: Checksum validation ───────────────────────────────────────────

    @Test
    @Disabled("Stage 3: start when all Stage 2 tests pass")
    public void validateChecksumReturnsValidFor123456789() {
        assertEquals("valid", bankOcr.validateChecksum("123456789"));
    }

    @Test
    @Disabled("Stage 3")
    public void validateChecksumReturnsInvalidFor000000001() {
        assertEquals("invalid", bankOcr.validateChecksum("000000001"));
    }

    // ── Stage 4: Illegible digits ───────────────────────────────────────────────

    @Test
    @Disabled("Stage 4: start when all Stage 3 tests pass")
    public void parseAccountNumberWithStatusReturnsILLForUnrecognizedDigit() {
        // Last digit glyph: [" _ ", "|  ", "|_|"] — middle-row right pipe removed
        String[] lines = {
            " _  _  _  _  _  _  _  _  _ ",
            "| || || || || || || || ||  ",
            "|_||_||_||_||_||_||_||_||_|",
            ""
        };
        assertEquals("00000000? ILL", bankOcr.parseAccountNumberWithStatus(lines));
    }

    // ── Stage 5: Ambiguous digits ───────────────────────────────────────────────

    @Test
    @Disabled("Stage 5: start when all Stage 4 tests pass")
    public void parseAccountNumberWithStatusRecoversUnambiguousDigit() {
        // 123456789 with first digit (1) bottom-row left pipe added — exactly one correction: 1
        String[] lines = {
            "    _  _     _  _  _  _  _ ",
            "  | _| _||_||_ |_   ||_||_|",
            "| ||_  _|  | _||_|  ||_| _|",
            ""
        };
        assertEquals("123456789", bankOcr.parseAccountNumberWithStatus(lines));
    }

    @Test
    @Disabled("Stage 5")
    public void parseAccountNumberWithStatusReturnsAMBForMultipleCorrections() {
        // Same block as Stage 4 ILL test. Stage 5 tries recovery: 0 or 6 both valid → AMB.
        // After implementing Stage 5, update the Stage 4 test above to expect "00000000? AMB".
        String[] lines = {
            " _  _  _  _  _  _  _  _  _ ",
            "| || || || || || || || ||  ",
            "|_||_||_||_||_||_||_||_||_|",
            ""
        };
        assertEquals("00000000? AMB", bankOcr.parseAccountNumberWithStatus(lines));
    }
}
