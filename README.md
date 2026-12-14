# Dominos

**The sequel to MatchMatch, in which the dominoes fell over before the game was finished.**

An unfinished 2020-era C# Xamarin.Android prototype, restored to native .NET 10 for Android without replacing the original procedural game or four-direction board. The original source is preserved on [archive/pre-ai](https://github.com/ARMoir/Dominos/tree/archive/pre-ai).

[Latest Android APK (when CI succeeds)](https://github.com/ARMoir/Dominos/releases/latest) · [Build history](https://github.com/ARMoir/Dominos/actions)

## Restoration

- Native .NET 10 Android, minimum API 24, no Xamarin packages.
- Original 14 hand-slot handlers, four placement directions, initial deal and Unicode tile mapping retained; fixed the missing 6–0 tile, duplicate 4–5 code point, stale selection and empty-hand interactions.
- Original board arrangement, subdued colors, adaptive glyph sizing and horizontally scrollable hand. New adaptive domino launcher icon (the legacy project had no app artwork).
- Rolling signed APK and SHA256SUMS, staged and verified before replacing earlier automated releases.
- Bundled Noto Sans Symbols 2 under OFL 1.1; legacy fonts and historical APK removed from master. The archive and earlier history still contain old assets; keep repository private pending separate provenance/history review.

## Playable prototype, not a finished game

The original computer hand is dealt and may supply the opening double, but there is no computer-turn engine, full scoring, round completion or blocked-game handling. The restored build leaves manual player placement available rather than inventing rules. The original 14-slot hand is retained; drawing stops at 14 until a tile is played. Device testing remains outstanding.

## Build

Install .NET 10 and Android workload, JDK 21, Android API 36.

```sh
dotnet workload install android
dotnet build Dominos/Dominos.csproj -t:InstallAndroidDependencies -p:AcceptAndroidSdkLicenses=True
dotnet publish Dominos/Dominos.csproj -c Release -f net10.0-android
```

CI test signing may require uninstalling a differently signed APK. See [LICENSE](LICENSE) and [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md).
