# Bank OCR Meetup Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Produce three meetup deliverables: REQUIREMENTS.md, FACILITATOR.md, and Bank OCR starter code templates in JavaScript, TypeScript, Python, Java, Kotlin, and C#.

**Architecture:** Three independent artifact types: (1) documentation files at repo root, (2) per-language BankOcr stub classes with four method stubs each, (3) per-language test files with all tests skipped (suite starts green). All I/O examples flow from the design spec into REQUIREMENTS.md, then verbatim into test stubs.

**Tech Stack:** Markdown, Jest (JS/TS), unittest/pytest (Python), JUnit 5/Gradle (Java/Kotlin), NUnit/.NET 9 (C#)

---

## File Map

**Create:**
- `REQUIREMENTS.md` — participant-facing problem statement
- `FACILITATOR.md` — session timeline and per-stage coaching notes
- `Templates/JavaScript/src/BankOcr.js` — stub class
- `Templates/JavaScript/src/BankOcr.spec.js` — skipped test suite
- `Templates/TypeScript/src/BankOcr.ts` — stub class
- `Templates/TypeScript/src/BankOcr.spec.ts` — skipped test suite
- `Templates/Python/app/bank_ocr.py` — stub class
- `Templates/Python/tests/test_bank_ocr.py` — skipped test suite
- `Templates/Java/src/main/java/BankOcr.java` — stub class
- `Templates/Java/src/test/java/BankOcrTest.java` — skipped test suite
- `Templates/Kotlin/src/main/kotlin/BankOcr.kt` — stub class
- `Templates/Kotlin/src/test/kotlin/BankOcrTest.kt` — skipped test suite
- `Templates/C#/SolutionTemplate/Project/BankOcr.cs` — stub class
- `Templates/C#/SolutionTemplate/Project.Test/BankOcrTests.cs` — skipped test suite

---

### Task 1: Requirements Sheet

**Files:**
- Create: `REQUIREMENTS.md`

- [ ] **Step 1: Write REQUIREMENTS.md**

```markdown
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
```

- [ ] **Step 2: Commit**

```bash
git add REQUIREMENTS.md
git commit -m "docs: add Bank OCR requirements sheet"
```

---

### Task 2: Facilitator Guide

**Files:**
- Create: `FACILITATOR.md`

- [ ] **Step 1: Write FACILITATOR.md**

```markdown
# Bank OCR — Facilitator Guide

**Event:** C3 Developer Meetup — April 15, 2026
**Format:** 2-hour session, senior/junior pairs, TDD focus

---

## Intro Talking Points

Open with 5–10 minutes of context before handing out the requirements.

**MICR (Magnetic Ink Character Recognition)**
- Invented in the 1950s and still used on the bottom of paper checks today
- The E-13B font uses angular, distinctive digits specifically designed to be read by magnetic
  sensors — not human eyes
- Machines detect the magnetic properties of the ink, not the visual shape — reliable even on
  crumpled or damaged paper
- Allowed banks to process millions of checks daily; before MICR, sorting and routing were
  entirely manual

**OCR (Optical Character Recognition)**
- Reads characters by visual shape — what your phone camera does when you photograph a check for
  mobile deposit
- Can read any text without special ink, but can be confused by smudged, rotated, or ambiguous
  glyphs
- Every scanned document, photographed form, or phone-deposited check relies on OCR

**The connection to this kata**
- This kata is the OCR problem in miniature: given a visual encoding, decode the number
- Even participants who have never written a check have used OCR every time they scan a document
  or photograph something with text
- The interesting engineering challenge: map a visual pattern to a meaning, and decide what to
  do when the pattern is ambiguous

---

## Session Timeline

| Time | Activity |
|------|----------|
| 0:00 | Welcome; MICR/OCR history lesson (facilitator-led) |
| 0:10 | Introduce the kata; walk through the digit map and input format in REQUIREMENTS.md |
| 0:15 | Pairs pick language, open templates, confirm tests run (all skipped = green) |
| 0:20 | Pairing begins — Stage 1 |
| 0:50 | Check-in: how far has each pair gotten? Brief share from 2–3 pairs |
| 0:55 | Resume pairing |
| 1:45 | Wrap-up: each pair shares one thing they learned or struggled with |
| 2:00 | Done |

**Completion benchmarks** (for your expectations, not the group's):
- **Stages 1–2:** Baseline success — most pairs should reach this
- **Stage 3:** Strong result — pairs who designed clean parsing will get here
- **Stages 4–5:** Excellent — offer these pairs an extension: add the actual list of alternative
  account numbers to the AMB suffix (the full kata format is `"XXXXXXXXX AMB ['alt1', 'alt2']"`)

---

## Pairing Format

This session uses a simplified **Strong-Style Pairing** (concept by Llewellyn Falco):

- **Senior = Navigator:** explains what to do and why; reasons aloud; does not touch the keyboard
- **Junior = Driver:** writes the code exactly as directed by the navigator

This is intentionally reversed from "senior takes the keyboard." It forces seniors to articulate
their thinking clearly and gives juniors hands-on muscle memory with a real-time guide.

**Suggest role swaps** after each completed stage, or at the 0:50 check-in at minimum.

**Same-level pairs** (two seniors or two juniors): encourage alternating driver/navigator
regardless — one person dominating the keyboard defeats the purpose.

**If a navigator is just dictating syntax:** redirect them — "Can you explain *why* you'd
approach it that way? What problem does this solve?" The value of navigation is the reasoning,
not the keystrokes.

---

## Per-Stage Coaching Notes

### Stage 1 — Parse a single digit

**Common struggle:** How to represent the 10 digit patterns. Some pairs reach for `if/else`
chains; others over-engineer a character-by-character parser.

**TDD nudge:** "What's the simplest test you could write that proves `parseDigit` works for just
the digit `0`? Write that test, watch it fail, then make it pass."

**Hint (phrased as a question):** "If you had a lookup table where each key is a 3-row pattern
and each value is the digit character, how would you build and query it?"

**Watch for:** Pairs building character-by-character parsers instead of a lookup table. A
dictionary/map approach is simpler and pays off dramatically in Stage 5 when you need to generate
and look up variations.

---

### Stage 2 — Parse a full account number

**Common struggle:** Slicing input into 3×3 digit blocks. Many pairs try to process row by row
instead of extracting per-digit column slices across all three rows.

**TDD nudge:** "What would a test look like for the all-zeros account number? Write it first —
don't write `parseAccountNumber` until that test exists and fails."

**Hint:** "Each digit is 3 columns wide. How would you extract columns 0–2 for all 3 rows, then
columns 3–5, then 6–8... and pass each set of 3 strings to `parseDigit`?"

**Watch for:** Pairs iterating column by column. Redirect toward chunks: one `parseDigit` call
per digit, looping `i` from 0 to 8, slicing each row at `i*3` to `i*3+3`.

---

### Stage 3 — Checksum validation

**Common struggle:** Getting the direction right. d1 is the *rightmost* digit. Many pairs apply
weights left-to-right and get `"invalid"` for `"123456789"`.

**TDD nudge:** "Can you write a test that would fail if the weights are applied in the wrong
order? What would that test check?"

**Hint:** "Try reversing the string before applying weights — does using a simple 0-based index
become more natural after the reversal?"

**Watch for:** Pairs trying to validate by pattern-matching digit values instead of doing
arithmetic. Guide them back to the formula.

---

### Stage 4 — Illegible digits

**Common struggle:** Deciding where `"?"` is handled. Some pairs add special cases throughout
the pipeline; others aren't sure whether `parseDigit` or the caller should own it.

**TDD nudge:** "What should `parseDigit` return when it sees a glyph it doesn't recognize? Write
that test first."

**Hint:** "If `parseDigit` returns `"?"` for any unrecognized glyph, the account number logic
can simply check whether the result string contains `"?"` — without knowing anything about OCR."

**Watch for:** Pairs coupling illegibility to specific positions. Let `parseDigit` handle it
uniformly — the rest of the pipeline just checks for `"?"` in the output string.

---

### Stage 5 — Ambiguous digits

**Common struggle:** Generating all single-segment variations for a glyph. The 3×3 grid has 9
cells; some pairs aren't sure how to enumerate them systematically or what "one segment" means.

**TDD nudge:** "Before writing the recovery logic, write a test for a known-recoverable digit.
What input would give exactly one valid correction?"

**Hint:** "For each of the 9 cells: if it's a space, try replacing it with `_` or `|` (one at a
time); if it's `_` or `|`, try replacing it with a space. Pass each 3×3 variation to your
existing `parseDigit` lookup. Count valid matches."

**Watch for:**
- Pairs hardcoding which cells can hold `_` vs `|` — brute-force across all positions and both
  substitutions is correct and simple for 9 cells
- Pairs jumping to Stage 5 before Stage 4 is solid — `"?"` from Stage 4 is the foundation

---

## Common Wrong Turns

1. **Character-by-character parsing instead of 3×3 blocks** — steer toward chunking early;
   `parseDigit` is the natural abstraction boundary
2. **`if/else` chains for digit patterns** — a lookup table is simpler and essential for
   Stage 5 variations
3. **Checksum validation by pattern-matching instead of arithmetic** — guide back to the formula
4. **Jumping to Stage 5 before Stage 4 is solid** — `"?"` from Stage 4 is the foundation for
   Stage 5 ambiguity detection
5. **Forgetting the blank 4th line in test input** — comes up when constructing blocks manually;
   the spec requires it
```

- [ ] **Step 2: Commit**

```bash
git add FACILITATOR.md
git commit -m "docs: add Bank OCR facilitator guide"
```

---

### Task 3: JavaScript Starter Code

**Files:**
- Create: `Templates/JavaScript/src/BankOcr.js`
- Create: `Templates/JavaScript/src/BankOcr.spec.js`

- [ ] **Step 1: Write `Templates/JavaScript/src/BankOcr.js`**

```javascript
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
```

- [ ] **Step 2: Write `Templates/JavaScript/src/BankOcr.spec.js`**

```javascript
const BankOcr = require('./BankOcr');

let bankOcr;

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
```

- [ ] **Step 3: Run tests and verify all skipped (green)**

```bash
cd Templates/JavaScript && npm test -- --testPathPattern=BankOcr
```

Expected output: `7 skipped, 7 total` with 0 failures.

- [ ] **Step 4: Commit**

```bash
git add Templates/JavaScript/src/BankOcr.js Templates/JavaScript/src/BankOcr.spec.js
git commit -m "feat: add JavaScript BankOcr starter code"
```

---

### Task 4: TypeScript Starter Code

**Files:**
- Create: `Templates/TypeScript/src/BankOcr.ts`
- Create: `Templates/TypeScript/src/BankOcr.spec.ts`

- [ ] **Step 1: Write `Templates/TypeScript/src/BankOcr.ts`**

```typescript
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
```

- [ ] **Step 2: Write `Templates/TypeScript/src/BankOcr.spec.ts`**

```typescript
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
```

- [ ] **Step 3: Run tests and verify all skipped (green)**

```bash
cd Templates/TypeScript && npm test -- --testPathPattern=BankOcr
```

Expected output: `7 skipped, 7 total` with 0 failures.

- [ ] **Step 4: Commit**

```bash
git add Templates/TypeScript/src/BankOcr.ts Templates/TypeScript/src/BankOcr.spec.ts
git commit -m "feat: add TypeScript BankOcr starter code"
```

---

### Task 5: Python Starter Code

**Files:**
- Create: `Templates/Python/app/bank_ocr.py`
- Create: `Templates/Python/tests/test_bank_ocr.py`

- [ ] **Step 1: Write `Templates/Python/app/bank_ocr.py`**

```python
class BankOcr:
    def parse_digit(self, block):
        """
        block: list of 3 strings, each 3 characters wide
        Returns: "0"-"9" for a recognized glyph, "?" for unrecognized
        """
        raise NotImplementedError

    def parse_account_number(self, lines):
        """
        lines: list of 4 strings (3 digit rows + 1 blank); each digit row is 27 chars wide
        Returns: 9-character string
        """
        raise NotImplementedError

    def validate_checksum(self, account_number):
        """
        account_number: 9-character string
        Returns: "valid" or "invalid"
        Formula: (1*d1 + 2*d2 + ... + 9*d9) % 11 == 0, where d1 is the rightmost digit
        """
        raise NotImplementedError

    def parse_account_number_with_status(self, lines):
        """
        lines: list of 4 strings (3 digit rows + 1 blank)
        Returns: account number string, optionally suffixed with " ERR", " ILL", or " AMB"
        Suffix priority: ILL > AMB > ERR
        """
        raise NotImplementedError
```

- [ ] **Step 2: Write `Templates/Python/tests/test_bank_ocr.py`**

```python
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
```

- [ ] **Step 3: Run tests and verify all skipped (green)**

```bash
cd Templates/Python && python -m pytest tests/test_bank_ocr.py -v
```

Expected output: `7 skipped` with 0 failures/errors.

- [ ] **Step 4: Commit**

```bash
git add Templates/Python/app/bank_ocr.py Templates/Python/tests/test_bank_ocr.py
git commit -m "feat: add Python BankOcr starter code"
```

---

### Task 6: Java Starter Code

**Files:**
- Create: `Templates/Java/src/main/java/BankOcr.java`
- Create: `Templates/Java/src/test/java/BankOcrTest.java`

- [ ] **Step 1: Write `Templates/Java/src/main/java/BankOcr.java`**

```java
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
```

- [ ] **Step 2: Write `Templates/Java/src/test/java/BankOcrTest.java`**

```java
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

    // ── Stage 1: Parse a single digit ─────────────────────────────────────────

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

    // ── Stage 2: Parse a full account number ──────────────────────────────────

    @Test
    @Disabled("Stage 2: start when all Stage 1 tests pass")
    public void parseAccountNumberReturnsAllZeros() {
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
    public void parseAccountNumberReturns123456789() {
        String[] lines = {
            "    _  _     _  _  _  _  _ ",
            "  | _| _||_||_ |_   ||_||_|",
            "  ||_  _|  | _||_|  ||_| _|",
            ""
        };
        assertEquals("123456789", bankOcr.parseAccountNumber(lines));
    }

    // ── Stage 3: Checksum validation ──────────────────────────────────────────

    @Test
    @Disabled("Stage 3: start when all Stage 2 tests pass")
    public void validateChecksumValidFor123456789() {
        assertEquals("valid", bankOcr.validateChecksum("123456789"));
    }

    @Test
    @Disabled("Stage 3")
    public void validateChecksumInvalidFor000000001() {
        assertEquals("invalid", bankOcr.validateChecksum("000000001"));
    }

    // ── Stage 4: Illegible digits ──────────────────────────────────────────────

    @Test
    @Disabled("Stage 4: start when all Stage 3 tests pass")
    public void parseAccountNumberWithStatusReturnsIllForUnrecognizedDigit() {
        // Last digit glyph: {" _ ", "|  ", "|_|"} — middle-row right pipe removed
        String[] lines = {
            " _  _  _  _  _  _  _  _  _ ",
            "| || || || || || || || ||  ",
            "|_||_||_||_||_||_||_||_||_|",
            ""
        };
        assertEquals("00000000? ILL", bankOcr.parseAccountNumberWithStatus(lines));
    }

    // ── Stage 5: Ambiguous digits ──────────────────────────────────────────────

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
    public void parseAccountNumberWithStatusReturnsAmbForMultipleCorrections() {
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
```

- [ ] **Step 3: Run tests and verify all skipped (green)**

```bash
cd Templates/Java && ./gradlew test
```

Expected output: Build `SUCCESS`, all 7 tests skipped/disabled with 0 failures.

- [ ] **Step 4: Commit**

```bash
git add Templates/Java/src/main/java/BankOcr.java Templates/Java/src/test/java/BankOcrTest.java
git commit -m "feat: add Java BankOcr starter code"
```

---

### Task 7: Kotlin Starter Code

**Files:**
- Create: `Templates/Kotlin/src/main/kotlin/BankOcr.kt`
- Create: `Templates/Kotlin/src/test/kotlin/BankOcrTest.kt`

- [ ] **Step 1: Write `Templates/Kotlin/src/main/kotlin/BankOcr.kt`**

```kotlin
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
```

- [ ] **Step 2: Write `Templates/Kotlin/src/test/kotlin/BankOcrTest.kt`**

```kotlin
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
```

- [ ] **Step 3: Run tests and verify all skipped (green)**

```bash
cd Templates/Kotlin && ./gradlew test
```

Expected output: Build `SUCCESS`, all 7 tests skipped/disabled with 0 failures.

- [ ] **Step 4: Commit**

```bash
git add Templates/Kotlin/src/main/kotlin/BankOcr.kt Templates/Kotlin/src/test/kotlin/BankOcrTest.kt
git commit -m "feat: add Kotlin BankOcr starter code"
```

---

### Task 8: C# Starter Code

**Files:**
- Create: `Templates/C#/SolutionTemplate/Project/BankOcr.cs`
- Create: `Templates/C#/SolutionTemplate/Project.Test/BankOcrTests.cs`

- [ ] **Step 1: Write `Templates/C#/SolutionTemplate/Project/BankOcr.cs`**

```csharp
using System;

namespace Project
{
    public class BankOcr
    {
        /// <summary>Parses a single 3×3 glyph.</summary>
        /// <param name="block">3-element array of strings (one per row)</param>
        /// <returns>"0"–"9" for a recognized glyph, "?" for unrecognized</returns>
        public string ParseDigit(string[] block)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Parses a full 9-digit account number from a 4-line block.
        /// </summary>
        /// <param name="lines">4-element array (3 digit rows + 1 blank); each digit row is 27 chars wide</param>
        /// <returns>9-character string</returns>
        public string ParseAccountNumber(string[] lines)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Validates the checksum of a 9-digit account number.
        /// Formula: (1*d1 + 2*d2 + ... + 9*d9) % 11 == 0, where d1 is the rightmost digit.
        /// </summary>
        /// <param name="accountNumber">9-character string</param>
        /// <returns>"valid" or "invalid"</returns>
        public string ValidateChecksum(string accountNumber)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Parses an account number and returns it with an optional status suffix.
        /// Suffix priority: ILL > AMB > ERR
        /// </summary>
        /// <param name="lines">4-element array (3 digit rows + 1 blank)</param>
        /// <returns>Account number string, optionally suffixed with " ERR", " ILL", or " AMB"</returns>
        public string ParseAccountNumberWithStatus(string[] lines)
        {
            throw new NotImplementedException();
        }
    }
}
```

- [ ] **Step 2: Write `Templates/C#/SolutionTemplate/Project.Test/BankOcrTests.cs`**

```csharp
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
        [Ignore("Stage 1: start here — un-skip, watch it fail, then implement")]
        public void ParseDigitReturns0ForZeroGlyph()
        {
            Assert.That(_bankOcr.ParseDigit(new[] { " _ ", "| |", "|_|" }), Is.EqualTo("0"));
        }

        [Test]
        [Ignore("Stage 1")]
        public void ParseDigitReturns1ForOneGlyph()
        {
            Assert.That(_bankOcr.ParseDigit(new[] { "   ", "  |", "  |" }), Is.EqualTo("1"));
        }

        [Test]
        [Ignore("Stage 1")]
        public void ParseDigitReturns8ForEightGlyph()
        {
            Assert.That(_bankOcr.ParseDigit(new[] { " _ ", "|_|", "|_|" }), Is.EqualTo("8"));
        }

        // ── Stage 2: Parse a full account number ──────────────────────────────

        [Test]
        [Ignore("Stage 2: start when all Stage 1 tests pass")]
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
        [Ignore("Stage 2")]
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
        [Ignore("Stage 3: start when all Stage 2 tests pass")]
        public void ValidateChecksumValidFor123456789()
        {
            Assert.That(_bankOcr.ValidateChecksum("123456789"), Is.EqualTo("valid"));
        }

        [Test]
        [Ignore("Stage 3")]
        public void ValidateChecksumInvalidFor000000001()
        {
            Assert.That(_bankOcr.ValidateChecksum("000000001"), Is.EqualTo("invalid"));
        }

        // ── Stage 4: Illegible digits ──────────────────────────────────────────

        [Test]
        [Ignore("Stage 4: start when all Stage 3 tests pass")]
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
            Assert.That(_bankOcr.ParseAccountNumberWithStatus(lines), Is.EqualTo("00000000? ILL"));
        }

        // ── Stage 5: Ambiguous digits ──────────────────────────────────────────

        [Test]
        [Ignore("Stage 5: start when all Stage 4 tests pass")]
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
        [Ignore("Stage 5")]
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
```

- [ ] **Step 3: Run tests and verify all skipped (green)**

```bash
cd "Templates/C#/SolutionTemplate" && dotnet test
```

Expected output: Build succeeded, all 7 tests ignored/skipped with 0 failures.

- [ ] **Step 4: Commit**

```bash
git add "Templates/C#/SolutionTemplate/Project/BankOcr.cs" \
        "Templates/C#/SolutionTemplate/Project.Test/BankOcrTests.cs"
git commit -m "feat: add C# BankOcr starter code"
```
