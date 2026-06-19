using Snake;

public class Program
{
    public static void Main()
    {

        SnakeGameLogic gameLogic = new SnakeGameLogic();
        ConsoleInput Input = new ConsoleInput();
        gameLogic.InitializeInput(Input);
        DateTime lastFrameTime = DateTime.Now;
        gameLogic.GotoGameplay();

        while (true)
        {
            Input.Update();
            DateTime frameStartTime = DateTime.Now;
            float deltaTime = (float)(frameStartTime - lastFrameTime).TotalSeconds;
            gameLogic.Update(deltaTime);
            lastFrameTime = frameStartTime;
        }

    }
}
