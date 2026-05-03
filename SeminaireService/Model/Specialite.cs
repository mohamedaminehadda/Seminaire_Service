namespace SeminaireService.Model
{
    public class Specialite
    {
        public int SpecialiteId { get; set; }
        public string? Nom {  get; set; }
        public string? Abreviation { get; set; }

        public List<Seminaire> Seminaires { get; set; } = new List<Seminaire>();
    }
}
