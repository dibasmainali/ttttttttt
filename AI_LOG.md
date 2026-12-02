# AI Log Index

This repository keeps AI evidence in two brief-required files:

| File | Contents |
|---|---|
| [`AI_programming_log.md`](AI_programming_log.md) | Developer-style Lead AI task briefs, Implementation AI responses, review findings, corrections, build/test evidence. |
| [`AI_domainExpert_log.md`](AI_domainExpert_log.md) | Astronomy/domain research used by the star-chart features: HYG units, naming conventions, constellations, magnitude, data quality, and licence. |

## Roles

The AI log uses two roles only:

1. **Lead AI** — writes task briefs, reviews implementation, verifies builds/tests, and records evidence.
2. **Implementation AI** — implements assigned coding tasks and reports files, decisions, tests, and limitations.

There are no additional roles in these logs. The programming log records the
actual Lead AI ↔ Implementation AI interaction.

## Reading order

1. Start with `AI_programming_log.md` for the feature implementation history.
2. Use `AI_domainExpert_log.md` for the astronomy reasoning behind the data and
   naming decisions.
3. Inspect the source files linked from each programming-log entry for the full
   code.
