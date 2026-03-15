
### a) Game Over screen with Play Again button
- Added a full-screen game-over panel after the last level is cleared.
- Added a `Play Again` button that resets level/shot progression and starts from level 1.

### b) 4 levels with increasing difficulty
- The scene now uses 4 castle levels (`Castle 0` to `Castle 3`) in order.
- Difficulty progression is reinforced by stronger wind ranges each level.

### c) Slingshot rubber band via Line Renderer
- Added two `LineRenderer` bands in `Slingshot.cs`.
- Bands connect from the slingshot anchors (`Left` and `Right`) to the projectile while aiming.

### d) Added sound
- Added slingshot snap sound on release.
- Sound is generated procedurally and played with `AudioSource.PlayOneShot`.

### e) Meaningful cool enhancement
- Added **dynamic wind** that changes each level and affects projectile flight.
- Wind value is shown in the UI during gameplay.
