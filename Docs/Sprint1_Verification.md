# Quaker: Digital Prototype Sprint 1, verification (backlog items 3 to 9)

Items 3 to 9 of the Sprint 1 product backlog ask to verify systems that were already built. They were checked in the
**Sprint-1** scene on 2026-12-02 with the full-game tests (QUAKER Play mode, `QuakerPlay.RunGameTests`), which play
10 complete matches through the real buttons and `Place()`, the same path a mouse click takes, and stop on any rule the
game gets wrong ("conflict").

**Result: 10 matches, 0 conflicts, 0 errors, 47 of 48 checks reached** (commit `b48db151`). The one check not reached,
"event 20 point lost", needs event 20 face up at the moment the tower collapses; the test sets that up, but whether it
happens depends on the shuffle. Full report: `BoardGame/Logs/QuakerGameTests.txt` after a run.

| # | Backlog item | Checks that cover it | Result |
|---|--------------|----------------------|--------|
| 3 | Block placement: snap, A/D/W/S turn, Q/E overhang, off-base refused | Every placement in the 10 matches goes through `Place()` and the rule check: the test tries all 24 turns of each block at every height, including under overhangs, and only the spots the rules accept are placed. "blocks set aside", "blind placement", "second block placed" | **Verified**, with one gap: the test sets the turn directly instead of pressing A/D/W/S and Q/E. The keys need one check by hand. |
| 4 | Shake every round after all placed (5 s, 0.6, shake-only escalation) | "two shakes", "double-speed shake", "aftershocks run", "deck short shake-only round", "shake-only escalation" (normal shake 0.60; shake-only rounds 0.75, 0.90, ... up to the maximum) | **Verified**, but not automatic: the first player starts the shake with a button (R-15, "Only the first player runs the shake"). The backlog line says "automatic"; confirm which one the table wants. |
| 5 | Collapse check (50%, min 2 blocks), loser and +1 point to the others, strikes (R-27) | "collapse during shake", "collapse while placing", "blocks set aside"; after every game the test checks that exactly the losers scored nothing and everyone else scored 1 | **Verified.** The test header confirms the values it ran with: collapse 50% / 2 blocks. Strikes and the three-strike loss were tested by hand on 2026-11-17 (commits `9b0675e8`, `97f671b6`); a game the tests end on three strikes is also accepted as a correct ending. |
| 6 | Turn order, first player passes clockwise, only the active player acts | "first player rotated" (the test checks the turn order turns by one seat per round), "turn banner"; every action goes through `RuleCheck`, which refuses anyone but the active player (R-03, R-06, R-15) | **Verified.** |
| 7 | Shuffle 30 block / 20 event cards, 1 draw per round, short-deck rule (R-05) | Setup steps 3 and 4 log 30 block cards and 20 event cards; "deck short shake-only round", "event deck reshuffled", "new seed each game"; the test also checks that no card is ever lost or duplicated | **Verified.** |
| 8 | 2 to 4 player setup and opening placement (R-01) | The 10 matches use 2, 3 and 4 players, set up through the setup screen's own buttons; every game starts with the opening placement ("next game started") | **Verified.** |
| 9 | End of match at 3 points and result screen (R-18) | "match won", "shared match win" (test 7: two players reach 3 together and share it) | **Verified.** |

## The other Sprint 1 items (built in the Sprint-1 scene)

| # | Item | Commit |
|---|------|--------|
| 1 | Dead card: skip the placement (no redraw), with a "Placement skipped" banner; RuleBook and Help updated | `5edf8085` |
| 2 | Ties and losers on screen: shared-win line on the Turn order panel, loser banner, Help "Ties" heading | `282b3199` |
| 10 | Event card readable while placing | `33506aa3` |
| 11 | Shake-only banner with round number and strength | `01f0b26d` |
| 12 | collapseMinBlocks 2 and shakeStrength 0.6 confirmed at the table, logged in CHANGELOG | `6f7b07b0` |
| 13 | Collapse meter | `11f5e281` |
| 14 | Tower height readout | `11f5e281` |

The Sprint-1 scene (`871c81c6`) switches these on with `QuakerPlay.sprint1`; Build-9 keeps playing the way it was tagged.
