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
}
