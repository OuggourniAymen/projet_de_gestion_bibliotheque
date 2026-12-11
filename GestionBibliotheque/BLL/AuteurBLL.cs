using System.Data;

namespace GestionBibliotheque
{
    public class AuteurBLL : IGestion<Auteur>
    {
        private AuteurDAL dal = new AuteurDAL();

        public DataTable Lister()
        {
            return dal.Lister();
        }

        public DataTable ListerPourListe()
        {
            return dal.ListerPourListe();
        }

        public void Ajouter(Auteur a)
        {
            Valider(a);
            dal.Ajouter(a);
        }

        public void Modifier(Auteur a)
        {
            if (a.Id <= 0)
                throw new RegleMetierException("Sélectionnez d'abord un auteur dans la liste.");
            Valider(a);
            dal.Modifier(a);
        }

        public void Supprimer(int id)
        {
            if (id <= 0)
                throw new RegleMetierException("Sélectionnez d'abord un auteur dans la liste.");

            int nb = dal.CompterLivres(id);
            if (nb > 0)
                throw new RegleMetierException("Suppression impossible : cet auteur a " + nb +
                    " livre(s) dans le catalogue. Supprimez ou modifiez d'abord ses livres.");

            dal.Supprimer(id);
        }

        private void Valider(Auteur a)
        {
            a.Nom = (a.Nom ?? "").Trim();
            a.Prenom = (a.Prenom ?? "").Trim();
            a.Nationalite = string.IsNullOrWhiteSpace(a.Nationalite) ? null : a.Nationalite.Trim();

            Validation.Obligatoire(a.Nom, "Nom");
            Validation.Obligatoire(a.Prenom, "Prénom");
            Validation.LongueurMax(a.Nom, 50, "Nom");
            Validation.LongueurMax(a.Prenom, 50, "Prénom");
            Validation.LongueurMax(a.Nationalite, 50, "Nationalité");
        }
    }
}
