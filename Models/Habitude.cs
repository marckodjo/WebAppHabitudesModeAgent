namespace WebAppHabitudesModeAgent.Models
{
    public class Habitude
    {
        public int Id { get; set; }
        public string Nom { get; set; } = string.Empty;
        public string Frequence { get; set; } = string.Empty;
        public DateTime? DerniereSaisie { get; set; }
        public string Notes { get; set; } = string.Empty;
    }
}