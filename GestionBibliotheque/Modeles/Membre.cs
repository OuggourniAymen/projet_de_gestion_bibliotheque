using System;

namespace GestionBibliotheque
{
    /// <summary>Un membre (adhérent) de la bibliothèque.</summary>
    public class Membre
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string Email { get; set; }
        public DateTime DateInscription { get; set; }

        public string NomComplet
        {
            get { return Nom + " " + Prenom; }
        }

        public override string ToString()
        {
            return NomComplet;
        }
    }
}
