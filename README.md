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

With the tick box on, the game runs in a window (Alt+Enter: full screen), using [cnc-ddraw](https://github.com/FunkyFr3sh/cnc-ddraw) 7.1 by FunkyFr3sh. The translation was tested in the window, and full screen with Alt+Enter was looked at too. Without the tick the game uses its own full screen; that was not tested.

Windows may warn about an unknown publisher, because the program is not signed. The full source is in `src`, and `src/build.cmd` builds the same program with the compiler that comes with Windows.

If you use another patch or mod, let Steam verify the game files first. The patch needs the original files and stops, without changing anything, if it finds others.

## Back to Japanese
Start the patch again and click **Remove (back to Japanese)**. It takes away the files it added and asks Steam to verify the game, which brings the Japanese files back. No backup is made.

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
