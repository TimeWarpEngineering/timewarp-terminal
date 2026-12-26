# Work: repository review of timewarp-terminal

## Notes

- Review state: `repo-review/state.md`
- Candidate tasks (proposal, nothing filed): `repo-review/recommendations.md`
- Ballot for the seven escalated findings: `rfc/rfc.md` (open, no votes)

## Session

- 2026-12-23 inventory: claude-opus-5-6 / b405aa51-1b9e-46f5-bc22-a8f788840396
- 2026-12-23 boundary core-io: claude-opus-5-6 / 44154489-060e-4b85-80d4-76b018d10269
- 2026-12-23 boundary widgets: claude-opus-5-6 / 18e6805e-680c-44f4-b131-a4dd94dc65e2
- 2026-12-23 boundary ansi-text: claude-opus-5-6 / 9953b6f1-232c-46b1-9b31-7d0378c96055
- 2026-12-23 boundary layout: claude-opus-5-6 / fd6ddd64-3b83-4184-b429-2bcc5db25aa3
- 2026-12-23 boundary delivery: claude-opus-5-6 / d0189f54-80d9-4683-933f-d231ec3c5ff9
- 2026-12-23 boundary docs-samples: claude-opus-5-6 / 86a37725-2907-4181-b63e-f79206231898
- 2026-12-23 synthesis: claude-opus-5-6 / a9bc6371-75b1-441c-8697-20a6045d4093
- 2026-12-23 challenge round 1: grok-4.7 / 01a2a2ea-7064-7901-aefe-de079b85e428
- 2026-12-23 challenge round 2: grok-4.7 / 01a2a2f3-5599-7d60-8f0a-bc987a86a1ba
- 2026-12-23 disposition: claude-opus-5-6 / 987689cf-1b0d-421e-9cd1-d842f5bbbc0e
- 2026-12-23 recommendations: claude-opus-5-6 / 53e41de4-447a-418f-b9e7-5c856de65e0d

## Owner questions

### Owner question

Decision 1: Does Flexbox stay in Core? (RR-widgets-09)

Recommendations: none directly

Answer: Flexbox stays in the main package. (suggested answer, taken on Steven's request of 2026-12-26)

### Owner question

Decision 2: Does Layout stay a separate package? (RR-layout-08)

Recommendations: T33, T34, T35

Answer: Layout moves into the main package, and the separate package ends. (suggested answer, taken on Steven's request of 2026-12-26)

### Owner question

Decision 3: Do the builders keep `IBuilder<T>` from TimeWarp.Builder? (RR-x-01)

Recommendations: none directly

Answer: The builders drop `IBuilder<T>` and the dependency on TimeWarp.Builder, which is being retired. (suggested answer, taken on Steven's request of 2026-12-26)

### Owner question

Decision 4: When should optional columns drop? (RR-widgets-10)

Recommendations: none directly

Answer: A wrapping column that states a `MinWidth` counts with that width when optional columns are dropped. (suggested answer, taken on Steven's request of 2026-12-26)

### Owner question

Decision 5: Do the format overloads and `FormatProvider` stay? (RR-core-io-06)

Recommendations: none directly

Answer: The format overloads and `FormatProvider` are deleted. (suggested answer, taken on Steven's request of 2026-12-26)

### Owner question

Decision 6: Does the static `Terminal.CancelKeyPress` stay? (RR-core-io-07)

Recommendations: T31, T32

Answer: The static `Terminal.CancelKeyPress` is deleted. (suggested answer, taken on Steven's request of 2026-12-26)

### Owner question

Decision 7: Do widget colors follow `SupportsColor`? (RR-widgets-15)

Recommendations: none directly

Answer: Widget colors follow `SupportsColor`. (suggested answer, taken on Steven's request of 2026-12-26)

## Blocked

waiting on Steven: decisions recorded, ready to close
