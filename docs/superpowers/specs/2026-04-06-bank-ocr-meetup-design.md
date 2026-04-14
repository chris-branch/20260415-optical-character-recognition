---
name: Bank OCR Meetup Design
description: Design spec for the April 15, 2026 C3 developer meetup — Bank OCR kata deliverables
type: project
date: 2026-04-06
---

# Bank OCR Meetup — Design Spec

**Event:** C3 Developer Meetup — April 15, 2026
**Format:** 2-hour session, senior/junior pairs, TDD focus, no AI tools

---

## Overview

Three deliverables will be produced for this meetup:

1. **Requirements Sheet** — participant-facing problem statement with staged I/O examples
2. **Starter Code** — scaffolded templates in C#, Java, JavaScript, Kotlin, Python, TypeScript
3. **Facilitator Guide** — session timeline, pairing tips, per-stage coaching notes

---

## Approach: Requirements-as-Test-Cases

The requirements sheet contains concrete Given/Expected I/O examples for each stage. The starter tests are a direct code translation of those examples. The facilitator guide references the same examples. All three artifacts tell the same story.

This approach reinforces the TDD skill explicitly: participants can see the connection between a written requirement and a test case.

---

## Requirements Sheet Design

### Structure

1. **Background** — 1–2 paragraphs on MICR vs OCR: magnetic ink character recognition (used on physical checks) vs optical scanning. Real-world context for why this problem exists, especially for attendees who may not have grown up writing checks.

2. **The Problem** — 2–3 sentences framing the task: write a parser for a bank scanner that reads account numbers encoded as ASCII art digits.

3. **The Input Format** — The canonical digit map for 0–9, explanation of the 3×3 grid, and a complete 4-line account number example with expected output.

4. **The Stages** — Five stages, each with:
   - Plain-English description
   - Given/Expected I/O block (becomes the starter tests verbatim)
   - Callout: `> Only start this stage when all previous tests pass`

5. **A Note on TDD** — One short paragraph: write the test first, watch it fail, make it pass.

### Digit Reference Map

Each digit is 3 columns wide × 3 rows tall. An account number entry is 4 lines: 3 digit rows + 1 blank delimiter line. Each of the 3 digit rows is exactly 27 characters wide (9 digits × 3 columns). **Trailing spaces are significant** — markdown renderers strip them from the code blocks below, so parsers must right-pad all input rows to 27 characters before slicing into 3-column blocks. The reference map rows are likewise 30 characters (10 digits × 3 columns).

```
 _     _  _     _  _  _  _  _
| |  | _| _||_||_ |_   ||_||_|
|_|  ||_  _|  | _||_|  ||_| _|
 0   1  2  3  4  5  6  7  8  9
```

### Stage I/O Examples

**Stage 1 — Parse a single digit**
```
Given:  [" _ ", "| |", "|_|"]  →  Expected: "0"
Given:  ["   ", "  |", "  |"]  →  Expected: "1"
Given:  [" _ ", "|_|", "|_|"]  →  Expected: "8"
```

If the 3×3 block does not match any known digit, `parseDigit` returns `"?"`.

**Stage 2 — Parse a full account number**

000000000:
```
 _  _  _  _  _  _  _  _  _
| || || || || || || || || |
|_||_||_||_||_||_||_||_||_|

```
Expected: `"000000000"`

123456789:
```
    _  _     _  _  _  _  _
  | _| _||_||_ |_   ||_||_|
  ||_  _|  | _||_|  ||_| _|

```
Expected: `"123456789"`

**Stage 3 — Checksum validation**

Formula: `(d1 + 2*d2 + 3*d3 + ... + 9*d9) % 11 == 0`
where d1 is the rightmost digit, d9 is the leftmost.
```
Given: "123456789"  →  Expected: "valid"    (checksum = 165, 165 % 11 = 0)
Given: "000000001"  →  Expected: "invalid"  (checksum = 1)
```

**Stage 4 — Illegible digits**

