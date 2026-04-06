# Bank OCR — Requirements

## Background

In the mid-20th century, banks developed MICR (Magnetic Ink Character Recognition) to automate
check processing. The E-13B font — distinctive stylized digits printed with magnetic ink — allowed
specialized machines to read account numbers by detecting the magnetic properties of the ink. Banks
used MICR to automate check sorting and routing; before it, processing millions of checks daily was
entirely manual.

Today, OCR (Optical Character Recognition) has largely taken over. OCR reads characters by their
*visual shape* — which is what your phone does when you photograph a check for mobile deposit.
Unlike MICR, OCR can read any text without special ink, but it can be confused by distorted or
ambiguous glyphs.

## The Problem

Your bank has purchased a scanner that digitizes account numbers as ASCII art. Each digit is
rendered using pipes (`|`), underscores (`_`), and spaces in a 3×3 grid. Your job is to write a
parser that converts scanner output into account number strings — and handles the cases where the
scanner produces unrecognizable glyphs.

## The Input Format

Each digit occupies a 3×3 grid. An account number entry is **4 lines**: three digit rows followed
by one blank line. Each digit row is exactly **27 characters wide** (9 digits × 3 columns).

**Digit reference map** (10 digits × 3 columns = 30 chars per row):

```
 _     _  _     _  _  _  _  _
| |  | _| _||_||_ |_   ||_||_|
|_|  ||_  _|  | _||_|  ||_| _|
 0   1  2  3  4  5  6  7  8  9
```

> **Trailing spaces:** Markdown renderers strip trailing spaces from code blocks. When constructing
> test input, right-pad each of the 3 digit rows to exactly 27 characters before slicing into
> 3-column digit blocks.

**Example — account number `000000000`:**

```
 _  _  _  _  _  _  _  _  _
| || || || || || || || || |
|_||_||_||_||_||_||_||_||_|

```

Expected output: `"000000000"`

## The Stages

Work through the stages in order. Each stage builds on the previous one.

---

### Stage 1 — Parse a single digit

Implement `parseDigit` (Java/JS/TS/Kotlin), `parse_digit` (Python), or `ParseDigit` (C#).

- **Input:** A 3-element array of strings (one per row of a single 3×3 glyph)
- **Output:** The digit character (`"0"`–`"9"`), or `"?"` for any unrecognized glyph

| Given | Expected |
|-------|----------|
| `[" _ ", "| |", "|_|"]` | `"0"` |
| `["   ", "  |", "  |"]` | `"1"` |
| `[" _ ", "|_|", "|_|"]` | `"8"` |

> Only start this stage when your project compiles and the test suite runs (all tests skipped = green).

---

### Stage 2 — Parse a full account number

Implement `parseAccountNumber` / `parse_account_number` / `ParseAccountNumber`.

- **Input:** A 4-element array of strings (3 digit rows + 1 blank)
- **Output:** A 9-character string of digits and/or `"?"` for unrecognized glyphs

Account number `000000000`:

```
 _  _  _  _  _  _  _  _  _
| || || || || || || || || |
|_||_||_||_||_||_||_||_||_|

```

Expected: `"000000000"`

Account number `123456789`:

```
    _  _     _  _  _  _  _
  | _| _||_||_ |_   ||_||_|
  ||_  _|  | _||_|  ||_| _|

```

Expected: `"123456789"`

> Only start this stage when all Stage 1 tests pass.

---

### Stage 3 — Checksum validation

Implement `validateChecksum` / `validate_checksum` / `ValidateChecksum`.

- **Input:** A 9-character account number string
- **Output:** `"valid"` or `"invalid"`

**Checksum formula** (d1 = rightmost digit, d9 = leftmost digit):

```
(1×d1 + 2×d2 + 3×d3 + 4×d4 + 5×d5 + 6×d6 + 7×d7 + 8×d8 + 9×d9) % 11 == 0
```

| Given | Expected | Notes |
|-------|----------|-------|
| `"123456789"` | `"valid"` | sum = 165, 165 % 11 = 0 |
| `"000000001"` | `"invalid"` | sum = 1 |

> Only start this stage when all Stage 2 tests pass.

---

### Stage 4 — Illegible digits

Implement `parseAccountNumberWithStatus` / `parse_account_number_with_status` /
`ParseAccountNumberWithStatus`. This supersedes `parseAccountNumber` for Stages 4–5.

- **Input:** A 4-element array of strings (same as Stage 2)
- **Output:** Account number string, suffixed with ` ILL` if any digit is unrecognized

The block below is `000000000` with the last digit's middle-row right pipe removed.
The last digit glyph `[" _ ", "|  ", "|_|"]` does not match any known digit:

```
 _  _  _  _  _  _  _  _  _
| || || || || || || || ||  
|_||_||_||_||_||_||_||_||_|

```

Expected: `"00000000? ILL"`

**Suffix priority** (relevant for Stage 5): `ILL` > `AMB` > `ERR`

> Only start this stage when all Stage 3 tests pass.

---

### Stage 5 — Ambiguous digits

Extend `parseAccountNumberWithStatus` to attempt single-segment correction for illegible digits.

For each illegible digit, compare it against all 10 known digit glyphs. A known digit is a
**candidate correction** if it differs from the illegible glyph in exactly one cell position:

- **Exactly one candidate:** substitute the recovered digit and continue
- **More than one candidate:** leave as `"?"`, suffix with ` AMB`
- **Zero candidates:** leave as `"?"`, suffix with ` ILL` (unchanged from Stage 4)

This kata uses simplified `AMB` format — just the suffix, no list of alternatives.

**Single correction** — `123456789` with the first digit's (`1`) bottom-row left pipe added.
The corrupted `1` glyph `["   ", "  |", "| |"]` differs from exactly one known digit by one
cell — digit `1` (remove the extra bottom-left pipe):

```
    _  _     _  _  _  _  _ 
  | _| _||_||_ |_   ||_||_|
| ||_  _|  | _||_|  ||_| _|

```

Expected: `"123456789"` (recovered; valid checksum; no suffix)

**Multiple corrections** — same block as Stage 4 (`000000000` with last digit's middle-row right
pipe removed). The corrupted `0` glyph corrects to either `0` or `6`:

```
 _  _  _  _  _  _  _  _  _
| || || || || || || || ||  
|_||_||_||_||_||_||_||_||_|

```

Expected: `"00000000? AMB"`

> Only start this stage when all Stage 4 tests pass.
> **Note:** Stage 5 changes the expected output for the Stage 4 example from `ILL` to `AMB`.
> Update your Stage 4 test to expect `"00000000? AMB"` once Stage 5 is working.

---

## A Note on TDD

Write each test before writing the code that makes it pass. Run the test first to confirm it
fails — this tells you the test is actually checking something. Then write the minimal
implementation to make it pass. Red → Green → Refactor. The test stubs in the starter templates
follow this discipline: un-skip them one at a time, working through the stages in order.
