# Nobunaga's Ambition: Ranseiki with Power Up Kit – unofficial English patch (Steam)

A free fan translation of the PC version ([Steam app 628120](https://store.steampowered.com/app/628120/)), which is only sold in Japanese.
**You need the original game.** This download contains only the differences; the English files are made from your own copy.

> **This is an AI translation.** The text was translated with an AI model (Claude), staying close to the Japanese.
> No fluent Japanese speaker has proofread it. Expect some mistakes, and please report them.

## What is in English
- Menus, buttons, labels and menu graphics
- Dialogue, events, missions, tutorials and help pages
- Officer, clan, castle and place names, biographies and scenario texts
- The launcher and the PDF manual, with English screenshots

## Install
1. Close the game and its launcher.
2. Download `Ranseiki-English-Patch.exe` from the [Releases page](../../releases/latest) and start it. It looks for the Steam game by itself; otherwise choose the folder with `Nobunaga9WPK.exe`.
3. Click **Install English**.

The game then runs in a window, and Alt+Enter switches between window and full screen. This uses [cnc-ddraw](https://github.com/FunkyFr3sh/cnc-ddraw) 7.1 by FunkyFr3sh. If you take out the tick at **Play in a window** before installing, the game uses its own full screen like the original.

**More than one monitor?** Keep the tick. The game's own full screen can leave the main monitor black and show the picture in a corner of another one. The untouched Japanese game does the same.

Windows may warn about an unknown publisher, because the program is not signed. The full source is in `src`, and `src/build.cmd` builds the same program with the compiler that comes with Windows.

To update from an older version of this patch, just install the new one over it.

If you use another patch or mod, let Steam verify the game files first. The patch needs the original files and stops, without changing anything, if it finds others.

## Back to Japanese
1. Steam > right-click the game > Properties > Installed Files > *Verify integrity of game files*. No backup is made.
2. Delete `KOEILWO.dll` and `WINSPOOL.DRV` in the game's folder. Steam does not remove them, and `WINSPOOL.DRV` keeps the launcher in English. If you kept the window option, delete `ddraw.dll`, `ddraw.ini` and the folder `Shaders` too. Do not delete any of these while the patch is installed. `KOEILW.dll` (without the second O) belongs to the game.

If Steam updates or verifies the game, install the patch again.

## Known issues
- Narrow columns and small buttons use abbreviations (Comm., Lead., 3Rank ...).
- Names longer than about 16 letters are cut in sea battles.
- The logos, the clan crests, the readings of names (kana), some signs inside paintings and the staff credits in the ending movie are still Japanese.
- Start a new campaign. Saves made in Japanese will probably keep Japanese names.

Please report problems with a screenshot under [Issues](../../issues).

## Legal
Unofficial, not connected with or approved by KOEI TECMO GAMES. All rights to the game belong to them. The patch is free; please do not sell it, and do not upload patched game files. It does not remove any copy protection of the game and does not work without it.
The window option uses cnc-ddraw, a separate free program under the MIT license (`cnc-ddraw-LICENSE.txt`).
