using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConnectFour
{
    public class Board
    {
        //for testing
        static void Main(string[] args)
        {
            Piece[,] p =
               {
                {Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK, },
                {Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK, },
                {Piece.BLACK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK, },
                {Piece.BLACK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK, },
                {Piece.BLACK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK, },
                {Piece.BLACK,Piece.BLANK,Piece.RED,Piece.RED,Piece.BLANK,Piece.BLANK,Piece.BLANK, }
            };

            Board b = new Board(p);
            Console.WriteLine(b);

            Console.WriteLine(b.CheckIfWinner());

            Console.WriteLine(b.PlayIfLegal(Piece.BLACK, 1));
            Console.WriteLine(b.PlayIfLegal(Piece.BLACK, 1));
            Console.WriteLine(b.PlayIfLegal(Piece.BLACK, 1));
            Console.WriteLine(b.PlayIfLegal(Piece.BLACK, 1));
            Console.WriteLine(b.PlayIfLegal(Piece.BLACK, 1));
            Console.WriteLine(b.PlayIfLegal(Piece.BLACK, 1));
            Console.WriteLine(b.PlayIfLegal(Piece.BLACK, 1));
        }
        private Piece[,] board;

        public const int height = 6;
        public const int length = 7;
        public const int winAmount = 4;

        public Board()
        {
            board = new Piece[height, length];
            for (int i = 0; i < board.GetLength(0); i++)
            {
                for (int j = 0; j < board.GetLength(1); j++)
                {
                    board[i, j] = Piece.BLANK;
                }
            }
        }

        public Board(Piece[,] p)
        {
            this.board = p;
        }
        public Piece this[int row, int col]
        {
            get { return this.board[row, col]; }
            set { this.board[row, col] = value; }
        }

        public Result CheckIfWinner()
        {
            if (this.checkWin(Piece.BLACK)) return Result.BLACK;
            if (this.checkWin(Piece.RED)) return Result.RED;
            foreach(Piece p in this.board)
            {
                if (p == Piece.BLANK) return Result.NOWINNER;
            }
            return Result.TIE;
        }

        private bool checkWin(Piece p)
        {
            //vertical
            if (check(true, false)) return true;
            //horizontal
            if (check(false, true)) return true;
            //diagonal
            if (check(true, true)) return true;
            return false;

            bool check(bool vertical, bool horizontal)
            {
                int vert = vertical ? winAmount-1 : 0;
                int hor = horizontal ? winAmount-1 : 0;

                for (int row = 0; row < board.GetLength(0) - vert; row++)
                {
                    for (int col = 0; col < board.GetLength(1) - hor; col++)
                    {
                        //Console.WriteLine(row + " " + col);
                        bool win = true;
                        for (int b = 0; b < winAmount; b++)
                        {
                            //Console.WriteLine("     " + (row + (vertical ? b : 0)) + (col + (horizontal ? b : 0)) + board[row + (vertical ? b : 0), col + (horizontal ? b : 0)]);
                            if (board[row + (vertical ? b : 0), col + (horizontal ? b : 0)] != p)
                            {
                                win = false;
                            }
                        }
                        if (win) return win;
                    }
                }

                if( vertical & horizontal)
                {
                    for (int row = board.GetLength(0) -1; row >= winAmount-1; row--)
                    {
                        for (int col = 0; col < board.GetLength(1) - hor; col++)
                        {
                            bool win = true;
                            //Console.WriteLine(row + " " + col);
                            for (int b = 0; b < winAmount; b++)
                            {
                                //Console.WriteLine("     " + (row - (vertical ? b : 0)) + (col + (horizontal ? b : 0)));
                                if (board[row - (vertical ? b : 0), col + (horizontal ? b : 0)] != p)
                                {
                                    win = false;
                                }
                            }
                            if (win) return win;
                        }
                    }
                }
                return false;
            }
        }

        public bool PlayIfLegal(Piece player, int column)
        {
            if (board[height - 1, column] != Piece.BLANK) return false;
            for(int i = 0; i < board.GetLength(0); i++)
            {
                if(board[i, column] == Piece.BLANK)
                {
                    board[i, column] = player;
                    return true;
                }
            }            
            return false;
        }

        public Board Copy()
        {
            Piece[,] boardCopy = new Piece[height, length];
            for (int i = 0; i < boardCopy.GetLength(0); i++)
            {
                for (int j = 0; j < boardCopy.GetLength(1); j++)
                {
                    boardCopy[i, j] = board[i,j];
                }
            }
            return new Board(boardCopy);
        }

        public override string ToString()
        {
            String boardString = "";
            for (int i = board.GetLength(0)-1; i >= 0; i--)
            {
                for (int j = 0; j < board.GetLength(1); j++)
                {
                    String s = "";
                    switch (this.board[i, j])
                    {
                        case Piece.BLACK:
                            {
                                s = "B ";
                                break;
                            }
                        case Piece.RED:
                            {
                                s = "R ";
                                break;
                            }
                        case Piece.BLANK:
                            {
                                s = "E ";
                                break;
                            }
                    }
                    boardString += s;
                }
                boardString += "\n";
            }
            return boardString;
        }
    }
}
