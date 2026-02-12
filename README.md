# Chess Game - Combined Unity 2D Chess

This is a combined chess game built in Unity 2D, featuring:
- **Player vs Player** mode
- **Player vs AI** mode  
- **AI vs AI** mode

## Features

- Full chess rules implementation (including castling, en passant, promotion)
- AI opponent with configurable difficulty
- Beautiful 2D graphics and themes
- Move highlighting and animations
- Game result detection (checkmate, stalemate, draws)

## Game Modes

### Player vs Player
Two human players take turns playing on the same computer.

### Player vs AI
Play against the AI. The human player plays as White by default.

### AI vs AI
Watch two AI opponents play against each other.

## Setup Instructions

1. Open the project in Unity (version 6000.2.6f2 or compatible)
2. The main game scene is `Assets/Scenes/Chess.unity`
3. To use game mode selection:
   - You can directly open the Chess scene and set the game mode in the GameManager component's inspector
   - Or create a menu scene (see below)

### Creating a Main Menu Scene

The MainMenu scene should contain all game mode buttons. To set it up:

1. **Open MainMenu.unity** in Unity Editor (or create it if it doesn't exist)
2. **Add a Canvas:**
   - Right-click in Hierarchy > UI > Canvas
   - This creates Canvas with EventSystem automatically
3. **Add MainMenu Controller:**
   - Right-click in Hierarchy > Create Empty
   - Name it "MainMenuController"
   - Add Component > Chess.Game.MainMenu
4. **Create Buttons:**
   For each game mode, create a button:
   - Right-click Canvas > UI > Button - TextMeshPro
   - Name and set text appropriately:
     - "Play White" button
     - "Play Black" button  
     - "Player vs Player" button
     - "AI vs AI" button
     - "Export" button (optional - mainly used in game)
     - "Quit" button
5. **Connect Buttons:**
   - Select each button
   - In Inspector, find "Button" component > "On Click ()"
   - Click "+" to add event
   - Drag MainMenuController to object field
   - Select the method:
     - Play White → `PlayWhite()`
     - Play Black → `PlayBlack()`
     - Player vs Player → `PlayHumanVsHuman()`
     - AI vs AI → `PlayAIVsAI()`
     - Export → `ExportGame()` (optional)
     - Quit → `QuitGame()`
6. **Set as Startup Scene:**
   - File > Build Settings
   - Add MainMenu scene
   - Drag it to index 0 (first scene)

**Note:** The buttons from Chess.unity can be copied and moved to MainMenu.unity, then reconnected to MainMenuController instead of GameManager.

## Controls

- **Left Click**: Select and move pieces
- **Right Click**: Cancel piece selection
- **E Key**: Export game to PGN (opens in browser)

## Credits

This project combines:
- Chess engine and AI from ChessAI-Unity-2D
- Player vs Player functionality adapted from Chess-main

All assets and core functionality are from the ChessAI-Unity-2D project.

