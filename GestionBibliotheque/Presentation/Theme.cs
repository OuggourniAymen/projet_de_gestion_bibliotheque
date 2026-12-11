using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace GestionBibliotheque
{
    /// <summary>
    /// Thème visuel commun à toute l'application (style « campus moderne ») :
    /// bleu nuit + or académique, fond gris-bleu clair, cartes blanches arrondies, icônes Segoe.
    /// Pour changer l'apparence de toute l'application, il suffit de modifier ce fichier.
    /// </summary>
    public static class Theme
    {
        // ----- Mise à l'échelle (écrans réglés à 125 %, 150 %...) -----
        // Les formulaires sont mis à l'échelle automatiquement (AutoScaleMode = Dpi) ;
        // S() ne sert que pour les dessins faits à la main (OnPaint) et les réglages faits à l'exécution.
        public static readonly float Echelle;

        static Theme()
        {
            using (Graphics g = Graphics.FromHwnd(IntPtr.Zero))
            {
                Echelle = g.DpiX / 96f;
            }
        }

        public static int S(int pixels)
        {
            return (int)Math.Round(pixels * Echelle);
        }

        // ----- Couleurs -----
        public static readonly Color BleuNuit = Color.FromArgb(20, 33, 61);       // barre latérale
        public static readonly Color BleuNuitClair = Color.FromArgb(34, 52, 90);  // survol barre latérale
        public static readonly Color Primaire = Color.FromArgb(37, 72, 140);      // boutons principaux
        public static readonly Color Or = Color.FromArgb(200, 155, 60);           // touche académique
        public static readonly Color Danger = Color.FromArgb(185, 40, 50);
        public static readonly Color Succes = Color.FromArgb(30, 125, 80);
        public static readonly Color Violet = Color.FromArgb(105, 70, 160);
        public static readonly Color Turquoise = Color.FromArgb(0, 128, 140);

        public static readonly Color Fond = Color.FromArgb(243, 245, 250);        // fond des fenêtres
        public static readonly Color Carte = Color.White;   // fond des cartes
        public static readonly Color Bordure = Color.FromArgb(225, 229, 238);
        public static readonly Color Texte = Color.FromArgb(28, 35, 51);
        public static readonly Color TexteDoux = Color.FromArgb(105, 114, 133);
        public static readonly Color EnTeteGrille = Color.FromArgb(244, 246, 251);
        public static readonly Color Selection = Color.FromArgb(226, 234, 250);
        public static readonly Color FondRetard = Color.FromArgb(253, 236, 236);
        public static readonly Color FondRenduRetard = Color.FromArgb(255, 245, 225);

        // ----- Polices -----
        public static readonly Font PoliceMarque = new Font("Georgia", 17F, FontStyle.Bold);
        public static readonly Font PoliceTitre = new Font("Segoe UI Semibold", 16F);
        public static readonly Font PoliceGrandTitre = new Font("Segoe UI Semibold", 20F);
        public static readonly Font PoliceSousTitre = new Font("Segoe UI", 9.5F);
        public static readonly Font PoliceSection = new Font("Segoe UI Semibold", 11.5F);
        public static readonly Font PoliceNormale = new Font("Segoe UI", 10F);
        public static readonly Font PoliceGras = new Font("Segoe UI Semibold", 10F);
        public static readonly Font PoliceLibelle = new Font("Segoe UI Semibold", 9F);
        public static readonly Font PolicePetite = new Font("Segoe UI", 8.5F);
        public static readonly Font PoliceChiffre = new Font("Segoe UI Semibold", 24F);
        public static readonly Font PoliceIcone = new Font("Segoe MDL2 Assets", 14F);
        public static readonly Font PoliceIconePetite = new Font("Segoe MDL2 Assets", 10.5F);
        public static readonly Font PoliceIconeGrande = new Font("Segoe MDL2 Assets", 20F);

        // ----- Icônes (police « Segoe MDL2 Assets », livrée avec Windows 10 et 11) -----
        public const string IconeAccueil = "";
        public const string IconeTableauBord = "";
        public const string IconeMembres = "";
        public const string IconeAuteurs = "";
        public const string IconeCategories = "";
        public const string IconeLivres = "";
        public const string IconeEmprunt = "";
        public const string IconeRetour = "";
        public const string IconeSuivi = "";
        public const string IconeDiplome = "";
        public const string IconeAjouter = "";
        public const string IconeModifier = "";
        public const string IconeSupprimer = "";
        public const string IconeEffacer = "";
        public const string IconeRecherche = "";
        public const string IconeExporter = "";
        public const string IconeValider = "";
        public const string IconeDeconnexion = "";
        public const string IconeCalendrier = "";
        public const string IconeAlerte = "";

        // Mélange une couleur avec du blanc (0 = couleur d'origine, 1 = blanc) : fonds teintés
        public static Color Eclaircir(Color c, float quantite)
        {
            return Color.FromArgb(
                (int)(c.R + (255 - c.R) * quantite),
                (int)(c.G + (255 - c.G) * quantite),
                (int)(c.B + (255 - c.B) * quantite));
        }

        public static Color Assombrir(Color c, float quantite)
        {
            return Color.FromArgb((int)(c.R * (1 - quantite)), (int)(c.G * (1 - quantite)), (int)(c.B * (1 - quantite)));
        }

        // Rectangle aux coins arrondis (pour les cartes et les boutons)
        public static GraphicsPath RectangleArrondi(Rectangle r, int rayon)
        {
            int d = rayon * 2;
            GraphicsPath chemin = new GraphicsPath();
            if (d <= 0 || r.Width <= d || r.Height <= d)
            {
                // trop petit pour des coins arrondis : simple rectangle
                chemin.AddRectangle(new Rectangle(r.X, r.Y, Math.Max(r.Width, 1), Math.Max(r.Height, 1)));
                return chemin;
            }
            chemin.AddArc(r.X, r.Y, d, d, 180, 90);
            chemin.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            chemin.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            chemin.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            chemin.CloseFigure();
            return chemin;
        }

        // ----- Réglages appliqués à l'exécution (après InitializeComponent) -----

        // Échap ferme la fenêtre (raccourci clavier demandé par le cahier des charges)
        public static void ActiverEchap(Form formulaire)
        {
            formulaire.KeyPreview = true;
            formulaire.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Escape)
                    formulaire.Close();
            };
        }

        // Active le double tampon d'un contrôle (évite le scintillement quand on redimensionne)
        public static void DoubleTampon(Control c)
        {
            typeof(Control).GetProperty("DoubleBuffered",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                .SetValue(c, true, null);
        }

        // Style « tableau moderne » d'un DataGridView posé dans le concepteur
        public static void StyliserGrille(DataGridView dgv)
        {
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.MultiSelect = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.RowHeadersVisible = false;

            dgv.BackgroundColor = Carte;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = Bordure;
            dgv.Font = PoliceNormale;
            dgv.RowTemplate.Height = S(36);

            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersHeight = S(42);
            dgv.ColumnHeadersDefaultCellStyle.BackColor = EnTeteGrille;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = TexteDoux;
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = EnTeteGrille;
            dgv.ColumnHeadersDefaultCellStyle.Font = PoliceLibelle;
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(S(8), 0, 0, 0);

            dgv.DefaultCellStyle.ForeColor = Texte;
            dgv.DefaultCellStyle.Padding = new Padding(S(8), 0, 0, 0);
            dgv.DefaultCellStyle.SelectionBackColor = Selection;
            dgv.DefaultCellStyle.SelectionForeColor = Texte;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 251, 253);

            // Après chaque chargement, aucune ligne n'est sélectionnée : l'utilisateur clique lui-même
            dgv.DataBindingComplete += (s, e) => dgv.ClearSelection();
            DoubleTampon(dgv);
        }

        // Donne un titre lisible aux colonnes, et cache celles dont le titre est vide
        // Exemple : Theme.TitresColonnes(dgv, "id_membre", "", "nom", "Nom")
        public static void TitresColonnes(DataGridView dgv, params string[] nomsEtTitres)
        {
            for (int i = 0; i + 1 < nomsEtTitres.Length; i += 2)
            {
                DataGridViewColumn col = dgv.Columns[nomsEtTitres[i]];
                if (col == null)
                    continue;
                if (nomsEtTitres[i + 1] == "")
                    col.Visible = false;
                else
                    col.HeaderText = nomsEtTitres[i + 1];
            }
        }

        // Colore les emprunts en retard (colonne "statut") : rouge = en retard, orange = rendu en retard
        public static void ColorerRetards(DataGridView dgv)
        {
            if (dgv.Columns["statut"] == null)
                return;

            foreach (DataGridViewRow ligne in dgv.Rows)
            {
                string statut = Convert.ToString(ligne.Cells["statut"].Value);
                if (statut == "En retard")
                {
                    ligne.DefaultCellStyle.BackColor = FondRetard;
                    ligne.Cells["statut"].Style.ForeColor = Danger;
                    ligne.Cells["statut"].Style.Font = PoliceGras;
                }
                else if (statut == "Rendu en retard")
                {
                    ligne.DefaultCellStyle.BackColor = FondRenduRetard;
                    ligne.Cells["statut"].Style.ForeColor = Assombrir(Or, 0.3f);
                }
                else if (statut == "En cours")
                {
                    ligne.Cells["statut"].Style.ForeColor = Primaire;
                }
                else if (statut == "Rendu")
                {
                    ligne.Cells["statut"].Style.ForeColor = Succes;
                }
            }
        }

        // Menu (MenuStrip) plat et blanc
        public static void StyliserMenu(MenuStrip menu)
        {
            menu.Font = PoliceNormale;
            menu.BackColor = Carte;
            menu.Padding = new Padding(S(8), S(4), 0, S(4));
            menu.Renderer = new ToolStripProfessionalRenderer(new CouleursMenu());
        }

        private class CouleursMenu : ProfessionalColorTable
        {
            public override Color MenuItemSelected { get { return Selection; } }
            public override Color MenuItemSelectedGradientBegin { get { return Selection; } }
            public override Color MenuItemSelectedGradientEnd { get { return Selection; } }
            public override Color MenuItemPressedGradientBegin { get { return Selection; } }
            public override Color MenuItemPressedGradientEnd { get { return Selection; } }
            public override Color MenuItemBorder { get { return Bordure; } }
            public override Color MenuBorder { get { return Bordure; } }
            public override Color ToolStripDropDownBackground { get { return Carte; } }
            public override Color ImageMarginGradientBegin { get { return Carte; } }
            public override Color ImageMarginGradientMiddle { get { return Carte; } }
            public override Color ImageMarginGradientEnd { get { return Carte; } }
        }
    }

    /// <summary>Boîtes de message uniformes dans toute l'application.</summary>
    public static class Boite
    {
        public static void Info(string texte)
        {
            MessageBox.Show(texte, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void Attention(string texte)
        {
            MessageBox.Show(texte, "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static void Erreur(Exception ex)
        {
            // Une règle métier : on affiche juste le message ; sinon c'est une erreur technique
            if (ex is RegleMetierException)
                Attention(ex.Message);
            else
                MessageBox.Show("Une erreur est survenue :\n" + ex.Message +
                                "\n\nVérifiez que SQL Server est démarré et que la chaîne de connexion est correcte.",
                                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static bool Confirmer(string texte)
        {
            return MessageBox.Show(texte, "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                   == DialogResult.Yes;
        }
    }
}
