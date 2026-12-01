namespace TriRecherche;

public static class Algorithmes
{
    // ---------- TRI ----------

    /// <summary>Tri par insertion. Complexité : O(n²) moyen/pire, O(n) meilleur cas. Stable, en place.</summary>
    public static void TriInsertion(Client[] t, Comparison<Client> cmp)
    {
        for (int i = 1; i < t.Length; i++)
        {
            Client cle = t[i];
            int j = i - 1;
            while (j >= 0 && cmp(t[j], cle) > 0)
            {
                t[j + 1] = t[j];
                j--;
            }
            t[j + 1] = cle;
        }
    }

    /// <summary>Tri fusion. Complexité : O(n log n) dans tous les cas. Stable, mémoire auxiliaire O(n).</summary>
    public static void TriFusion(Client[] t, Comparison<Client> cmp)
    {
        if (t.Length < 2) return;
        var aux = new Client[t.Length];
        TriFusion(t, aux, 0, t.Length - 1, cmp);
    }

    private static void TriFusion(Client[] t, Client[] aux, int gauche, int droite, Comparison<Client> cmp)
    {
        if (gauche >= droite) return;
        int milieu = gauche + (droite - gauche) / 2;
        TriFusion(t, aux, gauche, milieu, cmp);
        TriFusion(t, aux, milieu + 1, droite, cmp);
        Fusionner(t, aux, gauche, milieu, droite, cmp);
    }

    private static void Fusionner(Client[] t, Client[] aux, int gauche, int milieu, int droite, Comparison<Client> cmp)
    {
        Array.Copy(t, gauche, aux, gauche, droite - gauche + 1);
        int i = gauche, j = milieu + 1, k = gauche;
        while (i <= milieu && j <= droite)
            t[k++] = cmp(aux[j], aux[i]) < 0 ? aux[j++] : aux[i++]; // < 0 strict : conserve la stabilité
        while (i <= milieu) t[k++] = aux[i++];
        while (j <= droite) t[k++] = aux[j++];
    }

    // ---------- RECHERCHE (clé : Nom) ----------

    /// <summary>Recherche linéaire. Complexité : O(n). Retourne l'index du premier client portant ce nom, ou -1.</summary>
    public static int RechercheLineaire(Client[] t, string nom)
    {
        for (int i = 0; i < t.Length; i++)
            if (string.Equals(t[i].Nom, nom, StringComparison.Ordinal))
                return i;
        return -1;
    }

    /// <summary>
    /// Recherche dichotomique (borne inférieure). Prérequis : tableau trié par Nom.
    /// Complexité : O(log n). Retourne l'index de la première occurrence, ou -1.
    /// </summary>
    public static int RechercheDichotomique(Client[] t, string nom)
    {
        int bas = 0, haut = t.Length - 1, resultat = -1;
        while (bas <= haut)
        {
            int milieu = bas + (haut - bas) / 2;
            int c = string.CompareOrdinal(t[milieu].Nom, nom);
            if (c == 0) { resultat = milieu; haut = milieu - 1; }
            else if (c < 0) bas = milieu + 1;
            else haut = milieu - 1;
        }
        return resultat;
    }
}
