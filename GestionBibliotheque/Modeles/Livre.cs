namespace GestionBibliotheque
{
    /// <summary>Un livre du catalogue. NbExemplaires = nombre d'exemplaires disponibles en rayon.</summary>
    public class Livre
    {
        public int Id { get; set; }
        public string Titre { get; set; }
        public int IdAuteur { get; set; }
        public int IdCategorie { get; set; }
        public int? AnneePublication { get; set; }   // peut être vide
        public decimal Prix { get; set; }
        public int NbExemplaires { get; set; }

        public bool EstDisponible
        {
            get { return NbExemplaires > 0; }
        }

        public override string ToString()
        {
            return Titre;
        }
    }
}
