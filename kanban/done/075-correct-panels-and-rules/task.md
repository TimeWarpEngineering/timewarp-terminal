# Correct panels and rules

## Description

The repository review found the problems below. This task fixes them together.

## Checklist

- [x] **RR-widgets-03:** Borderless Panel ignores Width, WordWrap, padding, and header (constructed trigger).
- [x] **RR-widgets-06:** Line break in a panel header or rule title breaks the frame (constructed trigger).

## What to do

Correct panels and rules. A borderless panel uses the same width, padding, and wrapping as a bordered one. Record in the Design region what it does with a header. Headers and titles become a single line through one shared helper.

## Findings

### RR-widgets-03

- **Where:** `panel-widget.cs:104-107,112-120`
- **Fix:** use one render path in which the border adds zero or two cells. Padding, wrapping, and
  width then apply to both. What to do with a borderless header is an **evidence gap**: no Design
  region or test covers it.

### RR-widgets-06

- **Where:** `panel-widget.cs:196-213`; `rule-widget.cs:75-96`
- **Fix:** move `HeaderText`'s rule into one shared single-line helper and use it in all three
  widgets.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot eb0ee81da.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T10 of the repository review in task 065. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
