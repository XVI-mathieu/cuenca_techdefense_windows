using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace cuenca_techdefense
{
    /// <summary>
    /// Palette et polices de l'application, reprises du site TechDefense (bleu #002395 · blanc · rouge #ED2939 · fond gris clair).
    /// L'apparence des fenêtres ne se programme pas ici : elle est portée par les contrôles FormTD, BoutonTD, GrilleTD
    /// et MenuTD (voir ControlesTechDefense.cs), donc identique dans le Designer de Visual Studio et à l'exécution.
    /// </summary>
    internal static class ThemeTechDefense
    {
        #region Palette

        public static readonly Color Bleu       = Color.FromArgb(0, 35, 149);
        public static readonly Color BleuFonce  = Color.FromArgb(0, 25, 110);
        public static readonly Color Rouge      = Color.FromArgb(237, 41, 57);
        public static readonly Color RougeFonce = Color.FromArgb(160, 0, 24);
        public static readonly Color Blanc      = Color.White;
        public static readonly Color BleuClair  = Color.FromArgb(220, 226, 243);
        public static readonly Color BleuPale   = Color.FromArgb(240, 243, 252);
        public static readonly Color GrisClair  = Color.FromArgb(244, 244, 240);
        public static readonly Color GrisTexte  = Color.FromArgb(42, 42, 42);
        public static readonly Color GrisMoyen  = Color.FromArgb(136, 136, 136);

        #endregion

        #region Polices et icône

        private static Icon icone;

        /// <summary>Logo de l'application (celui de l'exécutable), pour la barre de titre des fenêtres.</summary>
        public static Icon Icone
        {
            get
            {
                if (icone == null)
                {
                    try { icone = Icon.ExtractAssociatedIcon(Application.ExecutablePath); }
                    catch (Exception) { /* icône par défaut */ }
                }
                return icone;
            }
        }

        /// <summary>Police de texte de l'application (Segoe UI).</summary>
        public static Font Police(float taille, FontStyle style = FontStyle.Regular)
        {
            return new Font("Segoe UI", taille, style);
        }

        /// <summary>Police des titres (Georgia, comme Playfair Display sur le site).</summary>
        public static Font PoliceTitre(float taille)
        {
            return new Font("Georgia", taille, FontStyle.Bold);
        }

        #endregion

        #region Grilles de données

        // Titres de colonnes plus lisibles que les noms de la base de données
        private static readonly Dictionary<string, string> TITRES_COLONNES = new Dictionary<string, string>
        {
            { "id", "N°" }, { "prenom", "Prénom" }, { "tel", "Téléphone" }, { "libelle", "Libellé" },
            { "isAdmin", "Administrateur" }, { "categorie", "Catégorie" }, { "codePostal", "Code postal" },
            { "dateModif", "Date de modification" }, { "quantite", "Quantité" }, { "role", "Rôle" }, { "typeCompte", "Type de compte" }
        };

        /// <summary>Habille une grille aux couleurs de l'application (appelé par le constructeur de GrilleTD).</summary>
        public static void StyleGrille(DataGridView g)
        {
            g.EnableHeadersVisualStyles = false;
            g.BackgroundColor = Blanc;
            g.BorderStyle = BorderStyle.None;
            g.GridColor = BleuClair;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.RowHeadersVisible = false;

            g.ColumnHeadersDefaultCellStyle.BackColor = Bleu;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Blanc;
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Bleu;
            g.ColumnHeadersDefaultCellStyle.Font = Police(8.5F, FontStyle.Bold);
            g.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 0, 0);
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersHeight = 34;

            g.DefaultCellStyle.BackColor = Blanc;
            g.DefaultCellStyle.ForeColor = GrisTexte;
            g.DefaultCellStyle.Font = Police(9F);
            g.DefaultCellStyle.SelectionBackColor = BleuClair;
            g.DefaultCellStyle.SelectionForeColor = Bleu;
            g.DefaultCellStyle.Padding = new Padding(4, 0, 4, 0);
            g.AlternatingRowsDefaultCellStyle.BackColor = BleuPale;
            g.RowTemplate.Height = 28;

            g.AllowUserToAddRows = false;
            g.AllowUserToDeleteRows = false;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // La mise en forme des colonnes se fait à chaque (re)chargement des données
            g.DataBindingComplete += MettreEnFormeColonnes;
        }

        /// <summary>
        /// Met en forme les colonnes d'une grille : titres lisibles, prix en euros, dates en français,
        /// colonnes de clés étrangères (idCategorie, idClient...) masquées mais toujours lisibles par le code.
        /// </summary>
        private static void MettreEnFormeColonnes(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            DataGridView g = (DataGridView)sender;
            foreach (DataGridViewColumn c in g.Columns)
            {
                string nom = c.Name;
                string titre;
                c.HeaderText = TITRES_COLONNES.TryGetValue(nom, out titre) ? titre : Humaniser(nom);

                // idCategorie, idClient... : clés étrangères inutiles à l'écran
                if (nom.Length > 2 && nom.StartsWith("id", StringComparison.Ordinal) && char.IsUpper(nom[2]))
                    c.Visible = false;

                if (nom == "id")
                    c.FillWeight = 30;

                if (c.ValueType == typeof(decimal) || c.ValueType == typeof(double) || c.ValueType == typeof(float))
                {
                    string minuscules = nom.ToLowerInvariant();
                    bool montant = minuscules.Contains("prix") || minuscules.Contains("total");
                    c.DefaultCellStyle.Format = montant ? "#,##0.00 €" : "N2";
                    c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                else if (c.ValueType == typeof(DateTime))
                {
                    c.DefaultCellStyle.Format = "dd/MM/yyyy";
                }
            }
        }

        /// <summary>Transforme un nom technique en texte lisible : codePostal -> « Code postal ».</summary>
        private static string Humaniser(string nom)
        {
            if (string.IsNullOrEmpty(nom)) return "";
            nom = Regex.Replace(nom, "(?<=[a-z])(?=[A-Z])", " ");
            return char.ToUpper(nom[0]) + nom.Substring(1).ToLowerInvariant();
        }

        #endregion
    }
}
