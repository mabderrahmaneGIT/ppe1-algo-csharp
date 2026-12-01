using TriRecherche;

Console.OutputEncoding = System.Text.Encoding.UTF8;

// Aperçu du jeu de données
Console.WriteLine("=== Aperçu du jeu de données (5 premiers clients) ===");
foreach (var c in GenerateurClients.Generer(5))
    Console.WriteLine($"{c.Id,4} | {c.Nom,-10} | {c.Prenom,-8} | {c.Ville,-10} | {c.Email}");
Console.WriteLine();

if (!Tests.Executer())
{
    Console.WriteLine("Tests en échec : benchmark annulé.");
    return 1;
}

Benchmark.Executer(new[] { 100, 500, 1000, 5000, 10000, 50000 });
return 0;
