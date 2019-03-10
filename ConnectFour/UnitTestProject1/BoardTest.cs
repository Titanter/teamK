using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using ConnectFour;
namespace UnitTestProject1
{
    [TestClass]
    public class BoardTest
    {
        [TestMethod]
        public void testConstructorEmpty()            
        {
            Board b = new Board();
            for(int i = 0; i < Board.height; i ++)
            {
                for (int j = 0; j < Board.length; j++)
                {
                    if (b[i, j] != Piece.BLANK) Assert.Fail("Blank constructor did not build empty piece array");
                }
            }
        }


        [TestMethod]
        public void testConstructorWithArguments1()
        {
            Piece[,] p =
            {
                {Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK, },
                {Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK, },
                {Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK, },
                {Piece.BLANK,Piece.RED,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK, },
                {Piece.BLANK,Piece.BLACK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK, },
                {Piece.RED,Piece.RED,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK, }
            };
        }
        [TestMethod]
        public void testWin1()
        {
            Piece[,] p =
            {
                {Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK, },
                {Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK, },
                {Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK, },
                {Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK, },
                {Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK, },
                {Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK, }
            };

            Board b = new Board(p, true);
            Assert.AreEqual(b.CheckIfWinner(), Result.NOWINNER, "Empty board");
        }

        [TestMethod]
        public void testWin2()
        {
            Piece[,] p =
            {
                {Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK, },
                {Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK, },
                {Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK, },
                {Piece.BLACK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK, },
                {Piece.RED,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK, },
                {Piece.RED,Piece.RED,Piece.RED,Piece.BLANK,Piece.RED,Piece.BLANK,Piece.BLACK, }
            };

            Board b = new Board(p, true);
            Assert.AreEqual(b.CheckIfWinner(), Result.NOWINNER, "Random pieces");
        }

        [TestMethod]
        public void testWin3()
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

            Board b = new Board(p, true);
            Console.WriteLine(b);
            Assert.AreEqual(b.CheckIfWinner(), Result.BLACK, "Black vertical win");
        }

        [TestMethod]
        public void testWin4()
        {
            Piece[,] p =
            {
                {Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK, },
                {Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK, },
                {Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK, },
                {Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK, },
                {Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.RED,Piece.BLANK, },
                {Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.RED,Piece.RED,Piece.RED,Piece.RED, }
            };

            Board b = new Board(p, true);
            Assert.AreEqual(b.CheckIfWinner(), Result.RED, "Red horizontal win");
        }

        [TestMethod]
        public void testWin5()
        {
            Piece[,] p =
            {
                {Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK, },
                {Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.RED,Piece.BLANK,Piece.BLANK, },
                {Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.RED,Piece.BLANK,Piece.BLANK,Piece.BLANK, },
                {Piece.BLANK,Piece.BLANK,Piece.RED,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK, },
                {Piece.BLANK,Piece.RED,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK, },
                {Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK, }
            };

            Board b = new Board(p, true);
            Assert.AreEqual(b.CheckIfWinner(), Result.RED, "Red diagonal upwards win");
        }

        [TestMethod]
        public void testWin6()
        {
            Piece[,] p =
            {
                {Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK, },
                {Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK, },
                {Piece.BLACK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK, },
                {Piece.BLANK,Piece.BLACK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK, },
                {Piece.BLANK,Piece.BLANK,Piece.BLACK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK, },
                {Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLACK,Piece.BLANK,Piece.BLANK,Piece.BLANK, }
            };

            Board b = new Board(p, true);
            Assert.AreEqual(b.CheckIfWinner(), Result.BLACK, "Black diagonal downwards");
        }

        [TestMethod]
        public void testPlayIfLegal1()
        {
            Piece[,] p =
            {
                {Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK, },
                {Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK, },
                {Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK, },
                {Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK, },
                {Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK, },
                {Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK, }
            };
            Board b = new Board(p, true);

            bool r = b.PlayIfLegal(Piece.BLACK, 1);

            Assert.AreEqual(Piece.BLACK, b[0, 1]);
        }

        [TestMethod]
        public void testPlayIfLegal2()
        {
            Piece[,] p =
            {
                {Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK, },
                {Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK, },
                {Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK, },
                {Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK, },
                {Piece.RED,Piece.BLACK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK, },
                {Piece.RED,Piece.RED,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK, }
            };
            Board b = new Board(p, true);

            bool r = b.PlayIfLegal(Piece.RED, 0);
            
            Assert.AreEqual(Piece.RED, b[1, 0]);
        }

        [TestMethod]
        public void testPlayIfLegal3()
        {
            Piece[,] p =
            {
                {Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.RED, },
                {Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.RED, },
                {Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.RED, },
                {Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLACK, },
                {Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.RED, },
                {Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.BLANK,Piece.RED, }
            };
            Board b = new Board(p, true);

            bool r = b.PlayIfLegal(Piece.BLACK, 6);

            Assert.IsFalse(r);
        }

        [TestMethod]
        public void test()
        {
        }
        


    }
}
