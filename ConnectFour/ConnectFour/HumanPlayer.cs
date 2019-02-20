using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConnectFour;

namespace Players
{
    class HumanPlayer : Player
    {
        public int ChooseMove(Board board)
        {
            Board TempBoard = board.Copy();
            Console.WriteLine(TempBoard);

            int column = 0 ;

            while (column == 0)
            {
                Console.Write("Select a column to play in (from 1-7):");
                ConsoleKeyInfo input = Console.ReadKey();

                if (char.IsDigit(input.KeyChar) && int.Parse(input.KeyChar.ToString()) >= 1 && int.Parse(input.KeyChar.ToString()) <= 7)
                {
                    column = int.Parse(input.KeyChar.ToString());
                }
                else
                {
                    Console.Write("Invalid input");
                }
            }

            return column;

        }



    }
}
