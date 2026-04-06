import org.junit.jupiter.api.Assertions.assertEquals
import org.junit.jupiter.api.BeforeEach
import org.junit.jupiter.api.Disabled
import org.junit.jupiter.api.Test

class BankOcrTest {
    private lateinit var bankOcr: BankOcr

    @BeforeEach
    fun setUp() {
        bankOcr = BankOcr()
    }

    // ── Stage 1: Parse a single digit ──────────────────────────────────────────

    @Test
    @Disabled("Stage 1: start here — un-skip, watch it fail, then implement")
    fun `parseDigit returns 0 for zero glyph`() {
        assertEquals("0", bankOcr.parseDigit(arrayOf(" _ ", "| |", "|_|")))
    }

    @Test
    @Disabled("Stage 1")
    fun `parseDigit returns 1 for one glyph`() {
        assertEquals("1", bankOcr.parseDigit(arrayOf("   ", "  |", "  |")))
    }

    @Test
    @Disabled("Stage 1")
    fun `parseDigit returns 8 for eight glyph`() {
        assertEquals("8", bankOcr.parseDigit(arrayOf(" _ ", "|_|", "|_|")))
    }

    // ── Stage 2: Parse a full account number ───────────────────────────────────

    @Test
    @Disabled("Stage 2: start when all Stage 1 tests pass")
    fun `parseAccountNumber returns 000000000 for all-zero block`() {
        val lines = arrayOf(
            " _  _  _  _  _  _  _  _  _ ",
            "| || || || || || || || || |",
            "|_||_||_||_||_||_||_||_||_|",
            ""
        )
        assertEquals("000000000", bankOcr.parseAccountNumber(lines))
    }

    @Test
    @Disabled("Stage 2")
    fun `parseAccountNumber returns 123456789 for sequential block`() {
        val lines = arrayOf(
            "    _  _     _  _  _  _  _ ",
            "  | _| _||_||_ |_   ||_||_|",
            "  ||_  _|  | _||_|  ||_| _|",
            ""
        )
        assertEquals("123456789", bankOcr.parseAccountNumber(lines))
    }

    // ── Stage 3: Checksum validation ───────────────────────────────────────────

    @Test
    @Disabled("Stage 3: start when all Stage 2 tests pass")
    fun `validateChecksum returns valid for 123456789`() {
        assertEquals("valid", bankOcr.validateChecksum("123456789"))
    }

    @Test
    @Disabled("Stage 3")
    fun `validateChecksum returns invalid for 000000001`() {
        assertEquals("invalid", bankOcr.validateChecksum("000000001"))
    }

    // ── Stage 4: Illegible digits ───────────────────────────────────────────────

    @Test
    @Disabled("Stage 4: start when all Stage 3 tests pass")
    fun `parseAccountNumberWithStatus returns ILL for unrecognized digit`() {
        // Last digit glyph: [" _ ", "|  ", "|_|"] — middle-row right pipe removed
        val lines = arrayOf(
            " _  _  _  _  _  _  _  _  _ ",
            "| || || || || || || || ||  ",
            "|_||_||_||_||_||_||_||_||_|",
            ""
        )
        assertEquals("00000000? ILL", bankOcr.parseAccountNumberWithStatus(lines))
    }

    // ── Stage 5: Ambiguous digits ───────────────────────────────────────────────

    @Test
    @Disabled("Stage 5: start when all Stage 4 tests pass")
    fun `parseAccountNumberWithStatus recovers unambiguous digit`() {
        // 123456789 with first digit (1) bottom-row left pipe added — exactly one correction: 1
        val lines = arrayOf(
            "    _  _     _  _  _  _  _ ",
            "  | _| _||_||_ |_   ||_||_|",
            "| ||_  _|  | _||_|  ||_| _|",
            ""
        )
        assertEquals("123456789", bankOcr.parseAccountNumberWithStatus(lines))
    }

    @Test
    @Disabled("Stage 5")
    fun `parseAccountNumberWithStatus returns AMB for multiple corrections`() {
        // Same block as Stage 4 ILL test. Stage 5 tries recovery: 0 or 6 both valid → AMB.
        // After implementing Stage 5, update the Stage 4 test above to expect "00000000? AMB".
        val lines = arrayOf(
            " _  _  _  _  _  _  _  _  _ ",
            "| || || || || || || || ||  ",
            "|_||_||_||_||_||_||_||_||_|",
            ""
        )
        assertEquals("00000000? AMB", bankOcr.parseAccountNumberWithStatus(lines))
    }
}
