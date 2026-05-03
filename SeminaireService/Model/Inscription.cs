namespace SeminaireService.Model
{
    public class Inscription
    {
        public DateTime DateInscription { get; set; }
        public double TauxReduction { get; set; }

        // Clés étrangères (simples entiers, pas de navigation inter-services)
        public int SeminaireCode { get; set; }
        public int ParticipantId { get; set; }
    }
    
}
