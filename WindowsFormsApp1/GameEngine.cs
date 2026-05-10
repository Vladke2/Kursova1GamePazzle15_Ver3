using System;
using System.Collections.Generic;
using System.Drawing;

namespace Puzzle15
{
    public class GameEngine
    {
        private int[,] board;
        private int size;
        private int emptyRow;
        private int emptyCol;

        public int Moves { get; private set; }
        public List<Point> History { get; private set; }

        public GameEngine(int size)
        {
            this.size = size;
            board = new int[size, size];
            History = new List<Point>();
            StartNewGame();
        }

        public void StartNewGame()
        {
            Moves = 0;
            History.Clear();

            int counter = 1;
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    board[i, j] = counter;
                    counter++;
                }
            }

            board[size - 1, size - 1] = 0;
            emptyRow = size - 1;
            emptyCol = size - 1;
            Shuffle();
        }

        private void Shuffle()
        {
            Random rand = new Random();
            int shuffleCount = size * size * 5;

            for (int i = 0; i < shuffleCount; i++)
            {
                List<Point> validMoves = new List<Point>();

                if (emptyRow > 0)
                {
                    validMoves.Add(new Point(emptyRow - 1, emptyCol));
                }
                if (emptyRow < size - 1)
                {
                    validMoves.Add(new Point(emptyRow + 1, emptyCol));
                }
                if (emptyCol > 0)
                {
                    validMoves.Add(new Point(emptyRow, emptyCol - 1));
                }
                if (emptyCol < size - 1)
                {
                    validMoves.Add(new Point(emptyRow, emptyCol + 1));
                }

                int randomIndex = rand.Next(validMoves.Count);
                Point move = validMoves[randomIndex];

                History.Add(new Point(emptyRow, emptyCol));

                board[emptyRow, emptyCol] = board[move.X, move.Y];
                board[move.X, move.Y] = 0;
                emptyRow = move.X;
                emptyCol = move.Y;
            }
        }

        public void LoadState(int savedMoves, List<int> flatBoard)
        {
            Moves = savedMoves;
            History.Clear();
            int idx = 0;

            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    board[i, j] = flatBoard[idx];
                    idx++;

                    if (board[i, j] == 0)
                    {
                        emptyRow = i;
                        emptyCol = j;
                    }
                }
            }
        }

        public List<int> GetFlatBoard()
        {
            List<int> flat = new List<int>();

            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    flat.Add(board[i, j]);
                }
            }
            return flat;
        }

        public bool TryMove(int r, int c)
        {
            if (r < 0 || r >= size || c < 0 || c >= size)
            {
                return false;
            }

            int rowDiff = Math.Abs(emptyRow - r);
            int colDiff = Math.Abs(emptyCol - c);

            if (rowDiff + colDiff == 1)
            {
                History.Add(new Point(emptyRow, emptyCol));

                board[emptyRow, emptyCol] = board[r, c];
                board[r, c] = 0;
                emptyRow = r;
                emptyCol = c;
                Moves++;

                return true;
            }
            return false;
        }

        public void ReverseMove(int r, int c)
        {
            if (r < 0 || r >= size || c < 0 || c >= size)
            {
                return;
            }

            board[emptyRow, emptyCol] = board[r, c];
            board[r, c] = 0;
            emptyRow = r;
            emptyCol = c;
        }

        public int GetValue(int r, int c)
        {
            return board[r, c];
        }

        public int Size
        {
            get { return size; }
        }

        public bool CheckWin()
        {
            int counter = 1;
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    if (i == size - 1 && j == size - 1)
                    {
                        if (board[i, j] == 0)
                        {
                            return true;
                        }
                        return false;
                    }

                    if (board[i, j] != counter)
                    {
                        return false;
                    }
                    counter++;
                }
            }
            return true;
        }
    }
}