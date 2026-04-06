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

```
 _     _  _     _  _   _  _  _
| |  | _| _||_||_ |_    ||_||_|
|_|  ||_  _|  | _||_|   ||_| _|
 0   1  2  3  4  5  6   7  8  9
```

Each digit is 3 columns wide × 3 rows tall. An account number entry is 4 lines: 3 digit rows + 1 blank delimiter line.

### Stage I/O Examples

**Stage 1 — Parse a single digit**
```
Given:  [" _ ", "| |", "|_|"]  →  Expected: "0"
Given:  ["   ", "  |", "  |"]  →  Expected: "1"
Given:  [" _ ", "|_|", "|_|"]  →  Expected: "8"
```

**Stage 2 — Parse a full account number**
```
Given: 4-line block for 000000000  →  Expected: "000000000"
Given: 4-line block for 123456789  →  Expected: "123456789"
```

**Stage 3 — Checksum validation**

Formula: `(d1 + 2*d2 + 3*d3 + ... + 9*d9) % 11 == 0`
where d1 is the rightmost digit, d9 is the leftmost.
```
Given: "123456789"  →  Expected: "valid"    (checksum = 165, 165 % 11 = 0)
Given: "000000001"  →  Expected: "invalid"  (checksum = 1)
```

**Stage 4 — Illegible digits**
```
Given: a 4-line block where the first digit is corrupted (unrecognizable)
→  Expected: "?23456789 ILL"
```

**Stage 5 — Ambiguous digits**
```
Given: a 4-line block where one digit is missing one segment but uniquely recoverable
→  Expected: the recovered account number

Given: a 4-line block where one digit is missing one segment but matches multiple valid digits
→  Expected: the account number with " AMB" appended
```

---

## Starter Code Design

### Files per language template

| File | Purpose |
|------|---------|
| `BankOcr` source file | Stub class/module with empty method implementations |
| Test file | Stage 1 tests written out; Stages 2–5 as skipped/pending stubs |

### Method signatures (language-agnostic)

| Method | Input | Output |
|--------|-------|--------|
| `parseDigit(block)` | 3-element string array (the 3 rows) | Single character string (`"0"`–`"9"`) |
| `parseAccountNumber(lines)` | 4-element string array | 9-character string |
| `validateChecksum(accountNumber)` | 9-character string | `"valid"` or `"invalid"` |
| `parseAccountNumberWithStatus(lines)` | 4-element string array | Account number string, optionally suffixed with ` ILL` or ` AMB` |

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

1. **Intro Talking Points** — MICR vs OCR background notes to support the opening history lesson. Covers: what MICR is, why banks use it, how OCR differs, and the connection to this kata.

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

3. **Pairing Tips** — Strong-Style pairing explanation (senior navigates, junior drives), when to suggest swapping roles, how to handle pairs where both are seniors or both are juniors.

4. **Per-Stage Coaching Notes** — For each stage:
   - What pairs typically struggle with
   - A TDD nudge if they're coding without tests
   - A hint phrased as a question (not an answer) for pairs that are truly stuck

5. **Common Wrong Turns** — Pitfalls to watch for across the whole session:
   - Parsing character-by-character instead of 3×3 blocks
   - Hardcoding digit strings instead of a lookup map/dictionary
   - Skipping the checksum formula and trying to validate by pattern
   - Jumping to Stage 5 before Stage 4 is solid

---

## File Locations

| Artifact | Path |
|----------|------|
| Requirements sheet | `REQUIREMENTS.md` (repo root) |
| Facilitator guide | `FACILITATOR.md` (repo root) |
| Starter code | `Templates/<Language>/` (each existing template directory) |
| This spec | `docs/superpowers/specs/2026-04-06-bank-ocr-meetup-design.md` |