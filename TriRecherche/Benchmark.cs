using System.Diagnostics;

namespace TriRecherche;

public static class Benchmark
{
    private const int Repetitions = 7;

    // Médiane en millisecondes de plusieurs exécutions (réduit l'effet des pics isolés).
    private static double Mesurer(Action preparation, Action action)
    {
        var temps = new double[Repetitions];
        for (int r = 0; r < Repetitions; r++)
        {
            preparation();
            var sw = Stopwatch.StartNew();
            action();
            sw.Stop();
            temps[r] = sw.Elapsed.TotalMilliseconds;
        }
        Array.Sort(temps);
        return temps[Repetitions / 2];
    }

    // Recherche : très rapide, donc on répète la recherche sur un lot de clés.
    private static double MesurerParRecherche(Func<string, int> recherche, string[] cles)
    {
        var temps = new double[Repetitions];
        for (int r = 0; r < Repetitions; r++)
        {
            var sw = Stopwatch.StartNew();
            foreach (var k in cles) recherche(k);
            sw.Stop();
            temps[r] = sw.Elapsed.TotalMilliseconds * 1000.0 / cles.Length; // µs par recherche
        }
        Array.Sort(temps);
        return temps[Repetitions / 2];
    }

    public static void Executer(int[] tailles)
    {
        Comparison<Client> cmp = ClientComparer.Comparer;

        // Échauffement JIT
        var chaud = GenerateurClients.Generer(500).ToArray();
        Algorithmes.TriInsertion((Client[])chaud.Clone(), cmp);
        Algorithmes.TriFusion((Client[])chaud.Clone(), cmp);
        Array.Sort((Client[])chaud.Clone(), cmp);
        Algorithmes.RechercheLineaire(chaud, "Martin");

        Console.WriteLine("=== TRI (ms, médiane de " + Repetitions + " exécutions) ===");
        Console.WriteLine($"{"n",8} | {"Insertion",10} | {"Fusion",10} | {"Array.Sort",10} | {"Fusion/Native",13}");
        Console.WriteLine(new string('-', 62));

        foreach (int n in tailles)
        {
            var source = GenerateurClients.Generer(n).ToArray();
            Client[] tmp = source;

            double ins = Mesurer(() => tmp = (Client[])source.Clone(), () => Algorithmes.TriInsertion(tmp, cmp));
            double fus = Mesurer(() => tmp = (Client[])source.Clone(), () => Algorithmes.TriFusion(tmp, cmp));
            double nat = Mesurer(() => tmp = (Client[])source.Clone(), () => Array.Sort(tmp, cmp));

            Console.WriteLine($"{n,8} | {ins,10:F3} | {fus,10:F3} | {nat,10:F3} | {fus / Math.Max(nat, 1e-6),12:F1}x");
        }

        Console.WriteLine();
        Console.WriteLine("=== RECHERCHE (µs par recherche, médiane de " + Repetitions + " lots de 1000 clés) ===");
        Console.WriteLine($"{"n",8} | {"Lineaire",10} | {"List.Find",10} | {"Dichotomie",10} | {"Array.BinSrch",13}");
        Console.WriteLine(new string('-', 62));

        foreach (int n in tailles)
        {
            var source = GenerateurClients.Generer(n).ToArray();
            var triee = (Client[])source.Clone();
            Algorithmes.TriFusion(triee, cmp);
            var liste = new List<Client>(source);

            // Clés réparties de façon déterministe, dont des absentes (pire cas pour la linéaire).
            var rnd = new Random(7);
            var cles = new string[1000];
            for (int i = 0; i < cles.Length; i++)
                cles[i] = i % 2 == 0 ? source[rnd.Next(n)].Nom : "Absent" + i;

            var sentinelle = new Client(0, "", "", "", "");
            int Natif(string k)
            {
                var c = sentinelle with { Nom = k };
                return Array.BinarySearch(triee, c, Comparer<Client>.Create((a, b) => string.CompareOrdinal(a.Nom, b.Nom)));
            }

            double lin = MesurerParRecherche(k => Algorithmes.RechercheLineaire(source, k), cles);
            double find = MesurerParRecherche(k => liste.Find(c => c.Nom == k) is null ? -1 : 1, cles);
            double dic = MesurerParRecherche(k => Algorithmes.RechercheDichotomique(triee, k), cles);
            double bs = MesurerParRecherche(Natif, cles);

            Console.WriteLine($"{n,8} | {lin,10:F3} | {find,10:F3} | {dic,10:F3} | {bs,13:F3}");
        }
        Console.WriteLine();
    }
}
