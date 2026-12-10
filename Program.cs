namespace Arcade_project_C_
{
    internal class Program
    {
        //Settings:
        static readonly int mapColumn = 25;
        static readonly int mapRow = 10;
        static readonly string spaceship = "🚀";
        static readonly string S1enemy = "🛸";
        static readonly string S2enemy = "👽";
        static readonly string S3enemy = "👾";
        static readonly string bullet = "🧨";
        static string[] spaceshipRow = new string[mapColumn];
        static string[,] matrix = new string[mapRow, mapColumn];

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
            string[,] map = MapGenerate();

            for (int i = 0; i < mapRow; i++)
            {
                for (int j = 0; j < mapColumn; j++)
                {
                    if (j == 0)
                    {
                        Console.Write(map[i, j] + " ");
                    }
                    else
                    {
                        Console.Write(map[i, j] + " ");
                    }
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

        static void MoveSpaceship()
        {
            int playerPosition = 13;
            bool isDead = false;

            MapSpaceshipRow();

            spaceshipRow[playerPosition] = spaceship;
            SpaceshipWrite();

            while (!isDead)
            {
                if (Console.KeyAvailable)
                {
                    ConsoleKeyInfo inputKey = Console.ReadKey(true);

                    if (inputKey.Key == ConsoleKey.LeftArrow && playerPosition > 0)
                    {
                        spaceshipRow[playerPosition] = "  ";
                        playerPosition--;
                        spaceshipRow[playerPosition] = spaceship;
                        Console.SetCursorPosition(0, Console.CursorTop - 1);
                        
                        SpaceshipWrite();
                    }
                    else if (inputKey.Key == ConsoleKey.RightArrow && playerPosition < 24)
                    {
                        spaceshipRow[playerPosition] = "  ";
                        playerPosition++;
                        spaceshipRow[playerPosition] = spaceship;
                        Console.SetCursorPosition(0, Console.CursorTop - 1);
                        SpaceshipWrite();
                    }
                }
            }
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;
            Console.CursorVisible = false;

            MapWrite();
            SpaceshipWrite();
            MoveSpaceship();
        }
    }
}
