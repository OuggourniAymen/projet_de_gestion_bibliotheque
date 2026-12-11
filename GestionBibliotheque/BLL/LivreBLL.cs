using System;
using System.Data;

namespace GestionBibliotheque
{
    public class LivreBLL : IGestion<Livre>
    {
        private LivreDAL dal = new LivreDAL();

        public DataTable Rechercher(string titre, int idAuteur, int idCategorie, int? annee, bool disponiblesSeulement)
        {
            return dal.Rechercher(titre == null ? "" : titre.Trim(), idAuteur, idCategorie, annee, disponiblesSeulement);
        }

        public DataTable ListerDisponibles()
        {
            return dal.ListerDisponibles();
        }

        public void Ajouter(Livre l)
        {
            Valider(l);
            dal.Ajouter(l);
        }

        public void Modifier(Livre l)
        {
            if (l.Id <= 0)
                throw new RegleMetierException("Sélectionnez d'abord un livre dans la liste.");
            Valider(l);
            dal.Modifier(l);
        }

        public void Supprimer(int id)
        {
            if (id <= 0)
                throw new RegleMetierException("Sélectionnez d'abord un livre dans la liste.");

            int nb = dal.CompterEmprunts(id);
            if (nb > 0)
                throw new RegleMetierException("Suppression impossible : ce livre apparaît dans " + nb + " emprunt(s).");

            dal.Supprimer(id);
        }

        private void Valider(Livre l)
        {
            l.Titre = (l.Titre ?? "").Trim();
            Validation.Obligatoire(l.Titre, "Titre");
            Validation.LongueurMax(l.Titre, 150, "Titre");

            if (l.IdAuteur <= 0)
                throw new RegleMetierException("Choisissez un auteur.");
            if (l.IdCategorie <= 0)
                throw new RegleMetierException("Choisissez une catégorie.");
            if (l.AnneePublication != null && (l.AnneePublication < 1000 || l.AnneePublication > DateTime.Today.Year))
                throw new RegleMetierException("L'année de publication doit être comprise entre 1000 et " + DateTime.Today.Year + ".");
            if (l.Prix < 0)
                throw new RegleMetierException("Le prix ne peut pas être négatif.");
            if (l.NbExemplaires < 0)
                throw new RegleMetierException("Le nombre d'exemplaires ne peut pas être négatif.");
        }
    }
}
