# SPT Recoil Rework (Legacy) 2.4.0, for SPT 5.0

## Install
1. Remove the old version of the mod.
2. Extract the release zip into your SPT folder. It adds files under `BepInEx` and `SPT_Runtime`.
3. Optional: to keep old settings, copy your `com.pein.camerarecoilmod.cfg` into `BepInEx\config`.

## Changes since the 4.1 version
- Ported to SPT 5.0.
- Bots no longer get the client-side recoil changes. The server's weapon stat changes still apply to them.
- Less per-frame work.
- New setting, **Allow Game Camera Recoil** (off by default), for use with other camera mods.
- Weapon settings apply as soon as you change them.
- Dynamic recoil adjustments now use the weapon you are switching to, not the previous one, so some guns may feel different.
- Fast camera shake now works with Real Recoil turned off.
- **Real Recoil Decay Speed** is limited to 1-40.
- The server mod skips a broken weapon file with a warning and ignores non-JSON files.

## Known limitations
- Dynamic recoil adjustments rarely trigger on non-pistols.
- The camera spring still shakes with iron sights, even with the iron sight multiplier at 0.
- Some launchers get no real recoil while weapon class multipliers are on.
- Not tested with Fika.

## Reporting a problem
Turn on **Enable Debug** (advanced settings), reproduce it, and send `BepInEx\LogOutput.log` and the server console output.
