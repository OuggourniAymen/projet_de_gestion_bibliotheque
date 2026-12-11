namespace GestionBibliotheque
{
    /// <summary>Un auteur de livres.</summary>
    public class Auteur
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string Nationalite { get; set; }

        public override string ToString()
        {
            return Nom + " " + Prenom;
        }
    }
}
