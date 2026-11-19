using System.Windows.Forms;

namespace cuenca_techdefense
{
    /// <summary>
    /// Adapte une fenêtre aux droits de l'utilisateur connecté : un « lecteur » ne voit pas les boutons
    /// qui modifient les données (même si on les lui montrait, son compte MySQL refuserait l'écriture).
    /// </summary>
    internal static class Droits
    {
        // Boutons qui écrivent dans la base, repérés par le début de leur nom
        private static readonly string[] BOUTONS_ECRITURE =
        {
            "btnAjouter", "btnModifier", "btnSupprimer", "btnNouvelle", "btnPromouvoir", "btnRetirer", "btnReinitialise", "btnAppliquerRole"
        };

        private static bool estBoutonEcriture(Button b)
        {
            foreach (string debut in BOUTONS_ECRITURE)
            {
                if (b.Name.StartsWith(debut)) { return true; }
            }
            return false;
        }

        /// <summary>Masque les boutons d'écriture si l'utilisateur n'a pas le droit de modifier.</summary>
        public static void Appliquer(Control racine)
        {
            if (!Session.EstConnecte || Session.PeutModifier) { return; }
            foreach (Control c in racine.Controls)
            {
                Button b = c as Button;
                if (b != null && estBoutonEcriture(b))
                {
                    b.Visible = false;
                }
                Appliquer(c);
            }
        }
    }
}
