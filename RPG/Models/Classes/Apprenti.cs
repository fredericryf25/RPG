using System;

namespace RPGConsoleV16.Models.Classes
{
    /// <summary>
    /// Classe fictive utilisée uniquement pour le tutoriel
    /// Pas de compétences spéciales, juste une attaque de base
    /// </summary>
    public class Apprenti : Joueur
    {
        public Apprenti()
        {
            Classe = "Apprenti";
            ClasseId = 99; // ID spécial pour le tutoriel
            VieMaxBase = 150;
            VieMax = 150;
            Vie = 150;
            DegatsBase = 25;
            Recalculer();
        }
    }
}
