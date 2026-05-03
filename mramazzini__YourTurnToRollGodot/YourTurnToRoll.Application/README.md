

# Your Turn To Roll

A turn-based game framework designed for both CLI and future UI implementation. This project is built in **.NET C#**, following a **layered architecture** to keep dependencies structured and maintainable.

## Table of Contents
- [Overview](#overview)
- [Installation](#installation)
- [Usage](#usage)
- [Architecture](#architecture)
    - [Registry](#registry)
    - [Factories](#factories)
    - [Managers](#managers)
    - [Services](#services)
    - [Listeners](#listeners)
- [Contributing](#contributing)
- [License](#license)

---

## Overview

Your Turn To Roll is a **modular** and **extensible** game framework designed with **scalability** in mind. It currently supports **command-line interactions**, with a plan to integrate with **Unity for UI-based gameplay**.

Key Features:
- Turn-based action handling
- Flexible data models
- Event-driven architecture
- Dependency injection for modularity
- Easily extendable with new mechanics

---

## Installation

### Prerequisites:
- [.NET SDK](https://dotnet.microsoft.com/en-us/download)
- Godot v 4.3

### Steps:
1. Clone the repository:
   +++
   git clone https://github.com/mramazzini/your-turn-to-roll.git
   cd your-turn-to-roll
   +++
2. Restore dependencies:
   +++
   dotnet restore
   +++
3. Run the game:
   +++
   dotnet run
   +++

---

## Usage

### Running in CLI Mode:
Execute the program with:
+++
dotnet run
+++
The game will prompt for commands, handling turns dynamically.

---

## Architecture

This project follows a **layered design pattern**, separating concerns into **Application**, **Services**, and **Core** layers. Below are explanations for each major system.

---

### Registry
The Registry acts as a **centralized store** for objects that need global access. They allow you to read the store through an associated enum.

```IRegistry<SpeciesType, ISpecies> speciesRegistry``` represents the speciesRegistry, and can be injected throughout the application to retrieve data on any species like so:
```speciesRegistry.GetInstance(SpeciesType.Human)```

---

### Factories
Factories handle the **creation of instances of game objects**, ensuring they are initialized correctly. 
They are split into two types:
- `IFactory<TInstance>`
- `IRegistryFactory<TEnum, TInstance>`

`IFactory` are empty, and just states that this implementation intends to generate some object with a limited lifetime, represented by an `IInstance`. 

`IRegistryFactory` extends `IFactory`.   It containes a method `CreateFromRegistry`, that allows you to generate an instance from the associated registry.

---

### Managers
Managers are responsible for interacting with a single factory, holding the instances they produce, providing helper methods to interact with them in a more meaningful way. 

---

### Services
Services handle complex game mechanics. They interact with different managers, tieing them together to produce a comprehensive system of mechanics. 

Example:
- MapManager
- CreatureManager
- EncounterManager

All hold different instances, (a map, some creatures, and an encounters data), but CombatService has them interact with each other. 

This way, a creature does not concern itself with *where it is on a map*, just its status and stats, like its hp, abilities, etc. Its coordinates are stored in the service layer. 

Likewise, the map and its tiles does not care what creatures are on top of it.

---

### Listeners
Listeners live on the UI layer, providing a structure way to interact with the eventbus. They are initialized when the game begins, and will wait until an event is raised. They communicate with a controller, which will directly affect the ui.

### Controllers
Controllers provide methods to interact with the UI. Listeners access these methods in order to bridge the gap.

---

## Contributing

Want to contribute? Open a pull request or submit an issue.

---

## License

This project is licensed under the **MIT License**. See `LICENSE` for details.

---
