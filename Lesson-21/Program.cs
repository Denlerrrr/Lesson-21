namespace Lesson_21
{
    internal class Program
    {
        private static int[,] garden;
        private static int w;
        private static int l;
        static void Main(string[] args)
        {
            Console.WriteLine("Введите ширину поля");
            w = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Введите длину поля");
            l = Convert.ToInt32(Console.ReadLine());

            garden = new int[l, w];

            Thread thread1 = new Thread(Gardner1);
            Thread thread2 = new Thread(Gardner2);

            thread1.Start();
            thread2.Start();

            thread1.Join();
            thread2.Join();

            for (int i = 0; i < l; i++)
            {
                for (int j = 0; j < w; j++)
                {
                    Console.Write(garden[i, j] + " ");
                }
                Console.WriteLine();
            }
            Console.ReadLine();
        }

        private static void Gardner1()
        {
            for (int i = 0; i < l; i++)
            {
                for (int j = 0; j < w; j++)
                {
                    if (garden[i, j] == 0)
                        garden[i, j] = 1;
                    Thread.Sleep(1);
                }
            }
        }

        private static void Gardner2()
        {
            for (int i = w - 1; i > 0; i--)
            {
                for (int j = l - 1; j > 0; j--)
                {
                    if (garden[j, i] == 0)
                        garden[j, i] = 2;
                    Thread.Sleep(1);
                }
            }
        }
    }
}
    

