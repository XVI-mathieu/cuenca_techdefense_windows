using cuenca_techdefense;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace cuenca_boutique
{
    internal static class Program
    {
        /// <summary>
        /// Point d'entrée principal de l'application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Base injoignable : on le dit clairement avant d'ouvrir la moindre fenêtre
            string erreur;
            if (!GestionBD.MySQL.GestionBoutique.tester(out erreur))
            {
                MessageBox.Show(
                    "Aucune connexion à la base de données.\n\n" +
                    "Vérifiez que MySQL / MariaDB (WampServer, XAMPP...) est démarré\n" +
                    "et que la base « cuenca_techdefense » a bien été importée.\n\n" +
                    "─────────────────────────────────\n" +
                    "Détail : " + erreur,
                    "Connexion impossible",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            Application.Run(new FrmDemarrage());
        }
    }
}
