using System.Data;

namespace GestionBibliotheque
{
    public class CategorieBLL : IGestion<Categorie>
    {
        private CategorieDAL dal = new CategorieDAL();

        public DataTable Lister()
        {
            return dal.Lister();
        }

        public DataTable ListerPourListe()
        {
            return dal.ListerPourListe();
        }

        public void Ajouter(Categorie c)
        {
            Valider(c);
            dal.Ajouter(c);
        }

        public void Modifier(Categorie c)
        {
            if (c.Id <= 0)
                throw new RegleMetierException("Sélectionnez d'abord une catégorie dans la liste.");
            Valider(c);
            dal.Modifier(c);
        }

        public void Supprimer(int id)
        {
            if (id <= 0)
                throw new RegleMetierException("Sélectionnez d'abord une catégorie dans la liste.");

            // F4 : suppression refusée si la catégorie contient des livres
            int nb = dal.CompterLivres(id);
            if (nb > 0)
                throw new RegleMetierException("Suppression impossible : cette catégorie contient " + nb + " livre(s).");

            dal.Supprimer(id);
        }

        private void Valider(Categorie c)
        {
            c.Libelle = (c.Libelle ?? "").Trim();
            Validation.Obligatoire(c.Libelle, "Libellé");
            Validation.LongueurMax(c.Libelle, 50, "Libellé");
            if (dal.LibelleExiste(c.Libelle, c.Id))
                throw new RegleMetierException("Cette catégorie existe déjà.");
        }
    }
}
