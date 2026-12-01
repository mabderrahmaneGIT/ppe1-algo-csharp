# Projet 2 — Tri et recherche sur un jeu de données clients

Classe E1A — Algorithmique C# — .NET 8

## 1. Contenu

| Fichier | Rôle |
|---|---|
| `Client.cs` | Modèle `Client` et comparateur (Nom, Prénom, Id) |
| `GenerateurClients.cs` | Génération déterministe (graine fixe) d'un jeu de données |
| `Algorithmes.cs` | Tri par insertion, tri fusion, recherche linéaire, recherche dichotomique |
| `Tests.cs` | 51 tests de validation |
| `Benchmark.cs` | Mesure comparative manuel vs natif |
| `Program.cs` | Aperçu des données, tests, benchmark |

Exécution : `dotnet run -c Release`. Les tests s'exécutent avant le benchmark ; un échec l'annule.

## 2. Méthode

- Données : clients générés avec `Random(42)`. Clé de recherche : `Nom` (40 noms distincts, doublons nombreux).
- Tri : ordre `Nom`, `Prénom`, `Id`. Référence : `Array.Sort` avec le même comparateur.
- Recherche : linéaire sur tableau non trié, dichotomique sur tableau trié (première occurrence). Références : `List.Find`, `Array.BinarySearch`.
- Lot de recherche : 1000 clés, 50 % présentes, 50 % absentes.
- Mesure : `Stopwatch`, échauffement JIT, médiane de 7 exécutions, build Release.
- Algorithmes manuels : aucune méthode native de tri ou de recherche (`Array.Copy` utilisé uniquement dans la fusion pour copier un segment).

## 3. Validation (51/51 réussis)

- Tri : tableau vide, 1 élément, tailles 2 à 1000 sur 3 graines, tableau déjà trié, ordre inverse. Résultat identique à `Array.Sort` élément par élément.
- Recherche : nom présent, nom absent, tableau vide, premier et dernier élément, première occurrence, cohérence avec `List.Find` pour tous les noms.

## 4. Résultats

Machine d'exécution : environnement conteneur Linux, .NET 8.0. Valeurs absolues non transposables ; seuls les ordres de grandeur et les ratios sont exploitables.

### Tri (ms)

| n | Insertion | Fusion | Array.Sort | Fusion / natif |
|---:|---:|---:|---:|---:|
| 100 | 0,052 | 0,030 | 0,009 | 3,3x |
| 500 | 0,730 | 0,209 | 0,083 | 2,5x |
| 1 000 | 2,756 | 0,481 | 0,216 | 2,2x |
| 5 000 | 68,717 | 2,667 | 1,446 | 1,8x |
| 10 000 | 291,485 | 2,586 | 2,416 | 1,1x |
| 50 000 | 5 212,004 | 18,945 | 14,522 | 1,3x |

### Recherche (µs par recherche)

| n | Linéaire | List.Find | Dichotomique | Array.BinarySearch |
|---:|---:|---:|---:|---:|
| 100 | 0,764 | 0,654 | 0,128 | 0,143 |
| 500 | 2,900 | 2,527 | 0,169 | 0,155 |
| 1 000 | 5,787 | 4,848 | 0,160 | 0,166 |
| 5 000 | 9,942 | 22,939 | 0,189 | 0,182 |
| 10 000 | 12,774 | 46,017 | 0,199 | 0,217 |
| 50 000 | 105,453 | 127,222 | 0,077 | 0,263 |

## 5. Complexités observées

### Tri

| Algorithme | Théorie (moyen) | Observation |
|---|---|---|
| Insertion | O(n²) | n ×10 (1 000 → 10 000) : temps ×106. Attendu ×100. Conforme. |
| Fusion | O(n log n) | n ×5 (10 000 → 50 000) : temps ×7,3. Attendu ≈ ×5,8. Conforme à l'ordre de grandeur. |
| Array.Sort | O(n log n) (introsort) | Même croissance que la fusion. |

- À n = 50 000, l'insertion prend 5,2 s contre 19 ms pour la fusion : facteur ≈ 275.
- À n ≤ 100, l'insertion reste compétitive (surcoût de récursion et d'allocation de la fusion).
- La fusion manuelle reste 1,1x à 3,3x plus lente que `Array.Sort`. Le natif gagne par un code optimisé et sans allocation auxiliaire.
- Le tri fusion consomme O(n) de mémoire auxiliaire ; l'insertion O(1). Le tri fusion est stable ; `Array.Sort` ne l'est pas, mais l'ordre total (Id en dernier critère) rend les résultats identiques.

### Recherche

| Algorithme | Théorie | Observation |
|---|---|---|
| Linéaire | O(n) | Croissance proche du linéaire de 500 à 50 000 (2,9 → 105 µs). |
| List.Find | O(n) | Même classe ; surcoût du délégué visible sur certaines tailles. |
| Dichotomique | O(log n) | Quasi constante (≈ 0,13–0,20 µs) sur 100 → 50 000 éléments. |
| Array.BinarySearch | O(log n) | Équivalent à la version manuelle. |

- Amortissement du tri : le coût du tri (O(n log n)) est rentabilisé dès que le nombre de recherches dépasse environ log n × constante ; pour 1 000 recherches sur 50 000 clients, tri (19 ms) + dichotomie (≈ 0,2 ms) reste inférieur à la linéaire (≈ 105 ms).

## 6. Limites de la mesure

- Les clés présentes sont trouvées très tôt (40 noms distincts) ; le coût linéaire provient surtout des clés absentes (parcours complet). La valeur de n = 5 000 → 10 000 (9,9 → 12,8 µs) est sous-linéaire à cause de ce biais et de la précision du chronomètre.
- Anomalie : dichotomie à n = 50 000 (0,077 µs) inférieure aux autres tailles. Cause probable : bruit de mesure / compilation JIT par paliers. Non interprétable comme propriété algorithmique.
- Mesures à l'échelle sub-microseconde : résolution du chronomètre et activité du système influencent les valeurs. La médiane limite l'effet, ne l'élimine pas.
- Un benchmark rigoureux utiliserait BenchmarkDotNet (indisponible dans l'environnement sans accès NuGet).
- Jeu de données synthétique : distribution uniforme des noms, non représentative d'un fichier clients réel.
