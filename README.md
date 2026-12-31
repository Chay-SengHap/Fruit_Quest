# Fruit Quest

Fruit Quest is a 2D game made with Unity and C#. You play through two levels, jumping across platforms and picking up fruit along the way. To finish each level, collect every fruit and then reach the finish point.

## Game and demo

- [Download the Windows game](https://drive.google.com/file/d/10ezqu7sTd4hYNbfi0JfYYWrlvWiCzhra/view?usp=sharing)
- [Watch the video demo](https://drive.google.com/file/d/1v5TeWseWcFnStYgUDIoQqARc07IL5lPS/view?usp=sharing)

## How to play

You start with three hearts. Each time you pick up a fruit, you earn points. The fruit counter shows how many you have found and how many are in the level. For example, if it shows **4/5**, you still have one fruit to find before you can finish.

Watch out for traps as you move. A hit pushes you back and costs one heart. If you lose all three hearts, the game ends.

| Key | What it does |
| --- | --- |
| A | Move left |
| D | Move right |
| Space | Jump. Let go early for a shorter jump. |
| Esc | Pause or resume the game. |

You can also jump off a wall. When your character starts sliding down one, press **Space** to push away from it.

## Run the game on Windows

1. Download the game using the build link above.
2. If it comes as a ZIP file, extract the whole folder.
3. Open the folder and run **Fruit_Quest.exe**. Keep the other files beside it so the game can load them.

## How the code works

The C# scripts are in [Assets/Scripts](Assets/Scripts). A good way to follow the code is to look at what happens when you pick up one fruit.

1. [FruitCollectible.cs](Assets/Scripts/Collectibles/FruitCollectible.cs) checks whether the player touched the fruit. It plays the pickup animation and makes sure the same fruit can only count once.
2. [GameManager.cs](Assets/Scripts/GameManagement/GameManager.cs) adds one to the fruit count, adds the fruit's points to your score, and tells the screen that the numbers have changed.
3. [HUDManager.cs](Assets/Scripts/UI/HUDManager.cs) shows the new score and fruit count. It also updates the hearts when you take damage.
4. Later, when you reach the finish, [WinPoint.cs](Assets/Scripts/WinPoint.cs) asks the game manager to check your fruit count. If any fruit is missing, the level stays open so you can go back for it.

Two other scripts handle movement and hits. [PlayerController.cs](Assets/Scripts/PlayerController.cs) reads your keys, moves the character, and checks when you touch the ground or a wall. [Trap.cs](Assets/Scripts/Trap.cs) tells the player script when a trap hits you. The player script then pushes the character away and gives you a short time to move before another hit can hurt you.

## Open the project in Unity

1. Open Unity Hub and add the **Fruit_Quest** folder. Choose the folder that contains **Assets**, **Packages**, and **ProjectSettings**.
2. Open the project with Unity **6000.3.8f1**, the version used for this game.
3. In the Project window, open **Assets/Scenes/MainMenu_Hab.unity**.
4. Press **Play** at the top of the editor to start from the main menu.

To explore how a level was built, open **level 1** or **level 2** in [Assets/Scenes](Assets/Scenes). Select a fruit in the scene to see its points in the Inspector. The game counts the fruit when the level starts, so adding another fruit also changes how many the player needs to collect.
