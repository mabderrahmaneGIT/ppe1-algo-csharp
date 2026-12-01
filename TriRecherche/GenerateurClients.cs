namespace TriRecherche;

public static class GenerateurClients
{
    private static readonly string[] Noms =
    {
        "Martin","Bernard","Dubois","Thomas","Robert","Richard","Petit","Durand","Leroy","Moreau",
        "Simon","Laurent","Lefebvre","Michel","Garcia","David","Bertrand","Roux","Vincent","Fournier",
        "Morel","Girard","Andre","Mercier","Dupont","Lambert","Bonnet","Francois","Martinez","Muller",
        "Meier","Keller","Weber","Huber","Schneider","Meyer","Steiner","Fischer","Gerber","Brunner"
    };

    private static readonly string[] Prenoms =
    {
        "Lucas","Emma","Louis","Jade","Gabriel","Louise","Arthur","Alice","Hugo","Lina",
        "Jules","Chloe","Adam","Rose","Leo","Anna","Noah","Mia","Nathan","Zoe",
        "Liam","Sarah","Ethan","Eva","Maxime","Clara","Theo","Lea","Samuel","Nora"
    };

    private static readonly string[] Villes =
    {
        "Geneve","Lausanne","Zurich","Berne","Bale","Fribourg","Neuchatel","Sion","Lucerne","Lugano"
    };

    public static List<Client> Generer(int n, int graine = 42)
    {
        var rnd = new Random(graine);
        var liste = new List<Client>(n);
        for (int i = 1; i <= n; i++)
        {
            string nom = Noms[rnd.Next(Noms.Length)];
            string prenom = Prenoms[rnd.Next(Prenoms.Length)];
            string ville = Villes[rnd.Next(Villes.Length)];
            string email = $"{prenom}.{nom}{i}@exemple.ch".ToLowerInvariant();
            liste.Add(new Client(i, nom, prenom, ville, email));
        }
        return liste;
    }
}
