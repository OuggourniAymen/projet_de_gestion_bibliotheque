namespace GestionBibliotheque
{
    partial class FormNouvelEmprunt
    {
        /// <summary>
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Nettoyage des ressources utilisées.
        /// </summary>
        /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur Windows Form

        /// <summary>
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            this.tlpDisposition = new System.Windows.Forms.TableLayoutPanel();
            this.carteFiche = new GestionBibliotheque.Carte();
            this.carteListe = new GestionBibliotheque.Carte();
            this.tlpFiche = new System.Windows.Forms.TableLayoutPanel();
            this.lblMembre = new System.Windows.Forms.Label();
            this.cmbMembre = new System.Windows.Forms.ComboBox();
            this.lblVide = new System.Windows.Forms.Label();
            this.lblSituation = new System.Windows.Forms.Label();
            this.lblLivre = new System.Windows.Forms.Label();
            this.cmbLivre = new System.Windows.Forms.ComboBox();
            this.lblDateEmprunt = new System.Windows.Forms.Label();
            this.dtpEmprunt = new System.Windows.Forms.DateTimePicker();
            this.lblDateRetour = new System.Windows.Forms.Label();
            this.dtpRetourPrevue = new System.Windows.Forms.DateTimePicker();
            this.tlpBoutons = new System.Windows.Forms.TableLayoutPanel();
            this.btnEnregistrer = new GestionBibliotheque.BoutonArrondi();
            this.btnFermer = new GestionBibliotheque.BoutonArrondi();
            this.lblRegles = new System.Windows.Forms.Label();
            this.pnlTrait = new System.Windows.Forms.Panel();
            this.pnlEntete = new System.Windows.Forms.Panel();
            this.lblIcone = new System.Windows.Forms.Label();
            this.lblTitre = new System.Windows.Forms.Label();
            this.lblSousTitre = new System.Windows.Forms.Label();
            this.pnlLisere = new System.Windows.Forms.Panel();
            this.tlpDisposition.SuspendLayout();
            this.carteFiche.SuspendLayout();
            this.carteListe.SuspendLayout();
            this.tlpFiche.SuspendLayout();
            this.tlpBoutons.SuspendLayout();
            this.pnlEntete.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpDisposition
            // 
            this.tlpDisposition.ColumnCount = 2;
            this.tlpDisposition.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 520F));
            this.tlpDisposition.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpDisposition.Controls.Add(this.carteFiche, 0, 0);
            this.tlpDisposition.Controls.Add(this.carteListe, 1, 0);
            this.tlpDisposition.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpDisposition.Name = "tlpDisposition";
            this.tlpDisposition.Padding = new System.Windows.Forms.Padding(12);
            this.tlpDisposition.TabIndex = 0;
            this.tlpDisposition.RowCount = 1;
            this.tlpDisposition.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            // 
            // carteFiche
            // 
            this.carteFiche.Controls.Add(this.tlpFiche);
            this.carteFiche.AutoScroll = true;
            this.carteFiche.Dock = System.Windows.Forms.DockStyle.Fill;
            this.carteFiche.Margin = new System.Windows.Forms.Padding(6);
            this.carteFiche.Name = "carteFiche";
            this.carteFiche.TabIndex = 0;
            this.carteFiche.Titre = "Enregistrer un emprunt";
            // 
            // carteListe
            // 
            this.carteListe.Controls.Add(this.lblRegles);
            this.carteListe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.carteListe.Margin = new System.Windows.Forms.Padding(6);
            this.carteListe.Name = "carteListe";
            this.carteListe.TabIndex = 1;
            this.carteListe.Titre = "Règles de prêt";
            // 
            // tlpFiche
            // 
            this.tlpFiche.ColumnCount = 1;
            this.tlpFiche.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpFiche.Controls.Add(this.lblMembre, 0, 0);
            this.tlpFiche.Controls.Add(this.cmbMembre, 0, 1);
            this.tlpFiche.Controls.Add(this.lblVide, 0, 2);
            this.tlpFiche.Controls.Add(this.lblSituation, 0, 3);
            this.tlpFiche.Controls.Add(this.lblLivre, 0, 4);
            this.tlpFiche.Controls.Add(this.cmbLivre, 0, 5);
            this.tlpFiche.Controls.Add(this.lblDateEmprunt, 0, 6);
            this.tlpFiche.Controls.Add(this.dtpEmprunt, 0, 7);
            this.tlpFiche.Controls.Add(this.lblDateRetour, 0, 8);
            this.tlpFiche.Controls.Add(this.dtpRetourPrevue, 0, 9);
            this.tlpFiche.Controls.Add(this.tlpBoutons, 0, 10);
            this.tlpFiche.AutoSize = true;
            this.tlpFiche.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tlpFiche.BackColor = System.Drawing.Color.White;
            this.tlpFiche.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpFiche.Margin = new System.Windows.Forms.Padding(0);
            this.tlpFiche.Name = "tlpFiche";
            this.tlpFiche.TabIndex = 0;
            this.tlpFiche.RowCount = 11;
            this.tlpFiche.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpFiche.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpFiche.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpFiche.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpFiche.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpFiche.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpFiche.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpFiche.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpFiche.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpFiche.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpFiche.RowStyles.Add(new System.Windows.Forms.RowStyle());
            // 
            // lblMembre
            // 
            this.lblMembre.AutoSize = true;
            this.lblMembre.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblMembre.ForeColor = System.Drawing.Color.FromArgb((int)(((byte)(105))), (int)(((byte)(114))), (int)(((byte)(133))));
            this.lblMembre.Margin = new System.Windows.Forms.Padding(0, 10, 0, 4);
            this.lblMembre.Name = "lblMembre";
            this.lblMembre.TabIndex = 0;
            this.lblMembre.Text = "MEMBRE *";
            // 
            // cmbMembre
            // 
            this.cmbMembre.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbMembre.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMembre.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbMembre.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbMembre.Margin = new System.Windows.Forms.Padding(0);
            this.cmbMembre.Name = "cmbMembre";
            this.cmbMembre.Size = new System.Drawing.Size(300, 25);
            this.cmbMembre.TabIndex = 1;
            this.cmbMembre.SelectedIndexChanged += new System.EventHandler(this.cmbMembre_SelectedIndexChanged);
            // 
            // lblVide
            // 
            this.lblVide.AutoSize = true;
            this.lblVide.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblVide.ForeColor = System.Drawing.Color.FromArgb((int)(((byte)(105))), (int)(((byte)(114))), (int)(((byte)(133))));
            this.lblVide.Margin = new System.Windows.Forms.Padding(0);
            this.lblVide.Name = "lblVide";
            this.lblVide.TabIndex = 2;
            this.lblVide.Text = "";
            // 
            // lblSituation
            // 
            this.lblSituation.AutoSize = true;
            this.lblSituation.BackColor = System.Drawing.Color.FromArgb((int)(((byte)(222))), (int)(((byte)(239))), (int)(((byte)(231))));
            this.lblSituation.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.lblSituation.ForeColor = System.Drawing.Color.FromArgb((int)(((byte)(30))), (int)(((byte)(125))), (int)(((byte)(80))));
            this.lblSituation.Margin = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.lblSituation.Name = "lblSituation";
            this.lblSituation.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);
            this.lblSituation.TabIndex = 3;
            this.lblSituation.Text = "Situation du membre";
            this.lblSituation.Visible = false;
            // 
            // lblLivre
            // 
            this.lblLivre.AutoSize = true;
            this.lblLivre.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblLivre.ForeColor = System.Drawing.Color.FromArgb((int)(((byte)(105))), (int)(((byte)(114))), (int)(((byte)(133))));
            this.lblLivre.Margin = new System.Windows.Forms.Padding(0, 10, 0, 4);
            this.lblLivre.Name = "lblLivre";
            this.lblLivre.TabIndex = 4;
            this.lblLivre.Text = "LIVRE * (SEULS LES LIVRES DISPONIBLES SONT PROPOSÉS)";
            // 
            // cmbLivre
            // 
            this.cmbLivre.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbLivre.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLivre.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbLivre.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbLivre.Margin = new System.Windows.Forms.Padding(0);
            this.cmbLivre.Name = "cmbLivre";
            this.cmbLivre.Size = new System.Drawing.Size(300, 25);
            this.cmbLivre.TabIndex = 5;
            // 
            // lblDateEmprunt
            // 
            this.lblDateEmprunt.AutoSize = true;
            this.lblDateEmprunt.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblDateEmprunt.ForeColor = System.Drawing.Color.FromArgb((int)(((byte)(105))), (int)(((byte)(114))), (int)(((byte)(133))));
            this.lblDateEmprunt.Margin = new System.Windows.Forms.Padding(0, 10, 0, 4);
            this.lblDateEmprunt.Name = "lblDateEmprunt";
            this.lblDateEmprunt.TabIndex = 6;
            this.lblDateEmprunt.Text = "DATE D'EMPRUNT";
            // 
            // dtpEmprunt
            // 
            this.dtpEmprunt.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpEmprunt.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpEmprunt.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpEmprunt.Margin = new System.Windows.Forms.Padding(0);
            this.dtpEmprunt.Name = "dtpEmprunt";
            this.dtpEmprunt.Size = new System.Drawing.Size(300, 25);
            this.dtpEmprunt.TabIndex = 7;
            this.dtpEmprunt.ValueChanged += new System.EventHandler(this.dtpEmprunt_ValueChanged);
            // 
            // lblDateRetour
            // 
            this.lblDateRetour.AutoSize = true;
            this.lblDateRetour.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblDateRetour.ForeColor = System.Drawing.Color.FromArgb((int)(((byte)(105))), (int)(((byte)(114))), (int)(((byte)(133))));
            this.lblDateRetour.Margin = new System.Windows.Forms.Padding(0, 10, 0, 4);
            this.lblDateRetour.Name = "lblDateRetour";
            this.lblDateRetour.TabIndex = 8;
            this.lblDateRetour.Text = "DATE DE RETOUR PRÉVUE (CALCULÉE AUTOMATIQUEMENT)";
            // 
            // dtpRetourPrevue
            // 
            this.dtpRetourPrevue.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpRetourPrevue.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpRetourPrevue.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpRetourPrevue.Margin = new System.Windows.Forms.Padding(0);
            this.dtpRetourPrevue.Name = "dtpRetourPrevue";
            this.dtpRetourPrevue.Size = new System.Drawing.Size(300, 25);
            this.dtpRetourPrevue.TabIndex = 9;
            // 
            // tlpBoutons
            // 
            this.tlpBoutons.ColumnCount = 2;
            this.tlpBoutons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpBoutons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpBoutons.Controls.Add(this.btnEnregistrer, 0, 0);
            this.tlpBoutons.Controls.Add(this.btnFermer, 1, 0);
            this.tlpBoutons.AutoSize = true;
            this.tlpBoutons.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tlpBoutons.BackColor = System.Drawing.Color.White;
            this.tlpBoutons.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpBoutons.Margin = new System.Windows.Forms.Padding(0, 18, 0, 0);
            this.tlpBoutons.Name = "tlpBoutons";
            this.tlpBoutons.TabIndex = 10;
            this.tlpBoutons.RowCount = 1;
            this.tlpBoutons.RowStyles.Add(new System.Windows.Forms.RowStyle());
            // 
            // btnEnregistrer
            // 
            this.btnEnregistrer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnEnregistrer.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnEnregistrer.Icone = "\uE73E";
            this.btnEnregistrer.Margin = new System.Windows.Forms.Padding(4);
            this.btnEnregistrer.Name = "btnEnregistrer";
            this.btnEnregistrer.Size = new System.Drawing.Size(150, 40);
            this.btnEnregistrer.Style = GestionBibliotheque.StyleBouton.Succes;
            this.btnEnregistrer.TabIndex = 0;
            this.btnEnregistrer.Text = "&Enregistrer l'emprunt";
            this.btnEnregistrer.Click += new System.EventHandler(this.btnEnregistrer_Click);
            // 
            // btnFermer
            // 
            this.btnFermer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnFermer.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnFermer.Margin = new System.Windows.Forms.Padding(4);
            this.btnFermer.Name = "btnFermer";
            this.btnFermer.Size = new System.Drawing.Size(150, 40);
            this.btnFermer.Style = GestionBibliotheque.StyleBouton.Secondaire;
            this.btnFermer.TabIndex = 1;
            this.btnFermer.Text = "&Fermer";
            this.btnFermer.Click += new System.EventHandler(this.btnFermer_Click);
            // 
            // lblRegles
            // 
            this.lblRegles.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRegles.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblRegles.ForeColor = System.Drawing.Color.FromArgb((int)(((byte)(105))), (int)(((byte)(114))), (int)(((byte)(133))));
            this.lblRegles.Name = "lblRegles";
            this.lblRegles.TabIndex = 0;
            this.lblRegles.Text = "Les règles de prêt sont affichées ici.";
            // 
            // pnlTrait
            // 
            this.pnlTrait.BackColor = System.Drawing.Color.FromArgb((int)(((byte)(225))), (int)(((byte)(229))), (int)(((byte)(238))));
            this.pnlTrait.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTrait.Name = "pnlTrait";
            this.pnlTrait.Size = new System.Drawing.Size(900, 1);
            this.pnlTrait.TabIndex = 1;
            // 
            // pnlEntete
            // 
            this.pnlEntete.Controls.Add(this.lblIcone);
            this.pnlEntete.Controls.Add(this.lblTitre);
            this.pnlEntete.Controls.Add(this.lblSousTitre);
            this.pnlEntete.BackColor = System.Drawing.Color.White;
            this.pnlEntete.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlEntete.Name = "pnlEntete";
            this.pnlEntete.Size = new System.Drawing.Size(900, 80);
            this.pnlEntete.TabIndex = 2;
            // 
            // lblIcone
            // 
            this.lblIcone.BackColor = System.Drawing.Color.FromArgb((int)(((byte)(228))), (int)(((byte)(233))), (int)(((byte)(241))));
            this.lblIcone.Font = new System.Drawing.Font("Segoe MDL2 Assets", 14F);
            this.lblIcone.ForeColor = System.Drawing.Color.FromArgb((int)(((byte)(37))), (int)(((byte)(72))), (int)(((byte)(140))));
            this.lblIcone.Location = new System.Drawing.Point(28, 16);
            this.lblIcone.Name = "lblIcone";
            this.lblIcone.Size = new System.Drawing.Size(48, 48);
            this.lblIcone.TabIndex = 0;
            this.lblIcone.Text = "\uE736";
            this.lblIcone.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTitre
            // 
            this.lblTitre.AutoSize = true;
            this.lblTitre.Font = new System.Drawing.Font("Segoe UI Semibold", 16F);
            this.lblTitre.ForeColor = System.Drawing.Color.FromArgb((int)(((byte)(28))), (int)(((byte)(35))), (int)(((byte)(51))));
            this.lblTitre.Location = new System.Drawing.Point(90, 12);
            this.lblTitre.Name = "lblTitre";
            this.lblTitre.TabIndex = 1;
            this.lblTitre.Text = "Nouvel emprunt";
            // 
            // lblSousTitre
            // 
            this.lblSousTitre.AutoSize = true;
            this.lblSousTitre.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSousTitre.ForeColor = System.Drawing.Color.FromArgb((int)(((byte)(105))), (int)(((byte)(114))), (int)(((byte)(133))));
            this.lblSousTitre.Location = new System.Drawing.Point(92, 46);
            this.lblSousTitre.Name = "lblSousTitre";
            this.lblSousTitre.TabIndex = 2;
            this.lblSousTitre.Text = "Prêter un livre à un membre";
            // 
            // pnlLisere
            // 
            this.pnlLisere.BackColor = System.Drawing.Color.FromArgb((int)(((byte)(200))), (int)(((byte)(155))), (int)(((byte)(60))));
            this.pnlLisere.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLisere.Name = "pnlLisere";
            this.pnlLisere.Size = new System.Drawing.Size(900, 4);
            this.pnlLisere.TabIndex = 3;
            // 
            // FormNouvelEmprunt
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb((int)(((byte)(243))), (int)(((byte)(245))), (int)(((byte)(250))));
            this.ClientSize = new System.Drawing.Size(1000, 620);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb((int)(((byte)(28))), (int)(((byte)(35))), (int)(((byte)(51))));
            this.MinimumSize = new System.Drawing.Size(820, 560);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Nouvel emprunt - Gestion Bibliothèque";
            this.Controls.Add(this.tlpDisposition);
            this.Controls.Add(this.pnlTrait);
            this.Controls.Add(this.pnlEntete);
            this.Controls.Add(this.pnlLisere);
            this.AcceptButton = this.btnEnregistrer;
            this.CancelButton = this.btnFermer;
            this.Name = "FormNouvelEmprunt";
            this.Load += new System.EventHandler(this.FormNouvelEmprunt_Load);
            this.pnlEntete.ResumeLayout(false);
            this.pnlEntete.PerformLayout();
            this.tlpBoutons.ResumeLayout(false);
            this.tlpBoutons.PerformLayout();
            this.tlpFiche.ResumeLayout(false);
            this.tlpFiche.PerformLayout();
            this.carteListe.ResumeLayout(false);
            this.carteListe.PerformLayout();
            this.carteFiche.ResumeLayout(false);
            this.carteFiche.PerformLayout();
            this.tlpDisposition.ResumeLayout(false);
            this.tlpDisposition.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpDisposition;
        private GestionBibliotheque.Carte carteFiche;
        private GestionBibliotheque.Carte carteListe;
        private System.Windows.Forms.TableLayoutPanel tlpFiche;
        private System.Windows.Forms.Label lblMembre;
        private System.Windows.Forms.ComboBox cmbMembre;
        private System.Windows.Forms.Label lblVide;
        private System.Windows.Forms.Label lblSituation;
        private System.Windows.Forms.Label lblLivre;
        private System.Windows.Forms.ComboBox cmbLivre;
        private System.Windows.Forms.Label lblDateEmprunt;
        private System.Windows.Forms.DateTimePicker dtpEmprunt;
        private System.Windows.Forms.Label lblDateRetour;
        private System.Windows.Forms.DateTimePicker dtpRetourPrevue;
        private System.Windows.Forms.TableLayoutPanel tlpBoutons;
        private GestionBibliotheque.BoutonArrondi btnEnregistrer;
        private GestionBibliotheque.BoutonArrondi btnFermer;
        private System.Windows.Forms.Label lblRegles;
        private System.Windows.Forms.Panel pnlTrait;
        private System.Windows.Forms.Panel pnlEntete;
        private System.Windows.Forms.Label lblIcone;
        private System.Windows.Forms.Label lblTitre;
        private System.Windows.Forms.Label lblSousTitre;
        private System.Windows.Forms.Panel pnlLisere;
    }
}
