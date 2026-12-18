# LEGENDS OF HEROES

Original 3D mobile MOBA made with Unity and C#.

## Targets
- Android phones and tablets, landscape orientation
- Touch-first UI and controls
- Offline practice against AI; online multiplayer planned
- Stylized, detailed 3D art with non-blocky heroes and environments

## Current source foundation
- Local prototype wallet (Gold, Tickets, Hero Fragments)
- Hero/cosmetic shop catalog and purchase flow
- Daily login reward and mission progress/claim logic
- Five original hero definitions: Auren, Nyx, Bram, Lyra, and Kael
- Hero selection tab with locally persisted selection and shop ownership checks
- Practice arena movement controller and Android touch HUD (left movement stick, right camera drag, three ability input buttons)
- Editor scene generators for the lobby and practice arena

These are local prototype systems, not a finished online service. Do not use local PlayerPrefs for competitive currency or purchases in production. Server-authoritative accounts, purchases, matchmaking, and multiplayer are not implemented.

## Unity setup
1. Install a Unity LTS release with Android Build Support.
2. Open this repository as a Unity project.
3. Create a scene and add the required manager components.
4. Set Player Settings > Resolution and Presentation > Default Orientation to Landscape.
5. Build for Android after adding your own original art, scenes, and gameplay.

## Original IP
Use original heroes, names, maps, models, audio, and branding. Do not copy assets from other games.

## Status
Early C# source foundation. The generated practice arena is a controller/UI test space, not a complete MOBA match. Hero models, ability effects, minions, towers, combat, AI opponents, matchmaking, and network multiplayer are still outstanding. Not yet compiled, tested, or exported as an APK.
