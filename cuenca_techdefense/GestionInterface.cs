using System;
using System.Data;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using GestionBD.MySQL;

namespace cuenca_techdefense
{
    /// <summary>
    /// Fonctions d'aide partagées par tous les formulaires : remplissage des contrôles, boutons,
    /// contrôles de saisie (expressions régulières + ErrorProvider) et messages à l'utilisateur.
    /// Les formulaires restent ainsi courts : leurs méthodes événementielles appellent ces fonctions.
    /// </summary>
    internal class GestionInterface
    {
        #region Expressions régulières communes

        /// <summary>Nom ou prénom : lettres, espaces et tirets (2 caractères minimum).</summary>
        public const string REGEX_NOM = @"^[\p{L}\s\-]{2,}$";

        /// <summary>Adresse e-mail : texte@domaine.extension.</summary>
        public const string REGEX_EMAIL = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

        /// <summary>Code postal français : 5 chiffres.</summary>
        public const string REGEX_CODE_POSTAL = @"^\d{5}$";

        /// <summary>Téléphone français : 0 ou +33, puis 9 chiffres (espaces, points et tirets acceptés).</summary>
        public const string REGEX_TELEPHONE = @"^(0|\+33)[1-9]([ .-]?\d{2}){4}$";

        #endregion

        #region Remplissage des contrôles

        /// <summary>Remplit une liste déroulante à partir d'une DataTable.</summary>
        /// <param name="maComboBox">Liste à remplir</param>
        /// <param name="maDataTable">Données à afficher</param>
        /// <param name="displayMember">Colonne affichée à l'utilisateur</param>
        /// <param name="valueMember">Colonne retournée par SelectedValue (en général l'id)</param>
        public static void remplirComboBox(ComboBox maComboBox, DataTable maDataTable, string displayMember, string valueMember)
        {
            maComboBox.DataSource = maDataTable;
            maComboBox.DisplayMember = displayMember;
            maComboBox.ValueMember = valueMember;
        }

        /// <summary>Sélectionne dans la grille la ligne qui correspond à l'élément choisi dans la liste déroulante.</summary>
        public static void selectionnerLigneDataGridViewDepuisCombo(ComboBox maCombo, DataGridView maDataGridView)
        {
            if (maCombo.SelectedIndex >= 0 && maCombo.SelectedIndex < maDataGridView.Rows.Count)
            {
                maDataGridView.ClearSelection();
                maDataGridView.Rows[maCombo.SelectedIndex].Selected = true;
                maDataGridView.CurrentCell = maDataGridView.Rows[maCombo.SelectedIndex].Cells[0];
                maDataGridView.FirstDisplayedScrollingRowIndex = maCombo.SelectedIndex;   // fait défiler jusqu'à la ligne
            }
        }

        #endregion

        #region Contrôles de saisie

        /// <summary>
        /// Contrôle de saisie : si la condition n'est pas remplie, affiche le message (pastille rouge de l'ErrorProvider)
        /// à côté du champ, sinon l'efface. Retourne la condition, pour enchaîner les contrôles avec &amp;=.
        /// </summary>
        public static bool valider(ErrorProvider erreurs, Control champ, bool condition, string message)
        {
            erreurs.SetError(champ, condition ? "" : message);
            return condition;
        }

        /// <summary>
        /// Contrôle un champ par expression régulière. Un champ facultatif peut rester vide.
        /// </summary>
        /// <param name="erreurs">ErrorProvider du formulaire</param>
        /// <param name="champ">Zone de texte contrôlée</param>
        /// <param name="motif">Expression régulière (voir REGEX_...)</param>
        /// <param name="message">Message affiché si la saisie est incorrecte</param>
        /// <param name="facultatif">true : un champ vide est accepté</param>
        public static bool validerRegex(ErrorProvider erreurs, TextBox champ, string motif, string message, bool facultatif = false)
        {
            string saisie = champ.Text.Trim();
            return valider(erreurs, champ, (facultatif && saisie == "") || Regex.IsMatch(saisie, motif), message);
        }

        /// <summary>Un ErrorProvider qui efface l'erreur dès que l'utilisateur retape dans le champ.</summary>
        public static ErrorProvider creerErrorProvider(Form fenetre, params Control[] champs)
        {
            ErrorProvider ep = new ErrorProvider();
            ep.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            ep.ContainerControl = fenetre;
            foreach (Control c in champs)
            {
                Control champ = c;
                champ.TextChanged += delegate { ep.SetError(champ, ""); };
            }
            return ep;
        }

        /// <summary>Vrai si la chaîne contient au moins une lettre.</summary>
        public static bool isChaineValide(string chaine)
        {
            return Regex.IsMatch(chaine, "[a-zA-Z]");
        }

        #endregion

        #region Messages à l'utilisateur

        /// <summary>Message d'avertissement (saisie manquante, sélection oubliée...).</summary>
        public static void afficherAttention(string message)
        {
            MessageBox.Show(message, "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        /// <summary>Message de confirmation d'une action réussie.</summary>
        public static void afficherSucces(string message)
        {
            MessageBox.Show(message, "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>Message d'erreur construit à partir d'une exception (doublon, base injoignable... en clair).</summary>
        public static void afficherErreur(Exception ex)
        {
            afficherErreur("Erreur : " + GestionBoutique.messageErreur(ex));
        }

        /// <summary>Message d'erreur avec un texte libre.</summary>
        public static void afficherErreur(string message)
        {
            MessageBox.Show(message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        /// <summary>Pose une question Oui / Non (suppression, par exemple). Retourne true si l'utilisateur répond Oui.</summary>
        public static bool confirmer(string question)
        {
            return MessageBox.Show(question, "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        #endregion
    }
}
