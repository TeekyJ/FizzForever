# Fizz Forever

A **Survivor.io style** arena brawler built in Unity 6 (URP 2D) with a **League of Legends**
flavour: you are Fizz, a tiny yordle fish that auto attacks the nearest enemy, grows stronger
with every level and announces its kills the way the LoL announcer does.

The whole game is built at runtime from a single component in the scene, so there is nothing to
set up: open `Assets/Scenes/Main.unity` and press play.

---

## The basics

| Action | Input |
| --- | --- |
| Move | `WASD` / arrow keys, or drag anywhere in the bottom left corner (touch + mouse) |
| Attack | Automatic, the fish always shoots the closest enemy |
| Level up | Pick one of three cards with the mouse, `1` `2` `3` on the keyboard |
| Pause | `ESC` |
| Restart | `ENTER` on the game over screen |

## How a run works

1. You spawn in the middle of the arena. The fish attacks on its own, you only have to move.
2. Enemies spawn just outside of the screen and chase you. Kills drop green experience gems.
3. Gems are pulled in when you get close, every level gives you three upgrade cards.
4. Waves get heavier the longer you survive, bosses arrive at 2:00, 4:00 and 6:00.
5. The **Void Baron** (the final boss) spawns at 8:00. Kill it to win the run.

## Camera

A smooth orthographic top down camera with a small look ahead in the direction you are moving.
It zooms out slowly as you level up so more of the arena stays visible, punches out on level ups
and shakes when you get hit or a boss dies.

## What is in the box

* **Auto combat** - projectiles, pierce, critical strikes, chain lightning and burning.
* **Five enemy types** - minion, sprinter, juggernaut, hex caster and the Void Baron with a
  charge attack and an enrage phase at half health.
* **Thirty upgrade cards** - League of Legends items (Statikk Shiv, Kraken Slayer, Zhonya's
  Hourglass, Thornmail, ...) plus Fizz's own abilities, rolled with rarity weights.
* **LoL style announcements** - FIRST BLOOD, DOUBLE KILL, PENTA KILL, KILLING SPREE, RAMPAGE ...
* **Full hud** - health, shield, experience, timer, kill and gold counters plus a boss bar.
* **Touch support** - a virtual joystick that also works with the mouse.
* **No art assets** - every sprite is drawn in code (`SpriteFactory`) and every sound is
  synthesised (`ProceduralAudio`), so the repository stays tiny and the game never misses an
  asset.

## Project layout

```
Assets/FizzForever/
  Editor/            menu helpers (open scene, add bootstrap, print upgrades)
  Scripts/
    Combat/          health, damage, projectiles, damage numbers
    Core/            game manager, run state, bootstrap that builds the world
    Enemies/         enemy behaviour, spawning, experience gems
    Player/          movement, input, auto attack, health and progression
    Progression/     upgrade definitions, the upgrade library and the roller
    UI/              hud, level up cards, game over screen, announcer, joystick
    Utils/           procedural sprites, procedural audio, arena, particles, pooling
    View/            camera rig with follow, zoom and shake
```

### Code map

| Script | Responsibility |
| --- | --- |
| `GameBootstrap` | Builds camera, arena, player, spawner and UI; restarts the run |
| `GameManager` | Run state machine, timer, kill streaks, events, slow motion |
| `PlayerController` | Movement, knockback, hit reactions, stat sync |
| `PlayerCombat` | Auto attack, projectiles, crits |
| `EnemyController` | Chasing, separation, contact damage, ranged attacks, death |
| `EnemySpawner` | Wave pacing, difficulty scaling, boss milestones |
| `UpgradeManager` | Rolls the level up cards and applies the upgrades |
| `CameraRig` | Follow, look ahead, zoom, screen shake |
| `SpriteFactory` | Draws every sprite at runtime |
| `ProceduralAudio` | Synthesises every sound effect at runtime |

## Tuning

Most of the numbers live in plain C# fields so they can be tweaked while playing:

* `GameBootstrap` - arena size, obstacle count, starting health.
* `GameManager` - run length, kill streak window.
* `EnemySpawner` - spawn interval, enemy count, wave and boss timings.
* `EnemyData.Create` - the stats of every enemy type and the difficulty scaling.
* `PlayerStats` - the base stats of the fish.
* `UpgradeLibrary` - the full list of upgrades.
