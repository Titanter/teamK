using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Players;

namespace ConnectFour
{
    class ConnectFourMain
    {
        static void Main(string[] args)
        {
            Player player1 = new HumanPlayer();
            Player player2 = new RandomPlayer();
            int input1 = 0;
            int input2 = 0;

            while (input1 == 0)
            {
                Console.WriteLine("Select a type of player for player 1 (1 for human, 2 for fixed, 3 for random):");
                ConsoleKeyInfo answer = Console.ReadKey();

                if (char.IsDigit(answer.KeyChar) && int.Parse(answer.KeyChar.ToString()) >= 1 && int.Parse(answer.KeyChar.ToString()) <= 3)
                {
                    input1 = int.Parse(answer.KeyChar.ToString());
                    if(input1 == 1)
                    {
                        player1 = new HumanPlayer();

                    }else if (input1 == 2)
                    {
                        int number = ReceiveInt();
                        player1 = new FixedPlayer(number);

                    }else if (input1 == 3)
                    {
                        player1 = new RandomPlayer();
                    }
                    Console.WriteLine(" ");
                }
                else
                {
                    Console.WriteLine(" ");
                    Console.WriteLine("Invalid input");
                }
            }

            while (input2 == 0)
            {
                Console.WriteLine("Select a type of player for player 2 (1 for human, 2 for fixed, 3 for random):");
                ConsoleKeyInfo answer = Console.ReadKey();

                if (char.IsDigit(answer.KeyChar) && int.Parse(answer.KeyChar.ToString()) >= 1 && int.Parse(answer.KeyChar.ToString()) <= 3)
                {
                    input2 = int.Parse(answer.KeyChar.ToString());
                    if (input2 == 1)
                    {
                        player2 = new HumanPlayer();

                    }
                    else if (input2 == 2)
                    {
                        int number = ReceiveInt();
                        player2 = new FixedPlayer(number);

                    }
                    else if (input2 == 3)
                    {
                        player2 = new RandomPlayer();
                    }
                    Console.WriteLine("");
                }
                else
                {
                    Console.WriteLine(" ");
                    Console.WriteLine("Invalid input");
                }
            }

            Game game = new Game(player1, player2);
            Result result = game.Play();

            if (result == Result.RED)
            {
                Console.WriteLine("Red wins");
            }
            else if(result == Result.BLACK)
            {
                Console.WriteLine("Black wins");
            }
            else if (result == Result.TIE)
            {
                Console.WriteLine("Tie");
<<<<<<< HEAD
            } else
            {
                Console.WriteLine("No winner");
=======
>>>>>>> 4eb5442f438b0367f04de6011ef5cedf18ba6f4e
            }

        }

        public static int ReceiveInt()
        {
            Console.WriteLine(" ");
            int column = 0;

            while(column == 0)
            {
                Console.WriteLine("Select a column for player to start in (from 1-7):");
                ConsoleKeyInfo input = Console.ReadKey();

                if (char.IsDigit(input.KeyChar) && int.Parse(input.KeyChar.ToString()) >= 1 && int.Parse(input.KeyChar.ToString()) <= 7)
                {
                    column = int.Parse(input.KeyChar.ToString());
                    Console.WriteLine(" ");
                }
                else
                {
                    Console.WriteLine(" ");
                    Console.WriteLine("Invalid input");
                }
            }

            return column;
        }

    }
}
