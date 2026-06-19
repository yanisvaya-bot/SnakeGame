using System;
using System.Collections.Generic;
using System.Text;

namespace Snake
{
    public class ConsoleInput
    {
        public List<IArrowListener> arrowListeners = new List<IArrowListener>();
   
        public void Subscribe(IArrowListener listener)
        {
            arrowListeners.Add(listener);
        }

        public void Update()
        {
            if (Console.KeyAvailable)
            {
                var key = Console.ReadKey(true).Key;
                foreach (var listener in arrowListeners)
                {
                    switch (key)
                    {
                        case ConsoleKey.UpArrow:
                            listener.OnArrowUp();
                            break;
                        case ConsoleKey.DownArrow:
                            listener.OnArrowDown();
                            break;
                        case ConsoleKey.LeftArrow:
                            listener.OnArrowLeft();
                            break;
                        case ConsoleKey.RightArrow:
                            listener.OnArrowRight();
                            break;
                    }
                }
            }
        }

    }
    public interface IArrowListener
    {
        void OnArrowUp();
        void OnArrowDown();
        void OnArrowLeft();
        void OnArrowRight();
    }

}




