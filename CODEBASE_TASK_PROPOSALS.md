# Codebase Issue Triage and Proposed Tasks

## 1) Typo fix task
**Task:** Fix wording and brand formatting typos in accessibility descriptions on the main page.

- **Issue found:** `SemanticProperties.Description` currently contains awkward/incorrect text: `"Welcome to dot net Multi platform App U I"` and `"Cute dot net bot waving hi to you!"`.
- **Why it matters:** These strings are read by screen readers; typos and broken brand names reduce clarity and accessibility quality.
- **Proposed change:** Update to `"Welcome to .NET Multi-platform App UI"` and `"Cute .NET bot waving hi to you!"`.
- **Acceptance criteria:** Both descriptions are grammatically correct and use `.NET`/`Multi-platform` consistently.

## 2) Bug fix task
**Task:** Make `App.MauiVersion` robust when the informational version string does not include a `+` metadata separator.

- **Issue found:** `version[..version.IndexOf('+')]` will throw when `IndexOf('+') == -1`.
- **Why it matters:** This can crash version rendering in builds/contexts where assembly informational version omits commit metadata.
- **Proposed change:** Guard index lookup and fall back to full version string when `+` is absent.
- **Acceptance criteria:** `MauiVersion` returns a valid string both with and without `+` in `AssemblyInformationalVersion`.

## 3) Documentation discrepancy task
**Task:** Align README documentation with the current application behavior.

- **Issue found:** Repository is named `MiCalculadora`, but README currently only has the title and does not describe that the current UI is still the default MAUI counter-style sample.
- **Why it matters:** New contributors cannot tell whether missing calculator functionality is expected or a regression.
- **Proposed change:** Add a short README section that documents current status, how to run, and planned calculator scope.
- **Acceptance criteria:** README explains what the app currently does and what is planned, reducing onboarding ambiguity.

## 4) Test improvement task
**Task:** Add ViewModel unit tests for counter increment behavior.

- **Issue found:** There are no tests validating `MainViewModel.Increment()` behavior.
- **Why it matters:** Basic behavior (count increment, bound text update, and screen-reader announcement) can regress silently.
- **Proposed change:** Create tests that verify:
  1. `CountText` starts at `"Current count: 0"`.
  2. `IncrementCommand` updates `CountText` to `"Current count: 1"`, then `"Current count: 2"`.
  3. `ISemanticScreenReader.Announce` is called with the updated value.
- **Acceptance criteria:** Test suite fails on regression and passes when behavior matches expected outputs.
