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
            int middle = mapColumn / 2;
            for (int i = 0; i < mapColumn; i++)
            {
                if (i == 0)
                {
                    spaceshipRow[i] = "  ";
                } else if (i == middle)
                {
                    spaceshipRow[i] = spaceship;

                } else
                {
                    spaceshipRow[i] = "  ";
                }
            }
            return spaceshipRow;
        }

        static void SpaceshipWrite()
        {
            string[] spaceshipRow = MapSpaceshipRow();

            for (int i = 0;i < mapColumn; i++)
            {
                if (i == 0)
                {
                    Console.Write(spaceshipRow[i] + " ");
                } else
                {
                    Console.Write(spaceshipRow[i] + " ");
                }
            }
            Console.WriteLine();
        }

        static void MoveSpaceship()
        {
            int playerPosition = 13;
            bool isDead = false;

            while (isDead != true)
            {
                if (Console.KeyAvailable)
                {
                    ConsoleKeyInfo inputKey = Console.ReadKey(true);

                    if (inputKey.Key == ConsoleKey.LeftArrow)
                    {
                        if (playerPosition == 0)
                        {
                            playerPosition = 0;
                        } else
                        {
                            spaceshipRow[playerPosition] = "  ";
                            playerPosition--;
                            spaceshipRow[playerPosition] = spaceship;
                            SpaceshipWrite();
                        }
                    } else if (inputKey.Key == ConsoleKey.RightArrow)
                    {
                        if (playerPosition == 24)
                        {
                            playerPosition = 24;
                        } else
                        {
                            spaceshipRow[playerPosition] = "  ";
                            playerPosition++;
                            spaceshipRow[playerPosition] = spaceship;
                            SpaceshipWrite();
                        }
                    } else if (inputKey.Key == ConsoleKey.Spacebar)
                    {
                        continue;
                    }
                }
            }
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8; ;

            MapWrite();
            SpaceshipWrite();
            MoveSpaceship();
        }
    }
}
