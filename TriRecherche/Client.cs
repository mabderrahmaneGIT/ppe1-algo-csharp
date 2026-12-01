namespace TriRecherche;

public sealed record Client(int Id, string Nom, string Prenom, string Ville, string Email);

public static class ClientComparer
{
    // Ordre de tri : Nom, puis Prénom, puis Id (ordre total, résultat déterministe).
    public static int Comparer(Client a, Client b)
    {
        int c = string.CompareOrdinal(a.Nom, b.Nom);
        if (c != 0) return c;
        c = string.CompareOrdinal(a.Prenom, b.Prenom);
        if (c != 0) return c;
        return a.Id.CompareTo(b.Id);
    }
}
