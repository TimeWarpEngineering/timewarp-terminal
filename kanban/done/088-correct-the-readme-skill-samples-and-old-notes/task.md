# Correct the readme, skill, samples, and old notes

## Description

The repository review found the problems below. This task fixes them together.

## Checklist

- [x] **RR-docs-samples-01:** Documentation drift: readme and skill deny the Flexbox dependency and name an old version.
- [x] **RR-docs-samples-03:** Documentation drift: a testing example in the readme does not compile.
- [x] **RR-docs-samples-04:** Samples print or state things that are not true.
- [x] **RR-docs-samples-05:** Delete committed session notes and old analysis reports.
- [x] **RR-docs-samples-06:** Documentation drift: the hand-kept list of dependents is mostly wrong.

## What to do

Correct the readme, skill, samples, and old notes. Remove the version and both dependency sentences. Fix the example that does not compile. Correct the two sample texts and delete the version line and three links. Delete the dependents table, the beta.1 notes, and the five committed session and report files.

## Findings

### RR-docs-samples-01

- **Where:** `readme.md:7`, `readme.md:15`, `readme.md:3`; `skills/terminal/SKILL.md:10`
- **Fix:** name both dependencies, or drop the claim, since NuGet lists them. Say "2.x targets
  `net11.0`" so the line does not age. If RR-widgets-09 removes Flexbox from Core, the old sentence
  becomes true again, so settle that first.

### RR-docs-samples-03

- **Where:** `readme.md:246-249`
- **Fix:** delete the first line and write `using TestTerminal terminal = new("line1\nline2");`. The
  section repeats what `## Testing a plain Main` already shows, so only the scripted input needs keeping.

### RR-docs-samples-04

- **Where:** `samples/table-widget.cs:9-12`, `:211`; `samples/layout-dashboard.cs:30`;
  `samples/hyperlink-widget.cs:9`, `samples/panel-widget.cs:9`, `samples/rule-widget.cs:9`
- **Fix:** correct the two texts, delete the version line, and delete the three links. No sample shows the
  column roles, `Shrink`, `DropPriority`, or `WordWrap`. Replacing example 13 with the column roles
  removes the wrong text and shows the recommended way.

### RR-docs-samples-05

- **Where:** `.memsearch/memory/2026-07-02.md`, `.memsearch/memory/2026-07-03.md`; the three files in
  `.agent/workspace/`
- **Fix:** delete all five files. Git history keeps them, and it also keeps the paths public; that does
  not justify rewriting history here.

### RR-docs-samples-06

- **Where:** `documentation/dependents.md:13-20`, `:5-9`
- **Fix:** delete the table and the beta.1 section. Keep the two search commands, which already give the
  current answer. If the release skill covers updating consumers, delete the page.
  `documentation/release-notes/2.0.0-beta.1.md` can go as well: no later release has such a file, and the
  package links to GitHub Releases.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot eb0ee81da.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T23 of the repository review in task 065. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
