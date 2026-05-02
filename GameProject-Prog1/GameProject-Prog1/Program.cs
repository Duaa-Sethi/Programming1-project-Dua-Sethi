namespace GameProject_Prog1
{
    internal class Program
    {
        static int snakeX, snakeY;
        const char SnakeHeadChar = '@';
        const char SnakeBodyChar = 'o';
        static ConsoleKey currentDirection = ConsoleKey.RightArrow;
        static int foodX, foodY;
        const char FoodChar = '█';
        static int currentScore = 0;
        static int highScore = 0;
        static bool isGameOver = false;
        static readonly Random random = new Random();
        static int gameAreaWidth;
        static int gameAreaHeight;
        static DateTime startTime;
        static readonly TimeSpan gameDuration = TimeSpan.FromSeconds(60);

        static List<(int X, int Y)> snakeBody = new List<(int X, int Y)>();

        static (int X, int Y) oldTailPosition;

        public static void Main(string[] args)
        {
            Console.Title = "Dua's Snake Game";
            Console.CursorVisible = false;

            bool playing = false;
            while (!playing && !isGameOver)
            {
                playing = ShowMainMenu();
            }

            if (playing)
            {
                SetupGame();

                while (!isGameOver)
                {
                    if (DateTime.Now - startTime >= gameDuration)
                    {
                        isGameOver = true;
                        break;
                    }

                    ReadInput();
                    MoveSnake();
                    DrawGame();

                    Thread.Sleep(100);
                }
            }

            Console.Clear();
            Console.SetCursorPosition(gameAreaWidth / 2, gameAreaHeight / 2 - 2);
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(" =========================");
            Console.SetCursorPosition(gameAreaWidth / 2, gameAreaHeight / 2 - 1);
            Console.WriteLine(" --- G A M E  O V E R ---  ");
            Console.SetCursorPosition(gameAreaWidth / 2, gameAreaHeight / 2);
            Console.WriteLine(" =========================");
            Console.ResetColor();

            if (currentScore > highScore)
            {
                highScore = currentScore;
            }

            Console.SetCursorPosition(gameAreaWidth / 2 + 2, gameAreaHeight / 2 + 2);
            Console.WriteLine("Your Final Score is: " + currentScore);
            Console.SetCursorPosition(gameAreaWidth / 2 + 2, gameAreaHeight / 2 + 3);
            Console.WriteLine("High Score: " + highScore);
            Console.SetCursorPosition(gameAreaWidth / 2 + 2, gameAreaHeight / 2 + 5);
            Console.WriteLine("Press any key to close the game.");
            Console.ReadKey();
        }

        public static bool ShowMainMenu()
        {
            try
            {
                Console.SetWindowSize(62, 25);
                Console.SetBufferSize(62, 25);
            }
            catch (Exception)
            {
            }

            Console.Clear();

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("                       D U A ' S  S N A K E  G A M E ");
            Console.WriteLine("                  =======================================");

            Console.WriteLine("                            1. Start Game");
            Console.WriteLine("                            2. Instructions");
            Console.WriteLine("                            3. High Score");
            Console.WriteLine("                  =======================================");
            Console.Write("                        Choose an Option (1, 2, or 3): ");

            ConsoleKeyInfo keyInfo = Console.ReadKey(true);

            switch (keyInfo.Key)
            {
                case ConsoleKey.D1:
                    return true;
                case ConsoleKey.D2:
                    ShowInstructions();
                    return false;
                case ConsoleKey.D3:
                    ShowHighScores();
                    return false;
                default:
                    return false;
            }
        }

        public static void ShowHighScores()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("          --- HIGH SCORE ---");
            Console.WriteLine("          ==================");
            Console.ResetColor();

            Console.WriteLine($"          Current High Score: {highScore}");
            Console.WriteLine();

            Console.WriteLine("          Press Enter key to return to the Main Menu...");
            Console.ReadKey(true);
            Console.Clear();
        }

        public static void ShowInstructions()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("          --- HOW TO PLAY ---");
            Console.WriteLine("          ===================");
            Console.ResetColor();

            Console.WriteLine("          OBJECTIVE: Eat the '█' food to grow your snake.");

            Console.WriteLine("          MOVEMENT:");
            Console.WriteLine("          Arrow Keys: Up, Down, Left, Right to control the snake.");

            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("            DANGER (Game Over conditions):");
            Console.WriteLine("          - Do NOT touch the border of the game area.");
            Console.WriteLine("          - Do NOT bite or touch your tail (o).");
            Console.WriteLine("          - Do NOT let the 60 second timer run out.");
            Console.ResetColor();

            Console.WriteLine("          Press Enter key to return to the Main Menu...");
            Console.ReadKey(true);
            Console.Clear();
        }

        public static void SetupGame()
        {
            gameAreaWidth = Console.WindowWidth - 2;
            gameAreaHeight = Console.WindowHeight - 4;

            Console.SetBufferSize(Console.WindowWidth, Console.WindowHeight);

            Console.Clear();

            snakeX = gameAreaWidth / 4;
            snakeY = gameAreaHeight / 2;
            currentScore = 0;
            startTime = DateTime.Now;

            snakeBody.Clear();
            snakeBody.Add((snakeX - 1, snakeY));
            snakeBody.Add((snakeX - 2, snakeY));

            DrawBorder();

            PlaceFood();
        }

        public static void ReadInput()
        {
            if (Console.KeyAvailable)
            {
                ConsoleKeyInfo keyInfo = Console.ReadKey(true);

                switch (keyInfo.Key)
                {
                    case ConsoleKey.UpArrow:
                        if (currentDirection != ConsoleKey.DownArrow)
                            currentDirection = ConsoleKey.UpArrow;
                        break;
                    case ConsoleKey.DownArrow:
                        if (currentDirection != ConsoleKey.UpArrow)
                            currentDirection = ConsoleKey.DownArrow;
                        break;
                    case ConsoleKey.LeftArrow:
                        if (currentDirection != ConsoleKey.RightArrow)
                            currentDirection = ConsoleKey.LeftArrow;
                        break;
                    case ConsoleKey.RightArrow:
                        if (currentDirection != ConsoleKey.LeftArrow)
                            currentDirection = ConsoleKey.RightArrow;
                        break;
                    case ConsoleKey.Backspace:
                        isGameOver = true;
                        break;
                }
            }
        }

        public static void MoveSnake()
        {
            if (snakeBody.Count > 0)
            {
                oldTailPosition = snakeBody[snakeBody.Count - 1];
            }

            (int X, int Y) newHeadPosition = (snakeX, snakeY);
            snakeBody.Insert(0, newHeadPosition);

            switch (currentDirection)
            {
                case ConsoleKey.UpArrow:
                    snakeY--;
                    break;
                case ConsoleKey.DownArrow:
                    snakeY++;
                    break;
                case ConsoleKey.LeftArrow:
                    snakeX--;
                    break;
                case ConsoleKey.RightArrow:
                    snakeX++;
                    break;
            }

            if (snakeX < 0 || snakeX >= gameAreaWidth || snakeY < 0 || snakeY >= gameAreaHeight)
            {
                isGameOver = true;
                return;
            }

            for (int i = 1; i < snakeBody.Count; i++)
            {
                if (snakeBody[i].X == snakeX && snakeBody[i].Y == snakeY)
                {
                    isGameOver = true;
                    return;
                }
            }

            if (snakeX == foodX && snakeY == foodY)
            {
                currentScore = currentScore + 10;
                PlaceFood();
            }
            else
            {
                snakeBody.RemoveAt(snakeBody.Count - 1);
            }
        }

        public static void DrawBorder()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            for (int i = 0; i < gameAreaWidth + 2; i++)
            {
                Console.SetCursorPosition(i, 0);
                Console.Write('-');
                Console.SetCursorPosition(i, gameAreaHeight + 1);
                Console.Write('-');
            }
            for (int i = 0; i < gameAreaHeight + 2; i++)
            {
                Console.SetCursorPosition(0, i);
                Console.Write('|');
                Console.SetCursorPosition(gameAreaWidth + 1, i);
                Console.Write('|');
            }
            Console.ResetColor();
        }

        public static void DrawGame()
        {
            Console.SetCursorPosition(oldTailPosition.X + 1, oldTailPosition.Y + 1);
            Console.Write(' ');
            Console.SetCursorPosition(foodX + 1, foodY + 1);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write(FoodChar);
            Console.ResetColor();

            if (snakeBody.Count > 0)
            {
                Console.SetCursorPosition(snakeBody[0].X + 1, snakeBody[0].Y + 1);
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write(SnakeBodyChar);
                Console.ResetColor();
            }

            Console.SetCursorPosition(snakeX + 1, snakeY + 1);
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write(SnakeHeadChar);
            Console.ResetColor();

            TimeSpan remainingTime = gameDuration - (DateTime.Now - startTime);
            string timeString = remainingTime.TotalSeconds > 0 ? $"Time: {remainingTime.Seconds:D2}" : "TIME UP!";

            Console.SetCursorPosition(1, gameAreaHeight + 3);
            Console.Write("SCORE: " + currentScore + "       ");

            Console.SetCursorPosition(gameAreaWidth / 2 - 5, gameAreaHeight + 3);
            Console.Write(timeString + "      ");

            Console.SetCursorPosition(gameAreaWidth - 15, gameAreaHeight + 3);
            Console.Write("Exit: Backspace");
        }

        public static void PlaceFood()
        {
            foodX = random.Next(0, gameAreaWidth);
            foodY = random.Next(0, gameAreaHeight);
            for (int i = 0; i < snakeBody.Count; i++)
            {
                if (foodX == snakeBody[i].X && foodY == snakeBody[i].Y)
                {
                    PlaceFood();
                    return;
                }
            }
        }
    }
}
