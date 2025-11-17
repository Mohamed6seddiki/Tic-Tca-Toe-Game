# Tic Tac Toe Game

A classic Tic Tac Toe (Noughts and Crosses) game built in C# using Windows Forms. This is a two-player desktop application with an intuitive graphical interface.

## Features

- **Two-Player Gameplay**: Play against another player on the same computer
- **Visual Game Board**: A 3x3 grid with clear visual representation of game state
- **Round Tracking**: Keeps track of which round you're on
- **Win Detection**: Automatically detects winning conditions (rows, columns, diagonals)
- **Draw Detection**: Recognizes when the board is full with no winner
- **Restart Functionality**: Easily reset the game and play again
- **Modern UI**: Vibrant purple gradient background with clear player indicator

## How to Play

1. **Start the Game**: Launch the application
2. **Player 1's Turn**: Player 1 is represented by **X** and goes first
3. **Player 2's Turn**: Player 2 is represented by **O**
4. **Take Turns**: Players alternate clicking on empty cells to place their symbol
5. **Win Condition**: Get three of your symbols in a row (horizontal, vertical, or diagonal)
6. **Game Over**: The game ends when someone wins or all cells are filled (draw)
7. **Restart**: Click the "restat 🔄" button to start a new round and keep playing

## Game Rules

- The game board is 3x3, totaling 9 cells
- Players alternate turns
- A player can only place their symbol in an empty cell
- The first player to get three in a row wins
- If all nine cells are filled and no one has won, it's a draw

## System Requirements

- Windows operating system
- .NET Framework 4.7.2 or higher
- Minimum 50 MB free disk space

## File Structure

```
Tic_Tac_Toe/
├── Form1.cs              # Main game logic and event handlers
├── Form1.Designer.cs     # UI component definitions
├── Form1.resx            # Form resources
├── Program.cs            # Application entry point
├── App.config            # Application configuration
├── Properties/
│   ├── Resources.resx    # Image and asset resources
│   ├── Settings.settings # Application settings
│   └── AssemblyInfo.cs   # Assembly metadata
└── Resources/
    ├── back.jpg          # Background image
    ├── X.png             # X symbol image
    ├── O.png             # O symbol image
    └── question-mark-96.png # Empty cell placeholder
```

## Controls

- **Mouse Click**: Click on any empty cell to place your symbol
- **Restart Button**: Click "restat 🔄" to start a new round
- **Window Close**: Close the window to exit the application

## Technical Details

- **Language**: C# (.NET Framework 4.7.2)
- **UI Framework**: Windows Forms
- **Architecture**: Single-form desktop application
- **Game Logic**: Turn-based with win/draw detection algorithms

## Author

Created as a learning project for Windows Forms development in C#.

---
## 📜 License

This project is open-source and free to use for educational or non-commercial purposes.

**Enjoy playing Tic Tac Toe!** 🎮
