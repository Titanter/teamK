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

<<<<<<< HEAD
    //Gets input from human
=======
>>>>>>> 4eb5442f438b0367f04de6011ef5cedf18ba6f4e
    class HumanPlayer : Player
    {
        public int ChooseMove(Board board)
        {
            Board TempBoard = board.Copy();
            Console.WriteLine(TempBoard);

            int column = 0;
<<<<<<< HEAD
            bool valid = false;
            while (!valid)
=======

            while (column == 0)
>>>>>>> 4eb5442f438b0367f04de6011ef5cedf18ba6f4e
            {
                Console.WriteLine("Select a column to play in (from 1-7):");
                ConsoleKeyInfo input = Console.ReadKey();

                if (char.IsDigit(input.KeyChar) && int.Parse(input.KeyChar.ToString()) >= 1 && int.Parse(input.KeyChar.ToString()) <= 7)
                {
                    column = int.Parse(input.KeyChar.ToString());
<<<<<<< HEAD
                    valid = TempBoard.PlayIfLegal(Piece.BLACK, int.Parse(input.KeyChar.ToString())-1);
=======
>>>>>>> 4eb5442f438b0367f04de6011ef5cedf18ba6f4e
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

<<<<<<< HEAD
    //Plays in a given column, and then moves to the next one if it's full
=======
>>>>>>> 4eb5442f438b0367f04de6011ef5cedf18ba6f4e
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
<<<<<<< HEAD
                legal = TempBoard.PlayIfLegal(Piece.BLACK, choice-1);
                if (legal) break;
=======
                legal = TempBoard.PlayIfLegal(Piece.BLACK, choice);

>>>>>>> 4eb5442f438b0367f04de6011ef5cedf18ba6f4e
                choice++;

                if (choice == 8)
                {
                    choice = 1;
                }
            }

<<<<<<< HEAD
            return choice - 1;
        }
    }

    //Plays in random spot
=======
            choice--;

            return choice - 1;

        }
    }

>>>>>>> 4eb5442f438b0367f04de6011ef5cedf18ba6f4e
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
<<<<<<< HEAD
                choice = r.Next(7);
                legal = TempBoard.PlayIfLegal(Piece.BLACK, choice);
            }

            return choice;
=======
                choice = r.Next(6) + 1;
                legal = TempBoard.PlayIfLegal(Piece.BLACK, choice);
            }

            return choice - 1;
>>>>>>> 4eb5442f438b0367f04de6011ef5cedf18ba6f4e

        }


    }

}
