# GDIM 31 Final: 2D
Xiangyi Li, she/her

## Devlogs
### Milestone 1
One problem I ran into was that the Game view was completely brown when I pressed Play. The timer and checklist UI still worked, so I knew `HUD.UpdateTimerText()` was running and the problem was only with drawing. I selected the `Main Camera` (a child of the Player) and saw its Position Z was 0, the same as all the sprites, while its Near Clipping Plane was 0.3. So every sprite was too close to the camera and got clipped, and only the brown Background color showed. The UI still appeared because the Canvas uses Screen Space mode.

I fixed it by setting the camera's Position Z to -10, so the sprites are between the Near and Far clipping planes. To confirm, I set Z back to 0 and the screen turned brown again. I also set Y to 1.5 so the player can see the platforms above. I learned that even in 2D, objects still have a Z position and the camera must be in front of them.

### Milestone 2
TODO.

## Playtesting Reports
### Milestone 1
#### Report 1
Lexie - https://ra9xxx.itch.io/milestone1-31

Summary: I liked the cozy room design and the furniture, and kicking items off the list felt fun. Movement, jumping, and the checklist worked well.

Bugs found: The Game Over screen always showed "##" for the scores, so I thought it was a bug. Lexie explained the score display is part of Milestone 2.
![alt text](72df5a9c89139e09340d4bbacec725f.png)

#### Report 2
Rainco - https://raincozhang.itch.io/milestone1

Summary: The room theme with the windows and lamp looks nice, and the movement and checklist worked well. Some platforms could be spaced out more.

Bugs found: The cat can get stuck in the small gap between two close platforms in the middle of the screen, because the gap is narrower than the cat's collider.
![alt text](image.png)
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