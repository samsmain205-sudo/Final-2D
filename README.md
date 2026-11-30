# GDIM 31 Final: 2D
## Devlogs
### Milestone 1
  One of the biggest technical problems I've faced was understanding the prefab and GameObject, which caused me to receive a NullReferenceException when setting up the HUD. I kept mistakenly putting in HUD with ChecklistItem from the hierarchy. It was only after reviewing the lecture notes again that I saw the difference between a prefab and a GameObject. By reading that a prefab is a template of a GameObject saved under the assets folder, I figured out that I needed to assign the prefab from the project window instead of the hierarchy. There, I went directly into the prefab to assign everything correctly, such as the image components, and then was able to edit the HUD script correctly. 
  Another struggle I faced was making sure the checklist worked correctly. I only saw the checkbox rather than both the sprite image and the checkbox. I wanted to make sure my code was running correctly, so I added debug statements so I knew at the very least my Checklist UI code was working and assigning the required items. By adding the debug log under SetItem(), I did see that it was assigning the item objects correctly. It was only after inspecting in Unity that I saw the item and check images were overlapping. So I simply changed their sizes and positioning 

### Milestone 2
TODO.

## Playtesting Reports
### Milestone 1

#### Report 1
Yahir: 
- playtest report: On my very first time I somehow ended up going through the right wall and fell out of the map..💀 Other than that the game works as intended👍

#### Report 2
Tasha:
- It looks great!! I think the platforms could be a little more accessible and at one point I did lowkey fall through the ground for a sec but it looks like you have everything set up right and the environment is cool!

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
