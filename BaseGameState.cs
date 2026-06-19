using System;
using System.Collections.Generic;
using System.Text;

namespace Snake
{
    public abstract class BaseGameState
    {
        public abstract void Update(float deltaTime);

        public abstract void Reset();

    }
}

