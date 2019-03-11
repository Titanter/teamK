using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConnectFour;

namespace Players
{
    interface Player
    {
        int ChooseMove(Board board);

        //add exception to throw if board is full

    }
    
    //Gets input from human
    class HumanPlayer : Player
    {
        public int ChooseMove(Board board)
        {
            Board TempBoard = board.Copy();
            Console.WriteLine(TempBoard);

            int column = 0;

            bool valid = false;
            while (!valid)
            {
                Console.WriteLine("Select a column to play in (from 1-7):");
                ConsoleKeyInfo input = Console.ReadKey();

                if (char.IsDigit(input.KeyChar) && int.Parse(input.KeyChar.ToString()) >= 1 && int.Parse(input.KeyChar.ToString()) <= 7)
                {
                    column = int.Parse(input.KeyChar.ToString());
                    valid = TempBoard.PlayIfLegal(Piece.BLACK, int.Parse(input.KeyChar.ToString())-1);
                    Console.WriteLine(" ");
                }
                else
                {
                    Console.WriteLine(" ");
                    Console.WriteLine("Invalid input");
                }
            }

            return column - 1;

        }
    }
    
    //Plays in a given column, and then moves to the next one if it's full
    class FixedPlayer : Player
    {
        private int col;

        public FixedPlayer(int col)
        {
            this.col = col;
        }

        public int ChooseMove(Board board)
        {
            Board TempBoard = board.Copy();

            int choice = this.col;

            bool legal = false;

            while (!legal)
            {
                legal = TempBoard.PlayIfLegal(Piece.BLACK, choice-1);
                if (legal) break;
                choice++;

                if (choice == 8)
                {
                    choice = 1;
                }
            }
            
            return choice - 1;
        }
    }

    //Plays in random spot

    class RandomPlayer : Player
    {
        public int ChooseMove(Board board)
        {
            Board TempBoard = board.Copy();

            int choice = 0;

            bool legal = false;

            while (!legal)
            {
                Random r = new Random();

                choice = r.Next(7);
                legal = TempBoard.PlayIfLegal(Piece.BLACK, choice);
            }

            return choice;


        }


    }

}
