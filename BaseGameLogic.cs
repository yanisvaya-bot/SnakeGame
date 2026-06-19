using System;
using System.Collections.Generic;
using System.Text;

namespace Snake
{
    public abstract class BaseGameLogic : IArrowListener
    {
        public abstract void OnArrowDown();

        public abstract void OnArrowLeft();     

        public abstract void OnArrowRight();

        public abstract void OnArrowUp();

        public void InitializeInput(ConsoleInput input)
        {
            input.Subscribe(this);
        }

        public abstract void Update(float deltaTime);
    }
}
