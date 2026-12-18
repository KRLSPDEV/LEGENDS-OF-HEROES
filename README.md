# LEGENDS OF HEROES

Original 3D mobile MOBA made with Unity and C#.

## Targets
- Android phones and tablets, landscape orientation
- Touch-first controls
- Offline practice foundation; online multiplayer is planned
- Original stylized fantasy heroes and environments

## Implemented prototype systems
- Local prototype wallet, hero/cosmetic shop, daily rewards and missions
- Five original hero definitions: Auren, Nyx, Bram, Lyra and Kael
- Home, Heroes, Shop and Events hub screens
- Three-lane fantasy MOBA arena generator: sculpted meadow terrain, stone lanes, river crossing, bridges, blue/red bases, defensive towers, jungle trees, shrines and rock boundaries
- Practice arena movement and Android touch HUD
- Basic attack input and three hero-specific ability slots
- Combatant health, team filtering, damage, healing and timed respawn
- Three red-team training rivals in the practice arena
- MLBB-style three-lane objective prototype: timed minion waves (melee and ranged), lane turrets with minion-priority targeting, and protected team cores
- Neutral jungle camps, Azure/Crimson Sentinel camps, Turtle and Lord bosses with aggro, attacks and respawn timers
- Sentinel and Turtle objective rewards: temporary team-wide damage and movement buffs
- Defeating Lord spawns an allied Lord unit that advances down the lane and pressures opposing units
- Offline 5v5 practice roster: player plus four allied bots against five enemy bots, with basic target selection, movement, attacks and skill use\n- Jungle objective rewards: Sentinel damage/movement buffs and Turtle team-wide temporary combat buff; rewards go to the nearest living hero's team when an objective is defeated\n- Lord lane-pressure prototype that advances along a configured lane path and damages nearby opposing units/structures\n- Offline 5v5 practice roster: player plus four allied bots against five enemy bots, with basic lane movement, target acquisition, attacks and ability use
- Minion movement along lane waypoints, automatic minion combat, turret health and core health
- Cooldowns for basic attacks and skills
- Runtime smooth-shape hero visual fallback (rounded forms, no cube/block character primitives); authored prefabs can replace these

## Combat prototype
- Basic Attack: automatically selects the nearest living enemy in range.
- Skill 1: hero-specific single-target move, strike or support action.
- Skill 2: area damage/support around the selected enemy.
- Ultimate: larger area effect with a longer cooldown.
- Auren: forward rush / impact / wide burst.
- Nyx: shadow lunge / multi-target burst / high-damage finisher.
- Bram: defensive heal / area strike / team-guardian style heal and burst.
- Lyra: arcane strike / area magic / large arcane burst.
- Kael: precision strike / ranged-style burst / heavy volley damage.

This is an early gameplay prototype. The practice arena now includes simple 5v5 bots, but their decision-making and lane strategy are basic prototypes, not competitive AI. The practice arena is an original MOBA-style map prototype; it is not a recreation of another game's map or assets. Skill effects are currently lightweight visual pulses and gameplay calculations, not final animated VFX. The runtime hero fallback is a simple stylized rounded-mesh stand-in, not a finished rigged AAA character model. Replace it with original, rigged, animated character assets for production quality.

## Unity setup
1. Open this repository in Unity 2022.3 LTS with Android Build Support installed.
2. Use **Legends of Heroes → Create Lobby Scene**.
3. Use **Legends of Heroes → Create Practice Arena Scene**.
4. Open `Assets/Scenes/Lobby.unity` and press Play.
5. Select a hero, enter the practice arena, approach a red training rival, then use ATTACK, SKILL 1, SKILL 2 or ULTIMATE.

## Not implemented yet
- Polished 5v5 match HUD, strategic lane assignments, advanced bot decision-making and balanced objective timing
- Advanced turret aggro rules, lane-specific Lord strategy and full objective presentation
- Matchmaking and online multiplayer
- Rigged hero animation, production character models, polished ability VFX and sound
- Server-authoritative accounts, currency, purchases and progression
- Android APK export

The code has not been compiled or tested in Unity in this environment, and no APK has been exported. Local PlayerPrefs are prototype-only and must not be used for competitive or real-money transactions.
