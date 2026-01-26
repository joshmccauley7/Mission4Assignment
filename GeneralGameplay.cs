using System;
using System.Collections.Generic;
using System.Text;

namespace Mission4Assignment
{
    internal class GeneralGameplay
    {
        public void DisplayBoard(string[] gameBoard)
        { 
            Console.WriteLine($"{gameBoard[0]}|{gameBoard[1]}|{gameBoard[2]}");
            Console.WriteLine("----------------");
            Console.WriteLine($"{gameBoard[3]}|{gameBoard[4]}|{gameBoard[5]}");
            Console.WriteLine("----------------");
            Console.WriteLine($"{gameBoard[6]}|{gameBoard[7]}|{gameBoard[8]}");

        }


        public bool GameWinner(string[] gameBoard)
        {
            bool winner = false;
            List<string> combinations = new List<string>()
            {
                "036",
                "147",
                "258",// Vertical
                "012",
                "345",
                "678",// Horizontal
                "048",
                "246" // Diagonal
            };
            foreach (string combination in combinations)
            {
                int pos0 = combination[0] - '0';
                int pos1 = combination[1] - '0';
                int pos2 = combination[2] - '0';

                if (gameBoard[combination[pos0]].ToString() == 'X'.ToString() &&
                    gameBoard[combination[pos1]].ToString() == 'X'.ToString() &&
                    gameBoard[combination[pos2]].ToString() == 'X'.ToString())
                {
                    winner = true;
                }
                else if (gameBoard[combination[pos0]].ToString() == 'O'.ToString() &&
                         gameBoard[combination[pos1]].ToString() == 'O'.ToString() &&
                         gameBoard[combination[pos2]].ToString() == 'O'.ToString())
                {
                    winner = true;
                }
            }
            return winner;
        }
    }
}
