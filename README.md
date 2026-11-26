# Procedural Terrain Generator

An interactive procedural terrain generator built with Unity. Hills and valleys are generated from Perlin noise entirely in code, the landscape continuously flows in real time, and a pause menu with sliders lets you reshape the terrain while it runs.

## Demo Video

https://github.com/user-attachments/assets/708d2285-7a23-4853-b63e-e477d137d5f0

## Overview

Instead of sculpting a terrain by hand, this project builds one from a two-dimensional height map calculated with Perlin noise, a kind of "smooth randomness" that produces natural-looking hills and valleys. The map is constantly shifted along one axis, so the landscape appears to scroll forward. A menu lets you pause the simulation and change how tall and how large the hills are.

## Features

- **Procedural generation** – The terrain heights are calculated from Perlin noise at runtime
- **Random seeds** – Every run starts from a random position in the noise field, so each landscape is unique
- **Animated terrain** – The offset moves over time, creating an endless flowing landscape
- **Pause menu** – Press `Esc` or the on-screen button to pause, resume or quit
- **Settings menu** – Sliders change the terrain depth (height) and scale (size of hills) while playing
- **UI built in Unity** – Buttons, panels and sliders styled with colors for normal, hover and pressed states

## Controls

| Input              | Action                              |
|--------------------|-------------------------------------|
| Esc                | Pause or resume                     |
| Menu button        | Open the pause menu                 |
| Resume / Settings / Quit | Pause menu options            |
| Depth slider       | Change the height of the terrain    |
| Scale slider       | Change the size of the hills        |
| Back button        | Return to the game                  |
