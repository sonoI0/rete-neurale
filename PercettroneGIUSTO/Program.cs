using System.Collections.Generic;

namespace Percettrone
{
    internal class Program
    {
        const int domande = 5;
        const double threshold = 0.5;
        const double lerning_rate = 0.1;
        static double[] pesi = new double[domande] { 0.7, 0.6, 0.5, 0.3, 0.4 };
        static double bias = 0.0;
        static void Main(string[] args)
        {
            string scelta = "";
            Console.WriteLine("Premere A se vuoi addestrare il percettrone o P se vuoi usarlo");
            scelta = Console.ReadLine();

            if (scelta == "P")
            {
                int[] input = new int[domande];
                Console.WriteLine("Artista famoso? (1=Sì, 0=No):");
                input[0] = int.Parse(Console.ReadLine());
                Console.WriteLine("Bel meteo? (1=Sì, 0=No):");
                input[1] = int.Parse(Console.ReadLine());
                Console.WriteLine("Amici presenti? (1=Sì, 0=No):");
                input[2] = int.Parse(Console.ReadLine());
                Console.WriteLine("Cibo buono? (1=Sì, 0=No):");
                input[3] = int.Parse(Console.ReadLine());
                Console.WriteLine("Si può bere? (1=Sì, 0=No):");
                input[4] = int.Parse(Console.ReadLine());

                int decisione = Prevedi(input);
                if (decisione == 0)
                {
                    Console.WriteLine("Non andare al concerto");
                }
                else Console.WriteLine("Vai al concerto");
            }
            else
            {
                StreamReader sr = new StreamReader("Esempio.txt");
                int carattere;
                while ((carattere = sr.Read()) != null)
                {
                    int[] input = new int[domande];
                    input[0] = carattere - 48;
                    input[1] = sr.Read() - 48;
                    input[2] = sr.Read() - 48;
                    input[3] = sr.Read() - 48;
                    input[4] = sr.Read() - 48;
                    int risposta = sr.Read() - 48;

                    double sum = bias;

                    for (int j = 0; j < domande; j++)
                    {
                        sum += input[j] * pesi[j];
                    }

                    int output = Attivazione(sum);
                    int error = risposta - output;

                    for (int j = 0; j < domande; j++)
                    {
                        pesi[j] += lerning_rate*error*input[j];
                    }

                    bias += lerning_rate * error;
                }

                Console.WriteLine("I pesi calcolati sono: " + pesi[0] + " " + pesi[1] + " " + pesi[2] + " " + pesi[3] + " " + pesi[4]);
            }

        }

        static int Attivazione(double x)
        {
            if (x > threshold)
                return 1;
            else return 0;
        }

        static int Prevedi(int[] input)
        {
            double somma = bias;
            for (int i = 0; i < domande; i++)
            {
                somma += input[i] * pesi[i];
            }
            return Attivazione(somma);
        }
    }
}
