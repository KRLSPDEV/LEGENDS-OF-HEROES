# LEGENDS OF HEROES

Original 3D mobile MOBA prototype built with Unity and C#.

## Targets
- Android phones and tablets, landscape orientation
- Touch-first controls
- Offline practice foundation; online multiplayer is planned
- Original stylized fantasy heroes, environments and game identity

## Implemented prototype systems
- Local prototype Diamond wallet, hero/cosmetic shop, daily rewards and missions
- Five original heroes: Auren, Nyx, Bram, Lyra and Kael
- Home, Heroes, Shop and Events hub screens
- Three-lane fantasy arena generator with sculpted terrain, stone lanes, river, bridges, bases, towers and jungle props
- Practice movement, camera controls and Android touch HUD
- Basic attacks and three hero-specific skill slots with cooldowns
- Combatant health, team filtering, damage, healing and timed respawn
- Rounded procedural hero visual stand-ins
- Three-lane minion waves, melee/ranged minions, defensive turrets and protected team cores
- Neutral jungle camps, Sentinel buffs, Turtle and Lord objectives
- Temporary team rewards for defeating jungle objectives
- Allied Lord lane-pushing prototype after Lord defeat
- Offline 5v5 practice roster with basic bots on both teams
- Six-slot in-match equipment system with 12 purchasable items
- Match gold: starting gold, passive income, minion/hero/structure takedown rewards and item resale
- Equipment stats affect hero damage, defense, maximum health, attack speed and movement speed
- Touch-friendly equipment shop panel with six sellable equipment slots

## Equipment shop prototype
- Open the **EQUIPMENT** button during Practice Arena.
- Start with 2,000 match gold and gain passive match gold over time.
- Earn extra gold for defeating enemy minions, heroes and structures.
- Buy up to six unique items; sell an equipped item for 60% of its listed cost.
- Physical attack, magic power, defense, maximum health, attack speed and movement speed bonuses affect the player hero.
- Current item names and prices are original prototype placeholders, not copied game item assets or branding.

## Unity setup
1. Open the repository in Unity 2022.3 LTS with Android Build Support installed.
2. Use **Legends of Heroes → Create Lobby Scene**.
3. Use **Legends of Heroes → Create Practice Arena Scene**.
4. Open `Assets/Scenes/Lobby.unity` and press Play.
5. Select a hero, enter Practice Arena, then open EQUIPMENT to purchase items.

## Still in development
- Full online 5v5 networking, matchmaking and server-authoritative match state
- Advanced lane strategy and competitive bot AI
- Complete objective presentation, balanced item economy and polished match HUD
- Rigged hero animation, production-quality character models, polished VFX and sound
- Server-authoritative accounts, currency, purchases and progression
- Android APK export

This is an early gameplay prototype. The code has not been compiled or tested in Unity in this environment, and no APK has been exported. Local PlayerPrefs and local match economy are prototype-only and are not suitable for competitive or real-money transactions. The arena and gameplay are inspired by the general three-lane mobile MOBA genre; all project characters, names, models and assets are intended to remain original.


### Match HUD and replay
- Added a compact landscape-friendly match HUD with elapsed match time, Blue/Red core health percentages, and the player's live match gold.
- Added core-destruction victory/defeat detection and a Play Again action that reloads the active practice scene.
- The HUD is attached automatically by `PracticeArenaBootstrap`.


### Hero match progression
- Added match-only hero XP and levels from 1 to 15. The player gains XP for defeating lane minions, enemy heroes, and structures.
- Each level increases the player's damage by 3.5%; XP thresholds rise as the match progresses.
- The match HUD now shows the player's level and an XP progress bar, including a MAX-level state.
- This progression is currently local to the offline practice match and is not a server-authoritative ranked progression system.

## Scaling lane waves

Practice matches now spawn four minions per lane for each team every 25 seconds. Every third wave adds a slower, tougher siege minion that deals increased structure pressure. Minion health and damage gradually scale with wave number (capped), so later waves become more threatening without immediately overwhelming the opening minutes. This remains an offline prototype system; wave balance and pathing still need Unity playtesting.

## Improved practice-match bot AI

Offline 5v5 bots now receive separate lane destinations instead of all marching toward the same point. Bots acquire nearby enemies, prioritize heroes in local skirmishes, assist when an enemy threatens an allied structure, use skills more often during combat, and retreat toward their spawn area at low health. They recover health near home and rejoin the lane after recovering. This is prototype decision-making, not server-authoritative competitive AI; bot pathing, lane assignment, and combat balance still require Unity playtesting.

## Live match minimap

The practice-match HUD now draws a compact top-right minimap with the three lane routes, river, allied and enemy heroes, minions, defensive towers, team cores, and neutral jungle objectives. The selected player hero is highlighted in white. The minimap updates from live world positions and scales with screen width for landscape mobile layouts. Visual sizing and readability still need testing on actual Android aspect ratios.

## Procedural hero rig and combat animation

The generated fallback heroes now use articulated capsule-based arm and leg assemblies instead of static limb shapes. A lightweight `HeroAnimationDriver` adds a movement gait, idle torso motion, attack swing, and skill pose. `HeroCombat` triggers the attack and skill animation hooks. These are procedural prototype animations, not authored skeletal rigs or final character art; custom hero prefabs still need their own animation controllers.

## Hero-specific ability effects

The three skill slots now trigger lightweight procedural visual effects. Each hero has a distinct spell color, with an expanding ground ring and burst particles. Nyx's first skill adds a shadow-rift slash, while Lyra's ultimate adds arcane marker pillars. Effects self-clean after a short duration to limit scene clutter. These are prototype VFX built from Unity runtime components; final authored effects, pooling, and Android GPU profiling remain future work.

