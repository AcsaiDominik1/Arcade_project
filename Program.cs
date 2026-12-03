namespace Arcade_project_C_
{
    internal class Program
    {
        //Settings:
        static int mapColumn = 15;
        static int mapRow = 10;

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

        static void Main(string[] args)
        {
            string[,] map = MapGenerate();

            for (int i = 0; i < mapRow; i++)
            {
                for (int j = 0; j < mapColumn; j++)
                {
                    Console.Write(map[i, j] + " ");
                }
                Console.WriteLine();
            }
        }
    }
}
