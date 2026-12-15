
namespace Arcade_project_C_
{
    using System.Diagnostics;
    using System.Reflection;

    internal class Program
    {
        static Random r = new Random();

        // Settings
        static readonly int mapColumn = 25;
        static readonly int mapRow = 10;

        const string spaceship = "🚀";
        const string S1enemy = "🛸";
        const string bullet = "🧨";

        static readonly int bulletMoveTime = 100;

        static string[] spaceshipRow = new string[mapColumn];
        static string[,] matrix = new string[mapRow, mapColumn];
        static int[,] bulletPositions = new int[20, 2];
        static string[,] enemies = new string[mapRow, mapColumn];

        static Stopwatch bulletTimer = new Stopwatch();
        static Stopwatch gameTimer = new Stopwatch();
        static Stopwatch spawnTimer = Stopwatch.StartNew();
        static Stopwatch moveTimer = Stopwatch.StartNew();

        static bool isDead = false;
        static int playerPosition = 13;
        static bool keyPressed = false;
        static int enemiesKilled = 0;
        static int livesLeft = 3;
        const int maxLives = 3;

        static string[,] MapGenerate()
        {
            for (int i = 0; i < mapRow; i++)
            {
                for (int j = 0; j < mapColumn; j++)
                {
                    matrix[i, j] = "  ";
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

            for (int i = 0; i < enemies.GetLength(0); i++)
            {
                for (int j = 0; j < enemies.GetLength(1); j++)
                {
                    if (enemies[i, j] != null && enemies[i, j] != "")
                    {
                        matrix[i % mapRow, j] = enemies[i, j];
                    }
                }
            }

            Title();

            HUD();

            Console.SetCursorPosition(0, 4);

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

            gameTimer.Start();

            spaceshipRow[playerPosition] = spaceship;

            Console.Clear();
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
                        bool bulletPlaced = false;

                        for (int i = 0; i < bulletPositions.GetLength(0); i++)
                        {
                            if (bulletPositions[i, 0] == -1 && !bulletPlaced)
                            {
                                bulletPositions[i, 0] = mapRow - 1;
                                bulletPositions[i, 1] = playerPosition;

                                bulletPlaced = true;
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
                BulletInspection();
                UpdateEnemies();
                CheckAlive();
                GameDraw();
                if (isDead == true)
                {
                    GameOver();
                }
            }
        }

        static void UpdateEnemies()
        {
            if (moveTimer.ElapsedMilliseconds >= 500)
            {
                MoveEnemies();
                moveTimer.Restart();
            }

            if (spawnTimer.ElapsedMilliseconds >= 1000)
            {
                SpawnEnemy();
                spawnTimer.Restart();
            }
        }

        static bool isColumnFree(int oszlop)
        {
            for (int i = 0; i < enemies.GetLength(0); i++)
            {
                if (enemies[i, oszlop] == S1enemy)
                {
                    return false;
                }
            }

            return true;
        }

        static bool hasFreeColumn()
        {
            for (int i = 0; i < enemies.GetLength(1); i++)
            {
                if (isColumnFree(i))
                {
                    return true;
                }
            }

            return false;
        }

        static void SpawnEnemy()
        {
            if (hasFreeColumn() == true)
            {
                int oszlop = r.Next(0, enemies.GetLength(1));

                while (isColumnFree(oszlop) == false)
                {
                    oszlop = r.Next(0, enemies.GetLength(1));
                }

                enemies[0, oszlop] = S1enemy;
            }
        }

        static void MoveEnemies()
        {
            for (int i = enemies.GetLength(0) - 1; i >= 0; i--)
            {
                for (int j = 0; j < enemies.GetLength(1); j++)
                {
                    if (enemies[i, j] == S1enemy)
                    {
                        if (i < enemies.GetLength(0) - 1)
                        {
                            enemies[i + 1, j] = S1enemy;
                        }
                        else
                        {
                            enemies[i, j] = "";
                            livesLeft--;

                            if (livesLeft == 0)
                            {
                                isDead = true;
                            }
                        }

                        if (i < enemies.GetLength(0) - 1)
                        {
                            enemies[i, j] = "";
                        }
                    }
                }
            }
        }

        static void BulletInspection()
        {
            for (int i = 0; i < enemies.GetLength(0); i++)
            {
                for (int j = 0; j < enemies.GetLength(1); j++)
                {
                    if (enemies[i, j] == S1enemy)
                    {
                        bool hit = false;

                        for (int k = 0; k < bulletPositions.GetLength(0); k++)
                        {
                            if (!hit &&
                                bulletPositions[k, 0] == i &&
                                bulletPositions[k, 1] == j)
                            {
                                enemiesKilled++;

                                enemies[i, j] = "";

                                bulletPositions[k, 0] = -1;
                                bulletPositions[k, 1] = -1;

                                hit = true;
                            }
                        }
                    }
                }
            }
        }

        static void Title()
        {
            Console.SetCursorPosition(0, 0);
            Console.WriteLine("\t Space Warrior");
            Console.WriteLine("");
        }

        static void HUD()
        {
            int width = mapColumn * 3;

            string hearts = "";
            for (int i = 0; i < maxLives; i++)
            {
                hearts += i < livesLeft ? "💖" : "🖤";
            }

            string time = gameTimer.Elapsed.ToString(@"m\:ss");

            Console.SetCursorPosition(0, 2);
            Console.Write($"{hearts}   Pontszám: {enemiesKilled}   Idő: {time}".PadRight(width));

            Console.SetCursorPosition(0, mapRow + 5);
            Console.Write("← → mozgás    SPACE lövés".PadRight(width));
        }

        static void CheckAlive()
        {
            if (enemies[mapRow - 1, playerPosition] == S1enemy)
            {
                isDead = true;
            }
        }

        static void GameOver()
        {
            gameTimer.Stop();
            Console.Clear();

            string time = gameTimer.Elapsed.ToString(@"m\:ss");

            Console.SetCursorPosition(0, 0);
            Console.WriteLine("\t Game Over");
            Console.WriteLine();
            Console.Write($"\t Pontszám: {enemiesKilled} Idő: {time}");
            Console.WriteLine();
            Console.WriteLine("Köszönjük, hogy a játékunkat választotta!");
            Thread.Sleep(10000);
            Console.Clear();
            Console.SetCursorPosition(0, 0);
            Menu();
        }

        static void Exit()
        {
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("Köszönjük, hogy a játékunkat választotta!");
            Thread.Sleep(2000);
            Console.WriteLine();
        }

        static void Menu()
        {
            keyPressed = false;
            Console.WriteLine();
            Console.WriteLine("Üdvözöllek a Space Warrior nevű játékunkban!");
            Console.WriteLine("A játékot fejlesztették: ");
            Console.WriteLine("\t• Gülcan Samet Levente");
            Console.WriteLine("\t• Takács-Taksonyi Botond");
            Console.WriteLine("\t• Acsai Dominik");
            Console.WriteLine("");
            Console.WriteLine("A játék indításához nyomja meg az 1-es gombot");
            Console.WriteLine("A kilépéshez nyomja meg a 2-es gombot");

            do
            {
                if (Console.KeyAvailable)
                {
                    ConsoleKeyInfo inputKey = Console.ReadKey(true);

                    if (inputKey.Key == ConsoleKey.D1)
                    {
                        keyPressed = true;
                        GameLoop();
                    }
                    else if (inputKey.Key == ConsoleKey.D2)
                    {
                        keyPressed = true;
                        Exit();
                    }
                }
            } while (keyPressed == false);
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;
            Console.CursorVisible = false;

            Menu();
        }
    }
}