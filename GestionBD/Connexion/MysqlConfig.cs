using System;
using System.Collections.Generic;
using System.IO;

namespace GestionBD.MySQL //Exemple de nom de namespace bien approprié pour ranger la classe
{
    /// <summary>
    /// Paramètres de connexion à MySQL.
    /// Valeurs par défaut : la base MySQL de Hostinger (celle du site web).
    /// Pour utiliser WampServer en local à la place (serveur=localhost, base=cuenca_techdefense, utilisateur=root), éditer %APPDATA%\TechDefense\connexion.ini (lignes « clé=valeur »,
    /// clés : serveur, port, base, utilisateur, motdepasse) : pas besoin de recompiler.
    /// </summary>
    internal static class MysqlConfig
    {
        /// <summary>Emplacement du fichier de réglages de l'utilisateur.</summary>
        public static readonly string FICHIER = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "TechDefense", "connexion.ini");

        public static readonly string SERVEUR;
        public static readonly uint PORT;
        public static readonly string BASE;
        public static readonly string UTILISATEUR;
        public static readonly string MOT_DE_PASSE;

        static MysqlConfig()
        {
            Dictionary<string, string> reglages = lireFichier();
            // Valeurs par défaut : la base HOSTINGER du site (la même que celle utilisée par le site web, donc les
            // commandes passées sur le site apparaissent dans l'application). Le mot de passe n'est jamais écrit dans
            // le code : il se saisit dans connexion.ini.
            SERVEUR = valeur(reglages, "serveur", "auth-db1794.hstgr.io");
            uint port;
            PORT = uint.TryParse(valeur(reglages, "port", "3306"), out port) ? port : 3306;
            BASE = valeur(reglages, "base", "u943054996_techdefense");
            UTILISATEUR = valeur(reglages, "utilisateur", "");
            MOT_DE_PASSE = valeur(reglages, "motdepasse", "");
        }

        private static string valeur(Dictionary<string, string> reglages, string cle, string parDefaut)
        {
            string v;
            return reglages.TryGetValue(cle, out v) ? v : parDefaut;
        }

        /// <summary>
        /// Compte MySQL associé à un rôle de l'application (lecteur, gestionnaire, admin).
        /// Valeurs par défaut : les comptes créés par ObjetsServeur ; modifiables dans connexion.ini
        /// (clés lecteur_utilisateur, lecteur_motdepasse, gestionnaire_..., admin_...).
        /// </summary>
        public static void compteDuRole(string role, out string utilisateur, out string motDePasse)
        {
            Dictionary<string, string> reglages = lireFichier();
            switch (role)
            {
                case "admin":
                    utilisateur = valeur(reglages, "admin_utilisateur", "td_admin");
                    motDePasse = valeur(reglages, "admin_motdepasse", "Admin#2026");
                    break;
                case "gestionnaire":
                    utilisateur = valeur(reglages, "gestionnaire_utilisateur", "td_gestionnaire");
                    motDePasse = valeur(reglages, "gestionnaire_motdepasse", "Gestionnaire#2026");
                    break;
                default:
                    utilisateur = valeur(reglages, "lecteur_utilisateur", "td_lecteur");
                    motDePasse = valeur(reglages, "lecteur_motdepasse", "Lecteur#2026");
                    break;
            }
        }

        /// <summary>Lit connexion.ini ; fichier absent ou illisible = valeurs par défaut.</summary>
        private static Dictionary<string, string> lireFichier()
        {
            Dictionary<string, string> reglages = new Dictionary<string, string>();
            try
            {
                foreach (string ligne in File.ReadAllLines(FICHIER))
                {
                    int egal = ligne.IndexOf('=');
                    if (egal <= 0 || ligne.TrimStart().StartsWith("#") || ligne.TrimStart().StartsWith(";"))
                    {
                        continue;
                    }
                    reglages[ligne.Substring(0, egal).Trim().ToLowerInvariant()] = ligne.Substring(egal + 1).Trim();
                }
            }
            catch (Exception)
            {
                // pas de fichier : on garde les valeurs par défaut
            }
            return reglages;
        }
    }
}
