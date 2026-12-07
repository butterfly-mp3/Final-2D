# GDIM 31 Final: 2D
## Devlogs
### Milestone 1
1. Tell me about a technical problem you encountered while building your final and how you solved it.
    When I was trying to compare the item that had just been kicked in the HUD script, I encountered a problem. Whenever I tried to get the _checklistItems list, it returned null! I realized that I hadn't been adding anything to the list, so I went to the SetRequiredItems method and added each checklistItem I was instantiating to the list. That's when I encountered an even bigger issue that I was confused about for a while: trying to add the checklistItem to the _checklistItems list resulted in null. Eventually I figured out that I hadn't actually created the list! It had been declared, but there wasn't the code that actually created the list. After I found that out, I added the required code to the code that was previously there to create this line: 
        *private List<ChecklistItemUI> _checklistItems = new List<ChecklistItemUI>();*

### Milestone 2
1. Tell me about a technical problem you encountered while building your final and how you solved it.
    I didn't really encounter any technical problems, due mostly to the fact that I had accidentally completed most of the milestone 2 requirements when doing milestone 1. However, a small hiccup I had was when I was trying to fix the player getting stuck to walls. I learned that it was the friction causing this effect, and that I could create a new physics material to fix the issue. When I tried to create the physics material though, I couldn't drag it into the rigidBody2D! Turns out I had accidentally created a 3D physics material, and I had to create a 2D physics material instead (which was buried fairly deep into context menus)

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
Hello! I like the approach of making it outdoors, and everything seems to work according to the rubric. However, the beer is stuck inside the tilemap and I can't find the mushroom anywhere. Other than that everything seems to be in place :D

#### Report 2
Hello! I noticed the same thing where the player would snag on the floor and I couldn't move unless I jumped. This could be for a few reasons, but if you have the player as a square collider it could be snagging on the tilemap. Everything else seems to work, though, so good job!

## Open-Source Assets
- [Interior sprites](https://rcpstd.itch.io/interior-tileset-asset-pack-16x16)
- [Ninja cat sprites](https://opengameart.org/content/cat-fighter-sprite-sheet)
- [Food sprites](https://ghostpixxells.itch.io/pixelfood)
- [More food and item sprites](https://ipixl.itch.io/pixel-art-items-part-1)