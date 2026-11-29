# GDIM 31 Final: 2D
## Devlogs
### Milestone 1
1. Tell me about a technical problem you encountered while building your final and how you solved it.
    When I was trying to compare the item that had just been kicked in the HUD script, I encountered a problem. Whenever I tried to get the _checklistItems list, it returned null! I realized that I hadn't been adding anything to the list, so I went to the SetRequiredItems method and added each checklistItem I was instantiating to the list. That's when I encountered an even bigger issue that I was confused about for a while: trying to add the checklistItem to the _checklistItems list resulted in null. Eventually I figured out that I hadn't actually created the list! It had been declared, but there wasn't the code that actually created the list. After I found that out, I added the required code to the code that was previously there to create this line: 
        *private List<ChecklistItemUI> _checklistItems = new List<ChecklistItemUI>();*

### Milestone 2
TODO.

## Playtesting Reports
### Milestone 1
#### Report 1
This is great! I'm not immediately noticing any big bugs and everything from the checklist seems to be present. There was a bug I got where I wasn't able to jump, but it happened once and never again so I'm sure it's fine.

#### Report 2
This was fun, I liked the addition of music :D
A few things missing:
- No UI elements for points while playing
- Up arrow key doesn't jump, just W key
- Explosions don't spawn when a kickable object is destroyed
- End game screen doesn't show up

### Milestone 2
#### Report 1
TODO.

#### Report 2
TODO.

## Open-Source Assets
- [Interior sprites](https://rcpstd.itch.io/interior-tileset-asset-pack-16x16)
- [Ninja cat sprites](https://opengameart.org/content/cat-fighter-sprite-sheet)
- [Food sprites](https://ghostpixxells.itch.io/pixelfood)
- [More food and item sprites](https://ipixl.itch.io/pixel-art-items-part-1)