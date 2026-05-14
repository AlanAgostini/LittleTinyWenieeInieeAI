using System;

class Program
{
    static void Main(string[] args)
    {
        float[] weights = new float[Config.Features];
        float bias;

        // Richiama la funzione dalla classe Config passandogli i parametri con le keyword adatte
        if (!Config.CaricaPesi("pesi_concerto.txt", weights, out bias))
        {
            Environment.Exit(1);
        }

        Console.WriteLine("Inserisci i dati:");
        int[] input = new int[Config.Features];

        input[0] = LeggiIntero("Artista famoso? (1=Si, 0=No): ");
        input[1] = LeggiIntero("Bel meteo? (1=Si, 0=No): ");
        input[2] = LeggiIntero("Amici presenti? (1=Si, 0=No): ");
        input[3] = LeggiIntero("Cibo buono? (1=Si, 0=No): ");
        input[4] = LeggiIntero("Alcool disponibile? (1=Si, 0=No): ");

        // Richiama la funzione dalla classe Config
        int decisione = Config.Prevedi(weights, bias, input);

        if (decisione == 1) 
        {
            Console.WriteLine("\n🎉 Vai al concerto!");
        } 
        else 
        {
            Console.WriteLine("\n🏠 Resta a casa!");
        }
    }

    // Funzione di supporto per gestire l'input dell'utente in modo sicuro evitando crash
    static int LeggiIntero(string prompt)
    {
        Console.Write(prompt);
        while (true)
        {
            int result;
            if (int.TryParse(Console.ReadLine(), out result))
            {
                return result;
            }
            Console.WriteLine("Input non valido. Inserisci 1 o 0.");
            Console.Write(prompt);
        }
    }
}
