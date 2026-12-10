
namespace Arcade_project_C_
{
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

        static bool isDead = false;
        static int playerPosition = 13;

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
            Console.SetCursorPosition(0, 0);

            MapWrite();
            SpaceshipWrite();
        }

        static void GameLoop()
        {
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
                        matrix[mapRow - 1, playerPosition] = bullet;
                    }

                    for (int i = 0; i < mapColumn; i++)
                    {
                        spaceshipRow[i] = "  ";
                    }

                    spaceshipRow[playerPosition] = spaceship;

                    GameDraw();
                }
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
