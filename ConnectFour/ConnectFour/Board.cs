using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConnectFour
{
    public class Board
    {
        private Piece[,] board;

        public const int height = 6;
        public const int length = 7;
        public const int winAmount = 4;

        //Initialized as empty
        public Board()
        {
            board = new Piece[height, length];
            for (int i = 0; i < board.GetLength(0) ; i++)
            {
                for (int j = 0; j < board.GetLength(1); j++)
                {
                    this[i, j] = Piece.BLANK;
                }
            }
        }
        //Initializes using preset board
        public Board(Piece[,] p)
        {

            if (p.GetLength(0) != height || p.GetLength(1) != length) throw new ArgumentOutOfRangeException();
            bool firstTime = this.board == null;

            board = new Piece[height, length];
            for (int i = 0; i < board.GetLength(0); i++)
            {
                for (int j = 0; j < board.GetLength(1); j++)
                {
                        board[i, j] = p[i, j];

                }
            }

        }

        //Initializes using preset board, but allows the option to flip it upside down so hardcodes boards are easier to make
        public Board(Piece[,] p, bool flip)
        {

            if (p.GetLength(0) != height || p.GetLength(1) != length) throw new ArgumentOutOfRangeException();
            board = new Piece[height, length];
            for (int i = 0; i < board.GetLength(0); i++)
            {
                for (int j = 0; j < board.GetLength(1); j++)
                {
                    //So that you don't need to initialize array upside down when testing
                    if (flip)
                    {
                        board[i, j] = p[board.GetLength(0) - 1 - i, j];
                    }
                    else
                    {
                        board[i, j] = p[i, j];
                    }

                }
            }

        }

        public Piece this[int row, int col]
        {
            get { return board[row, col]; }
            set { board[row, col] = value; }
        }

        //Checks
        public Result CheckIfWinner()
        {
            if (this.checkWin(Piece.RED)) return Result.RED;
            if (this.checkWin(Piece.BLACK)) return Result.BLACK;
            foreach(Piece p in this.board)
            {
                if (p == Piece.BLANK) return Result.NOWINNER;
            }
            return Result.TIE;
        }

        //Checks if there is a winner on the board
        private bool checkWin(Piece p)
        {
            //vertical
            if (check(true, false)) return true;
            //horizontal
            if (check(false, true)) return true;
            //diagonal
            if (check(true, true)) return true;
            return false;

            //Checks for specific direction, with whether or not a direction is true deciding whether it's taken into account
            bool check(bool vertical, bool horizontal)
            {
                if (!vertical && !horizontal) return false;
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
                            //Console.WriteLine("     " + (row + (vertical ? b : 0)) + (col + (horizontal ? b : 0)) + this[row + (vertical ? b : 0), col + (horizontal ? b : 0)]);
                            if (this[row + (vertical ? b : 0), col + (horizontal ? b : 0)] != p)
                            {
                                win = false;
                            }
                        }
                        if (win) return win;
                    }
                }

                //To check both diagonal directions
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
                                if (this[row - (vertical ? b : 0), col + (horizontal ? b : 0)] != p)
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

        //Plays a piece if it is legal and returns whether or not the operation was succesful
        public bool PlayIfLegal(Piece player, int column)
        {
            if (this[height - 1, column] != Piece.BLANK) return false;
            for(int i = 0; i < board.GetLength(0); i++)
            {
                if(this[i, column] == Piece.BLANK)
                {
                    this[i, column] = player;
                    return true;
                }
            }            
            return false;
        }

        //Copy of Board class
        public Board Copy()
        {
            Piece[,] boardCopy = new Piece[height, length];
            for (int i = 0; i < boardCopy.GetLength(0); i++)
            {
                for (int j = 0; j < boardCopy.GetLength(1); j++)
                {
                    boardCopy[i, j] = this[i,j];
                }
            }
            return new Board(boardCopy);
        }

        public override string ToString()
        {
            String boardString = "";
            for (int i = board.GetLength(0)-1; i >= 0 ; i--)
            {
                for (int j = 0; j < board.GetLength(1); j++)
                {
                    String s = "";
                    switch (this[i, j])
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
