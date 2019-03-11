using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Players;

namespace ConnectFour
{
    class Game
    {
        Player player1;
        Player player2;
        Piece[,] blank =
            {
                {Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK, },
                {Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK, },
                {Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK, },
                {Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK, },
                {Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK, },
                {Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK, }
            };
        Board board;

        public Game (Player play1, Player play2)
        {
            this.player1 = play1;
            this.player2 = play2;
            this.board = new Board();

        }

        public Result Play()
        {
            Result result = Result.NOWINNER;

            while(result == Result.NOWINNER)
            {
                int move1 = this.player1.ChooseMove(this.board);
                this.board.PlayIfLegal(Piece.RED, move1);

                result = this.board.CheckIfWinner();
                if (result != Result.NOWINNER) break;
                int move2 = this.player2.ChooseMove(this.board);
                this.board.PlayIfLegal(Piece.BLACK, move2);
                result = this.board.CheckIfWinner();
            }

            Console.WriteLine(this.board);

            return result;
        }
    }
}
