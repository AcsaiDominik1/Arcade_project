
namespace Arcade_project_C_
{
    using System.Diagnostics;
    internal class Program
    {
        // Settings
        static readonly int mapColumn = 25;
        static readonly int mapRow = 10;

        static readonly string spaceship = "🚀";
        static readonly string S1enemy = "🛸";
        static readonly string S2enemy = "👽";
        static readonly string S3enemy = "👾";
        static readonly string bullet = "🧨";

        static readonly int bulletMoveTime = 100;

        static string[] spaceshipRow = new string[mapColumn];
        static string[,] matrix = new string[mapRow, mapColumn];
        static int[,] bulletPositions = new int[10, 2];

        static Stopwatch bulletTimer = new Stopwatch();
        static Stopwatch gameTimer = new Stopwatch();

        static bool isDead = false;
        static int playerPosition = 13;
        static int playerPoints = 0;

        static string[,] MapGenerate()
        {
            for (int i = 0; i < mapRow; i++)
            {
                for (int j = 0; j < mapColumn; j++)
                {
                    matrix[i, j] = "--";
                }
            }
            return matrix;
        }

        static void MapWrite()
        {
            for (int i = 0; i < mapRow; i++)
            {
                for (int j = 0; j < mapColumn; j++)
                {
                    Console.Write(matrix[i, j] + " ");
                }

                Console.WriteLine();
            }
        }

        static string[] MapSpaceshipRow()
        {
            for (int i = 0; i < mapColumn; i++)
            {
                spaceshipRow[i] = "  ";
            }

            return spaceshipRow;
        }

        static void SpaceshipWrite()
        {
            for (int i = 0; i < mapColumn; i++)
            {
                Console.Write(spaceshipRow[i] + " ");
            }

            Console.WriteLine();
        }

        static void GameDraw()
        {
            MapGenerate();
            for (int i = 0; i < bulletPositions.GetLength(0); i++)
            {
                if (bulletPositions[i, 0] != -1)
                {
                    matrix[bulletPositions[i, 0], bulletPositions[i, 1]] = bullet;
                }
            }

            Console.SetCursorPosition(0, 0);

            MapWrite();
            SpaceshipWrite();
        }

        static void BulletsInitialize()
        {
            for (int i = 0; i < bulletPositions.GetLength(0); i++)
            {
                bulletPositions[i, 0] = -1;
                bulletPositions[i, 1] = -1;
            }
        }

        static void MoveBullets()
        {
            if (bulletTimer.ElapsedMilliseconds >= bulletMoveTime)
            {
                for (int i = 0; i < bulletPositions.GetLength(0); i++)
                {
                    if (bulletPositions[i, 0] != -1)
                    {
                        bulletPositions[i, 0]--;

                        if (bulletPositions[i, 0] < 0)
                        {
                            bulletPositions[i, 0] = -1;
                            bulletPositions[i, 1] = -1;
                        }
                    }
                }
                bulletTimer.Restart();
            }
        }

        static void GameLoop()
        {
            BulletsInitialize();
            bulletTimer.Start();
            MapGenerate();
            MapSpaceshipRow();

            spaceshipRow[playerPosition] = spaceship;

            GameDraw();

            while (!isDead)
            {
                if (Console.KeyAvailable)
                {
                    ConsoleKeyInfo inputKey = Console.ReadKey(true);

                    if (inputKey.Key == ConsoleKey.LeftArrow &&
                        playerPosition > 0)
                    {
                        playerPosition--;
                    }

                    else if (inputKey.Key == ConsoleKey.RightArrow &&
                             playerPosition < mapColumn - 1)
                    {
                        playerPosition++;
                    }

                    else if (inputKey.Key == ConsoleKey.Spacebar)
                    {
                        for (int i = 0; i < bulletPositions.GetLength(0); i ++)
                        {
                            if (bulletPositions[i, 0] == -1)
                            {
                                bulletPositions[i, 0] = mapRow - 1;
                                bulletPositions[i, 1] = playerPosition;

                                break;
                            }
                        }
                        matrix[mapRow - 1, playerPosition] = bullet;
                    }

                    for (int i = 0; i < mapColumn; i++)
                    {
                        spaceshipRow[i] = "  ";
                    }

                    spaceshipRow[playerPosition] = spaceship;

                }
                MoveBullets();
                GameDraw();
            }
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;
            Console.CursorVisible = false;

            GameLoop();
        }
    }
}
