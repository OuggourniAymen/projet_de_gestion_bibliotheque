namespace GestionBibliotheque
{
    partial class FormConnexion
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
            this.pnlDroite = new System.Windows.Forms.Panel();
            this.tlpConnexion = new System.Windows.Forms.TableLayoutPanel();
            this.lblBienvenue = new System.Windows.Forms.Label();
            this.lblConsigne = new System.Windows.Forms.Label();
            this.lblLogin = new System.Windows.Forms.Label();
            this.txtLogin = new System.Windows.Forms.TextBox();
            this.lblMotDePasse = new System.Windows.Forms.Label();
            this.txtMotDePasse = new System.Windows.Forms.TextBox();
            this.chkAfficher = new System.Windows.Forms.CheckBox();
            this.btnConnexion = new GestionBibliotheque.BoutonArrondi();
            this.lblAide = new System.Windows.Forms.Label();
            this.pnlMarque = new GestionBibliotheque.PanneauMarque();
            this.pnlDroite.SuspendLayout();
            this.tlpConnexion.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlDroite
            // 
            this.pnlDroite.Controls.Add(this.tlpConnexion);
            this.pnlDroite.BackColor = System.Drawing.Color.White;
            this.pnlDroite.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDroite.Name = "pnlDroite";
            this.pnlDroite.Padding = new System.Windows.Forms.Padding(70, 70, 70, 20);
            this.pnlDroite.TabIndex = 0;
            // 
            // tlpConnexion
            // 
            this.tlpConnexion.ColumnCount = 1;
            this.tlpConnexion.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpConnexion.Controls.Add(this.lblBienvenue, 0, 0);
            this.tlpConnexion.Controls.Add(this.lblConsigne, 0, 1);
            this.tlpConnexion.Controls.Add(this.lblLogin, 0, 2);
            this.tlpConnexion.Controls.Add(this.txtLogin, 0, 3);
            this.tlpConnexion.Controls.Add(this.lblMotDePasse, 0, 4);
            this.tlpConnexion.Controls.Add(this.txtMotDePasse, 0, 5);
            this.tlpConnexion.Controls.Add(this.chkAfficher, 0, 6);
            this.tlpConnexion.Controls.Add(this.btnConnexion, 0, 7);
            this.tlpConnexion.Controls.Add(this.lblAide, 0, 8);
            this.tlpConnexion.AutoSize = true;
            this.tlpConnexion.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tlpConnexion.BackColor = System.Drawing.Color.White;
            this.tlpConnexion.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpConnexion.Name = "tlpConnexion";
            this.tlpConnexion.TabIndex = 0;
            this.tlpConnexion.RowCount = 9;
            this.tlpConnexion.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpConnexion.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpConnexion.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpConnexion.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpConnexion.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpConnexion.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpConnexion.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpConnexion.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpConnexion.RowStyles.Add(new System.Windows.Forms.RowStyle());
            // 
            // lblBienvenue
            // 
            this.lblBienvenue.AutoSize = true;
            this.lblBienvenue.Font = new System.Drawing.Font("Segoe UI Semibold", 20F);
            this.lblBienvenue.ForeColor = System.Drawing.Color.FromArgb((int)(((byte)(28))), (int)(((byte)(35))), (int)(((byte)(51))));
            this.lblBienvenue.Name = "lblBienvenue";
            this.lblBienvenue.TabIndex = 0;
            this.lblBienvenue.Text = "Bon retour !";
            // 
            // lblConsigne
            // 
            this.lblConsigne.AutoSize = true;
            this.lblConsigne.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblConsigne.ForeColor = System.Drawing.Color.FromArgb((int)(((byte)(105))), (int)(((byte)(114))), (int)(((byte)(133))));
            this.lblConsigne.Margin = new System.Windows.Forms.Padding(0, 4, 0, 14);
            this.lblConsigne.Name = "lblConsigne";
            this.lblConsigne.TabIndex = 1;
            this.lblConsigne.Text = "Connectez-vous à l'espace bibliothécaire.";
            // 
            // lblLogin
            // 
            this.lblLogin.AutoSize = true;
            this.lblLogin.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblLogin.ForeColor = System.Drawing.Color.FromArgb((int)(((byte)(105))), (int)(((byte)(114))), (int)(((byte)(133))));
            this.lblLogin.Margin = new System.Windows.Forms.Padding(0, 10, 0, 4);
            this.lblLogin.Name = "lblLogin";
            this.lblLogin.TabIndex = 2;
            this.lblLogin.Text = "IDENTIFIANT";
            // 
            // txtLogin
            // 
            this.txtLogin.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtLogin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLogin.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtLogin.Margin = new System.Windows.Forms.Padding(0);
            this.txtLogin.Name = "txtLogin";
            this.txtLogin.Size = new System.Drawing.Size(300, 25);
            this.txtLogin.TabIndex = 3;
            // 
            // lblMotDePasse
            // 
            this.lblMotDePasse.AutoSize = true;
            this.lblMotDePasse.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblMotDePasse.ForeColor = System.Drawing.Color.FromArgb((int)(((byte)(105))), (int)(((byte)(114))), (int)(((byte)(133))));
            this.lblMotDePasse.Margin = new System.Windows.Forms.Padding(0, 10, 0, 4);
            this.lblMotDePasse.Name = "lblMotDePasse";
            this.lblMotDePasse.TabIndex = 4;
            this.lblMotDePasse.Text = "MOT DE PASSE";
            // 
            // txtMotDePasse
            // 
            this.txtMotDePasse.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtMotDePasse.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMotDePasse.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtMotDePasse.Margin = new System.Windows.Forms.Padding(0);
            this.txtMotDePasse.Name = "txtMotDePasse";
            this.txtMotDePasse.Size = new System.Drawing.Size(300, 25);
            this.txtMotDePasse.TabIndex = 5;
            this.txtMotDePasse.UseSystemPasswordChar = true;
            // 
            // chkAfficher
            // 
            this.chkAfficher.AutoSize = true;
            this.chkAfficher.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkAfficher.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkAfficher.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.chkAfficher.Name = "chkAfficher";
            this.chkAfficher.TabIndex = 6;
            this.chkAfficher.Text = "Afficher le mot de passe";
            this.chkAfficher.CheckedChanged += new System.EventHandler(this.chkAfficher_CheckedChanged);
            // 
            // btnConnexion
            // 
            this.btnConnexion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnConnexion.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnConnexion.Icone = "\uE73E";
            this.btnConnexion.Margin = new System.Windows.Forms.Padding(4);
            this.btnConnexion.Margin = new System.Windows.Forms.Padding(0, 22, 0, 0);
            this.btnConnexion.Name = "btnConnexion";
            this.btnConnexion.Size = new System.Drawing.Size(380, 46);
            this.btnConnexion.Style = GestionBibliotheque.StyleBouton.Primaire;
            this.btnConnexion.TabIndex = 7;
            this.btnConnexion.Text = "Se connecter";
            this.btnConnexion.Click += new System.EventHandler(this.btnConnexion_Click);
            // 
            // lblAide
            // 
            this.lblAide.AutoSize = true;
            this.lblAide.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblAide.ForeColor = System.Drawing.Color.FromArgb((int)(((byte)(105))), (int)(((byte)(114))), (int)(((byte)(133))));
            this.lblAide.Margin = new System.Windows.Forms.Padding(0, 18, 0, 0);
            this.lblAide.Name = "lblAide";
            this.lblAide.TabIndex = 8;
            this.lblAide.Text = "Compte de test : admin / admin123";
            // 
            // pnlMarque
            // 
            this.pnlMarque.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlMarque.Name = "pnlMarque";
            this.pnlMarque.Size = new System.Drawing.Size(400, 560);
            this.pnlMarque.TabIndex = 1;
            // 
            // FormConnexion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(920, 560);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Connexion - Gestion Bibliothèque";
            this.Controls.Add(this.pnlDroite);
            this.Controls.Add(this.pnlMarque);
            this.AcceptButton = this.btnConnexion;
            this.Name = "FormConnexion";
            this.tlpConnexion.ResumeLayout(false);
            this.tlpConnexion.PerformLayout();
            this.pnlDroite.ResumeLayout(false);
            this.pnlDroite.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlDroite;
        private System.Windows.Forms.TableLayoutPanel tlpConnexion;
        private System.Windows.Forms.Label lblBienvenue;
        private System.Windows.Forms.Label lblConsigne;
        private System.Windows.Forms.Label lblLogin;
        private System.Windows.Forms.TextBox txtLogin;
        private System.Windows.Forms.Label lblMotDePasse;
        private System.Windows.Forms.TextBox txtMotDePasse;
        private System.Windows.Forms.CheckBox chkAfficher;
        private GestionBibliotheque.BoutonArrondi btnConnexion;
        private System.Windows.Forms.Label lblAide;
        private GestionBibliotheque.PanneauMarque pnlMarque;
    }
}
