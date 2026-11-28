Wooden XO

A two-player Tic Tac Toe game built with C# and Windows Forms, featuring a custom-drawn wooden board. Developed as a hands-on practice project for working with WinForms controls and GDI+ drawing.

Features

* Two Players: X and O play on the same computer, with a label showing whose turn it is.
* Custom Wooden Board: The board, cells, and pieces are drawn from scratch using GDI+ (shadows, gradients, and highlights).
* Win and Draw Detection: Checks rows, columns, and both diagonals, and detects a draw when the board is full.
* Score Board: Tracks X wins, O wins, and draws across games.
* Invalid Move Warning: Clicking an occupied cell shows a warning message.
* New Game: Resets the board while keeping the score.

Controls & Concepts Applied

* Language: C#
* Framework: .NET (Windows Forms)
* Custom Control: A WoodenBoard class inherited from Control, with overridden OnPaint and OnMouseClick
* Events: A custom MoveMade event connects the board to the form
* Graphics: GDI+ drawing with Graphics, Pen, and LinearGradientBrush
* Form Controls: Label and Button, created and positioned in code
* 2D Array: Stores the state of the board

How to Run the Project

1. Clone this repository:

git clone https://github.com/YossefHussien/XO-Game.git

2. Open the .sln file in Visual Studio.
3. Build and run the project.