## Combat animation and attack feedback

Basic attacks now show short melee arcs for Auren, Nyx, and Bram, while Kael and Lyra launch lightweight visual projectiles. Skill 1 for Kael and Lyra also displays a projectile cue. Combatants with `HeroAnimationDriver` play a brief hit reaction when damaged. Damage remains handled by the existing combat system; these visuals are feedback only. Projectile timing is not yet synchronized with authoritative hit validation, and the system still needs Unity compilation, pooled effects, and Android profiling.

## Directional skill aiming

The mobile practice HUD includes a dedicated right-side aim joystick. Drag it toward an enemy direction, then tap Skill 1, Skill 2, or Ultimate. Skills prioritize valid enemies inside the aim cone and range; if none are in the cone, combat falls back to the current target-lock / nearest-target behavior. The aim direction is relative to the camera yaw and remains selected after releasing the joystick. The camera-look drag area is kept separate from the aim stick.



## Combat feedback HUD

The practice match now adds lightweight world-projected health bars for heroes, minions, and structures, floating damage numbers, and an optional skill-range preview ring. Use the RANGE button to toggle the preview; tapping a skill button updates the preview radius to that skill's configured targeting range. Damage popups expire automatically and are capped to a small active list to limit mobile overhead.


## 3D hero selection showcase

The HUB > HEROES page now includes a live rotating 3D preview of the currently selected hero, plus the hero's role and ability names. Selecting an unlocked hero refreshes the showcase. The preview uses an isolated render camera and render texture; the camera is disabled when leaving the Heroes page to avoid unnecessary rendering on the other hub tabs.


## Hero roster filters and ability details

The HUB > HEROES screen now has role filters for All, Vanguard, Assassin, Guardian, Mage, and Marksman. Each hero card has a VIEW action that updates the 3D showcase without changing the saved selection, and SELECT remains available only for free or owned heroes. The preview panel displays a short description of each hero's three current prototype abilities.


## Hero mastery progression

Each hero has independent, locally saved mastery XP and a mastery level from 1 to 10. Completing a practice match awards mastery XP based on match duration, the player's match level, and a victory bonus. The match result panel shows the earned XP, and the hero showcase displays that hero's mastery level and progress toward the next level. This is a local prototype progression system; it is not server-authoritative or synchronized between devices.


## Hero skins and cosmetic effects

The hero showcase now previews the currently equipped skin. Each of the five original heroes has a Celestial alternate skin available for 1,500 local demo Diamonds. Players can unlock it from the hero preview or the shop, equip it, and switch back to the default appearance at any time. Celestial skins recolor armor and clothing and add a lightweight ambient particle effect. The equipped skin is saved locally per hero and is applied to the player's practice-match character. These are prototype palette-based cosmetics, not separate authored 3D character models; ownership and currency are local-only and not server-authoritative.


## Skin rarity tiers

The skin system supports Default, Celestial, Epic, Collector, and Event tiers for all five current heroes. Epic skins cost 599 Diamonds. Collector and Event skins are reserved for limited-time event rewards and are not directly purchasable. No event-token grind or event-progression track is included. Celestial skins are never sold and unlock only after reaching hero mastery level 10. The hub shop uses Diamonds for heroes and Epic cosmetics; match-only equipment gold remains separate. These are procedural recolor-and-particle prototypes, not unique authored 3D meshes or bespoke animations. Currency, ownership, event progress, and mastery are local prototype data, not server-managed live services.


## Skin tiers

- **Elite**: 299 Diamonds per hero; available directly in the Shop and never included in the lucky draw.
- **Epic**: 599 Diamonds per hero; available in the Shop and also remains a very rare lucky-draw reward (0.3% per hero).
- **Collector** and **Event**: reserved for event-exclusive unlock paths.
- **Celestial**: redeemable for 1,500 Celestial Coins.

Elite skins have their own visual palette and can be equipped from the hero preview. All skin ownership is currently stored locally on the device.

## Celestial lucky draw

Each roll costs 50 demo Diamonds and randomly awards one reward:
- Celestial Coins: 1 coin (20.4%), 3 (19.2%), 4 (16.8%), 5 (14.4%), 9 (9.6%), or 10 (6.6%).
- Emotes: Victory Salute (5%), Mystic Laugh (3%), or MVP Spotlight (2%).
- Recall effects: Celestial Return, Starlight Gate, or Royal Portal (0.5% each).
- Epic hero skins: Auren Solar Paladin, Nyx Void Dancer, Bram Ironwood Colossus, Lyra Starweaver, and Kael Ember Ranger (0.3% each).

Duplicate emote, recall, or Epic skin drops convert into 5 Celestial Coins. Collector and Event skins remain limited-time event rewards; Celestial skins remain redeemable for 1,500 Celestial Coins. These are local prototype probabilities and ownership records; no real-money transactions are involved.

## Skin signature combat effects

Equipped skins now add a matching cosmetic accent during play: a small colored impact burst on basic attacks, a larger expanding signature ring and particle burst when using skills, and a more noticeable elimination flourish when the player defeats an enemy. Epic effects use violet, Collector effects use gold, Event effects use emerald, and Celestial effects use cyan; default heroes use their individual hero accent colors. The effects are cosmetic and do not change hit detection, damage, cooldowns, or gameplay balance. Effects are short-lived and rate-limited to reduce clutter and mobile overhead. These are procedural Unity particle and line-renderer prototypes; visual tuning, pooling, sound design, and Android GPU profiling still require Unity testing.
