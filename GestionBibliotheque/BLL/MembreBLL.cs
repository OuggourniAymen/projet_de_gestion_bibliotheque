using System;
using System.Data;

namespace GestionBibliotheque
{
    public class MembreBLL : IGestion<Membre>
    {
        private MembreDAL dal = new MembreDAL();
        private EmpruntDAL empruntDal = new EmpruntDAL();

        public DataTable Lister(string recherche)
        {
            return dal.Lister(recherche == null ? "" : recherche.Trim());
        }

        public DataTable ListerPourListe()
        {
            return dal.ListerPourListe();
        }

        public DataTable Historique(int idMembre)
        {
            return empruntDal.HistoriqueMembre(idMembre);
        }

        public void Ajouter(Membre m)
        {
            Valider(m);
            dal.Ajouter(m);
        }

        public void Modifier(Membre m)
        {
            if (m.Id <= 0)
                throw new RegleMetierException("Sélectionnez d'abord un membre dans la liste.");
            Valider(m);
            dal.Modifier(m);
        }

        public void Supprimer(int id)
        {
            if (id <= 0)
                throw new RegleMetierException("Sélectionnez d'abord un membre dans la liste.");

            // Règle 7 : pas de suppression d'un membre qui a des emprunts
            int nb = dal.CompterEmprunts(id);
            if (nb > 0)
                throw new RegleMetierException("Suppression impossible : ce membre a " + nb +
                    " emprunt(s) enregistré(s) dans l'historique.");

            dal.Supprimer(id);
        }

        private void Valider(Membre m)
        {
            m.Nom = (m.Nom ?? "").Trim();
            m.Prenom = (m.Prenom ?? "").Trim();
            m.Email = (m.Email ?? "").Trim().ToLower();

            Validation.Obligatoire(m.Nom, "Nom");
            Validation.Obligatoire(m.Prenom, "Prénom");
            Validation.Obligatoire(m.Email, "Email");
            Validation.LongueurMax(m.Nom, 50, "Nom");
            Validation.LongueurMax(m.Prenom, 50, "Prénom");
            Validation.LongueurMax(m.Email, 100, "Email");

            // Règle 6 : email valide et unique
            if (!Validation.EmailValide(m.Email))
                throw new RegleMetierException("L'adresse email n'est pas valide (exemple : prenom.nom@etu.univ.ma).");
            if (dal.EmailExiste(m.Email, m.Id))
                throw new RegleMetierException("Cet email est déjà utilisé par un autre membre.");

            if (m.DateInscription.Date > DateTime.Today)
                throw new RegleMetierException("La date d'inscription ne peut pas être dans le futur.");
        }
    }
}
