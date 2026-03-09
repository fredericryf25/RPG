using System;

namespace RPGConsoleV16.Models
{
    public enum TypeObjectifQuete
    {
        TuerMonstre,           // Tuer X monstres spécifiques
        AcheterPotion,         // Acheter X potions
        GagnerCombatFarm,      // Gagner X combats en mode farm
        EquiperRarete,         // Équiper un objet d'une rareté donnée
        VendreEquipement,      // Vendre X équipements
        GagnerSansMourir,      // Gagner X combats consécutifs sans mourir
        ObtenirEquipement      // Obtenir X équipements
    }
    
    // Groupe de monstres pour les quêtes qui acceptent plusieurs types
    public enum GroupeMonstre
    {
        Aucun = 0,
        TousGargouilles = 1  // Inclut Gargouille, FrereGargouilles, ChefGargouilles
    }

    public class Quete
    {
        public int Id { get; set; }
        public int Zone { get; set; }
        public string Titre { get; set; }
        public string Description { get; set; }
        public TypeObjectifQuete TypeObjectif { get; set; }
        public string ObjectifCible { get; set; }  // Pour potions, rareté, etc. (non-monstres)
        public int MonstreIdCible { get; set; }    // ID du monstre pour TuerMonstre
        public GroupeMonstre GroupeCible { get; set; }  // Groupe de monstres acceptés
        public int QuantiteRequise { get; set; }
        public int QuantiteActuelle { get; set; }
        public bool EstComplete { get; set; }
        public bool EstReclamee { get; set; }
        public int RecompenseOr { get; set; }

        // Constructeur pour quêtes non-monstres
        public Quete(int id, int zone, string titre, string description, TypeObjectifQuete type, string cible, int quantite, int recompense)
        {
            Id = id;
            Zone = zone;
            Titre = titre;
            Description = description;
            TypeObjectif = type;
            ObjectifCible = cible;
            MonstreIdCible = 0;
            GroupeCible = GroupeMonstre.Aucun;
            QuantiteRequise = quantite;
            QuantiteActuelle = 0;
            EstComplete = false;
            EstReclamee = false;
            RecompenseOr = recompense;
        }
        
        // Constructeur pour quêtes de monstres (par ID)
        public Quete(int id, int zone, string titre, string description, int monstreId, int quantite, int recompense)
        {
            Id = id;
            Zone = zone;
            Titre = titre;
            Description = description;
            TypeObjectif = TypeObjectifQuete.TuerMonstre;
            ObjectifCible = "";
            MonstreIdCible = monstreId;
            GroupeCible = GroupeMonstre.Aucun;
            QuantiteRequise = quantite;
            QuantiteActuelle = 0;
            EstComplete = false;
            EstReclamee = false;
            RecompenseOr = recompense;
        }
        
        // Constructeur pour quêtes de groupe de monstres
        public Quete(int id, int zone, string titre, string description, GroupeMonstre groupe, int quantite, int recompense)
        {
            Id = id;
            Zone = zone;
            Titre = titre;
            Description = description;
            TypeObjectif = TypeObjectifQuete.TuerMonstre;
            ObjectifCible = "";
            MonstreIdCible = 0;
            GroupeCible = groupe;
            QuantiteRequise = quantite;
            QuantiteActuelle = 0;
            EstComplete = false;
            EstReclamee = false;
            RecompenseOr = recompense;
        }

        public void Progresser(int quantite = 1)
        {
            if (!EstComplete)
            {
                QuantiteActuelle += quantite;
                if (QuantiteActuelle >= QuantiteRequise)
                {
                    QuantiteActuelle = QuantiteRequise;
                    EstComplete = true;
                }
            }
        }

        public string AfficherProgression()
        {
            string symbole = EstComplete ? "[X]" : "[ ]";
            string statut = EstReclamee ? "[RÉCLAMÉE]" : (EstComplete ? "[À RÉCLAMER!]" : "[EN COURS]");
            return $"{symbole} {Titre} ({QuantiteActuelle}/{QuantiteRequise}) {statut}";
        }
    }
}
