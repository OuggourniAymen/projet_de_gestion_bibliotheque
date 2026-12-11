using System;
using System.Windows.Forms;

namespace GestionBibliotheque
{
    /// <summary>F4 : gestion des catégories (suppression refusée si la catégorie contient des livres).</summary>
    public partial class FormCategories : Form
    {
        private CategorieBLL bll = new CategorieBLL();
        private int idSelectionne = 0;

        public FormCategories()
        {
            InitializeComponent();
            Theme.StyliserGrille(dgvCategories);
            Theme.ActiverEchap(this);
        }

        private void ChargerCategories()
        {
            try
            {
                dgvCategories.DataSource = bll.Lister();
                Theme.TitresColonnes(dgvCategories,
                    "id_categorie", "N°", "libelle", "Libellé", "nb_livres", "Nombre de livres");
                dgvCategories.Columns["id_categorie"].FillWeight = 35;
            }
            catch (Exception ex)
            {
                Boite.Erreur(ex);
            }
        }

        private void dgvCategories_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow ligne = dgvCategories.Rows[e.RowIndex];
            idSelectionne = Convert.ToInt32(ligne.Cells["id_categorie"].Value);
            txtLibelle.Text = ligne.Cells["libelle"].Value.ToString();
        }

        private Categorie LireFiche()
        {
            Categorie c = new Categorie();
            c.Id = idSelectionne;
            c.Libelle = txtLibelle.Text;
            return c;
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            try
            {
                Categorie c = LireFiche();
                c.Id = 0;
                bll.Ajouter(c);
                Boite.Info("Catégorie ajoutée avec succès !");
                ChargerCategories();
                ViderChamps();
            }
            catch (Exception ex)
            {
                Boite.Erreur(ex);
            }
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            try
            {
                bll.Modifier(LireFiche());
                Boite.Info("Catégorie modifiée avec succès !");
                ChargerCategories();
                ViderChamps();
            }
            catch (Exception ex)
            {
                Boite.Erreur(ex);
            }
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (idSelectionne == 0)
            {
                Boite.Attention("Sélectionnez d'abord une catégorie dans la liste.");
                return;
            }
            if (!Boite.Confirmer("Voulez-vous vraiment supprimer la catégorie « " + txtLibelle.Text + " » ?"))
                return;

            try
            {
                bll.Supprimer(idSelectionne);
                Boite.Info("Catégorie supprimée.");
                ChargerCategories();
                ViderChamps();
            }
            catch (Exception ex)
            {
                Boite.Erreur(ex);
            }
        }

        private void ViderChamps()
        {
            idSelectionne = 0;
            txtLibelle.Clear();
            dgvCategories.ClearSelection();
            txtLibelle.Focus();
        }

        private void btnNouveau_Click(object sender, EventArgs e)
        {
            ViderChamps();
        }

        private void FormCategories_Load(object sender, EventArgs e)
        {
            ChargerCategories();
            ViderChamps();
        }
    }
}
