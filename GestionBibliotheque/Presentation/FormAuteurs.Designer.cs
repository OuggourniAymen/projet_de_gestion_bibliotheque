namespace GestionBibliotheque
{
    partial class FormAuteurs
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
            this.lblNom = new System.Windows.Forms.Label();
            this.txtNom = new System.Windows.Forms.TextBox();
            this.lblPrenom = new System.Windows.Forms.Label();
            this.txtPrenom = new System.Windows.Forms.TextBox();
            this.lblNationalite = new System.Windows.Forms.Label();
            this.cmbNationalite = new System.Windows.Forms.ComboBox();
            this.tlpBoutons = new System.Windows.Forms.TableLayoutPanel();
            this.btnAjouter = new GestionBibliotheque.BoutonArrondi();
            this.btnModifier = new GestionBibliotheque.BoutonArrondi();
            this.btnSupprimer = new GestionBibliotheque.BoutonArrondi();
            this.btnNouveau = new GestionBibliotheque.BoutonArrondi();
            this.dgvAuteurs = new System.Windows.Forms.DataGridView();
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
            ((System.ComponentModel.ISupportInitialize)(this.dgvAuteurs)).BeginInit();
            this.pnlEntete.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpDisposition
            // 
            this.tlpDisposition.ColumnCount = 2;
            this.tlpDisposition.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 360F));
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
            this.carteFiche.Titre = "Fiche auteur";
            // 
            // carteListe
            // 
            this.carteListe.Controls.Add(this.dgvAuteurs);
            this.carteListe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.carteListe.Margin = new System.Windows.Forms.Padding(6);
            this.carteListe.Name = "carteListe";
            this.carteListe.TabIndex = 1;
            this.carteListe.Titre = "Liste des auteurs";
            // 
            // tlpFiche
            // 
            this.tlpFiche.ColumnCount = 1;
            this.tlpFiche.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpFiche.Controls.Add(this.lblNom, 0, 0);
            this.tlpFiche.Controls.Add(this.txtNom, 0, 1);
            this.tlpFiche.Controls.Add(this.lblPrenom, 0, 2);
            this.tlpFiche.Controls.Add(this.txtPrenom, 0, 3);
            this.tlpFiche.Controls.Add(this.lblNationalite, 0, 4);
            this.tlpFiche.Controls.Add(this.cmbNationalite, 0, 5);
            this.tlpFiche.Controls.Add(this.tlpBoutons, 0, 6);
            this.tlpFiche.AutoSize = true;
            this.tlpFiche.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tlpFiche.BackColor = System.Drawing.Color.White;
            this.tlpFiche.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpFiche.Margin = new System.Windows.Forms.Padding(0);
            this.tlpFiche.Name = "tlpFiche";
            this.tlpFiche.TabIndex = 0;
            this.tlpFiche.RowCount = 7;
            this.tlpFiche.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpFiche.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpFiche.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpFiche.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpFiche.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpFiche.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpFiche.RowStyles.Add(new System.Windows.Forms.RowStyle());
            // 
            // lblNom
            // 
            this.lblNom.AutoSize = true;
            this.lblNom.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblNom.ForeColor = System.Drawing.Color.FromArgb((int)(((byte)(105))), (int)(((byte)(114))), (int)(((byte)(133))));
            this.lblNom.Margin = new System.Windows.Forms.Padding(0, 10, 0, 4);
            this.lblNom.Name = "lblNom";
            this.lblNom.TabIndex = 0;
            this.lblNom.Text = "NOM *";
            // 
            // txtNom
            // 
            this.txtNom.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtNom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNom.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtNom.Margin = new System.Windows.Forms.Padding(0);
            this.txtNom.Name = "txtNom";
            this.txtNom.Size = new System.Drawing.Size(300, 25);
            this.txtNom.TabIndex = 1;
            // 
            // lblPrenom
            // 
            this.lblPrenom.AutoSize = true;
            this.lblPrenom.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblPrenom.ForeColor = System.Drawing.Color.FromArgb((int)(((byte)(105))), (int)(((byte)(114))), (int)(((byte)(133))));
            this.lblPrenom.Margin = new System.Windows.Forms.Padding(0, 10, 0, 4);
            this.lblPrenom.Name = "lblPrenom";
            this.lblPrenom.TabIndex = 2;
            this.lblPrenom.Text = "PRÉNOM *";
            // 
            // txtPrenom
            // 
            this.txtPrenom.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPrenom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPrenom.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPrenom.Margin = new System.Windows.Forms.Padding(0);
            this.txtPrenom.Name = "txtPrenom";
            this.txtPrenom.Size = new System.Drawing.Size(300, 25);
            this.txtPrenom.TabIndex = 3;
            // 
            // lblNationalite
            // 
            this.lblNationalite.AutoSize = true;
            this.lblNationalite.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblNationalite.ForeColor = System.Drawing.Color.FromArgb((int)(((byte)(105))), (int)(((byte)(114))), (int)(((byte)(133))));
            this.lblNationalite.Margin = new System.Windows.Forms.Padding(0, 10, 0, 4);
            this.lblNationalite.Name = "lblNationalite";
            this.lblNationalite.TabIndex = 4;
            this.lblNationalite.Text = "NATIONALITÉ";
            // 
            // cmbNationalite
            // 
            this.cmbNationalite.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbNationalite.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbNationalite.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            this.cmbNationalite.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbNationalite.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbNationalite.Items.AddRange(new object[] {
            "Marocaine",
            "Française",
            "Britannique",
            "Américaine",
            "Espagnole",
            "Italienne",
            "Allemande",
            "Canadienne",
            "Japonaise",
            "Chinoise",
            "Égyptienne",
            "Tunisienne",
            "Algérienne"});
            this.cmbNationalite.Margin = new System.Windows.Forms.Padding(0);
            this.cmbNationalite.Name = "cmbNationalite";
            this.cmbNationalite.Size = new System.Drawing.Size(300, 25);
            this.cmbNationalite.TabIndex = 5;
            // 
            // tlpBoutons
            // 
            this.tlpBoutons.ColumnCount = 2;
            this.tlpBoutons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpBoutons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpBoutons.Controls.Add(this.btnAjouter, 0, 0);
            this.tlpBoutons.Controls.Add(this.btnModifier, 1, 0);
            this.tlpBoutons.Controls.Add(this.btnSupprimer, 0, 1);
            this.tlpBoutons.Controls.Add(this.btnNouveau, 1, 1);
            this.tlpBoutons.AutoSize = true;
            this.tlpBoutons.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tlpBoutons.BackColor = System.Drawing.Color.White;
            this.tlpBoutons.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpBoutons.Margin = new System.Windows.Forms.Padding(0, 18, 0, 0);
            this.tlpBoutons.Name = "tlpBoutons";
            this.tlpBoutons.TabIndex = 6;
            this.tlpBoutons.RowCount = 2;
            this.tlpBoutons.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpBoutons.RowStyles.Add(new System.Windows.Forms.RowStyle());
            // 
            // btnAjouter
            // 
            this.btnAjouter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnAjouter.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnAjouter.Icone = "\uE710";
            this.btnAjouter.Margin = new System.Windows.Forms.Padding(4);
            this.btnAjouter.Name = "btnAjouter";
            this.btnAjouter.Size = new System.Drawing.Size(150, 40);
            this.btnAjouter.Style = GestionBibliotheque.StyleBouton.Primaire;
            this.btnAjouter.TabIndex = 0;
            this.btnAjouter.Text = "&Ajouter";
            this.btnAjouter.Click += new System.EventHandler(this.btnAjouter_Click);
            // 
            // btnModifier
            // 
            this.btnModifier.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnModifier.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnModifier.Icone = "\uE70F";
            this.btnModifier.Margin = new System.Windows.Forms.Padding(4);
            this.btnModifier.Name = "btnModifier";
            this.btnModifier.Size = new System.Drawing.Size(150, 40);
            this.btnModifier.Style = GestionBibliotheque.StyleBouton.Secondaire;
            this.btnModifier.TabIndex = 1;
            this.btnModifier.Text = "&Modifier";
            this.btnModifier.Click += new System.EventHandler(this.btnModifier_Click);
            // 
            // btnSupprimer
            // 
            this.btnSupprimer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSupprimer.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnSupprimer.Icone = "\uE74D";
            this.btnSupprimer.Margin = new System.Windows.Forms.Padding(4);
            this.btnSupprimer.Name = "btnSupprimer";
            this.btnSupprimer.Size = new System.Drawing.Size(150, 40);
            this.btnSupprimer.Style = GestionBibliotheque.StyleBouton.Danger;
            this.btnSupprimer.TabIndex = 2;
            this.btnSupprimer.Text = "&Supprimer";
            this.btnSupprimer.Click += new System.EventHandler(this.btnSupprimer_Click);
            // 
            // btnNouveau
            // 
            this.btnNouveau.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnNouveau.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnNouveau.Icone = "\uE894";
            this.btnNouveau.Margin = new System.Windows.Forms.Padding(4);
            this.btnNouveau.Name = "btnNouveau";
            this.btnNouveau.Size = new System.Drawing.Size(150, 40);
            this.btnNouveau.Style = GestionBibliotheque.StyleBouton.Secondaire;
            this.btnNouveau.TabIndex = 3;
            this.btnNouveau.Text = "&Nouveau";
            this.btnNouveau.Click += new System.EventHandler(this.btnNouveau_Click);
            // 
            // dgvAuteurs
            // 
            this.dgvAuteurs.AllowUserToAddRows = false;
            this.dgvAuteurs.BackgroundColor = System.Drawing.Color.White;
            this.dgvAuteurs.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvAuteurs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAuteurs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvAuteurs.MultiSelect = false;
            this.dgvAuteurs.Name = "dgvAuteurs";
            this.dgvAuteurs.ReadOnly = true;
            this.dgvAuteurs.RowHeadersVisible = false;
            this.dgvAuteurs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAuteurs.Size = new System.Drawing.Size(600, 300);
            this.dgvAuteurs.TabIndex = 0;
            this.dgvAuteurs.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAuteurs_CellClick);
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
            this.lblIcone.Text = "\uE70F";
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
            this.lblTitre.Text = "Gestion des auteurs";
            // 
            // lblSousTitre
            // 
            this.lblSousTitre.AutoSize = true;
            this.lblSousTitre.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSousTitre.ForeColor = System.Drawing.Color.FromArgb((int)(((byte)(105))), (int)(((byte)(114))), (int)(((byte)(133))));
            this.lblSousTitre.Location = new System.Drawing.Point(92, 46);
            this.lblSousTitre.Name = "lblSousTitre";
            this.lblSousTitre.TabIndex = 2;
            this.lblSousTitre.Text = "Les plumes de notre catalogue et leur nombre de livres";
            // 
            // pnlLisere
            // 
            this.pnlLisere.BackColor = System.Drawing.Color.FromArgb((int)(((byte)(200))), (int)(((byte)(155))), (int)(((byte)(60))));
            this.pnlLisere.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLisere.Name = "pnlLisere";
            this.pnlLisere.Size = new System.Drawing.Size(900, 4);
            this.pnlLisere.TabIndex = 3;
            // 
            // FormAuteurs
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb((int)(((byte)(243))), (int)(((byte)(245))), (int)(((byte)(250))));
            this.ClientSize = new System.Drawing.Size(1050, 620);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb((int)(((byte)(28))), (int)(((byte)(35))), (int)(((byte)(51))));
            this.MinimumSize = new System.Drawing.Size(860, 520);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gestion des auteurs - Gestion Bibliothèque";
            this.Controls.Add(this.tlpDisposition);
            this.Controls.Add(this.pnlTrait);
            this.Controls.Add(this.pnlEntete);
            this.Controls.Add(this.pnlLisere);
            this.Name = "FormAuteurs";
            this.Load += new System.EventHandler(this.FormAuteurs_Load);
            this.pnlEntete.ResumeLayout(false);
            this.pnlEntete.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAuteurs)).EndInit();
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
        private System.Windows.Forms.Label lblNom;
        private System.Windows.Forms.TextBox txtNom;
        private System.Windows.Forms.Label lblPrenom;
        private System.Windows.Forms.TextBox txtPrenom;
        private System.Windows.Forms.Label lblNationalite;
        private System.Windows.Forms.ComboBox cmbNationalite;
        private System.Windows.Forms.TableLayoutPanel tlpBoutons;
        private GestionBibliotheque.BoutonArrondi btnAjouter;
        private GestionBibliotheque.BoutonArrondi btnModifier;
        private GestionBibliotheque.BoutonArrondi btnSupprimer;
        private GestionBibliotheque.BoutonArrondi btnNouveau;
        private System.Windows.Forms.DataGridView dgvAuteurs;
        private System.Windows.Forms.Panel pnlTrait;
        private System.Windows.Forms.Panel pnlEntete;
        private System.Windows.Forms.Label lblIcone;
        private System.Windows.Forms.Label lblTitre;
        private System.Windows.Forms.Label lblSousTitre;
        private System.Windows.Forms.Panel pnlLisere;
    }
}
