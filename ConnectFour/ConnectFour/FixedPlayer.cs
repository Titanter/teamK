using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConnectFour;

namespace Players
{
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
                legal = TempBoard.PlayIfLegal(Piece.BLACK, choice);

                if (choice == 7)
                {
                    choice = 0;
                }

                choice++;
            }

            choice--;

            return choice;

        }



        }
}
