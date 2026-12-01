namespace TriRecherche;

public static class Tests
{
    private static int _echecs;
    private static int _total;

    private static void Verifier(bool condition, string description)
    {
        _total++;
        if (!condition) { _echecs++; Console.WriteLine($"  [ECHEC] {description}"); }
        else Console.WriteLine($"  [OK]    {description}");
    }

    private static bool EstTrie(Client[] t)
    {
        for (int i = 1; i < t.Length; i++)
            if (ClientComparer.Comparer(t[i - 1], t[i]) > 0) return false;
        return true;
    }

    private static bool Identiques(Client[] a, Client[] b)
    {
        if (a.Length != b.Length) return false;
        for (int i = 0; i < a.Length; i++)
            if (!ReferenceEquals(a[i], b[i]) && a[i] != b[i]) return false;
        return true;
    }

    public static bool Executer()
    {
        Console.WriteLine("=== Tests de validation ===");
        Comparison<Client> cmp = ClientComparer.Comparer;

        // Tri : cas limites
        var vide = Array.Empty<Client>();
        Algorithmes.TriInsertion(vide, cmp); Algorithmes.TriFusion(vide, cmp);
        Verifier(vide.Length == 0, "Tri d'un tableau vide");

        var un = GenerateurClients.Generer(1).ToArray();
        var copieUn = (Client[])un.Clone();
        Algorithmes.TriInsertion(un, cmp); Algorithmes.TriFusion(un, cmp);
        Verifier(Identiques(un, copieUn), "Tri d'un tableau à 1 élément");

        // Tri : comparaison avec Array.Sort sur plusieurs tailles et graines
        foreach (int n in new[] { 2, 3, 10, 100, 537, 1000 })
        {
            foreach (int graine in new[] { 1, 2, 3 })
            {
                var source = GenerateurClients.Generer(n, graine).ToArray();
                var ref_ = (Client[])source.Clone();
                Array.Sort(ref_, cmp);

                var ins = (Client[])source.Clone(); Algorithmes.TriInsertion(ins, cmp);
                var fus = (Client[])source.Clone(); Algorithmes.TriFusion(fus, cmp);

                Verifier(EstTrie(ins) && Identiques(ins, ref_), $"Insertion = Array.Sort (n={n}, graine={graine})");
                Verifier(EstTrie(fus) && Identiques(fus, ref_), $"Fusion = Array.Sort (n={n}, graine={graine})");
            }
        }

        // Tri : déjà trié et ordre inverse
        var trie = GenerateurClients.Generer(500).ToArray(); Array.Sort(trie, cmp);
        var inverse = (Client[])trie.Clone(); Array.Reverse(inverse);
        var a1 = (Client[])trie.Clone(); Algorithmes.TriFusion(a1, cmp);
        var a2 = (Client[])inverse.Clone(); Algorithmes.TriFusion(a2, cmp);
        var a3 = (Client[])inverse.Clone(); Algorithmes.TriInsertion(a3, cmp);
        Verifier(Identiques(a1, trie), "Fusion sur tableau déjà trié");
        Verifier(Identiques(a2, trie), "Fusion sur tableau en ordre inverse");
        Verifier(Identiques(a3, trie), "Insertion sur tableau en ordre inverse");

        // Recherche
        var data = GenerateurClients.Generer(1000).ToArray();
        var dataTrie = (Client[])data.Clone(); Algorithmes.TriFusion(dataTrie, cmp);

        string present = data[500].Nom;
        int iL = Algorithmes.RechercheLineaire(data, present);
        int iD = Algorithmes.RechercheDichotomique(dataTrie, present);
        Verifier(iL >= 0 && data[iL].Nom == present, "Linéaire : nom présent trouvé");
        Verifier(iD >= 0 && dataTrie[iD].Nom == present, "Dichotomique : nom présent trouvé");
        Verifier(iD == 0 || dataTrie[iD - 1].Nom != present, "Dichotomique : première occurrence");

        Verifier(Algorithmes.RechercheLineaire(data, "Inexistant") == -1, "Linéaire : nom absent -> -1");
        Verifier(Algorithmes.RechercheDichotomique(dataTrie, "Inexistant") == -1, "Dichotomique : nom absent -> -1");
        Verifier(Algorithmes.RechercheDichotomique(vide, "X") == -1, "Dichotomique : tableau vide -> -1");
        Verifier(Algorithmes.RechercheLineaire(vide, "X") == -1, "Linéaire : tableau vide -> -1");

        // Recherche : bornes (premier et dernier nom dans l'ordre)
        Verifier(Algorithmes.RechercheDichotomique(dataTrie, dataTrie[0].Nom) == 0, "Dichotomique : premier élément");
        string dernier = dataTrie[^1].Nom;
        int iDer = Algorithmes.RechercheDichotomique(dataTrie, dernier);
        Verifier(iDer >= 0 && dataTrie[iDer].Nom == dernier, "Dichotomique : dernier nom");

        // Cohérence avec les méthodes natives pour tous les noms
        bool coherent = true;
        foreach (var nom in dataTrie.Select(c => c.Nom).Distinct())
        {
            bool nat = new List<Client>(data).Find(c => c.Nom == nom) != null;
            coherent &= nat && Algorithmes.RechercheLineaire(data, nom) >= 0
                            && Algorithmes.RechercheDichotomique(dataTrie, nom) >= 0;
        }
        Verifier(coherent, "Recherches manuelles cohérentes avec List.Find pour tous les noms");

        Console.WriteLine($"Résultat : {_total - _echecs}/{_total} tests réussis.\n");
        return _echecs == 0;
    }
}
