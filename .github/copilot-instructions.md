# Copilot Instructions

## Project Guidelines
- When adding console colors, choose background-aware, high-contrast palettes so text remains readable on both dark and light terminal backgrounds; use the same distinct color for each logical item's start and end messages. Prefer simple inline `Console.ForegroundColor`/`Console.BackgroundColor` assignments and `Console.ResetColor()` immediately around existing `Console.WriteLine` calls; do not introduce a shared helper or background-detection abstraction unless requested.