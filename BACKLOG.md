# Backlog

Planned changes to the game, in order: fixes for the game's own defects first, then changes and additions. Not shipped: the player-facing list of what this mod changes is `UnofficialPatch/README.md`. Task IDs are `U-nn`; the next new one is U-06. A task is done when it has been seen in the running game; it then moves to the README (what it changes) and the changelog, and leaves this page.

Nothing planned.

## Ideas

- **Tales** (the user, 2026-11-30): changes best told as a story (a villager asking for something and giving something back) can be new tales through ModdingTools (`TaleManager`, a Twine `.twee` file per tale), which this mod then depends on (`CLAUDE.md`, What this is). None planned yet.
- **A "Decorate Anywhere" mod**, separate from this one (the user's idea, 2026-11-30): placing and picking up decorations past the garden's outline. It would also reach the decorations below that stand outside it.

## Left for the user to decide

- **The Fire Pit's light** (U-04): it is the same all day; at night it lights the ground around it softly, the game's world materials taking little light. Whether it should also dim by day.
- **The Fire Pit given in Storage** (U-04): every world still gets one free; Willow Took now sells them too (U-05). Whether to keep the free one.
- **U-05's prices** (seen 2026-11-30): Windfall Wood 30 (it sells for 20; her trades give a nut, selling for 8-10, for one, and a coney, 30 a star, for five), the Fire Pit 150 (her benches are 60-80, her cabinets 200-240). She stocks 6-9 wood and 1 fire pit at every restock (daily), at any friendship.
- **Decorations standing wholly outside the garden** (seen with U-03, 2026-11-30): this can happen, and there is no fix for it now (the user, 2026-11-30). The test save has six decorations (a barrel, a large garden bed, a scarecrow, two rubble piles, a couch, a sack) standing in garden expansions 4 and 5, which that save has not unlocked. The game keeps them out of reach, and so does U-03's fix (it only reaches decorations whose base is inside the unlocked outline). See the "Decorate Anywhere" idea above.
- **The game's homestead outline is never set** (seen 2026-11-30): with only the first garden area unlocked, `DecorationManager.HomesteadBoundary` stays empty (apparently because the outlines are turned off from the largest down, the last one clearing it, and the first, already on, never registers again). Decorate mode then falls back to the area's outline, which is the same one, so nothing seen goes wrong; left alone.
