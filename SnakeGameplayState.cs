using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Snake
{
    public class SnakeGameplayState : BaseGameState
    {
        public List<Cell> body = new List<Cell>();
        public SnakeDir currentDir;
        public float timeToMove;


        public override void Update(float deltaTime)
        {
            timeToMove -= deltaTime;
            
            if(timeToMove > 0)
            {
                return;
            }
            else
            {
                timeToMove = 1f / 2f;
                Cell head = body[0];
                Cell nextCell = ShiftTo();
                body.RemoveAt(body.Count - 1);
                body.Insert(0, nextCell);

                Console.WriteLine($"Head position: X={body[0].X}, Y={body[0].Y}");
            }
        }
        public override void Reset()
        {
            body.Clear();
            body.Add(new Cell(0, 0));
            currentDir = SnakeDir.Right;
            timeToMove = 0;
        }

        public void SetDirection(SnakeDir dir)
        {
            currentDir = dir;
        }

        public Cell ShiftTo()
        {
            switch (currentDir)
            {
                    case SnakeDir.Up:
                    return new Cell(body[0].X, body[0].Y + 1);
                    case SnakeDir.Down:
                    return new Cell(body[0].X, body[0].Y - 1);
                    case SnakeDir.Left:
                    return new Cell(body[0].X - 1, body[0].Y);
                    case SnakeDir.Right:
                    return new Cell(body[0].X + 1, body[0].Y);
            }

            return new Cell(body[0].X, body[0].Y); 
        }

        public struct Cell
        {
            public int X;
            public int Y;

            public Cell(int x, int y)
            {
                X = x;
                Y = y;
            }
        }

        public enum SnakeDir
        {
            Up,
            Down,
            Left,
            Right
        }
    }
}

