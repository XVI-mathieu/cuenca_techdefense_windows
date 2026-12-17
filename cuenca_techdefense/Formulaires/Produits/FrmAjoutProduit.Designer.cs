namespace cuenca_techdefense
{
    partial class FrmAjoutProduit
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
            this.lblDescription = new System.Windows.Forms.Label();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.lblPrix = new System.Windows.Forms.Label();
            this.txtPrix = new System.Windows.Forms.TextBox();
            this.lblStock = new System.Windows.Forms.Label();
            this.nudStock = new System.Windows.Forms.NumericUpDown();
            this.lblImage = new System.Windows.Forms.Label();
            this.txtImage = new System.Windows.Forms.TextBox();
            this.btnChoixImage = new BoutonTD();
            this.lblCategorie = new System.Windows.Forms.Label();
            this.cbCategorie = new System.Windows.Forms.ComboBox();
            this.lblFournisseur = new System.Windows.Forms.Label();
            this.cbFournisseur = new System.Windows.Forms.ComboBox();
            this.btnValider = new BoutonTD();
            this.btnAnnuler = new BoutonTD();
            ((System.ComponentModel.ISupportInitialize)(this.nudStock)).BeginInit();
            this.SuspendLayout();
            // 
            // lblNom
            // 
            this.lblNom.AutoSize = true;
            this.lblNom.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblNom.Location = new System.Drawing.Point(35, 150);
            this.lblNom.Name = "lblNom";
            this.lblNom.Size = new System.Drawing.Size(44, 23);
            this.lblNom.TabIndex = 1;
            this.lblNom.Text = "Nom :";
            // 
            // txtNom
            // 
            this.txtNom.Location = new System.Drawing.Point(233, 148);
            this.txtNom.Name = "txtNom";
            this.txtNom.Size = new System.Drawing.Size(303, 23);
            this.txtNom.TabIndex = 0;
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDescription.Location = new System.Drawing.Point(35, 196);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(86, 23);
            this.lblDescription.TabIndex = 2;
            this.lblDescription.Text = "Description :";
            // 
            // txtDescription
            // 
            this.txtDescription.Multiline = true;
            this.txtDescription.Location = new System.Drawing.Point(233, 194);
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new System.Drawing.Size(303, 57);
            this.txtDescription.TabIndex = 1;
            // 
            // lblPrix
            // 
            this.lblPrix.AutoSize = true;
            this.lblPrix.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPrix.Location = new System.Drawing.Point(35, 274);
            this.lblPrix.Name = "lblPrix";
            this.lblPrix.Size = new System.Drawing.Size(60, 23);
            this.lblPrix.TabIndex = 3;
            this.lblPrix.Text = "Prix (€) :";
            // 
            // txtPrix
            // 
            this.txtPrix.Location = new System.Drawing.Point(233, 272);
            this.txtPrix.Name = "txtPrix";
            this.txtPrix.Size = new System.Drawing.Size(139, 23);
            this.txtPrix.TabIndex = 2;
            //
            // lblStock
            //
            this.lblStock.AutoSize = true;
            this.lblStock.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblStock.Location = new System.Drawing.Point(392, 274);
            this.lblStock.Name = "lblStock";
            this.lblStock.Size = new System.Drawing.Size(52, 23);
            this.lblStock.TabIndex = 20;
            this.lblStock.Text = "Stock :";
            //
            // nudStock
            //
            this.nudStock.Location = new System.Drawing.Point(455, 272);
            this.nudStock.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.nudStock.Name = "nudStock";
            this.nudStock.Size = new System.Drawing.Size(82, 23);
            this.nudStock.TabIndex = 21;
            this.nudStock.Value = new decimal(new int[] { 20, 0, 0, 0 });
            //
            // lblImage
            //
            this.lblImage.AutoSize = true;
            this.lblImage.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblImage.Location = new System.Drawing.Point(35, 321);
            this.lblImage.Name = "lblImage";
            this.lblImage.Size = new System.Drawing.Size(53, 23);
            this.lblImage.TabIndex = 4;
            this.lblImage.Text = "Image :";
            // 
            // txtImage
            // 
            this.txtImage.ReadOnly = true;
            this.txtImage.Location = new System.Drawing.Point(233, 318);
            this.txtImage.Name = "txtImage";
            this.txtImage.Size = new System.Drawing.Size(209, 23);
            this.txtImage.TabIndex = 3;
            // 
            // btnChoixImage
            // 
            this.btnChoixImage.Location = new System.Drawing.Point(455, 316);
            this.btnChoixImage.Name = "btnChoixImage";
            this.btnChoixImage.Size = new System.Drawing.Size(82, 28);
            this.btnChoixImage.TabIndex = 4;
            this.btnChoixImage.Text = "Parcourir";
            this.btnChoixImage.Click += new System.EventHandler(this.btnChoixImage_Click);
            // 
            // lblCategorie
            // 
            this.lblCategorie.AutoSize = true;
            this.lblCategorie.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCategorie.Location = new System.Drawing.Point(35, 367);
            this.lblCategorie.Name = "lblCategorie";
            this.lblCategorie.Size = new System.Drawing.Size(75, 23);
            this.lblCategorie.TabIndex = 5;
            this.lblCategorie.Text = "Catégorie :";
            // 
            // cbCategorie
            // 
            this.cbCategorie.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbCategorie.FormattingEnabled = true;
            this.cbCategorie.Location = new System.Drawing.Point(233, 364);
            this.cbCategorie.Name = "cbCategorie";
            this.cbCategorie.Size = new System.Drawing.Size(303, 23);
            this.cbCategorie.TabIndex = 5;
            // 
            // lblFournisseur
            // 
            this.lblFournisseur.AutoSize = true;
            this.lblFournisseur.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblFournisseur.Location = new System.Drawing.Point(35, 413);
            this.lblFournisseur.Name = "lblFournisseur";
            this.lblFournisseur.Size = new System.Drawing.Size(87, 23);
            this.lblFournisseur.TabIndex = 6;
            this.lblFournisseur.Text = "Fournisseur :";
            // 
            // cbFournisseur
            // 
            this.cbFournisseur.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbFournisseur.FormattingEnabled = true;
            this.cbFournisseur.Location = new System.Drawing.Point(233, 411);
            this.cbFournisseur.Name = "cbFournisseur";
            this.cbFournisseur.Size = new System.Drawing.Size(303, 23);
            this.cbFournisseur.TabIndex = 6;
            // 
            // btnValider
            // 
            this.btnValider.Location = new System.Drawing.Point(373, 471);
            this.btnValider.Name = "btnValider";
            this.btnValider.Size = new System.Drawing.Size(163, 46);
            this.btnValider.TabIndex = 7;
            this.btnValider.Text = "Valider";
            this.btnValider.Click += new System.EventHandler(this.btnValider_Click);
            // 
            // btnAnnuler
            // 
            this.btnAnnuler.Location = new System.Drawing.Point(187, 471);
            this.btnAnnuler.Name = "btnAnnuler";
            this.btnAnnuler.Size = new System.Drawing.Size(163, 46);
            this.btnAnnuler.TabIndex = 8;
            this.btnAnnuler.Text = "Annuler";
            this.btnAnnuler.Click += new System.EventHandler(this.btnAnnuler_Click);
            // 
            // FrmAjoutProduit
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(653, 542);
            this.Controls.Add(this.lblNom);
            this.Controls.Add(this.txtNom);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.txtDescription);
            this.Controls.Add(this.lblPrix);
            this.Controls.Add(this.txtPrix);
            this.Controls.Add(this.lblStock);
            this.Controls.Add(this.nudStock);
            this.Controls.Add(this.lblImage);
            this.Controls.Add(this.txtImage);
            this.Controls.Add(this.btnChoixImage);
            this.Controls.Add(this.lblCategorie);
            this.Controls.Add(this.cbCategorie);
            this.Controls.Add(this.lblFournisseur);
            this.Controls.Add(this.cbFournisseur);
            this.Controls.Add(this.btnValider);
            this.Controls.Add(this.btnAnnuler);
            this.Name = "FrmAjoutProduit";
            this.Text = "Fiche Produit";
            this.Load += new System.EventHandler(this.FrmAjoutProduit_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nudStock)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label    lblNom;
        private System.Windows.Forms.TextBox  txtNom;
        private System.Windows.Forms.Label    lblDescription;
        private System.Windows.Forms.TextBox  txtDescription;
        private System.Windows.Forms.Label    lblPrix;
        private System.Windows.Forms.TextBox  txtPrix;
        private System.Windows.Forms.Label    lblStock;
        private System.Windows.Forms.NumericUpDown nudStock;
        private System.Windows.Forms.Label    lblImage;
        private System.Windows.Forms.TextBox  txtImage;
        private BoutonTD                      btnChoixImage;
        private System.Windows.Forms.Label    lblCategorie;
        private System.Windows.Forms.ComboBox cbCategorie;
        private System.Windows.Forms.Label    lblFournisseur;
        private System.Windows.Forms.ComboBox cbFournisseur;
        private BoutonTD                      btnValider;
        private BoutonTD                      btnAnnuler;
    }
}
