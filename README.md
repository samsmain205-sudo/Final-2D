# GDIM 31 Final: 2D
## Devlogs
### Milestone 1
  One of the biggest technical problems I've faced was understanding the prefab and GameObject, which caused me to receive a NullReferenceException when setting up the HUD. I kept mistakenly putting in HUD with ChecklistItem from the hierarchy. It was only after reviewing the lecture notes again that I saw the difference between a prefab and a GameObject. By reading that a prefab is a template of a GameObject saved under the assets folder, I figured out that I needed to assign the prefab from the project window instead of the hierarchy. There, I went directly into the prefab to assign everything correctly, such as the image components, and then was able to edit the HUD script correctly. 
  
  Another struggle I faced was making sure the checklist worked correctly. I only saw the checkbox rather than both the sprite image and the checkbox. I wanted to make sure my code was running correctly, so I added debug statements so I knew at the very least my Checklist UI code was working and assigning the required items. By adding the debug log under SetItem(), I did see that it was assigning the item objects correctly. It was only after inspecting in Unity that I saw the item and check images were overlapping. So I simply changed their sizes and positioning 

### Milestone 2
One technical problem I faced was fully understanding how the kickable script worked. I initially believed that any kicked item would play the VFX and be destroyed, but by asking for clarification on the class Discord, it became clear what the kickable script's role was. I had to redo my CollisionCollider2D functionality, as I initially wrote that if an item was kicked, Explode(). But through revision, I initially wanted to make an if or else statement. But instead put a condition saying if it wasn't kicked or the collision wasn't the player then the item won't explode. Now it only explodes once the item doesn't meet those conditions. I also wanted to use tags initially, but since I have so many different game objects with different tags, I instead made it so when it GetComponentInParent<Player> wasn't the player does it explode. Finally, kickable now only works when a kick item hits something else; it does explode. 

## Playtesting Reports
### Milestone 1

#### Report 1
Yahir: 
- playtest report: On my very first time I somehow ended up going through the right wall and fell out of the map..💀 Other than that the game works as intended👍

#### Report 2
Lapis: 
- Hello Sam, overall the game seems pretty put together and the decoration is pretty unique.  Some areas for improvement would be player feedback for the jump, the movement itself feels nice, but it lacks a visual response. Also when items are kicked they don't disappear, but you can't kick them anymore. Also the bacon hitbox is kind of big, but honestly it was funny so I don't mind. Overall the game is pretty put together and enjoyable.

### Milestone 2
#### Report 1
Tasha:
- it looks great!! really loving the environment/layout. I do think that maybe you could make the timer a little longer or move the platforms slightly because I had trouble reaching them in the time limit. Or you could make the jump more powerful! But overall it is awesome.

#### Report 2
TODO.

## Open-Source Assets
- [Interior sprites](https://rcpstd.itch.io/interior-tileset-asset-pack-16x16)
- [Ninja cat sprites](https://opengameart.org/content/cat-fighter-sprite-sheet)
- [Food sprites](https://ghostpixxells.itch.io/pixelfood)
- [More food and item sprites](https://ipixl.itch.io/pixel-art-items-part-1)
