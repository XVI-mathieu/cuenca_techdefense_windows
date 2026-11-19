namespace cuenca_techdefense
{
    partial class FrmConnexion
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
            this.btnAnnuler = new BoutonTD();
            this.btnConnexion = new BoutonTD();
            this.lblPasse = new System.Windows.Forms.Label();
            this.lblLogin = new System.Windows.Forms.Label();
            this.txtBoxPasse = new System.Windows.Forms.TextBox();
            this.txtBoxLogin = new System.Windows.Forms.TextBox();
            this.lblConnexion = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnAnnuler
            // 
            this.btnAnnuler.Location = new System.Drawing.Point(172, 427);
            this.btnAnnuler.Name = "btnAnnuler";
            this.btnAnnuler.Size = new System.Drawing.Size(130, 68);
            this.btnAnnuler.TabIndex = 6;
            this.btnAnnuler.Text = "Annuler";
            this.btnAnnuler.Click += new System.EventHandler(this.btnAnnuler_Click_1);
            // 
            // btnConnexion
            // 
            this.btnConnexion.Location = new System.Drawing.Point(435, 427);
            this.btnConnexion.Name = "btnConnexion";
            this.btnConnexion.Size = new System.Drawing.Size(130, 68);
            this.btnConnexion.TabIndex = 5;
            this.btnConnexion.Text = "Connexion";
            this.btnConnexion.Click += new System.EventHandler(this.btnConnexion_Click_1);
            // 
            // lblPasse
            // 
            this.lblPasse.AutoSize = true;
            this.lblPasse.Font = new System.Drawing.Font("Georgia", 15.75F, System.Drawing.FontStyle.Bold);
            this.lblPasse.ForeColor = System.Drawing.Color.FromArgb(0, 35, 149);
            this.lblPasse.Location = new System.Drawing.Point(75, 308);
            this.lblPasse.Name = "lblPasse";
            this.lblPasse.Size = new System.Drawing.Size(167, 30);
            this.lblPasse.TabIndex = 4;
            this.lblPasse.Text = "Mots De Passe";
            // 
            // lblLogin
            // 
            this.lblLogin.AutoSize = true;
            this.lblLogin.Font = new System.Drawing.Font("Georgia", 15.75F, System.Drawing.FontStyle.Bold);
            this.lblLogin.ForeColor = System.Drawing.Color.FromArgb(0, 35, 149);
            this.lblLogin.Location = new System.Drawing.Point(208, 210);
            this.lblLogin.Name = "lblLogin";
            this.lblLogin.Size = new System.Drawing.Size(71, 30);
            this.lblLogin.TabIndex = 3;
            this.lblLogin.Text = "Login";
            // 
            // txtBoxPasse
            // 
            this.txtBoxPasse.Location = new System.Drawing.Point(329, 317);
            this.txtBoxPasse.Name = "txtBoxPasse";
            this.txtBoxPasse.Size = new System.Drawing.Size(116, 23);
            this.txtBoxPasse.TabIndex = 2;
            this.txtBoxPasse.TextChanged += new System.EventHandler(this.txtBoxPasse_TextChanged_1);
            // 
            // txtBoxLogin
            // 
            this.txtBoxLogin.Location = new System.Drawing.Point(329, 214);
            this.txtBoxLogin.Name = "txtBoxLogin";
            this.txtBoxLogin.Size = new System.Drawing.Size(116, 23);
            this.txtBoxLogin.TabIndex = 1;
            this.txtBoxLogin.TextChanged += new System.EventHandler(this.txtBoxLogin_TextChanged);
            // 
            // lblConnexion
            // 
            this.lblConnexion.AutoSize = true;
            this.lblConnexion.Font = new System.Drawing.Font("Georgia", 16F, System.Drawing.FontStyle.Bold);
            this.lblConnexion.ForeColor = System.Drawing.Color.FromArgb(0, 35, 149);
            this.lblConnexion.Location = new System.Drawing.Point(86, 85);
            this.lblConnexion.Name = "lblConnexion";
            this.lblConnexion.Size = new System.Drawing.Size(316, 30);
            this.lblConnexion.TabIndex = 0;
            this.lblConnexion.Text = "Connexion à votre compte :";
            // 
            // FrmConnexion
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(740, 613);
            this.Controls.Add(this.btnAnnuler);
            this.Controls.Add(this.btnConnexion);
            this.Controls.Add(this.lblPasse);
            this.Controls.Add(this.lblLogin);
            this.Controls.Add(this.txtBoxPasse);
            this.Controls.Add(this.txtBoxLogin);
            this.Controls.Add(this.lblConnexion);
            this.Name = "FrmConnexion";
            this.Text = "Connexion";
            this.Load += new System.EventHandler(this.FrmConnexion_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private BoutonTD                     btnAnnuler;
        private BoutonTD                     btnConnexion;
        private System.Windows.Forms.Label   lblPasse;
        private System.Windows.Forms.Label   lblLogin;
        private System.Windows.Forms.TextBox txtBoxPasse;
        private System.Windows.Forms.TextBox txtBoxLogin;
        private System.Windows.Forms.Label   lblConnexion;
    }
}
