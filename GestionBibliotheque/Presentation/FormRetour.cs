using System;
using System.Data;
using System.Windows.Forms;

namespace GestionBibliotheque
{
    /// <summary>F7 : retour d'un livre (stock + 1, retard signalé).</summary>
    public partial class FormRetour : Form
    {
        private EmpruntBLL bll = new EmpruntBLL();
        private DataTable empruntsEnCours;

        public FormRetour()
        {
            InitializeComponent();
            Theme.StyliserGrille(dgvEmprunts);
        }

        private void ChargerEmprunts()
        {
            try
            {
                empruntsEnCours = bll.Rechercher("encours", null, null, 0);
                dgvEmprunts.DataSource = empruntsEnCours;
                Theme.TitresColonnes(dgvEmprunts,
                    "id_emprunt", "N°", "id_livre", "", "id_membre", "", "membre", "Membre", "titre", "Livre",
                    "date_emprunt", "Emprunté le", "date_retour_prevue", "Retour prévu",
                    "date_retour_effective", "", "statut", "Statut", "jours_retard", "Jours de retard");
                dgvEmprunts.Columns["id_emprunt"].FillWeight = 35;
                dgvEmprunts.Columns["titre"].FillWeight = 180;
                AppliquerFiltre();
            }
            catch (Exception ex)
            {
                Boite.Erreur(ex);
            }
        }

        // Filtre en mémoire avec un DataView (pas de nouvelle requête SQL)
        private void AppliquerFiltre()
        {
            if (empruntsEnCours == null)
                return;

            // On retire les caractères spéciaux du filtre pour éviter une erreur de syntaxe
            string texte = txtFiltre.Text.Replace("'", "''").Replace("[", "").Replace("]", "")
                                         .Replace("%", "").Replace("*", "");
            empruntsEnCours.DefaultView.RowFilter = texte == "" ? "" :
                "membre LIKE '%" + texte + "%' OR titre LIKE '%" + texte + "%'";
        }

        private void btnRetour_Click(object sender, EventArgs e)
        {
            if (dgvEmprunts.SelectedRows.Count == 0)
            {
                Boite.Attention("Sélectionnez un emprunt dans la liste.");
                return;
            }

            DataGridViewRow ligne = dgvEmprunts.SelectedRows[0];
            int idEmprunt = Convert.ToInt32(ligne.Cells["id_emprunt"].Value);
            string titre = ligne.Cells["titre"].Value.ToString();

            if (!Boite.Confirmer("Enregistrer le retour de « " + titre + " » le " +
                                  dtpRetour.Value.ToString("dd/MM/yyyy") + " ?"))
                return;

            try
            {
                int joursRetard = bll.EnregistrerRetour(idEmprunt, dtpRetour.Value);

                if (joursRetard > 0)
                    Boite.Attention("Retour enregistré.\n\nATTENTION : ce livre est rendu avec " +
                                    joursRetard + " jour(s) de retard.");
                else
                    Boite.Info("Retour enregistré. Livre rendu dans les temps, merci !");

                ChargerEmprunts();
            }
            catch (Exception ex)
            {
                Boite.Erreur(ex);
            }
        }

        private void FormRetour_Load(object sender, EventArgs e)
        {
            dtpRetour.Value = DateTime.Today;
            ChargerEmprunts();
        }

        private void txtFiltre_TextChanged(object sender, EventArgs e)
        {
            AppliquerFiltre();
        }

        private void dgvEmprunts_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            Theme.ColorerRetards(dgvEmprunts);
        }

        private void btnFermer_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
