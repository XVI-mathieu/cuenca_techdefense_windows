namespace cuenca_techdefense
{
    partial class FrmAjoutFournisseur
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur Windows Form

        private void InitializeComponent()
        {
            this.lblNom = new System.Windows.Forms.Label();
            this.txtNom = new System.Windows.Forms.TextBox();
            this.lblRue = new System.Windows.Forms.Label();
            this.txtRue = new System.Windows.Forms.TextBox();
            this.lblCodePostal = new System.Windows.Forms.Label();
            this.txtCodePostal = new System.Windows.Forms.TextBox();
            this.lblVille = new System.Windows.Forms.Label();
            this.txtVille = new System.Windows.Forms.TextBox();
            this.lblTel = new System.Windows.Forms.Label();
            this.txtTel = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.btnValider = new BoutonTD();
            this.btnAnnuler = new BoutonTD();
            this.SuspendLayout();
            // 
            // lblNom
            // 
            this.lblNom.Location = new System.Drawing.Point(12, 101);
            this.lblNom.Name = "lblNom";
            this.lblNom.Size = new System.Drawing.Size(120, 23);
            this.lblNom.TabIndex = 1;
            this.lblNom.Text = "Nom :";
            this.lblNom.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtNom
            // 
            this.txtNom.Location = new System.Drawing.Point(140, 101);
            this.txtNom.Name = "txtNom";
            this.txtNom.Size = new System.Drawing.Size(250, 23);
            this.txtNom.TabIndex = 2;
            // 
            // lblRue
            // 
            this.lblRue.Location = new System.Drawing.Point(12, 136);
            this.lblRue.Name = "lblRue";
            this.lblRue.Size = new System.Drawing.Size(120, 23);
            this.lblRue.TabIndex = 3;
            this.lblRue.Text = "Rue :";
            this.lblRue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtRue
            // 
            this.txtRue.Location = new System.Drawing.Point(140, 136);
            this.txtRue.Name = "txtRue";
            this.txtRue.Size = new System.Drawing.Size(250, 23);
            this.txtRue.TabIndex = 4;
            // 
            // lblCodePostal
            // 
            this.lblCodePostal.Location = new System.Drawing.Point(12, 171);
            this.lblCodePostal.Name = "lblCodePostal";
            this.lblCodePostal.Size = new System.Drawing.Size(120, 23);
            this.lblCodePostal.TabIndex = 5;
            this.lblCodePostal.Text = "Code postal :";
            this.lblCodePostal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtCodePostal
            // 
            this.txtCodePostal.Location = new System.Drawing.Point(140, 171);
            this.txtCodePostal.Name = "txtCodePostal";
            this.txtCodePostal.Size = new System.Drawing.Size(250, 23);
            this.txtCodePostal.TabIndex = 6;
            // 
            // lblVille
            // 
            this.lblVille.Location = new System.Drawing.Point(12, 206);
            this.lblVille.Name = "lblVille";
            this.lblVille.Size = new System.Drawing.Size(120, 23);
            this.lblVille.TabIndex = 7;
            this.lblVille.Text = "Ville :";
            this.lblVille.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtVille
            // 
            this.txtVille.Location = new System.Drawing.Point(140, 206);
            this.txtVille.Name = "txtVille";
            this.txtVille.Size = new System.Drawing.Size(250, 23);
            this.txtVille.TabIndex = 8;
            // 
            // lblTel
            // 
            this.lblTel.Location = new System.Drawing.Point(12, 241);
            this.lblTel.Name = "lblTel";
            this.lblTel.Size = new System.Drawing.Size(120, 23);
            this.lblTel.TabIndex = 9;
            this.lblTel.Text = "Téléphone :";
            this.lblTel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtTel
            // 
            this.txtTel.Location = new System.Drawing.Point(140, 241);
            this.txtTel.Name = "txtTel";
            this.txtTel.Size = new System.Drawing.Size(250, 23);
            this.txtTel.TabIndex = 10;
            // 
            // lblEmail
            // 
            this.lblEmail.Location = new System.Drawing.Point(12, 276);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(120, 23);
            this.lblEmail.TabIndex = 11;
            this.lblEmail.Text = "Email :";
            this.lblEmail.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(140, 276);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(250, 23);
            this.txtEmail.TabIndex = 12;
            // 
            // btnValider
            // 
            this.btnValider.Location = new System.Drawing.Point(140, 321);
            this.btnValider.Name = "btnValider";
            this.btnValider.Size = new System.Drawing.Size(115, 30);
            this.btnValider.TabIndex = 13;
            this.btnValider.Text = "Valider";
            this.btnValider.Click += new System.EventHandler(this.btnValider_Click);
            // 
            // btnAnnuler
            // 
            this.btnAnnuler.Location = new System.Drawing.Point(265, 321);
            this.btnAnnuler.Name = "btnAnnuler";
            this.btnAnnuler.Size = new System.Drawing.Size(115, 30);
            this.btnAnnuler.TabIndex = 14;
            this.btnAnnuler.Text = "Annuler";
            this.btnAnnuler.Click += new System.EventHandler(this.btnAnnuler_Click);
            // 
            // FrmAjoutFournisseur
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(410, 371);
            this.Controls.Add(this.lblNom);
            this.Controls.Add(this.txtNom);
            this.Controls.Add(this.lblRue);
            this.Controls.Add(this.txtRue);
            this.Controls.Add(this.lblCodePostal);
            this.Controls.Add(this.txtCodePostal);
            this.Controls.Add(this.lblVille);
            this.Controls.Add(this.txtVille);
            this.Controls.Add(this.lblTel);
            this.Controls.Add(this.txtTel);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.btnValider);
            this.Controls.Add(this.btnAnnuler);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmAjoutFournisseur";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Fournisseur";
            this.Load += new System.EventHandler(this.FrmAjoutFournisseur_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label   lblNom;
        private System.Windows.Forms.TextBox txtNom;
        private System.Windows.Forms.Label   lblRue;
        private System.Windows.Forms.TextBox txtRue;
        private System.Windows.Forms.Label   lblCodePostal;
        private System.Windows.Forms.TextBox txtCodePostal;
        private System.Windows.Forms.Label   lblVille;
        private System.Windows.Forms.TextBox txtVille;
        private System.Windows.Forms.Label   lblTel;
        private System.Windows.Forms.TextBox txtTel;
        private System.Windows.Forms.Label   lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private BoutonTD                     btnValider;
        private BoutonTD                     btnAnnuler;
    }
}
