using NUnit.Framework;
using Project;

namespace Project.Test
{
    public class BankOcrTests
    {
        private BankOcr _bankOcr;

        [SetUp]
        public void SetUp()
        {
            _bankOcr = new BankOcr();
        }

        // ── Stage 1: Parse a single digit ─────────────────────────────────────

        [Test]
        //[Ignore("Stage 1: start here — un-skip, watch it fail, then implement")]
        public void ParseDigitReturns0ForZeroGlyph()
        {
            Assert.That(_bankOcr.ParseDigit(new[] { " _ ", "| |", "|_|" }), Is.EqualTo("0"));
        }

        [Test]
        //[Ignore("Stage 1")]
        public void ParseDigitReturns1ForOneGlyph()
        {
            Assert.That(_bankOcr.ParseDigit(new[] { "   ", "  |", "  |" }), Is.EqualTo("1"));
        }

        [Test]
        //[Ignore("Stage 1")]
        public void ParseDigitReturns8ForEightGlyph()
        {
            Assert.That(_bankOcr.ParseDigit(new[] { " _ ", "|_|", "|_|" }), Is.EqualTo("8"));
        }

        [Test]
        //[Ignore("Stage 1")]
        public void ParseDigitReturnsInvalid()
        {
            Assert.That(_bankOcr.ParseDigit(new[] { " _ ", " _|", "|_|" }), Is.EqualTo("?"));
        }

        // ── Stage 2: Parse a full account number ──────────────────────────────

        [Test]
        //[Ignore("Stage 2: start when all Stage 1 tests pass")]
        public void ParseAccountNumberReturnsAllZeros()
        {
            var lines = new[]
            {
                " _  _  _  _  _  _  _  _  _ ",
                "| || || || || || || || || |",
                "|_||_||_||_||_||_||_||_||_|",
                ""
            };
            Assert.That(_bankOcr.ParseAccountNumber(lines), Is.EqualTo("000000000"));
        }

        [Test]
        //[Ignore("Stage 2")]
        public void ParseAccountNumberReturns123456789()
        {
            var lines = new[]
            {
                "    _  _     _  _  _  _  _ ",
                "  | _| _||_||_ |_   ||_||_|",
                "  ||_  _|  | _||_|  ||_| _|",
                ""
            };
            Assert.That(_bankOcr.ParseAccountNumber(lines), Is.EqualTo("123456789"));
        }

        // ── Stage 3: Checksum validation ──────────────────────────────────────

        [Test]
        //[Ignore("Stage 3: start when all Stage 2 tests pass")]
        public void ValidateChecksumValidFor123456789()
        {
            Assert.That(_bankOcr.ValidateChecksum("123456789"), Is.EqualTo("valid"));
        }

        [Test]
        //[Ignore("Stage 3")]
        public void ValidateChecksumInvalidFor000000001()
        {
            Assert.That(_bankOcr.ValidateChecksum("000000001"), Is.EqualTo("invalid"));
        }

        // ── Stage 4: Illegible digits ──────────────────────────────────────────

        [Test]
        //[Ignore("Stage 4: start when all Stage 3 tests pass")]
        public void ParseAccountNumberWithStatusReturnsIllForUnrecognizedDigit()
        {
            // Last digit glyph: {" _ ", "|  ", "|_|"} — middle-row right pipe removed
            var lines = new[]
            {
                " _  _  _  _  _  _  _  _  _ ",
                "| || || || || || || || ||  ",
                "|_||_||_||_||_||_||_||_||_|",
                ""
            };
            //Assert.That(_bankOcr.ParseAccountNumberWithStatus(lines), Is.EqualTo("00000000? ILL"));
            Assert.That(_bankOcr.ParseAccountNumberWithStatus(lines), Is.EqualTo("00000000? AMB"));
        }

        // ── Stage 5: Ambiguous digits ──────────────────────────────────────────

        [Test]
//        [Ignore("Stage 5: start when all Stage 4 tests pass")]
        public void ParseAccountNumberWithStatusRecoversUnambiguousDigit()
        {
            // 123456789 with first digit (1) bottom-row left pipe added — exactly one correction: 1
            var lines = new[]
            {
                "    _  _     _  _  _  _  _ ",
                "  | _| _||_||_ |_   ||_||_|",
                "| ||_  _|  | _||_|  ||_| _|",
                ""
            };
            Assert.That(_bankOcr.ParseAccountNumberWithStatus(lines), Is.EqualTo("123456789"));
        }

        [Test]
//        [Ignore("Stage 5")]
        public void ParseAccountNumberWithStatusReturnsAmbForMultipleCorrections()
        {
            // Same block as Stage 4 ILL test. Stage 5 tries recovery: 0 or 6 both valid → AMB.
            // After implementing Stage 5, update the Stage 4 test above to expect "00000000? AMB".
            var lines = new[]
            {
                " _  _  _  _  _  _  _  _  _ ",
                "| || || || || || || || ||  ",
                "|_||_||_||_||_||_||_||_||_|",
                ""
            };
            Assert.That(_bankOcr.ParseAccountNumberWithStatus(lines), Is.EqualTo("00000000? AMB"));
        }
    }
}
