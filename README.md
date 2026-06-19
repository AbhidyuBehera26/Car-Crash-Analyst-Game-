# Crash Analyst — Final Year Project

## What is this?

Crash Analyst is a first-person forensic investigation game built in Unity. The idea behind it came from wanting to make something a bit different — instead of shooting things or collecting coins, you're actually investigating a car crash scene using real diagnostic tools.

You play as a crash investigator who arrives at a garage and has to figure out what went wrong with the vehicle before the accident happened. You do that by using four different analysis tools, each one giving you a different piece of the puzzle.

---

## How the game works

When you start the game, you get a briefing screen explaining the situation. Once you accept the mission, you're free to walk around the garage environment. There's a dashboard button on screen that opens up your investigation toolkit.

The four tools you have access to are:

**OBD-II Terminal** — this connects to the car's onboard computer and runs a diagnostic scan. It shows a live terminal that types out the results line by line, just like a real diagnostic interface would. At the end it tells you there are 4 fault codes to investigate.

**DTC Decrypter** — this is where you enter the fault codes found by the OBD scan. You type in a code like P0300 or C0200 and it tells you exactly what it means and how it relates to the crash. There are four codes hidden across the investigation.

**CAN Bus Network** — this shows you the car's internal network of control modules. You can click on each one (ECM, TCM, BCM, ABS) to see what data they were sending before the crash. The ABS module is the most important one — it was completely offline.

**BlackBox Recorder** — this is probably the most visual tool. It has a timeline slider that lets you scrub through the final 5 seconds before impact. As you move through the timeline, the speed, RPM, throttle and brake readings update to show exactly what the car was doing moment by moment.

Once you've opened all four tools, the game shows you a completion screen wrapping up the investigation.

---

## Controls

- **WASD** — move around
- **Mouse** — look around
- **Dashboard button** (on screen) — opens the investigation tools
- **ESC** — closes the dashboard
- **Close buttons** inside each panel — go back to the main dashboard

---

## What I built

The project is a Unity game using the UI Toolkit system (UXML + USS) for all the interface panels. The garage environment was set up using Unity's Starter Assets for the player controller, and I used a 3D garage scene with a car model as the main environment.

The scripts I wrote handle:
- All four diagnostic tool panels and their logic
- The mission briefing and progression system
- Background music that persists across scenes
- The main menu with scene loading

---

## Tools and tech used

- Unity (2022 LTS)
- C# scripting
- Unity UI Toolkit (UXML / USS)
- Unity Starter Assets (third person controller)
- Blender (garage environment)

---

## How to open it

1. Clone this repository
2. Open the folder in Unity Hub
3. Open the **Main Menu** scene first
4. Press Play

Make sure you're using Unity 2022.3 LTS or later or some UI Toolkit features might not work properly.

---

## Project structure

```
Assets/
  Simple Garage/
    Scripts/        ← all the C# game logic
    Scenes/         ← the garage scene and main menu
    UI Toolkit/     ← UXML and USS files for the panels
    Models/         ← 3D assets
  StarterAssets/    ← Unity's third person controller
```

---

## Notes

This was my final year project for my Computer Science degree at UCD. The concept was to make forensic vehicle investigation feel like an actual interactive experience rather than just reading from a screen. The four tools (OBD, DTC, CAN Bus, BlackBox) are all based on real systems that crash investigators use, just simplified for a game context.

It was a fun project to build — definitely learned a lot about Unity's UI Toolkit which is quite different from the old Unity UI system.
