# Instructions: Move Buttons from Chess Scene to MainMenu Scene

## Quick Method (Recommended):

1. **Open Unity Editor**

2. **Open Chess.unity scene**

3. **Select and copy all buttons:**
   - In Hierarchy, find the Canvas
   - Select these GameObjects (hold Ctrl/Cmd to multi-select):
     - "New White Game" (Play White button)
     - "New Black Game" (Play Black button) 
     - "Player vs Player"
     - "AI vs AI"
     - "Export"
     - "Quit"
   - Copy them (Ctrl+C / Cmd+C)

4. **Open MainMenu.unity scene**

5. **Set up MainMenu scene:**
   - If Canvas doesn't exist: Right-click Hierarchy > UI > Canvas
   - Right-click Hierarchy > Create Empty
   - Name it "MainMenuController"
   - Add Component > Chess.Game.MainMenu (search for MainMenu)

6. **Paste the buttons:**
   - Select the Canvas in MainMenu scene
   - Paste (Ctrl+V / Cmd+V)
   - The buttons should appear as children of Canvas

7. **Reconnect buttons to MainMenuController:**
   For each button:
   - Select the button
   - In Inspector, find "Button" component
   - Expand "On Click ()" section
   - Remove the old event (click "-")
   - Click "+" to add new event
   - Drag MainMenuController from Hierarchy to the object field
   - Select the appropriate method:
     - **Play White** button → `Chess.Game.MainMenu > PlayWhite()`
     - **Play Black** button → `Chess.Game.MainMenu > PlayBlack()`
     - **Player vs Player** button → `Chess.Game.MainMenu > PlayHumanVsHuman()`
     - **AI vs AI** button → `Chess.Game.MainMenu > PlayAIVsAI()`
     - **Export** button → `Chess.Game.MainMenu > ExportGame()` (or remove if not needed)
     - **Quit** button → `Chess.Game.MainMenu > QuitGame()`

8. **Set MainMenu as startup scene:**
   - File > Build Settings
   - If MainMenu isn't listed, click "Add Open Scenes"
   - Drag MainMenu to index 0 (top of list)

9. **Remove buttons from Chess scene:**
   - Open Chess.unity again
   - Select and delete the button GameObjects from Canvas
   - Save the scene

10. **Test:**
    - Press Play
    - MainMenu should load first
    - Click buttons to test they load Chess scene correctly

## Done!

All buttons should now be in MainMenu scene and working correctly!






