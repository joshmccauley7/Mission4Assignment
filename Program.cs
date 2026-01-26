// The “Driver” class (the Program.cs class with the main method where the program begins) will:
using System;
using Mission4Assignment;
GeneralGameplay gg = new GeneralGameplay();

// Welcome the user to the game 
Console.WriteLine("Welcome to Tic Tac Toe!");

// Create a game board array to store the players’ choices (one string array with 9 elements)
string[] board = { "0", "1", "2", "3", "4", "5", "6", "7", "8" };
gg.DisplayBoard(board);

// Ask each player in turn for their choice and update the game board array
// print the board after each choice, and check for a winner after each choice

bool isWinner = false;
int turns = 0;

while (isWinner == false)
{
    // Ask Player X for their choice
    Console.WriteLine("Player X, please enter your choice (0-8): ");
    string playerXChoice = Console.ReadLine();
    int choiceX = int.Parse(playerXChoice);
    board[choiceX] = "X";
    Console.WriteLine(string.Join(", ", board));
    gg.DisplayBoard(board);
    isWinner = gg.GameWinner(board);
    turns++;
    // Check for a winner
    if (isWinner)
    {
        Console.WriteLine("Player X wins!");
        break;
    }
    // Check for a tie
    if (turns >= 9 && isWinner == false)
    {
        Console.WriteLine("The game is a tie!");
        break;
    }
    // Ask Player O for their choice
    Console.WriteLine("Player O, please enter your choice (0-8): ");
    string playerOChoice = Console.ReadLine();
    int choiceO = int.Parse(playerOChoice);
    board[choiceO] = "O";
    gg.DisplayBoard(board);
    isWinner = gg.GameWinner(board);
    turns++;
    // Check for a winner
    if (isWinner)
    {
        Console.WriteLine("Player O wins!");
    }
}