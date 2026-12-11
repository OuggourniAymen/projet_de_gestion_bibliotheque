using System;

namespace GestionBibliotheque
{
    /// <summary>L'emprunt d'un livre par un membre.</summary>
    public class Emprunt
    {
        public int Id { get; set; }
        public int IdLivre { get; set; }
        public int IdMembre { get; set; }
        public DateTime DateEmprunt { get; set; }
        public DateTime DateRetourPrevue { get; set; }
        public DateTime? DateRetourEffective { get; set; }   // null tant que le livre n'est pas rendu

        public bool EstRendu
        {
            get { return DateRetourEffective != null; }
        }

        // Règle de gestion 5 : en retard si pas rendu et date prévue dépassée
        public bool EstEnRetard
        {
            get { return !EstRendu && DateRetourPrevue.Date < DateTime.Today; }
        }
    }
}
