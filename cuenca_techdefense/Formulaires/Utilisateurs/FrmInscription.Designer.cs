namespace cuenca_techdefense
{
    partial class FrmInscription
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
            this.lblInscription = new System.Windows.Forms.Label();
            this.lblLogin = new System.Windows.Forms.Label();
            this.txtLogin = new System.Windows.Forms.TextBox();
            this.lblPasse = new System.Windows.Forms.Label();
            this.txtPasse = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.btnInscrire = new BoutonTD();
            this.btnAnnuler = new BoutonTD();
            this.SuspendLayout();
            // 
            // lblInscription
            // 
            this.lblInscription.AutoSize = true;
            this.lblInscription.Font = new System.Drawing.Font("Georgia", 16F, System.Drawing.FontStyle.Bold);
            this.lblInscription.ForeColor = System.Drawing.Color.FromArgb(0, 35, 149);
            this.lblInscription.Location = new System.Drawing.Point(70, 74);
            this.lblInscription.Name = "lblInscription";
            this.lblInscription.Size = new System.Drawing.Size(252, 30);
            this.lblInscription.TabIndex = 0;
            this.lblInscription.Text = "Veuillez vous inscrire";
            // 
            // lblLogin
            // 
            this.lblLogin.AutoSize = true;
            this.lblLogin.Font = new System.Drawing.Font("Georgia", 14.25F, System.Drawing.FontStyle.Bold);
            this.lblLogin.ForeColor = System.Drawing.Color.FromArgb(0, 35, 149);
            this.lblLogin.Location = new System.Drawing.Point(210, 180);
            this.lblLogin.Name = "lblLogin";
            this.lblLogin.Size = new System.Drawing.Size(64, 27);
            this.lblLogin.TabIndex = 1;
            this.lblLogin.Text = "Login";
            // 
            // txtLogin
            // 
            this.txtLogin.Location = new System.Drawing.Point(338, 180);
            this.txtLogin.Name = "txtLogin";
            this.txtLogin.Size = new System.Drawing.Size(256, 23);
            this.txtLogin.TabIndex = 0;
            this.txtLogin.TextChanged += new System.EventHandler(this.txtLogin_TextChanged);
            // 
            // lblPasse
            // 
            this.lblPasse.AutoSize = true;
            this.lblPasse.Font = new System.Drawing.Font("Georgia", 14.25F, System.Drawing.FontStyle.Bold);
            this.lblPasse.ForeColor = System.Drawing.Color.FromArgb(0, 35, 149);
            this.lblPasse.Location = new System.Drawing.Point(117, 256);
            this.lblPasse.Name = "lblPasse";
            this.lblPasse.Size = new System.Drawing.Size(138, 27);
            this.lblPasse.TabIndex = 2;
            this.lblPasse.Text = "Mot de Passe";
            // 
            // txtPasse
            // 
            this.txtPasse.Location = new System.Drawing.Point(338, 256);
            this.txtPasse.Name = "txtPasse";
            this.txtPasse.Size = new System.Drawing.Size(256, 23);
            this.txtPasse.TabIndex = 1;
            this.txtPasse.TextChanged += new System.EventHandler(this.txtPasse_TextChanged);
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Georgia", 14.25F, System.Drawing.FontStyle.Bold);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(0, 35, 149);
            this.lblEmail.Location = new System.Drawing.Point(229, 332);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(66, 27);
            this.lblEmail.TabIndex = 3;
            this.lblEmail.Text = "Email";
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(338, 332);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(256, 23);
            this.txtEmail.TabIndex = 2;
            this.txtEmail.TextChanged += new System.EventHandler(this.txtEmail_TextChanged);
            // 
            // btnInscrire
            // 
            this.btnInscrire.Location = new System.Drawing.Point(467, 404);
            this.btnInscrire.Name = "btnInscrire";
            this.btnInscrire.Size = new System.Drawing.Size(173, 51);
            this.btnInscrire.TabIndex = 3;
            this.btnInscrire.Text = "Inscription";
            this.btnInscrire.Click += new System.EventHandler(this.btnInscrire_Click);
            // 
            // btnAnnuler
            // 
            this.btnAnnuler.Location = new System.Drawing.Point(233, 404);
            this.btnAnnuler.Name = "btnAnnuler";
            this.btnAnnuler.Size = new System.Drawing.Size(173, 51);
            this.btnAnnuler.TabIndex = 4;
            this.btnAnnuler.Text = "Annuler";
            this.btnAnnuler.Click += new System.EventHandler(this.btnAnnuler_Click);
            // 
            // FrmInscription
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(817, 531);
            this.Controls.Add(this.lblInscription);
            this.Controls.Add(this.lblLogin);
            this.Controls.Add(this.txtLogin);
            this.Controls.Add(this.lblPasse);
            this.Controls.Add(this.txtPasse);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.btnInscrire);
            this.Controls.Add(this.btnAnnuler);
            this.Name = "FrmInscription";
            this.Text = "Inscription";
            this.Load += new System.EventHandler(this.Inscription_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label   lblInscription;
        private System.Windows.Forms.Label   lblLogin;
        private System.Windows.Forms.TextBox txtLogin;
        private System.Windows.Forms.Label   lblPasse;
        private System.Windows.Forms.TextBox txtPasse;
        private System.Windows.Forms.Label   lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private BoutonTD                     btnInscrire;
        private BoutonTD                     btnAnnuler;
    }
}
