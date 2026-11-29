# Asset Pipeline and Sourcing Strategy — REAL CRICKET 3D

This document tracks how original, legally usable 3D assets should be acquired and integrated.
No ripped or proprietary game assets may be used.

## Licensing rules
- Prefer CC0 or clearly commercial-friendly licenses.
- Record source URL, author, license, and date for every asset.
- Store license files under `Assets/ThirdParty/<source>/LICENSE.txt`.

## Required asset groups
1. Player characters (humanoid rigs): batter, non-striker, fast/spin bowler, wicketkeeper, fielders.
2. Equipment: bat, red/white/pink balls, stumps + bails, helmet, pads, gloves, shoes, keeper gloves, boundary rope.
3. Stadium: ground, pitch, creases, stands, seats, crowd (instanced), scoreboard, ad boards (fictional brands), floodlights, sky.
4. Audio: bat-ball, bounce, stumps, crowd, boundary, wicket, footsteps, UI (original or licensed).
5. VFX: contact, boundary, wicket, catch, celebration.

## Integration checklist (per asset)
1. Verify license and format.
2. Check scale to Unity meters and polygon/texture budgets.
3. Create materials and prefabs under `Assets/Prefabs/...`.
4. Assign to scene and verify references (no missing scripts/materials).
5. Run Unity build via GitHub Actions.
6. Test on Android device.

## Fallback
If downloads are unavailable, keep the procedural greybox scene functional and document the gap.
Never substitute capsules/cubes silently and claim completion.
