namespace task.array2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] sozler = { "kitab", "defter", "qelem", "karandas","xetkes" };

            string soz = "qelem";

            bool tapildi = false;


            for (int i = 0; i < sozler.Length; i++)
            
            {
                if (sozler[i]==soz)
                {
                    tapildi = true;
                    break;
                }

            }
            if (tapildi)
                Console.WriteLine(soz);
            else
                Console.WriteLine("Soz tapilmadi");




















        }
    }
}
