namespace _28_EKİM_ÖDEV
{
    internal class Program
    {
        static void Main(string[] args)
        {


            Console.Write("Matris boyutunu girin (N): ");
            int N = Convert.ToInt32(Console.ReadLine());
            int negatif = 0;
            int[,] matris = new int[N, N];
            Random rastgele = new Random();

            for (int i = 0; i < N; i++)
            {
                for (int j = 0; j < N; j++)
                {
                    matris[i, j] = rastgele.Next(-9, 10);
                    if (matris[i, j]<0)
                    {
                        negatif++;
                    }
                }


            }


            Console.WriteLine("Oluşturulan matris:");
            for (int i = 0; i < N; i++)
            {
                for (int j = 0; j < N; j++)
                {


                    Console.Write($"{matris[i, j],3}");
                    if (j<N-1)
                    {
                        Console.Write(",");
                    }

                }
                Console.WriteLine();


            }
            Console.WriteLine("----------------------");
            int köşegen = 0;
            Console.Write("Ana köşegen toplamı:");
            for (int i = 0; i<N; i++)
            {
                köşegen+=matris[i, i];
                if (matris[i, i]<0)
                {
                    Console.Write("("+matris[i, i]+")");
                }
                else
                {
                    Console.Write(matris[i, i]);
                }
                if (i<N-1)
                {
                    Console.Write("+");
                }
            }
            Console.WriteLine("="+köşegen);
            Console.WriteLine("----------------------");
            int çarpım = 1;
            Console.Write("Yardımcı köşegen çarpımı:");
            for (int i = 0; i<N; i++)
            {
                if (matris[i, N-1-i]<0)
                {
                    Console.Write("("+matris[i, N-1-i]+")");
                }
                else
                {
                    Console.Write(matris[i, N-1-i]);
                }
                if (i<N-1)
                {
                    Console.Write("x");
                }
                çarpım*=matris[i, N-1-i];
            }
            Console.WriteLine("="+çarpım);
            Console.WriteLine("----------------------");
            Console.WriteLine("Matrisin içindeki negatif sayıların adedi:"+negatif);
            Console.WriteLine("----------------------");
            Console.Write("Matrisin asal elemanları:");
            for(int i=0; i<N; i++)
            {
                for(int j=0; j<N; j++)
                {
                    int sayı = matris[i, j];
                    bool asalMı = true;
                    if(sayı<2)
                        asalMı=false;
                    else
                    {
                        for(int k=0; k<N;  k++)
                        {
                            if(sayı%k==0)
                            {
                                asalMı=false;
                                break;
                            }
                        }
                    }
                    if(asalMı)
                    {
                        Console.Write(matris[i,j]+"   ");
                    }
                   
                }
            }

         



                }







            }
        }
    

