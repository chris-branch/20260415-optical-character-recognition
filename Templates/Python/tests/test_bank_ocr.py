import unittest
from app.bank_ocr import BankOcr


# ─── Stage 1: Parse a single digit ───────────────────────────────────────────

class TestParseDigit(unittest.TestCase):
    def setUp(self):
        self.ocr = BankOcr()

    @unittest.skip("Stage 1: start here — un-skip, watch it fail, then implement")
    def test_parse_digit_returns_0_for_zero_glyph(self):
        self.assertEqual(self.ocr.parse_digit([" _ ", "| |", "|_|"]), "0")

    @unittest.skip("Stage 1")
    def test_parse_digit_returns_1_for_one_glyph(self):
        self.assertEqual(self.ocr.parse_digit(["   ", "  |", "  |"]), "1")

    @unittest.skip("Stage 1")
    def test_parse_digit_returns_8_for_eight_glyph(self):
        self.assertEqual(self.ocr.parse_digit([" _ ", "|_|", "|_|"]), "8")


# ─── Stage 2: Parse a full account number ────────────────────────────────────

class TestParseAccountNumber(unittest.TestCase):
    def setUp(self):
        self.ocr = BankOcr()

    @unittest.skip("Stage 2: start when all Stage 1 tests pass")
    def test_parse_account_number_returns_all_zeros(self):
        lines = [
            " _  _  _  _  _  _  _  _  _ ",
            "| || || || || || || || || |",
            "|_||_||_||_||_||_||_||_||_|",
            ""
        ]
        self.assertEqual(self.ocr.parse_account_number(lines), "000000000")

    @unittest.skip("Stage 2")
    def test_parse_account_number_returns_123456789(self):
        lines = [
            "    _  _     _  _  _  _  _ ",
            "  | _| _||_||_ |_   ||_||_|",
            "  ||_  _|  | _||_|  ||_| _|",
            ""
        ]
        self.assertEqual(self.ocr.parse_account_number(lines), "123456789")


# ─── Stage 3: Checksum validation ────────────────────────────────────────────

class TestValidateChecksum(unittest.TestCase):
    def setUp(self):
        self.ocr = BankOcr()

    @unittest.skip("Stage 3: start when all Stage 2 tests pass")
    def test_validate_checksum_valid_for_123456789(self):
        self.assertEqual(self.ocr.validate_checksum("123456789"), "valid")

    @unittest.skip("Stage 3")
    def test_validate_checksum_invalid_for_000000001(self):
        self.assertEqual(self.ocr.validate_checksum("000000001"), "invalid")


# ─── Stage 4: Illegible digits ───────────────────────────────────────────────

class TestParseAccountNumberWithStatus(unittest.TestCase):
    def setUp(self):
        self.ocr = BankOcr()

    @unittest.skip("Stage 4: start when all Stage 3 tests pass")
    def test_returns_ill_for_unrecognized_digit(self):
        # Last digit glyph: [" _ ", "|  ", "|_|"] — middle-row right pipe removed
        lines = [
            " _  _  _  _  _  _  _  _  _ ",
            "| || || || || || || || ||  ",
            "|_||_||_||_||_||_||_||_||_|",
            ""
        ]
        self.assertEqual(self.ocr.parse_account_number_with_status(lines), "00000000? ILL")

    # ─── Stage 5: Ambiguous digits ───────────────────────────────────────────

    @unittest.skip("Stage 5: start when all Stage 4 tests pass")
    def test_recovers_unambiguous_digit(self):
        # 123456789 with first digit (1) bottom-row left pipe added — exactly one correction: 1
        lines = [
            "    _  _     _  _  _  _  _ ",
            "  | _| _||_||_ |_   ||_||_|",
            "| ||_  _|  | _||_|  ||_| _|",
            ""
        ]
        self.assertEqual(self.ocr.parse_account_number_with_status(lines), "123456789")

    @unittest.skip("Stage 5")
    def test_returns_amb_for_multiple_corrections(self):
        # Same block as Stage 4 ILL test. Stage 5 tries recovery: 0 or 6 both valid → AMB.
        # After implementing Stage 5, update the Stage 4 test above to expect "00000000? AMB".
        lines = [
            " _  _  _  _  _  _  _  _  _ ",
            "| || || || || || || || ||  ",
            "|_||_||_||_||_||_||_||_||_|",
            ""
        ]
        self.assertEqual(self.ocr.parse_account_number_with_status(lines), "00000000? AMB")


if __name__ == "__main__":
    unittest.main()
