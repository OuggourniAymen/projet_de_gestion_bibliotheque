using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;

namespace GestionBibliotheque
{
    public class EmpruntBLL
    {
        private EmpruntDAL dal = new EmpruntDAL();
        private LivreDAL livreDal = new LivreDAL();

        // Règle 4 : date de retour prévue = date d'emprunt + 14 jours
        public DateTime CalculerDateRetourPrevue(DateTime dateEmprunt)
        {
            return dateEmprunt.Date.AddDays(Parametres.DureeEmpruntJours);
        }

        // Petit résumé affiché quand on choisit un membre dans le formulaire d'emprunt
        public string SituationMembre(int idMembre)
        {
            List<Emprunt> enCours = dal.ListerEnCoursMembre(idMembre);
            int nbRetards = enCours.Count(e => e.EstEnRetard);   // LINQ

            string texte = enCours.Count + " emprunt(s) en cours sur " + Parametres.MaxEmpruntsEnCours + " autorisés";
            if (nbRetards > 0)
                texte += " — " + nbRetards + " en retard !";
            return texte;
        }

        // F6 : enregistrement d'un emprunt avec contrôle des règles 1, 2, 3 et 8
        public void Enregistrer(int idMembre, int idLivre, DateTime dateEmprunt, DateTime dateRetourPrevue)
        {
            if (idMembre <= 0)
                throw new RegleMetierException("Choisissez un membre.");
            if (idLivre <= 0)
                throw new RegleMetierException("Choisissez un livre.");
            if (dateEmprunt.Date > DateTime.Today)
                throw new RegleMetierException("La date d'emprunt ne peut pas être dans le futur.");
            if (dateRetourPrevue.Date < dateEmprunt.Date)
                throw new RegleMetierException("La date de retour prévue doit être postérieure ou égale à la date d'emprunt.");

            // Règle 1 : stock disponible
            if (livreDal.ObtenirStock(idLivre) <= 0)
                throw new RegleMetierException("Ce livre n'a plus d'exemplaire disponible.");

            List<Emprunt> enCours = dal.ListerEnCoursMembre(idMembre);

            // Règle 3 : pas de nouvel emprunt si un emprunt est en retard
            if (enCours.Any(e => e.EstEnRetard))
                throw new RegleMetierException("Ce membre a un emprunt en retard : il doit d'abord rendre le livre.");

            // Règle 2 : maximum d'emprunts simultanés
            if (enCours.Count >= Parametres.MaxEmpruntsEnCours)
                throw new RegleMetierException("Ce membre a déjà " + enCours.Count + " emprunts en cours (maximum " +
                    Parametres.MaxEmpruntsEnCours + ").");

            Emprunt emprunt = new Emprunt();
            emprunt.IdMembre = idMembre;
            emprunt.IdLivre = idLivre;
            emprunt.DateEmprunt = dateEmprunt.Date;
            emprunt.DateRetourPrevue = dateRetourPrevue.Date;

            if (!dal.Enregistrer(emprunt))
                throw new RegleMetierException("Ce livre n'a plus d'exemplaire disponible.");
        }

        // F7 : retour d'un livre. Renvoie le nombre de jours de retard (0 si à l'heure).
        public int EnregistrerRetour(int idEmprunt, DateTime dateRetour)
        {
            Emprunt e = dal.ObtenirParId(idEmprunt);
            if (e == null)
                throw new RegleMetierException("Sélectionnez un emprunt dans la liste.");
            if (e.EstRendu)
                throw new RegleMetierException("Ce livre a déjà été rendu.");
            if (dateRetour.Date < e.DateEmprunt.Date)
                throw new RegleMetierException("La date de retour ne peut pas être avant la date d'emprunt.");
            if (dateRetour.Date > DateTime.Today)
                throw new RegleMetierException("La date de retour ne peut pas être dans le futur.");

            dal.EnregistrerRetour(e, dateRetour);

            int joursRetard = (dateRetour.Date - e.DateRetourPrevue.Date).Days;
            return joursRetard > 0 ? joursRetard : 0;
        }

        // F8
        public DataTable Rechercher(string type, DateTime? debut, DateTime? fin, int idMembre)
        {
            if (debut != null && fin != null && debut.Value.Date > fin.Value.Date)
                throw new RegleMetierException("La date de début doit être avant la date de fin.");
            return dal.Rechercher(type, debut, fin, idMembre);
        }

        // F10 : export CSV des emprunts en retard (séparateur ; pour Excel en français)
        public int ExporterRetardsCsv(string cheminFichier)
        {
            DataTable retards = dal.Rechercher("retard", null, null, 0);

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("N° emprunt;Membre;Livre;Date emprunt;Retour prévu;Jours de retard");
            foreach (DataRow r in retards.Rows)
            {
                sb.AppendLine(r["id_emprunt"] + ";" +
                              Nettoyer(r["membre"].ToString()) + ";" +
                              Nettoyer(r["titre"].ToString()) + ";" +
                              Convert.ToDateTime(r["date_emprunt"]).ToString("dd/MM/yyyy") + ";" +
                              Convert.ToDateTime(r["date_retour_prevue"]).ToString("dd/MM/yyyy") + ";" +
                              r["jours_retard"]);
            }

            // UTF-8 avec BOM pour qu'Excel affiche bien les accents
            File.WriteAllText(cheminFichier, sb.ToString(), new UTF8Encoding(true));
            return retards.Rows.Count;
        }

        // Retire les ; et guillemets qui casseraient les colonnes du CSV
        private string Nettoyer(string texte)
        {
            return texte.Replace(";", ",").Replace("\"", "'");
        }
    }
}
