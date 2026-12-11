namespace GestionBibliotheque
{
    partial class FormRetour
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
            this.pnlCorps = new System.Windows.Forms.Panel();
            this.carteEmprunts = new GestionBibliotheque.Carte();
            this.tlpListe = new System.Windows.Forms.TableLayoutPanel();
            this.lblFiltre = new System.Windows.Forms.Label();
            this.tlpFiltre = new System.Windows.Forms.TableLayoutPanel();
            this.txtFiltre = new System.Windows.Forms.TextBox();
            this.lblLegende = new System.Windows.Forms.Label();
            this.dgvEmprunts = new System.Windows.Forms.DataGridView();
            this.tlpBas = new System.Windows.Forms.TableLayoutPanel();
            this.lblDateRetour = new System.Windows.Forms.Label();
            this.dtpRetour = new System.Windows.Forms.DateTimePicker();
            this.btnRetour = new GestionBibliotheque.BoutonArrondi();
            this.btnFermer = new GestionBibliotheque.BoutonArrondi();
            this.pnlTrait = new System.Windows.Forms.Panel();
            this.pnlEntete = new System.Windows.Forms.Panel();
            this.lblIcone = new System.Windows.Forms.Label();
            this.lblTitre = new System.Windows.Forms.Label();
            this.lblSousTitre = new System.Windows.Forms.Label();
            this.pnlLisere = new System.Windows.Forms.Panel();
            this.pnlCorps.SuspendLayout();
            this.carteEmprunts.SuspendLayout();
            this.tlpListe.SuspendLayout();
            this.tlpFiltre.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmprunts)).BeginInit();
            this.tlpBas.SuspendLayout();
            this.pnlEntete.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlCorps
            // 
            this.pnlCorps.Controls.Add(this.carteEmprunts);
            this.pnlCorps.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCorps.Name = "pnlCorps";
            this.pnlCorps.Padding = new System.Windows.Forms.Padding(16);
            this.pnlCorps.TabIndex = 0;
            // 
            // carteEmprunts
            // 
            this.carteEmprunts.Controls.Add(this.tlpListe);
            this.carteEmprunts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.carteEmprunts.Name = "carteEmprunts";
            this.carteEmprunts.TabIndex = 0;
            this.carteEmprunts.Titre = "Emprunts en cours";
            // 
            // tlpListe
            // 
            this.tlpListe.ColumnCount = 1;
            this.tlpListe.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpListe.Controls.Add(this.lblFiltre, 0, 0);
            this.tlpListe.Controls.Add(this.tlpFiltre, 0, 1);
            this.tlpListe.Controls.Add(this.dgvEmprunts, 0, 2);
            this.tlpListe.Controls.Add(this.tlpBas, 0, 3);
            this.tlpListe.BackColor = System.Drawing.Color.White;
            this.tlpListe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpListe.Name = "tlpListe";
            this.tlpListe.TabIndex = 0;
            this.tlpListe.RowCount = 4;
            this.tlpListe.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpListe.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpListe.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpListe.RowStyles.Add(new System.Windows.Forms.RowStyle());
            // 
            // lblFiltre
            // 
            this.lblFiltre.AutoSize = true;
            this.lblFiltre.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblFiltre.ForeColor = System.Drawing.Color.FromArgb((int)(((byte)(105))), (int)(((byte)(114))), (int)(((byte)(133))));
            this.lblFiltre.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblFiltre.Name = "lblFiltre";
            this.lblFiltre.TabIndex = 0;
            this.lblFiltre.Text = "FILTRER (NOM DU MEMBRE OU TITRE DU LIVRE)";
            // 
            // tlpFiltre
            // 
            this.tlpFiltre.ColumnCount = 3;
            this.tlpFiltre.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 380F));
            this.tlpFiltre.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpFiltre.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlpFiltre.Controls.Add(this.txtFiltre, 0, 0);
            this.tlpFiltre.Controls.Add(this.lblLegende, 2, 0);
            this.tlpFiltre.AutoSize = true;
            this.tlpFiltre.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tlpFiltre.BackColor = System.Drawing.Color.White;
            this.tlpFiltre.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpFiltre.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.tlpFiltre.Name = "tlpFiltre";
            this.tlpFiltre.TabIndex = 1;
            this.tlpFiltre.RowCount = 1;
            this.tlpFiltre.RowStyles.Add(new System.Windows.Forms.RowStyle());
            // 
            // txtFiltre
            // 
            this.txtFiltre.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtFiltre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFiltre.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtFiltre.Margin = new System.Windows.Forms.Padding(0);
            this.txtFiltre.Name = "txtFiltre";
            this.txtFiltre.PlaceholderText = "Nom du membre ou titre du livre...";
            this.txtFiltre.Size = new System.Drawing.Size(300, 25);
            this.txtFiltre.TabIndex = 0;
            this.txtFiltre.TextChanged += new System.EventHandler(this.txtFiltre_TextChanged);
            // 
            // lblLegende
            // 
            this.lblLegende.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblLegende.AutoSize = true;
            this.lblLegende.BackColor = System.Drawing.Color.FromArgb((int)(((byte)(253))), (int)(((byte)(236))), (int)(((byte)(236))));
            this.lblLegende.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblLegende.ForeColor = System.Drawing.Color.FromArgb((int)(((byte)(185))), (int)(((byte)(40))), (int)(((byte)(50))));
            this.lblLegende.Name = "lblLegende";
            this.lblLegende.Padding = new System.Windows.Forms.Padding(8, 5, 8, 5);
            this.lblLegende.TabIndex = 1;
            this.lblLegende.Text = "Lignes en rouge : emprunts en retard";
            // 
            // dgvEmprunts
            // 
            this.dgvEmprunts.AllowUserToAddRows = false;
            this.dgvEmprunts.BackgroundColor = System.Drawing.Color.White;
            this.dgvEmprunts.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvEmprunts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEmprunts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvEmprunts.MultiSelect = false;
            this.dgvEmprunts.Name = "dgvEmprunts";
            this.dgvEmprunts.ReadOnly = true;
            this.dgvEmprunts.RowHeadersVisible = false;
            this.dgvEmprunts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvEmprunts.Size = new System.Drawing.Size(600, 300);
            this.dgvEmprunts.TabIndex = 2;
            this.dgvEmprunts.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.dgvEmprunts_DataBindingComplete);
            // 
            // tlpBas
            // 
            this.tlpBas.ColumnCount = 5;
            this.tlpBas.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlpBas.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 200F));
            this.tlpBas.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBas.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlpBas.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlpBas.Controls.Add(this.lblDateRetour, 0, 0);
            this.tlpBas.Controls.Add(this.dtpRetour, 1, 0);
            this.tlpBas.Controls.Add(this.btnRetour, 3, 0);
            this.tlpBas.Controls.Add(this.btnFermer, 4, 0);
            this.tlpBas.AutoSize = true;
            this.tlpBas.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tlpBas.BackColor = System.Drawing.Color.White;
            this.tlpBas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpBas.Margin = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this.tlpBas.Name = "tlpBas";
            this.tlpBas.TabIndex = 3;
            this.tlpBas.RowCount = 1;
            this.tlpBas.RowStyles.Add(new System.Windows.Forms.RowStyle());
            // 
            // lblDateRetour
            // 
            this.lblDateRetour.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblDateRetour.AutoSize = true;
            this.lblDateRetour.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblDateRetour.ForeColor = System.Drawing.Color.FromArgb((int)(((byte)(105))), (int)(((byte)(114))), (int)(((byte)(133))));
            this.lblDateRetour.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.lblDateRetour.Name = "lblDateRetour";
            this.lblDateRetour.TabIndex = 0;
            this.lblDateRetour.Text = "DATE DE RETOUR EFFECTIVE";
            // 
            // dtpRetour
            // 
            this.dtpRetour.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpRetour.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpRetour.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpRetour.Margin = new System.Windows.Forms.Padding(0);
            this.dtpRetour.Name = "dtpRetour";
            this.dtpRetour.Size = new System.Drawing.Size(300, 25);
            this.dtpRetour.TabIndex = 1;
            // 
            // btnRetour
            // 
            this.btnRetour.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnRetour.Icone = "\uE73E";
            this.btnRetour.Margin = new System.Windows.Forms.Padding(4);
            this.btnRetour.Name = "btnRetour";
            this.btnRetour.Size = new System.Drawing.Size(240, 40);
            this.btnRetour.Style = GestionBibliotheque.StyleBouton.Succes;
            this.btnRetour.TabIndex = 2;
            this.btnRetour.Text = "&Enregistrer le retour";
            this.btnRetour.Click += new System.EventHandler(this.btnRetour_Click);
            // 
            // btnFermer
            // 
            this.btnFermer.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnFermer.Margin = new System.Windows.Forms.Padding(4);
            this.btnFermer.Name = "btnFermer";
            this.btnFermer.Size = new System.Drawing.Size(150, 40);
            this.btnFermer.Style = GestionBibliotheque.StyleBouton.Secondaire;
            this.btnFermer.TabIndex = 3;
            this.btnFermer.Text = "&Fermer";
            this.btnFermer.Click += new System.EventHandler(this.btnFermer_Click);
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
            this.lblIcone.Text = "\uE7A7";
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
            this.lblTitre.Text = "Retour d'un livre";
            // 
            // lblSousTitre
            // 
            this.lblSousTitre.AutoSize = true;
            this.lblSousTitre.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSousTitre.ForeColor = System.Drawing.Color.FromArgb((int)(((byte)(105))), (int)(((byte)(114))), (int)(((byte)(133))));
            this.lblSousTitre.Location = new System.Drawing.Point(92, 46);
            this.lblSousTitre.Name = "lblSousTitre";
            this.lblSousTitre.TabIndex = 2;
            this.lblSousTitre.Text = "Sélectionnez l'emprunt dans la liste, puis la date de retour";
            // 
            // pnlLisere
            // 
            this.pnlLisere.BackColor = System.Drawing.Color.FromArgb((int)(((byte)(200))), (int)(((byte)(155))), (int)(((byte)(60))));
            this.pnlLisere.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLisere.Name = "pnlLisere";
            this.pnlLisere.Size = new System.Drawing.Size(900, 4);
            this.pnlLisere.TabIndex = 3;
            // 
            // FormRetour
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb((int)(((byte)(243))), (int)(((byte)(245))), (int)(((byte)(250))));
            this.ClientSize = new System.Drawing.Size(1100, 640);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb((int)(((byte)(28))), (int)(((byte)(35))), (int)(((byte)(51))));
            this.MinimumSize = new System.Drawing.Size(860, 520);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Retour d'un livre - Gestion Bibliothèque";
            this.Controls.Add(this.pnlCorps);
            this.Controls.Add(this.pnlTrait);
            this.Controls.Add(this.pnlEntete);
            this.Controls.Add(this.pnlLisere);
            this.CancelButton = this.btnFermer;
            this.Name = "FormRetour";
            this.Load += new System.EventHandler(this.FormRetour_Load);
            this.pnlEntete.ResumeLayout(false);
            this.pnlEntete.PerformLayout();
            this.tlpBas.ResumeLayout(false);
            this.tlpBas.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmprunts)).EndInit();
            this.tlpFiltre.ResumeLayout(false);
            this.tlpFiltre.PerformLayout();
            this.tlpListe.ResumeLayout(false);
            this.tlpListe.PerformLayout();
            this.carteEmprunts.ResumeLayout(false);
            this.carteEmprunts.PerformLayout();
            this.pnlCorps.ResumeLayout(false);
            this.pnlCorps.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlCorps;
        private GestionBibliotheque.Carte carteEmprunts;
        private System.Windows.Forms.TableLayoutPanel tlpListe;
        private System.Windows.Forms.Label lblFiltre;
        private System.Windows.Forms.TableLayoutPanel tlpFiltre;
        private System.Windows.Forms.TextBox txtFiltre;
        private System.Windows.Forms.Label lblLegende;
        private System.Windows.Forms.DataGridView dgvEmprunts;
        private System.Windows.Forms.TableLayoutPanel tlpBas;
        private System.Windows.Forms.Label lblDateRetour;
        private System.Windows.Forms.DateTimePicker dtpRetour;
        private GestionBibliotheque.BoutonArrondi btnRetour;
        private GestionBibliotheque.BoutonArrondi btnFermer;
        private System.Windows.Forms.Panel pnlTrait;
        private System.Windows.Forms.Panel pnlEntete;
        private System.Windows.Forms.Label lblIcone;
        private System.Windows.Forms.Label lblTitre;
        private System.Windows.Forms.Label lblSousTitre;
        private System.Windows.Forms.Panel pnlLisere;
    }
}
