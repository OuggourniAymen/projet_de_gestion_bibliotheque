using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace GestionBibliotheque
{
    // Contrôles personnalisés utilisés par les formulaires.
    // Chacun hérite d'un contrôle Windows Forms et redessine son apparence dans OnPaint.
    // Après une première compilation (Générer > Générer la solution), ils apparaissent
    // dans la Boîte à outils de Visual Studio et dans le concepteur de formulaires.

    public enum StyleBouton { Primaire, Secondaire, Danger, Accent, Succes }

    /// <summary>Bouton plat aux coins arrondis, avec une icône facultative à gauche du texte.</summary>
    public class BoutonArrondi : Button
    {
        private bool survol = false;
        private StyleBouton style = StyleBouton.Primaire;
        private string icone = "";

        public BoutonArrondi()
        {
            Font = Theme.PoliceGras;
            Cursor = Cursors.Hand;
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Size = new Size(150, 40);
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        [Category("Apparence"), DefaultValue(StyleBouton.Primaire)]
        public StyleBouton Style
        {
            get { return style; }
            set { style = value; Invalidate(); }
        }

        [Category("Apparence"), DefaultValue("")]
        public string Icone
        {
            get { return icone; }
            set { icone = value ?? ""; Invalidate(); }
        }

        private Color CouleurFond()
        {
            if (style == StyleBouton.Danger) return Theme.Danger;
            if (style == StyleBouton.Accent) return Theme.Or;
            if (style == StyleBouton.Succes) return Theme.Succes;
            if (style == StyleBouton.Secondaire) return Color.White;
            return Theme.Primaire;
        }

        protected override void OnMouseEnter(EventArgs e) { survol = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { survol = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Parent != null ? Parent.BackColor : Theme.Fond);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            bool secondaire = style == StyleBouton.Secondaire;
            Color fond = CouleurFond();
            if (!Enabled) fond = Theme.Bordure;
            else if (survol) fond = secondaire ? Theme.EnTeteGrille : Theme.Assombrir(fond, 0.12f);

            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath chemin = Theme.RectangleArrondi(r, Theme.S(8)))
            using (SolidBrush pinceau = new SolidBrush(fond))
            {
                g.FillPath(pinceau, chemin);
                if (secondaire || Focused)
                {
                    using (Pen contour = new Pen(Focused ? Theme.Primaire : Theme.Bordure, Focused ? 2 : 1))
                        g.DrawPath(contour, chemin);
                }
            }

            // Icône + texte centrés ensemble
            Color texte = !Enabled ? Theme.TexteDoux : (secondaire ? Theme.Texte : Color.White);
            TextFormatFlags flags = TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine;
            Size tailleTexte = TextRenderer.MeasureText(g, Text, Font, Size.Empty, flags);
            int largeurIcone = 0;
            if (icone != "")
                largeurIcone = TextRenderer.MeasureText(g, icone, Theme.PoliceIconePetite).Width;

            int x = Math.Max(Theme.S(6), (Width - tailleTexte.Width - largeurIcone) / 2);
            if (largeurIcone > 0)
            {
                TextRenderer.DrawText(g, icone, Theme.PoliceIconePetite,
                    new Rectangle(x, 0, largeurIcone, Height), texte, flags);
                x += largeurIcone;
            }
            TextRenderer.DrawText(g, Text, Font, new Rectangle(x, 0, Width - x, Height), texte,
                flags | TextFormatFlags.EndEllipsis);
        }
    }

    /// <summary>
    /// Panneau blanc aux coins arrondis (une « carte »), avec un titre dessiné en haut.
    /// Laissez une marge intérieure (Padding) en haut d'environ 50 pour le titre.
    /// </summary>
    public class Carte : Panel
    {
        private string titre = "";

        public Carte()
        {
            BackColor = Color.White;
            Padding = new Padding(18, 50, 18, 16);
            DoubleBuffered = true;
            ResizeRedraw = true;
        }

        [Category("Apparence"), DefaultValue("")]
        public string Titre
        {
            get { return titre; }
            set { titre = value ?? ""; Invalidate(); }
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Parent != null ? Parent.BackColor : Theme.Fond);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath chemin = Theme.RectangleArrondi(r, Theme.S(12)))
            using (SolidBrush pinceau = new SolidBrush(BackColor))
            using (Pen contour = new Pen(Theme.Bordure))
            {
                g.FillPath(pinceau, chemin);
                g.DrawPath(contour, chemin);
            }

            if (titre != "")
            {
                TextRenderer.DrawText(g, titre, Theme.PoliceSection,
                    new Rectangle(Padding.Left, 0, Width - Padding.Left - Padding.Right, Padding.Top),
                    Theme.Texte, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            }
        }
    }

    /// <summary>Tuile cliquable de l'accueil : icône dans un cercle coloré, titre et description.</summary>
    public class Tuile : Control
    {
        private string titre = "", description = "", icone = "";
        private Color couleur = Color.FromArgb(37, 72, 140);
        private bool survol = false;

        public Tuile()
        {
            Cursor = Cursors.Hand;
            Size = new Size(200, 160);
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        [Category("Apparence"), DefaultValue("")]
        public string Titre { get { return titre; } set { titre = value ?? ""; Invalidate(); } }

        [Category("Apparence"), DefaultValue("")]
        public string Description { get { return description; } set { description = value ?? ""; Invalidate(); } }

        [Category("Apparence"), DefaultValue("")]
        public string Icone { get { return icone; } set { icone = value ?? ""; Invalidate(); } }

        [Category("Apparence"), DefaultValue(typeof(Color), "37, 72, 140")]
        public Color Couleur { get { return couleur; } set { couleur = value; Invalidate(); } }

        protected override void OnMouseEnter(EventArgs e) { survol = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { survol = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Parent != null ? Parent.BackColor : Theme.Fond);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle r = new Rectangle(1, 1, Width - 3, Height - 3);
            using (GraphicsPath chemin = Theme.RectangleArrondi(r, Theme.S(14)))
            using (SolidBrush fond = new SolidBrush(survol ? Theme.Eclaircir(couleur, 0.93f) : Color.White))
            using (Pen contour = new Pen(survol ? couleur : Theme.Bordure, survol ? 2 : 1))
            {
                g.FillPath(fond, chemin);
                g.DrawPath(contour, chemin);
            }

            // Cercle de couleur avec l'icône
            int marge = Theme.S(18);
            int diametre = Theme.S(48);
            Rectangle cercle = new Rectangle(marge, marge, diametre, diametre);
            using (SolidBrush pinceau = new SolidBrush(Theme.Eclaircir(couleur, 0.85f)))
                g.FillEllipse(pinceau, cercle);
            TextRenderer.DrawText(g, icone, Theme.PoliceIcone, cercle, couleur,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

            // Titre et description (retour à la ligne automatique)
            int y = marge + diametre + Theme.S(12);
            TextRenderer.DrawText(g, titre, Theme.PoliceSection,
                new Rectangle(marge, y, Width - 2 * marge, Theme.S(26)), Theme.Texte,
                TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
            TextRenderer.DrawText(g, description, Theme.PoliceSousTitre,
                new Rectangle(marge, y + Theme.S(28), Width - 2 * marge, Math.Max(0, Height - y - Theme.S(30))), Theme.TexteDoux,
                TextFormatFlags.Left | TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis);
        }
    }

    /// <summary>Carte de statistique : icône, grand chiffre et légende.</summary>
    public class CarteChiffre : Control
    {
        private string legende = "", icone = "", valeur = "0";
        private Color couleur = Color.FromArgb(37, 72, 140);

        public CarteChiffre()
        {
            Size = new Size(220, 100);
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        [Category("Apparence"), DefaultValue("")]
        public string Legende { get { return legende; } set { legende = value ?? ""; Invalidate(); } }

        [Category("Apparence"), DefaultValue("")]
        public string Icone { get { return icone; } set { icone = value ?? ""; Invalidate(); } }

        [Category("Apparence"), DefaultValue("0")]
        public string Valeur { get { return valeur; } set { valeur = value ?? ""; Invalidate(); } }

        [Category("Apparence"), DefaultValue(typeof(Color), "37, 72, 140")]
        public Color Couleur { get { return couleur; } set { couleur = value; Invalidate(); } }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Parent != null ? Parent.BackColor : Theme.Fond);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle r = new Rectangle(1, 1, Width - 3, Height - 3);
            using (GraphicsPath chemin = Theme.RectangleArrondi(r, Theme.S(14)))
            using (Pen contour = new Pen(Theme.Bordure))
            {
                g.FillPath(Brushes.White, chemin);
                g.DrawPath(contour, chemin);
            }

            int marge = Theme.S(18);
            int diametre = Theme.S(44);
            Rectangle cercle = new Rectangle(Width - marge - diametre, (Height - diametre) / 2, diametre, diametre);
            using (SolidBrush pinceau = new SolidBrush(Theme.Eclaircir(couleur, 0.85f)))
                g.FillEllipse(pinceau, cercle);
            TextRenderer.DrawText(g, icone, Theme.PoliceIcone, cercle, couleur,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

            int largeurTexte = Math.Max(0, Width - 3 * marge - diametre);
            TextRenderer.DrawText(g, valeur, Theme.PoliceChiffre,
                new Rectangle(marge, marge - Theme.S(4), largeurTexte, Theme.S(48)), couleur,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            TextRenderer.DrawText(g, legende, Theme.PoliceSousTitre,
                new Rectangle(marge, marge + Theme.S(44), largeurTexte, Theme.S(22)), Theme.TexteDoux,
                TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
        }
    }

    /// <summary>Bouton de la barre latérale de l'accueil (icône + texte, aligné à gauche).</summary>
    public class BoutonMenu : Button
    {
        private bool survol = false;
        private string icone = "";

        public BoutonMenu()
        {
            Font = Theme.PoliceNormale;
            ForeColor = Color.White;
            Cursor = Cursors.Hand;
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Size = new Size(250, 44);
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        [Category("Apparence"), DefaultValue("")]
        public string Icone { get { return icone; } set { icone = value ?? ""; Invalidate(); } }

        protected override void OnMouseEnter(EventArgs e) { survol = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { survol = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            bool actif = survol || Focused;
            g.Clear(actif ? Theme.BleuNuitClair : Theme.BleuNuit);
            if (actif)
            {
                using (SolidBrush barre = new SolidBrush(Theme.Or))
                    g.FillRectangle(barre, 0, Theme.S(8), Theme.S(4), Height - Theme.S(16));
            }

            TextFormatFlags flags = TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.SingleLine;
            TextRenderer.DrawText(g, icone, Theme.PoliceIconePetite,
                new Rectangle(Theme.S(24), 0, Theme.S(30), Height), actif ? Theme.Or : Color.FromArgb(180, 192, 215), flags);
            TextRenderer.DrawText(g, Text, Font,
                new Rectangle(Theme.S(60), 0, Width - Theme.S(64), Height), Color.White, flags | TextFormatFlags.EndEllipsis);
        }
    }

    /// <summary>Panneau de gauche de l'écran de connexion : dégradé bleu, logo, nom et citation.</summary>
    public class PanneauMarque : Panel
    {
        public PanneauMarque()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = ClientRectangle;
            if (r.Width <= 0 || r.Height <= 0)
                return;

            using (LinearGradientBrush degrade = new LinearGradientBrush(r, Theme.BleuNuit, Theme.Primaire, 60f))
                g.FillRectangle(degrade, r);

            using (SolidBrush cercle = new SolidBrush(Color.FromArgb(18, Color.White)))
            {
                g.FillEllipse(cercle, r.Width - Theme.S(170), -Theme.S(90), Theme.S(280), Theme.S(280));
                g.FillEllipse(cercle, -Theme.S(110), r.Height - Theme.S(190), Theme.S(260), Theme.S(260));
            }

            int x = Theme.S(48);
            int largeur = r.Width - 2 * x;

            Rectangle logo = new Rectangle(x, Theme.S(70), Theme.S(64), Theme.S(64));
            using (SolidBrush fondLogo = new SolidBrush(Color.FromArgb(40, Theme.Or)))
                g.FillEllipse(fondLogo, logo);
            TextRenderer.DrawText(g, Theme.IconeDiplome, Theme.PoliceIconeGrande, logo, Theme.Or,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

            using (Font marque = new Font("Georgia", 24F, FontStyle.Bold))
            using (Font marque2 = new Font("Georgia", 16F, FontStyle.Italic))
            using (Font citation = new Font("Georgia", 10.5F, FontStyle.Italic))
            {
                TextRenderer.DrawText(g, "Bibliothèque", marque, new Rectangle(x, Theme.S(155), largeur, Theme.S(48)), Color.White,
                    TextFormatFlags.Left);
                TextRenderer.DrawText(g, "Universitaire", marque2, new Rectangle(x, Theme.S(203), largeur, Theme.S(36)), Theme.Or,
                    TextFormatFlags.Left);

                using (SolidBrush trait = new SolidBrush(Theme.Or))
                    g.FillRectangle(trait, x, Theme.S(255), Theme.S(56), Theme.S(3));

                TextRenderer.DrawText(g,
                    "« Lire, c'est boire et manger. L'esprit qui ne lit pas maigrit comme le corps qui ne mange pas. »\n\n— Victor Hugo",
                    citation, new Rectangle(x, Theme.S(280), largeur, Theme.S(140)), Color.FromArgb(215, 222, 238),
                    TextFormatFlags.Left | TextFormatFlags.WordBreak);
            }

            TextRenderer.DrawText(g, "Projet C# · GI2 · 2026-2027", Theme.PolicePetite,
                new Rectangle(x, r.Height - Theme.S(50), largeur, Theme.S(24)), Color.FromArgb(160, 175, 205),
                TextFormatFlags.Left);
        }
    }

    /// <summary>Logo de la barre latérale de l'accueil (toque + nom de l'application).</summary>
    public class PanneauLogo : Panel
    {
        public PanneauLogo()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            TextRenderer.DrawText(g, Theme.IconeDiplome, Theme.PoliceIconeGrande,
                new Rectangle(Theme.S(22), Theme.S(28), Theme.S(44), Theme.S(44)), Theme.Or,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            TextRenderer.DrawText(g, "Bibliothèque", Theme.PoliceMarque,
                new Rectangle(Theme.S(72), Theme.S(24), Width - Theme.S(76), Theme.S(32)), Color.White, TextFormatFlags.Left);
            TextRenderer.DrawText(g, "Universitaire", Theme.PoliceSousTitre,
                new Rectangle(Theme.S(74), Theme.S(56), Width - Theme.S(76), Theme.S(22)), Theme.Or, TextFormatFlags.Left);
        }
    }
}
