using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace GestionBibliotheque
{
    /// <summary>
    /// Couche d'accès aux données : méthodes communes utilisées par toutes les classes DAL.
    /// Toutes les requêtes sont paramétrées (protection contre l'injection SQL).
    /// </summary>
    public static class BaseDonnees
    {
        public static SqlConnection ObtenirConnexion()
        {
            return new SqlConnection(Parametres.ChaineConnexion);
        }

        // Crée un paramètre SQL ; une valeur null devient DBNull.Value
        public static SqlParameter Parametre(string nom, object valeur)
        {
            return new SqlParameter(nom, valeur ?? DBNull.Value);
        }

        // SELECT qui renvoie un tableau (pour remplir un DataGridView ou un ComboBox)
        public static DataTable ExecuterSelect(string sql, params SqlParameter[] parametres)
        {
            using (SqlConnection con = ObtenirConnexion())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddRange(parametres);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // INSERT / UPDATE / DELETE : renvoie le nombre de lignes touchées
        public static int ExecuterCommande(string sql, params SqlParameter[] parametres)
        {
            using (SqlConnection con = ObtenirConnexion())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddRange(parametres);
                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        // Requête qui renvoie une seule valeur (COUNT, SUM...)
        public static object ExecuterScalaire(string sql, params SqlParameter[] parametres)
        {
            using (SqlConnection con = ObtenirConnexion())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddRange(parametres);
                con.Open();
                return cmd.ExecuteScalar();
            }
        }

        public static int CompterLignes(string sql, params SqlParameter[] parametres)
        {
            object resultat = ExecuterScalaire(sql, parametres);
            return resultat == null || resultat == DBNull.Value ? 0 : Convert.ToInt32(resultat);
        }
    }
}
