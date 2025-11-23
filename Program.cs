namespace next.tech12_anagram
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int i = 0;
            int a = 0;
            string[] w1 = { "aet", "eat", "tea" };
            string[] w2 = { "tan", "nat", "ant" };
            string[] w3 = { "abt", "bat", "tba" };
            int w1len = w1.Length;
            int w2len = w2.Length;
            int w3len = w3.Length;
            Console.WriteLine("Enter the one letter you are looking for:");
            char letter = (char)Console.Read();
            while (i <= w1len - 1)
            {
                Console.WriteLine(w1[a][i]);
                i++;
            }
            if (w1[a].Contains(letter))
            {
                Console.WriteLine("found");
            }

            //w1 done
            i = 0;
            a++;
            while (i <= w1len - 1)
            {
                Console.WriteLine(w1[a][i]);
                i++;
            }
            i = 0;
            a = 0;
            //w1 done
            while (i <= w2len - 1)
            {
                Console.WriteLine(w2[a][i]);
                i++;
            }
            if (w2[a].Contains(letter))
            {
                Console.WriteLine("found");
            }
            //w2 done
            i = 0;
            a = 0;
            while (i <= w3len - 1)
            {
                Console.WriteLine(w3[a][i]);
                i++;
            }
            if (w3[a].Contains(letter))
            {
                Console.WriteLine("found");
            }
            //w3 done


        }

    }
}
