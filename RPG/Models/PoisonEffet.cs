namespace RPGConsoleV16.Models
{
    public class PoisonEffet
    {
        public int Degats { get; set; }
        public int ToursRestants { get; set; }

        public PoisonEffet(int degats, int tours)
        {
            Degats = degats;
            ToursRestants = tours;
        }
    }
}
