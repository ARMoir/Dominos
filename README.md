# Dominos

**The sequel to MatchMatch, in which the dominoes fell over before the game was finished.**

A 2020-era C# Xamarin.Android prototype, now completed and restored to native .NET 10 for Android without replacing the original procedural game or four-direction board. The original source is preserved on [archive/pre-ai](https://github.com/ARMoir/Dominos/tree/archive/pre-ai).

[Latest Android APK (when CI succeeds)](https://github.com/ARMoir/Dominos/releases/latest) · [Build history](https://github.com/ARMoir/Dominos/actions)

## Restoration

- Native .NET 10 Android, minimum API 24, no Xamarin packages.
- Original 14 hand-slot handlers, four placement directions, initial deal and Unicode tile mapping retained; fixed the missing 6–0 tile, duplicate 4–5 code point, stale selection and empty-hand interactions.
- Original board arrangement, original crisp white, black and gray colors with orange-red selection, adaptive glyph sizing and horizontally scrollable hand. New adaptive domino launcher icon (the legacy project had no app artwork).
- Rolling signed APK and SHA256SUMS, staged and verified before replacing earlier automated releases.
- Bundled Noto Sans Symbols 2 under OFL 1.1; legacy fonts and historical APK removed from master. The archive and earlier history still contain old assets; keep repository private pending separate provenance/history review.

## How to play

The original code strongly suggested a four-arm, All Fives-style spinner game: highest double opens; both horizontal arms must receive a tile before the vertical arms unlock; opening double-five earns ten points. The previously unfinished rules are completed with the following explicit house rules:

- Seven tiles per player, highest double opens (redeal if neither has a double).
- Select a hand tile, then tap a matching open end. The board shows the latest tile on each arm; Used lists every played tile in order.
- Draw from Bone Yard only when no move is available. Draw until a move is possible; pass when the yard is empty.
- The computer uses its own hand and visible ends, preferring moves scoring the most immediate points, then higher pip tiles. It does not inspect your hand. A 900 ms thinking delay lets you see your own move first; the computer's latest tile is highlighted in pale orange and its direction appears in the status line. New Game cancels pending moves, and backgrounding suspends them.
- Award the sum of exposed ends when divisible by five; exposed doubles count both halves. The opening double counts both halves until both horizontal sides are covered; unplayed vertical spinner branches do not score. The move status displays the exposed-end sum. See [All Fives scoring](https://www.pagat.com/domino/cross/all_fives.html#score). The original opening double-five scores ten.
- Empty hand wins a round; two passes with an empty yard block it. Blocked rounds go to the lower pip total, ties award nothing. Round bonus is opponent pips (blocked: difference), rounded to nearest five.
- First to 150 wins. Next Round keeps cumulative scores; New Game resets them. All 21 possible player tiles fit in the scrollable hand.

These scoring, draw/pass, round-bonus and target choices are new defaults inferred from the original unfinished code, not a claim of exact tournament All Fives rules.

Implementation preserves the original Activity, four placement branches, named hand controls, mapping and UI delegates. The reset and button-state pattern is modeled on [original MatchMatch](https://github.com/ARMoir/MatchMatch/blob/archive/pre-ai/MatchMatch/MainActivity.cs) and the original [ASCIIPoker Android source](https://github.com/ARMoir/ASCIIPoker/blob/master/ASCIIPoker/ASCIIPoker/MainActivity.cs). A small shared pure rules helper has executable regression tests. Physical-device gameplay testing is still required.

## Build

Install .NET 10 and Android workload, JDK 21, Android API 36.

```sh
dotnet workload install android
dotnet build Dominos/Dominos.csproj -t:InstallAndroidDependencies -p:AcceptAndroidSdkLicenses=True
dotnet publish Dominos/Dominos.csproj -c Release -f net10.0-android
```

CI test signing may require uninstalling a differently signed APK. See [LICENSE](LICENSE) and [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md).

## Display and settings

The Used pile starts with large domino glyphs and shrinks to fit as tiles are played, adding rows when needed rather than making the glyphs unreadably small. The overflow menu follows the original Android apps: How to Play, Computer Speed (0.45 / 0.9 / 1.5 seconds), Highlight Computer Moves, About, and Close. Speed and highlight preferences persist locally; speed changes apply to subsequent queued turns. Close uses the normal Android activity lifecycle.

## Reliability

Empty board ends show the matching pip value and locked branches are labeled. Invalid placement preserves selection. New Game confirms before abandoning a match. Android saved instance state restores the existing hands, played tiles, board, scores, selected tile and pending computer turn on activity recreation (not a permanent save after explicit Close). Used-pile sizing is monotonic at a fixed screen width. CI runs the original scoring tests and 1,000 seeded headless rounds using the production rule helpers; Android lifecycle and touch rendering still require device testing.

## Game modes

Open the three-dot menu → Game Mode. Classic is the default: first to 150 wins. Reverse uses the same legal plays, opening double, exposed-pip calculation and draw/pass rules, but points are penalties and the first player to reach or exceed 150 loses immediately. The computer prefers the lowest-scoring legal move (then sheds higher-pip tiles). The round bonus is charged to the round loser instead of awarded to the winner, so emptying your hand is still beneficial. Switching modes starts a new match after confirmation; the mode is saved in preferences and in the Android saved-instance-state bundle. CI runs 1,000 simulated rounds per mode.
