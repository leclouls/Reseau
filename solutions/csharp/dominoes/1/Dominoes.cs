public static class Dominoes
{
    public static bool CanChain(IEnumerable<(int, int)> dominoes)
    {
        // On transforme en liste pour pouvoir la parcourir plusieurs fois
        var list = dominoes.ToList();

        // Aucun domino = rien à relier, donc c'est bon
        if (list.Count == 0) return true;

        // ----- ÉTAPE 1 : chaque nombre a-t-il un jumeau ? -----

        // Un carnet de comptage : nombre -> combien de fois on l'a vu
        var compteur = new Dictionary<int, int>();

        // Pour chaque domino, a = côté gauche, b = côté droit
        foreach (var (a, b) in list)
        {
            // GetValueOrDefault donne 0 si on n'a encore jamais vu ce nombre
            compteur[a] = compteur.GetValueOrDefault(a) + 1;
            compteur[b] = compteur.GetValueOrDefault(b) + 1;
        }

        // Ici, avec l'exemple : 1 -> 2 fois, 2 -> 2 fois, 3 -> 2 fois

        foreach (int total in compteur.Values)
        {
            // % 2 = le reste de la division par 2
            // S'il reste quelque chose, c'est impair : un nombre est tout seul
            if (total % 2 != 0) return false;
        }

        // ----- ÉTAPE 2 : tous les dominos sont-ils reliés ? -----

        // Les nombres qu'on peut atteindre (un HashSet ignore les doublons)
        var atteints = new HashSet<int>();

        // On part du côté gauche du premier domino
        atteints.Add(list[0].Item1);

        // On fait autant de tours qu'il y a de dominos,
        // car un domino peut devenir atteignable grâce à un suivant
        for (int tour = 0; tour < list.Count; tour++)
        {
            foreach (var (a, b) in list)
            {
                // Si on peut atteindre un côté, on peut traverser
                // le domino et donc atteindre l'autre côté
                if (atteints.Contains(a)) atteints.Add(b);
                if (atteints.Contains(b)) atteints.Add(a);
            }
        }

        // Si un domino n'a jamais été atteint, il est isolé
        foreach (var (a, b) in list)
        {
            if (!atteints.Contains(a)) return false;
        }

        // Tout va par deux ET tout est relié : la chaîne est possible
        return true;
    }
}

/*
  LE POINT "." veut dire : "dans cet objet, va chercher..."
  - avec des ( )  -> une action à faire      ex : list.ToList()
  - sans ( )      -> une info à lire         ex : list.Count

  dominoes.ToList()
      Copie les dominos dans une liste, plus facile à parcourir.

  list.Count
      Le nombre d'éléments dans la liste.
      [1|2] [2|3] [3|1] -> 3

  list[0].Item1
      list[0] = le premier domino (on compte à partir de 0).
      .Item1  = son côté gauche (.Item2 = son côté droit).
      [1|2] -> Item1 vaut 1, Item2 vaut 2

  compteur.GetValueOrDefault(a)
      Cherche le nombre a dans le carnet de comptage.
      S'il y est  -> donne combien de fois on l'a vu.
      S'il n'y est pas -> donne 0 (au lieu de planter).

  compteur.Values
      Seulement les totaux du carnet, sans les nombres associés.
      Carnet : 1 -> 2 fois, 2 -> 2 fois, 3 -> 2 fois
      Values : 2, 2, 2

  atteints.Add(b)
      Ajoute b dans l'ensemble des nombres atteints.
      S'il y est déjà, il ne se passe rien.

  atteints.Contains(a)
      Pose la question : "est-ce que a est dedans ?"
      Répond true (oui) ou false (non).

  using System.Linq;
      Ici le point sert juste d'adresse : "Linq, rangé dans System".
      C'est cette ligne qui permet d'utiliser .ToList().
*/