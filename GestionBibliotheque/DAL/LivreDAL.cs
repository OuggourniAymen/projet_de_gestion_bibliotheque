using System.Data;

namespace GestionBibliotheque
{
    public class LivreDAL
    {
        // Recherche multicritère (F5). 0 ou null = critère ignoré.
        public DataTable Rechercher(string titre, int idAuteur, int idCategorie, int? annee, bool disponiblesSeulement)
        {
            string sql = @"SELECT l.id_livre, l.titre, l.id_auteur, a.nom + ' ' + a.prenom AS auteur,
                                  l.id_categorie, c.libelle AS categorie, l.annee_publication,
                                  l.prix, l.nb_exemplaires
                           FROM Livres l
                           INNER JOIN Auteurs a    ON a.id_auteur = l.id_auteur
                           INNER JOIN Categories c ON c.id_categorie = l.id_categorie
                           WHERE (@titre = '' OR l.titre LIKE '%' + @titre + '%')
                             AND (@idAuteur = 0 OR l.id_auteur = @idAuteur)
                             AND (@idCategorie = 0 OR l.id_categorie = @idCategorie)
                             AND (@annee IS NULL OR l.annee_publication = @annee)
                             AND (@dispo = 0 OR l.nb_exemplaires > 0)
                           ORDER BY l.titre";
            return BaseDonnees.ExecuterSelect(sql,
                BaseDonnees.Parametre("@titre", titre),
                BaseDonnees.Parametre("@idAuteur", idAuteur),
                BaseDonnees.Parametre("@idCategorie", idCategorie),
                BaseDonnees.Parametre("@annee", annee),
                BaseDonnees.Parametre("@dispo", disponiblesSeulement ? 1 : 0));
        }

        // Livres disponibles pour la liste déroulante du formulaire d'emprunt
        public DataTable ListerDisponibles()
        {
            string sql = @"SELECT id_livre,
                                  titre + '  (' + CAST(nb_exemplaires AS VARCHAR(10)) + ' dispo.)' AS libelle
                           FROM Livres WHERE nb_exemplaires > 0 ORDER BY titre";
            return BaseDonnees.ExecuterSelect(sql);
        }

        public int ObtenirStock(int idLivre)
        {
            return BaseDonnees.CompterLignes("SELECT nb_exemplaires FROM Livres WHERE id_livre = @id",
                BaseDonnees.Parametre("@id", idLivre));
        }

        public void Ajouter(Livre l)
        {
            string sql = @"INSERT INTO Livres (titre, id_auteur, id_categorie, annee_publication, prix, nb_exemplaires)
                           VALUES (@titre, @idAuteur, @idCategorie, @annee, @prix, @nb)";
            BaseDonnees.ExecuterCommande(sql, ParametresLivre(l));
        }

        public void Modifier(Livre l)
        {
            string sql = @"UPDATE Livres
                           SET titre = @titre, id_auteur = @idAuteur, id_categorie = @idCategorie,
                               annee_publication = @annee, prix = @prix, nb_exemplaires = @nb
                           WHERE id_livre = @id";
            BaseDonnees.ExecuterCommande(sql, ParametresLivre(l));
        }

        public void Supprimer(int id)
        {
            BaseDonnees.ExecuterCommande("DELETE FROM Livres WHERE id_livre = @id",
                BaseDonnees.Parametre("@id", id));
        }

        public int CompterEmprunts(int idLivre)
        {
            return BaseDonnees.CompterLignes("SELECT COUNT(*) FROM Emprunts WHERE id_livre = @id",
                BaseDonnees.Parametre("@id", idLivre));
        }

        // Paramètres communs à Ajouter et Modifier (évite le code dupliqué)
        private Microsoft.Data.SqlClient.SqlParameter[] ParametresLivre(Livre l)
        {
            return new Microsoft.Data.SqlClient.SqlParameter[]
            {
                BaseDonnees.Parametre("@titre", l.Titre),
                BaseDonnees.Parametre("@idAuteur", l.IdAuteur),
                BaseDonnees.Parametre("@idCategorie", l.IdCategorie),
                BaseDonnees.Parametre("@annee", l.AnneePublication),
                BaseDonnees.Parametre("@prix", l.Prix),
                BaseDonnees.Parametre("@nb", l.NbExemplaires),
                BaseDonnees.Parametre("@id", l.Id)
            };
        }
    }
}
