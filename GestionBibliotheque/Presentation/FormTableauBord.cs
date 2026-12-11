using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace GestionBibliotheque
{
    /// <summary>F9 : tableau de bord (chiffres clés, top 5, graphique des livres par catégorie).</summary>
    public partial class FormTableauBord : Form
    {
        private StatistiqueBLL bll = new StatistiqueBLL();
        private DataTable livresParCategorie;

        public FormTableauBord()
        {
            InitializeComponent();
            Theme.StyliserGrille(dgvTop5);
            Theme.DoubleTampon(pnlGraphique);
            Theme.ActiverEchap(this);
        }

        private void FormTableauBord_Load(object sender, EventArgs e)
        {
            try
            {
                carteLivres.Valeur = bll.NombreLivres().ToString();
                carteMembres.Valeur = bll.NombreMembres().ToString();
                carteEnCours.Valeur = bll.NombreEmpruntsEnCours().ToString();
                carteRetards.Valeur = bll.NombreEmpruntsEnRetard().ToString();

                dgvTop5.DataSource = bll.Top5Livres();
                Theme.TitresColonnes(dgvTop5, "titre", "Titre", "auteur", "Auteur", "nb_emprunts", "Emprunts");
                dgvTop5.Columns["titre"].FillWeight = 180;
                dgvTop5.Columns["nb_emprunts"].FillWeight = 60;

                livresParCategorie = bll.LivresParCategorie();
                pnlGraphique.Invalidate();   // redessine le graphique
            }
            catch (Exception ex)
            {
                Boite.Erreur(ex);
            }
        }

        // Redessine le graphique quand la fenêtre change de taille
        private void pnlGraphique_Resize(object sender, EventArgs e)
        {
            pnlGraphique.Invalidate();
        }

        // Graphique en barres horizontales dessiné avec GDI+ (aucun package supplémentaire)
        private void pnlGraphique_Paint(object sender, PaintEventArgs e)
        {
            if (livresParCategorie == null || livresParCategorie.Rows.Count == 0)
                return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int largeur = pnlGraphique.ClientSize.Width;
            int hauteur = pnlGraphique.ClientSize.Height;
            int n = livresParCategorie.Rows.Count;

            int largeurLibelle = Math.Min(Theme.S(140), largeur / 3);
            int largeurValeur = Theme.S(40);
            int zoneBarres = largeur - largeurLibelle - largeurValeur - Theme.S(10);
            float hauteurLigne = Math.Min(Theme.S(48), (float)hauteur / n);
            int epaisseur = (int)(hauteurLigne * 0.55f);
            if (epaisseur < 2 || zoneBarres < 10)
                return;   // fenêtre trop petite pour dessiner

            int max = 1;
            foreach (DataRow r in livresParCategorie.Rows)
                max = Math.Max(max, Convert.ToInt32(r["nb_livres"]));

            for (int i = 0; i < n; i++)
            {
                DataRow r = livresParCategorie.Rows[i];
                int valeur = Convert.ToInt32(r["nb_livres"]);
                int y = (int)(i * hauteurLigne);
                int yBarre = y + ((int)hauteurLigne - epaisseur) / 2;

                // Libellé de la catégorie
                TextRenderer.DrawText(g, r["libelle"].ToString(), Theme.PoliceNormale,
                    new Rectangle(0, y, largeurLibelle - Theme.S(8), (int)hauteurLigne), Theme.Texte,
                    TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

                // Piste grise puis barre colorée, coins arrondis
                Rectangle piste = new Rectangle(largeurLibelle, yBarre, zoneBarres, epaisseur);
                using (GraphicsPath cheminPiste = Theme.RectangleArrondi(piste, epaisseur / 2))
                using (SolidBrush fond = new SolidBrush(Theme.EnTeteGrille))
                    g.FillPath(fond, cheminPiste);

                int longueur = Math.Max(epaisseur, zoneBarres * valeur / max);
                Rectangle barre = new Rectangle(largeurLibelle, yBarre, longueur, epaisseur);
                Color couleur = i == 0 ? Theme.Or : Theme.Primaire;   // la plus grande catégorie en or
                using (GraphicsPath cheminBarre = Theme.RectangleArrondi(barre, epaisseur / 2))
                using (SolidBrush pinceau = new SolidBrush(couleur))
                    g.FillPath(pinceau, cheminBarre);

                // Valeur à droite
                TextRenderer.DrawText(g, valeur.ToString(), Theme.PoliceGras,
                    new Rectangle(largeurLibelle + zoneBarres + Theme.S(6), y, largeurValeur, (int)hauteurLigne), Theme.Texte,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            }
        }
    }
}
