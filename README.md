# Crash Analyst

A first-person forensic investigation game built in Unity (C#). You play a crash investigator who arrives at a garage and works out what failed in the vehicle before the accident, using four simplified diagnostic tools.

Final-year project, BSc Computer Science with Data Science, University College Dublin.

## How it works

The game opens with a mission briefing: approach the damaged vehicle, open the Diagnostic Tablet, connect over OBD-II, then use the other tools to find evidence of sabotage or mechanical failure. Once you accept the mission, you walk around the garage and open the Vehicle Diagnostic Suite from an on-screen button.

The four tools are simplified versions of systems real crash investigators use:

- **OBD II Connection:** runs a diagnostic scan and prints the results line by line, ending with 4 fault codes to investigate.
- **DTC Analysis:** you enter a fault code (for example P0300 or C0200) and it explains what the code means and how it relates to the crash. Four codes are hidden across the investigation.
- **CAN Bus Network:** shows the car's control modules (ECM, TCM, BCM, ABS). Click each one to see what it was sending before the crash. The ABS module is the key one: it was offline.
- **BlackBox Data:** a timeline slider that lets you scrub through the last 5 seconds before impact, with speed, RPM, throttle and brake readings updating as you move. The values are scripted for the scenario.

Once you have opened all four tools, a completion screen wraps up the investigation.

## Controls

| Input | Action |
|---|---|
| On-screen joysticks (or WASD and mouse) | Move and look around |
| Diagnostic Tablet button | Open the investigation tools |
| ESC | Close the dashboard |
| Close buttons inside each panel | Return to the main dashboard |

## What I built

The interface uses Unity UI Toolkit (UXML and USS). My scripts handle:

- The logic for all four diagnostic panels
- The mission briefing and progression system
- Background music that persists across scenes
- The main menu and scene loading

I assembled the garage environment from free third-party assets and modelled some of the props myself in Blender. See Credits below.

## Tech

Unity 6.3 LTS, C#, Unity UI Toolkit (UXML/USS). Some props modelled in Blender.

## Run it

1. Clone this repository.
2. Open the folder in Unity Hub with Unity 6.3 LTS (6000.3) or later.
3. Open the **MainMenu** scene and press Play.

## Project structure

```
Assets/
  Simple Garage/
    Scripts/        C# game logic
    Scenes/         garage scene and main menu
    UI Toolkit/     UXML and USS files for the panels
    Models/         3D assets
  StarterAssets/    Unity's first-person player controller
```

## Credits

I assembled the garage environment from free third-party assets (including Unity's Starter Assets for the player controller) and modelled some of the props myself in Blender. The gameplay code, diagnostic tools and interface are my own work.
## What I learned

Unity UI Toolkit works quite differently from the older Unity UI system. Building the four tools taught me how to keep UI layout (UXML/USS) separate from game logic.