An account number block where one digit's glyph doesn't match any of the 10 known patterns. The unrecognized position becomes `"?"` and the result is suffixed with `" ILL"`.

000000000 with the last digit's middle-right pipe removed (making the last digit unrecognizable). The last digit's row 2 becomes `|  ` (pipe + 2 spaces) instead of `| |`. As with all blocks above, right-pad each row to 27 characters when using as a test fixture.
```
 _  _  _  _  _  _  _  _  _
| || || || || || || || ||
|_||_||_||_||_||_||_||_||_|

```
Expected: `"00000000? ILL"`

**Stage 5 — Ambiguous digits**

When a digit is illegible, the code should try adding or removing one segment (pipe or underscore) at each position in the 3×3 grid. If exactly one valid digit results, substitute it. If multiple valid digits result, append `" AMB"`.

Note: this kata uses a simplified AMB format (just the suffix, no list of alternatives).

```
Given: a block where one digit is illegible but has exactly one valid single-segment correction
→  Expected: the fully recovered account number (no suffix)

Given: a block where one digit is illegible and multiple single-segment corrections are valid
→  Expected: the account number with the illegible position as "?" and " AMB" appended
```

---

## Starter Code Design

### Files per language template

| File | Purpose |
|------|---------|
| `BankOcr` source file | Stub class/module with empty method implementations |
| Test file | Stage 1 tests written out; Stages 2–5 as skipped/pending stubs |

### Method signatures (language-agnostic)

| Method | Input | Output | Notes |
|--------|-------|--------|-------|
| `parseDigit(block)` | 3-element string array (the 3 rows) | Single character string (`"0"`–`"9"`, or `"?"` for unrecognized) | Used internally by later methods |
| `parseAccountNumber(lines)` | 4-element string array | 9-character string (digits and/or `"?"`) | Stages 1–2 |
| `validateChecksum(accountNumber)` | 9-character string | `"valid"` or `"invalid"` | Stage 3 |
| `parseAccountNumberWithStatus(lines)` | 4-element string array | Account number string, optionally suffixed with ` ERR`, ` ILL`, or ` AMB` | Stages 4–5; supersedes `parseAccountNumber` |

`parseAccountNumberWithStatus` is the final, complete method. It internally calls `parseDigit` (Stage 1), applies `validateChecksum` (Stage 3), and handles illegible/ambiguous cases (Stages 4–5). The suffix priority is: `ILL` > `AMB` > `ERR` (a number with illegible digits is ILL regardless of checksum; a number that is ambiguous is AMB; a fully legible number with a bad checksum is ERR).

### Stage 1 tests (written, green-ready after implementation)
Three tests using the Stage 1 I/O examples above, with descriptive names:
- `parseDigit returns "0" for zero glyph`
- `parseDigit returns "1" for one glyph`
- `parseDigit returns "8" for eight glyph`

### Stages 2–5 test stubs
Skeleton tests with descriptive names and expected I/O filled in from the requirements sheet, marked as skipped/pending. Test suite starts green.

---

## Facilitator Guide Design

### Structure

1. **Intro Talking Points** — MICR vs OCR background notes to support the opening history lesson:
   - MICR (Magnetic Ink Character Recognition): the E-13B font printed on the bottom of checks using magnetic ink; machine-readable by specialized readers; used by banks since the 1950s
   - OCR (Optical Character Recognition): reads characters by their visual shape, not magnetic properties; what scanners and phones do today
   - The connection: this kata simulates the OCR problem — given a visual encoding of a digit, what number does it represent?
   - Why it matters: even if juniors have never written a check, every time they scan a document or use a phone to deposit a check, OCR is at work

2. **Session Timeline**

