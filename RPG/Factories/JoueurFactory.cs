using System;
using RPGConsoleV16.Models;
using RPGConsoleV16.Models.Classes;

namespace RPGConsoleV16.Factories
{
    public class JoueurFactory
    {
        private readonly Random _rnd;

        public JoueurFactory(Random rnd)
        {
            _rnd = rnd;
        }

        public Joueur Creer(int choix)
        {
            return choix switch
            {
                1 => new Guerrier(),
                2 => new Mage(),
                3 => new Assassin(),
                4 => new Archer(),
                5 => new Satan(_rnd),
                _ => new Guerrier()
            };
        }
    }
}
