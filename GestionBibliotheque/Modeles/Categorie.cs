namespace GestionBibliotheque
{
    /// <summary>Une catégorie de livres (Roman, Informatique...).</summary>
    public class Categorie
    {
        public int Id { get; set; }
        public string Libelle { get; set; }

        public override string ToString()
        {
            return Libelle;
        }
    }
}