| Time | Activity |
|------|----------|
| 0:00 | Welcome; MICR/OCR history lesson (facilitator-led) |
| 0:10 | Introduce the kata; walk through the digit map and input format |
| 0:15 | Pairs pick language, open templates, confirm tests run |
| 0:20 | Pairing begins — Stage 1 |
| 0:50 | Check-in: how far has each pair gotten? Brief group share |
| 0:55 | Resume pairing |
| 1:45 | Wrap-up: each pair shares one thing they learned or struggled with |
| 2:00 | Done |

   **Completion benchmarks** (set expectations for yourself, not the group):
   - Stages 1–2: baseline success for the session — most pairs will reach this
   - Stage 3: strong result — pairs that approached parsing cleanly will get here
   - Stages 4–5: excellent — give these pairs the AMB list-of-alternatives extension if they want more

3. **Pairing Tips**

   This session uses a simplified version of Strong-Style pairing (original concept by Llewellyn Falco): the senior acts as Navigator (explains what to do and why), the junior acts as Driver (writes the code). This is intentionally reversed from "senior takes the keyboard" — it forces seniors to articulate their thinking clearly and gives juniors hands-on muscle memory.

   Suggest swapping roles after each stage completes, or at the 50-minute check-in. For pairs where both are seniors or both are juniors, encourage them to still switch driver/navigator roles regularly rather than one person dominating the keyboard.

4. **Per-Stage Coaching Notes**

   **Stage 1 — Parse a single digit**
   - *Common struggle:* How to represent the digit map (hardcoded strings? a 2D array? a dictionary?)
   - *TDD nudge:* "What's the simplest test you could write that would prove `parseDigit` works for the digit `0`?"
   - *Hint (phrased as a question):* "If you had a lookup table of all 10 digit patterns, what would you use as the key?"

   **Stage 2 — Parse a full account number**
   - *Common struggle:* Slicing the input into 3×3 blocks — many pairs try to read row by row instead of column-block by column-block
   - *TDD nudge:* "What would a test look like for the all-zeros account number?"
   - *Hint:* "If each digit is 3 columns wide, how would you extract columns 0–2, then 3–5, then 6–8... for each of the 3 rows?"

   **Stage 3 — Checksum validation**
   - *Common struggle:* Getting the index direction right (d1 = rightmost, d9 = leftmost)
   - *TDD nudge:* "Can you write a test for `123456789` that would fail if the weights are applied in the wrong direction?"
   - *Hint:* "Try reversing the string before applying weights — does that make the indexing more natural?"

   **Stage 4 — Illegible digits**
   - *Common struggle:* Deciding where to handle `"?"` — in `parseDigit` or somewhere above it
   - *TDD nudge:* "What should `parseDigit` return for a glyph it doesn't recognize? Write that test first."
   - *Hint:* "If `parseDigit` returns `"?"` for unknowns, the account number logic can check for `"?"` in the result string without knowing anything about OCR."

   **Stage 5 — Ambiguous digits**
   - *Common struggle:* Iterating over all 9 positions in a 3×3 grid and generating variations
   - *TDD nudge:* "Can you write a test for a known-recoverable digit before writing the recovery logic?"
   - *Hint:* "A 3×3 grid has 9 cells. For each cell, try toggling it (add a segment if empty, remove if present). How many variations does that produce per digit?"

5. **Common Wrong Turns**
   - Parsing character-by-character instead of in 3×3 blocks — steer them toward chunking early
   - Hardcoding digit strings in `if/else` chains instead of a lookup map — point out this will hurt them in Stage 5
   - Skipping the checksum formula and trying to validate by digit pattern
   - Jumping to Stage 5 before Stage 4 is solid — `"?"` handling is the foundation for ambiguity
   - Forgetting the blank 4th line delimiter when constructing test input strings

---

## File Locations

| Artifact | Path |
|----------|------|
| Requirements sheet | `REQUIREMENTS.md` (repo root) |
| Facilitator guide | `FACILITATOR.md` (repo root) |
| Starter code | `Templates/<Language>/` (each existing template directory) |
| This spec | `docs/superpowers/specs/2026-04-06-bank-ocr-meetup-design.md` |
