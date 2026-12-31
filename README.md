# Fizz Forever

A **League of Legends style arena survival roguelike** built in Unity 6 (URP 2D) with the new
Input System. You are a fighter in a neon arena: waves of enemies come at you, you pick who to
fight, and you climb a collection and a set of permanent upgrades between runs.

The whole game is built at runtime from a single component in the scene, so there is nothing to
set up: open `Assets/Scenes/Main.unity` and press play.

### Quick start (for beginners)

1. In Unity, open **`Assets/Scenes/Main.unity`** (double click it in the Project window). This is
   the only scene the game uses.
2. Press the **Play** button at the top of the editor.
3. You will see the title screen. Click **PLAY** to start a run. Your fighter is in the arena behind
   the menu, so you can see it before you start.

Ignore `Assets/_Recovery/`. It is a leftover backup scene that the game does not use.

---

## Controls

| Action | Input |
| --- | --- |
| Walk to a spot | **Left click** the ground, or **right click** anywhere |
| Attack an enemy | **Left click** the enemy — you walk up to it and strike it |
| Abilities | `Q` Urchin Strike · `W` Playful · `E` Chum the Waters · `R` Shark Eruption |
| Pause | `ESC` |
| Restart | `ENTER` on the game over screen |

The mouse is the real control scheme. `WASD` / arrow keys also work if you hold them down, but
they are only a convenience while testing.

## How a run works

1. You spawn in the middle of the arena and pick your first target.
2. Enemies spawn just outside of the screen and hunt you down. Melee enemies hit on contact,
   casters keep their distance and throw bolts at you.
3. Kills drop experience gems. Gems are pulled in when you get close, and every level gives you
   three upgrade cards (mouse, or the keys `1` `2` `3`).
4. Waves get heavier the longer you survive, bosses arrive at 2:00, 4:00 and 6:00.
5. The **Void Baron** spawns at 8:00. Kill it to win the run.
6. When you die the run ends and you are paid in coins: kills, your level, your survival time and
   a bonus for winning.

## The camera

A **perspective camera tilted 40° above the ground**, exactly like League of Legends — not a flat
top down view. It follows the player smoothly, looks slightly ahead in the direction you are
moving, pulls back as you level up so more of the arena stays visible, punches its field of view
on level ups and shakes when you get hit or a boss dies.

The game itself is still played on a flat 2D plane: `GameWorld` rotates the whole world by -90°
so the tilted camera can look at it, which means the gameplay code stays plain 2D while the game
looks three dimensional.

## What is in the box

* **Point and click combat** — choose your target, walk into range, strike it. Critical strikes,
  knockback, dodge, shields, lifesteal and Thornmail style reflection.
* **Four active abilities** on Q, W, E and R, with cooldowns that a permanent upgrade can speed up.
* **Five enemy types** — minion, sprinter, juggernaut, hex caster and the Void Baron with a charge
  attack and an enrage phase at half health.
* **Thirty upgrade cards** — League of Legends items (Statikk Shiv, Kraken Slayer, Zhonya's
  Hourglass, Thornmail, …) plus Fizz's own abilities, rolled with rarity weights.
* **LoL style announcements** — FIRST BLOOD, DOUBLE KILL, PENTA KILL, KILLING SPREE, RAMPAGE …
* **A collection** — four fighters with rarities to unlock, each with its own base stats.
* **Permanent upgrades** — four tracks bought with the coins you earn, saved between runs.
* **Full hud** — health, shield, experience, timer, kill and coin counters, boss bar, an ability
  bar with cooldowns, pause overlay, level up cards and a run summary screen.
* **No art assets** — every sprite is drawn in code (`SpriteFactory`) and every sound is
  synthesised (`ProceduralAudio`), so the repository stays tiny and the game never misses an asset.

## Project layout

```
Assets/FizzForever/
  Editor/            menu helpers (open scene, add bootstrap, print upgrades)
  Scripts/
    Combat/          health, damage, projectiles, damage numbers
    Core/            game manager, run state, save file, bootstrap that builds the world
    Enemies/         enemy behaviour, spawning, experience gems
    Player/          movement, input, melee combat, abilities, health and progression
    Progression/     upgrade definitions, the upgrade library, fighters and permanent upgrades
    UI/              hud, level up cards, game over screen, main menu, announcer
    Utils/           procedural sprites, procedural audio, arena, particles, pooling
    View/            the tilted world and the camera rig
```

### Code map

| Script | Responsibility |
| --- | --- |
| `GameBootstrap` | Builds the tilted world, camera, arena, player, spawner and UI; restarts the run |
| `GameWorld` | Rotates the gameplay plane and converts between gameplay and world coordinates |
| `CameraRig` | Perspective follow, look ahead, zoom, field of view punch and screen shake |
| `GameManager` | Run state machine, timer, kill streaks, coins, events, slow motion |
| `SaveSystem` | Reads and writes the progress file |
| `MetaProgression` | Fighters, permanent upgrades and how they shape a run |
| `PlayerInput` | Turns mouse clicks into move orders and target selections |
| `PlayerController` | Movement to the ordered spot, knockback, hit reactions |
| `PlayerCombat` | Strikes the selected enemy on every attack tick |
| `PlayerAbilities` | The QWER kit and its cooldowns |
| `EnemyController` | Chasing, separation, contact damage, ranged attacks, death |
| `EnemySpawner` | Wave pacing, difficulty scaling, boss milestones |
| `UpgradeManager` | Rolls the level up cards and applies the upgrades |
| `SpriteFactory` | Draws every sprite at runtime |
| `ProceduralAudio` | Synthesises every sound effect at runtime |

## Tuning

Most of the numbers live in plain C# fields so they can be tweaked while playing:

* `GameBootstrap` — arena size, obstacle count.
* `GameManager` — run length, kill streak window.
* `EnemySpawner` — spawn interval, enemy count, wave and boss timings.
* `EnemyData.Create` — the stats of every enemy type and the difficulty scaling.
* `PlayerStats` — the base stats of the fighter.
* `UpgradeLibrary` — the full list of in-run upgrades.
* `MetaProgression` — the fighters and the permanent upgrade tracks.
