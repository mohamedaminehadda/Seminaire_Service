namespace SeminaireService.Model
{
    public class Seminaire
    {
        public int Code { get; set; }
        public string? Intitule { get; set; }
        public string? Lieu { get; set; }
        public double Tarif {  get; set; }
        public DateTime DateSeminaire { get; set; }
        public int NombreMaximal { get; set; }

        public int? SpecialiteId { get; set; }
        public Specialite? Specialite { get; set; }
    }
}
