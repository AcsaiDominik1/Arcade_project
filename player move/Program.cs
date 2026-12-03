namespace player_move
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int plp = 25 / 2;

            bool isdead = false;

            while (isdead != true)
            {
                if (Console.KeyAvailable)
                {
                    ConsoleKeyInfo inputkey = Console.ReadKey(true);

                    if (inputkey.Key == ConsoleKey.LeftArrow)
                    {
                        if (plp == 0)
                        {
                            plp = 0;
                        }

                        else
                        {
                            plp--;
                        }
                    }
                    else if (inputkey.Key == ConsoleKey.RightArrow)
                    {
                        if (plp == 24)
                        {
                            plp = 24;
                        }

                        else
                        {
                            plp++;
                        }
                    }
                    else if (inputkey.Key == ConsoleKey.Spacebar)
                    {
                        continue;
                    }
                }
            }
        }
    }
}