public class ReteNeurale
{
    public int features = 5;
    public double threshold = 0.5;
    public double[] pesiT = {0.7, 0.6, 0.5, 0.3, 0.4};
    public double biasT = 0.0; 

    public int Attivazione(double x)
    {
        if (x > threshold) return 1;
        return 0;
    }

    public int CaricaPesiEBaias(double[] pesi, double bias, string filename = "baias.txt")
    {
        return 1;
    } 

    public int CalcolaPrevisione(double[] pesi, double bias, int[] input)
    {
        bias = biasT; 
        pesi = pesiT;
        double somma = bias;
        for (int i = 0; i < features; i++) 
        {
            somma += input[i] * pesi[i];
        } 
        return Attivazione(somma);
    }


    
} 


internal class Program
{
    static void main()
    {

    } 

    public class ReteNeurale
    {
        public int features = 5;
        public double threshold = 0.5;
        public double[] pesiT;
        public double biasT; 

        public int Attivazione(double x)
        {
            if (x > threshold) return 1;
            return 0;
        }

        public int CaricaPesiEBaias(double[] pesi, double bias, string filenamePesi = "pesi.txt", string filenameBias = "bias.txt")
        {
            using (StreamReader sr = new StreamReader(filenamePesi))
            {
                for (int i = 0; i < pesi.Length; i++)
                {
                    string riga = sr.ReadLine();
                    if (riga != null)
                    {
                        pesi[i] = double.Parse(riga); 
                    }
                }
                pesiT = pesi;
            }
            using (StreamReader sr = new StreamReader(filenameBias))
            {

                string rigaBias = sr.ReadLine();
                if (rigaBias != null)
                {
                    bias = double.Parse(rigaBias);
                    biasT = bias;
                    return 0;
                }
            }
            return 1;
        } 

        public int CalcolaPrevisione(double[] pesi, double bias, int[] input)
        {
            bias = biasT; 
            pesi = pesiT;
            double somma = bias;
            for (int i = 0; i < features; i++) 
            {
                somma += input[i] * pesi[i];
            } 
            return Attivazione(somma);
        } 
    } 
}


