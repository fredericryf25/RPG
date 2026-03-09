using System;
using RPGConsoleV16.Models;
using RPGConsoleV16.Factories;
using RPGConsoleV16.UI;

namespace RPGConsoleV16.Managers
{
    public class GameManager
    {
        private readonly Random _rnd;
        private readonly JoueurFactory _joueurFactory;
        private readonly SaveManager _saveManager;
        private readonly MenuManager _menuManager;
        private readonly CombatManager _combatManager;
        private readonly MonstreFactory _monstreFactory;
        private readonly EquipementFactory _equipementFactory;
        private readonly QuestManager _questManager;

        public GameManager()
        {
            _rnd = new Random();
            _joueurFactory = new JoueurFactory(_rnd);
            _saveManager = new SaveManager(_joueurFactory);
            _monstreFactory = new MonstreFactory(_rnd);
            _equipementFactory = new EquipementFactory(_rnd);
            _questManager = new QuestManager(_equipementFactory);
            _combatManager = new CombatManager(_rnd, _monstreFactory, _equipementFactory, _questManager);
            _menuManager = new MenuManager(_joueurFactory, _saveManager, _combatManager, _monstreFactory, _questManager);
        }

        public void Demarrer()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== MENU ===");
                Console.WriteLine("1 Jouer");
                Console.WriteLine("2 Règles");
                Console.WriteLine("3 Crédits");
                Console.WriteLine("4 Quitter");

                int c = LireChoix(1, 4);
                if (c == 1) _menuManager.MenuJouer();
                else if (c == 2) _menuManager.MenuRegles();
                else if (c == 3) _menuManager.MenuCredit();
                else return;
            }
        }

        private int LireChoix(int min, int max)
        {
            int c;
            while (!int.TryParse(Console.ReadLine(), out c) || c < min || c > max)
                Console.WriteLine(">>> Choix invalide, recommence...");
            return c;
        }
    }
}
