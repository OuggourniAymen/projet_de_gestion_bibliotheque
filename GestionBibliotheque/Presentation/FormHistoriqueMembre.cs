using System;
using System.Windows.Forms;

namespace GestionBibliotheque
{
    /// <summary>F2 : historique des emprunts d'un membre (les retards sont en rouge).</summary>
    public partial class FormHistoriqueMembre : Form
    {
        private int idMembre;

        public FormHistoriqueMembre(int idMembre, string nomMembre)
        {
            InitializeComponent();
            Theme.StyliserGrille(dgvHistorique);
            this.idMembre = idMembre;
            lblSousTitre.Text = nomMembre;
        }

        private void FormHistoriqueMembre_Load(object sender, EventArgs e)
        {
            try
            {
                MembreBLL bll = new MembreBLL();
                dgvHistorique.DataSource = bll.Historique(idMembre);
                Theme.TitresColonnes(dgvHistorique,
                    "id_emprunt", "N°", "id_livre", "", "id_membre", "", "membre", "",
                    "titre", "Livre", "date_emprunt", "Emprunté le", "date_retour_prevue", "Retour prévu",
                    "date_retour_effective", "Rendu le", "statut", "Statut", "jours_retard", "Jours de retard");
                dgvHistorique.Columns["id_emprunt"].FillWeight = 35;
                dgvHistorique.Columns["titre"].FillWeight = 200;
                lblTotal.Text = "Total : " + dgvHistorique.Rows.Count + " emprunt(s)";
            }
            catch (Exception ex)
            {
                Boite.Erreur(ex);
            }
        }

        private void dgvHistorique_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            Theme.ColorerRetards(dgvHistorique);
        }

        private void btnFermer_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
