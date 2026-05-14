using System;
using System.IO;
using System.Globalization;

public static class Config 
{
    public const int Features = 5;
    public const float Threshold = 0.5f;

    // Funzione di attivazione (step)
    public static int Activation(float x) 
    {
        return x > Threshold ? 1 : 0;
    }

    // Carica pesi e bias da file
    public static bool CaricaPesi(string filename, float[] weights, out float bias)
    {
        bias = 0.0f;

        if (!File.Exists(filename))
        {
            Console.WriteLine(string.Format("Errore: file {0} non trovato!", filename));
            return false;
        }

        try
        {
            string[] lines = File.ReadAllLines(filename);
            int lineIndex = 0;

            for (int i = 0; i < Features; i++)
            {
                if (lineIndex >= lines.Length)
                {
                    Console.WriteLine(string.Format("Errore nella lettura del peso {0}", i));
                    return false;
                }

                string line = lines[lineIndex++];
                // Divide the line at ':' and takes the right side, ignoring "Peso X"
                string[] parts = line.Split(':');
                if (parts.Length < 2 || !float.TryParse(parts[parts.Length - 1].Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out weights[i]))
                {
                    Console.WriteLine(string.Format("Errore nella lettura del peso {0}", i));
                    return false;
                }
            }

            if (lineIndex >= lines.Length)
            {
                Console.WriteLine("Errore nella lettura del bias");
                return false;
            }

            string biasLine = lines[lineIndex];
            string[] biasParts = biasLine.Split(':');
            if (biasParts.Length < 2 || !float.TryParse(biasParts[biasParts.Length - 1].Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out bias))
            {
                Console.WriteLine("Errore nella lettura del bias");
                return false;
            }

            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine(string.Format("Errore durante la lettura del file: {0}", ex.Message));
            return false;
        }
    }

    // Funzione di previsione
    public static int Prevedi(float[] weights, float bias, int[] input) 
    {
        float somma = bias;
        for (int i = 0; i < Features; i++) 
        {
            somma += input[i] * weights[i];
        }
        return Activation(somma);
    }
}
