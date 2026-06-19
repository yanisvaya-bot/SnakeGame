using System;
using System.Collections.Generic;
using System.Text;

namespace Snake
{
    public class SnakeGameLogic : BaseGameLogic
    {
        SnakeGameplayState gameplayState = new SnakeGameplayState();

        public override void OnArrowDown()
        {
            gameplayState.SetDirection(SnakeGameplayState.SnakeDir.Down);
        }

        public override void OnArrowLeft()
        {
            gameplayState.SetDirection(SnakeGameplayState.SnakeDir.Left);
        }

        public override void OnArrowRight()
        {
            gameplayState.SetDirection(SnakeGameplayState.SnakeDir.Right);
        }

        public override void OnArrowUp()
        {
            gameplayState.SetDirection(SnakeGameplayState.SnakeDir.Up);
        }
        public override void Update(float deltaTime)
        {
            gameplayState.Update(deltaTime);
        }

        public void GotoGameplay()
        {
            gameplayState.Reset();
        }
    }
}
