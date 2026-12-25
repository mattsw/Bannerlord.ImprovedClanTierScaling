# ExponentialClanTiers (Bannerlord.ImprovedClanTierScaling)

A lightweight Mount & Blade II: Bannerlord (`v1.5.7`) module that raises the maximum clan tier from `6` to `50` and replaces the default linear/capped scaling with a piecewise exponential renown curve, scaled companion and party limits, and growing party sizes.

## Features
- **Max Clan Tier:** Raised from `6` to `50`.
- **Piecewise Renown Curve:**
  - Tiers `1–6`: Matches vanilla renown thresholds (`50` to `6,150`).
  - Tiers `7–20`: Smooth exponential scaling (`1.20x` per tier).
  - Tiers `21–50`: Steeper late-game wall (`1.24x` per tier), clamped safely below `int.MaxValue`.
- **Companion Limit:** `3 + (tier / 4)` (+1 companion every 4 tiers).
- **Party Limit:** `1 + (tier / 6)` (+1 party every 6 tiers).
- **Party Size Bonus:** Adds a scaling bonus (`round(tier^1.35 * 3.0)`) on top of the vanilla `DefaultPartySizeLimitModel.GetPartyMemberSizeLimit` calculation.
- **Zero External Dependencies:** Uses native `DefaultClanTierModel` and `DefaultPartySizeLimitModel` overrides—no Harmony, ButterLib, UIExtenderEx, or MCM required.

## Building from Source
1. Open `Bannerlord.ImprovedClanTierScaling.sln` in Visual Studio (or use the .NET SDK CLI).
2. The project targets `net472` and pulls `Microsoft.NETFramework.ReferenceAssemblies.net472` and `Bannerlord.ReferenceAssemblies.Core` via NuGet—no local game DLL paths required.
3. Build in **Release** mode:
   ```powershell
   dotnet build -c Release