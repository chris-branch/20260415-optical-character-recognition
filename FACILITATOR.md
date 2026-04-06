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
