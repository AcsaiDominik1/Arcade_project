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

        static string[,] MapGenerate()
        {
            string[,] matrix = new string[mapRow, mapColumn];
            for (int i = 0; i < mapRow; i++)
            {
                for (int j = 0; j < mapColumn; j++)
                {
                    matrix[i, j] = "-";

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
                        Console.Write("\t\t\t\t\t" + map[i, j] + " ");
                    }
                    else
                    {
                        Console.Write(map[i, j] + " ");
                    }
                }
                Console.WriteLine();
            }
        }

        static void MapSpaceshipRow()
        {
            string[] spaceshipRow = new string[mapColumn];
            int middle = mapColumn / 2;
            for (int i = 0; i < mapColumn; i++)
            {
                if (i == 0)
                {
                    spaceshipRow[i] = " ";
                    Console.Write("\t\t\t\t\t" + spaceshipRow[i] + " ");
                } else if (i == middle)
                {
                    spaceshipRow[i] = spaceship ;
                    Console.Write(spaceshipRow[i] + " ");
                } else
                {
                    spaceshipRow[i] = " ";
                    Console.Write(spaceshipRow[i] + " ");
                }
            }
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8; ;

            MapWrite();
            MapSpaceshipRow();
        }
    }
}
