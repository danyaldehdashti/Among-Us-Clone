# Among Us Clone — Unity Client & Custom C# Master Server

A full-stack multiplayer social deduction game (**The Clue**) built in **Unity (C#)** using **Mirror Networking**, paired with a custom standalone **C# Master Server** handling authentication, matchmaking, player inventories, and server orchestration.

## Architecture

```mermaid
flowchart LR
    Client["Unity Client (Mirror + A* Pathfinding)"] <-->|Auth / Matchmaking / Inventory| Master["The_Clue_Master_Server (C#)"]
    Master -->|Spawns / Tracks| Room["Dedicated Mirror Game Server"]
    Client <-->|Real-time Gameplay Sync| Room
```

## Key Components

- **Custom C# Master Server (`The_Clue_Master_Server/`):**
  - Matchmaking queue & room lifecycle (`MatchMaker/`, `Match.cs`, `MatchRequest.cs`).
  - Encrypted authentication & credential security (`PasswordHashing.cs`, `PrivatePublicEncryption.cs`, `AuthenticationHelper.cs`).
  - Persistent player progression & cosmetics (`DailyReward.cs`, `Friend.cs`, `InventorySerializer.cs`, `ItemsManager.cs`).
- **Unity Multiplayer Client (`The_Clue_Mirror/`):**
  - Real-time client-server state synchronization via **Mirror**.
  - AI/bot navigation with **A* Pathfinding Project** and dynamic **Field of View** visibility.
  - Telemetry & monetization hooks (**GameAnalytics**, **Google Mobile Ads**, **RTLTMPro**).

## Repository Structure

- `The_Clue_Master_Server/` — Custom C# backend, matchmaking, encryption, and serialization.
- `The_Clue_Mirror/` — Main Unity client project.
- `The_Clue_Mirror_Build/` — Dedicated build/server-ready Unity configuration.
