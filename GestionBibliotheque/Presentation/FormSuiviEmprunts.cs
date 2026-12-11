using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace GestionBibliotheque
{
    /// <summary>
    /// F8 : suivi des emprunts (en cours / en retard / historique) avec filtres par période et par membre.
    /// F10 : export des emprunts en retard en CSV.
    /// </summary>
    public partial class FormSuiviEmprunts : Form
    {
        private EmpruntBLL bll = new EmpruntBLL();

        public FormSuiviEmprunts()
        {
            InitializeComponent();
            Theme.StyliserGrille(dgvEnCours);
            Theme.StyliserGrille(dgvRetard);
            Theme.StyliserGrille(dgvHistorique);
        }


        // Dessin des onglets : texte bleu et trait doré sous l'onglet sélectionné
        private void tabEmprunts_DrawItem(object sender, DrawItemEventArgs e)
        {
            Rectangle r = tabEmprunts.GetTabRect(e.Index);
            bool selectionne = e.Index == tabEmprunts.SelectedIndex;

            e.Graphics.FillRectangle(Brushes.White, r);
            TextRenderer.DrawText(e.Graphics, tabEmprunts.TabPages[e.Index].Text, Theme.PoliceGras, r,
                selectionne ? Theme.Primaire : Theme.TexteDoux,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

            if (selectionne)
            {
                using (SolidBrush trait = new SolidBrush(Theme.Or))
                    e.Graphics.FillRectangle(trait, r.X + Theme.S(12), r.Bottom - Theme.S(3), r.Width - Theme.S(24), Theme.S(3));
            }
        }

        private void FormSuiviEmprunts_Load(object sender, EventArgs e)
        {
            try
            {
                dtpDebut.Value = DateTime.Today.AddMonths(-1);
                dtpFin.Value = DateTime.Today;
                dtpDebut.Enabled = false;
                dtpFin.Enabled = false;

                DataTable membres = new MembreBLL().ListerPourListe();
                DataRow ligne = membres.NewRow();
                ligne["id_membre"] = 0;
                ligne["nom_complet"] = "(Tous les membres)";
                membres.Rows.InsertAt(ligne, 0);
                cmbMembre.DisplayMember = "nom_complet";
                cmbMembre.ValueMember = "id_membre";
                cmbMembre.DataSource = membres;

                ChargerTout();
            }
            catch (Exception ex)
            {
                Boite.Erreur(ex);
            }
        }

        private void ChargerTout()
        {
            try
            {
                DateTime? debut = null;
                DateTime? fin = null;
                if (chkPeriode.Checked)
                {
                    debut = dtpDebut.Value.Date;
                    fin = dtpFin.Value.Date;
                }
                int idMembre;
                int.TryParse(Convert.ToString(cmbMembre.SelectedValue), out idMembre);

                Remplir(dgvEnCours, pageEnCours, "En cours", bll.Rechercher("encours", debut, fin, idMembre));
                Remplir(dgvRetard, pageRetard, "En retard", bll.Rechercher("retard", debut, fin, idMembre));
                Remplir(dgvHistorique, pageHistorique, "Historique", bll.Rechercher("historique", debut, fin, idMembre));
                tabEmprunts.Invalidate();
            }
            catch (Exception ex)
            {
                Boite.Erreur(ex);
            }
        }

        private void Remplir(DataGridView dgv, TabPage page, string titre, DataTable donnees)
        {
            dgv.DataSource = donnees;
            Theme.TitresColonnes(dgv,
                "id_emprunt", "N°", "id_livre", "", "id_membre", "", "membre", "Membre", "titre", "Livre",
                "date_emprunt", "Emprunté le", "date_retour_prevue", "Retour prévu",
                "date_retour_effective", "Rendu le", "statut", "Statut", "jours_retard", "Jours de retard");
            dgv.Columns["id_emprunt"].FillWeight = 35;
            dgv.Columns["titre"].FillWeight = 180;
            page.Text = titre + " (" + donnees.Rows.Count + ")";
        }

        // F10 : export CSV
        private void btnExporter_Click(object sender, EventArgs e)
        {
            SaveFileDialog dialogue = new SaveFileDialog();
            dialogue.Title = "Exporter les emprunts en retard";
            dialogue.Filter = "Fichier CSV (*.csv)|*.csv";
            dialogue.FileName = "emprunts_en_retard_" + DateTime.Today.ToString("yyyy-MM-dd") + ".csv";

            if (dialogue.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                int nb = bll.ExporterRetardsCsv(dialogue.FileName);
                Boite.Info(nb + " emprunt(s) en retard exporté(s) dans :\n" + dialogue.FileName);
            }
            catch (Exception ex)
            {
                Boite.Erreur(ex);
            }
        }

        private void chkPeriode_CheckedChanged(object sender, EventArgs e)
        {
            dtpDebut.Enabled = chkPeriode.Checked;
            dtpFin.Enabled = chkPeriode.Checked;
        }

        private void btnFiltrer_Click(object sender, EventArgs e)
        {
            ChargerTout();
        }

        // Les retards sont colorés après chaque chargement (même méthode pour les 3 grilles)
        private void grille_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            Theme.ColorerRetards((DataGridView)sender);
        }

        private void btnFermer_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
