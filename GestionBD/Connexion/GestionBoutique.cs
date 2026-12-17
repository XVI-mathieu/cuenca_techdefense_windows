using System;
using System.Data;

//Ajout du namespace nécessaire pour les classes utiles avec la gestion de BD
using MySqlConnector;

namespace GestionBD.MySQL
{
    /// <summary>
    /// Accès à la base MySQL : connexion unique + trois méthodes de factorisation
    /// (SELECT, requête scalaire, requête d'action).
    /// Toutes acceptent des paramètres (@nom) : les valeurs saisies par l'utilisateur
    /// ne sont JAMAIS collées dans le texte SQL (protection contre l'injection SQL).
    /// </summary>
    public static class GestionBoutique
    {
        #region champs statiques

        private static MySqlConnection maConnexion = new MySqlConnection();
        private static MySqlCommand maCommandeSpecialRequete = new MySqlCommand();
        private static MySqlDataAdapter monRemplisseur = new MySqlDataAdapter();
        private static DataSet monJeuDeDonnees = new DataSet();
        private static MySqlTransaction maTransaction = null;
        private static int niveauTransaction = 0;

        #endregion

        #region Connexion

        /// <summary>
        /// Construit la chaîne de connexion (le builder échappe correctement les caractères spéciaux).
        /// </summary>
        private static string construireChaine(string nomServeur, string nomBase, string nomUtilisateur, string motDePasse)
        {
            MySqlConnectionStringBuilder builder = new MySqlConnectionStringBuilder();
            builder.Server = nomServeur;
            builder.Port = MysqlConfig.PORT;
            builder.Database = nomBase;
            builder.UserID = nomUtilisateur;
            builder.Password = motDePasse;
            builder.CharacterSet = "utf8mb4";
            builder.ConnectionTimeout = 5; // échoue vite si MySQL n'est pas démarré
            return builder.ConnectionString;
        }

        /// <summary>
        /// Permet de se connecter avec les infos de connexions de la classe MysqlConfig
        /// </summary>
        public static void seConnecter()
        {
            seConnecter(MysqlConfig.SERVEUR, MysqlConfig.BASE, MysqlConfig.UTILISATEUR, MysqlConfig.MOT_DE_PASSE);
        }

        /// <summary>
        /// Permet de se connecter à partir des infos fournies en paramètres
        /// (provenant d'un formulaire de Connexion par exemple...)
        /// Ne fait rien si la connexion est déjà ouverte ; la rouvre si elle est tombée.
        /// </summary>
        /// <param name="nomServeur">Nom du serveur</param>
        /// <param name="nomBase">Nom de la base de données</param>
        /// <param name="nomUtilisateur">Nom de l'utilisateur</param>
        /// <param name="motDePasse">Mot de passe</param>
        public static void seConnecter(string nomServeur, string nomBase, string nomUtilisateur, string motDePasse)
        {
            if (maConnexion.State == ConnectionState.Broken)
            {
                maConnexion.Close();
            }

            if (maConnexion.State == ConnectionState.Closed)
            {
                maConnexion.ConnectionString = construireChaine(nomServeur, nomBase, nomUtilisateur, motDePasse);
                maConnexion.Open();

                monJeuDeDonnees = new DataSet("dsBoutique");//On  nomme le DataSet
                maCommandeSpecialRequete.CommandType = CommandType.Text;
                maCommandeSpecialRequete.Connection = maConnexion;

                assurerSchema();
            }
        }

        /// <summary>
        /// Teste la connexion avec la configuration par défaut, sans lever d'exception.
        /// </summary>
        /// <param name="erreur">Message d'erreur si la connexion échoue, sinon vide</param>
        /// <returns>true si la base est joignable</returns>
        public static bool tester(out string erreur)
        {
            try
            {
                seConnecter();
                erreur = "";
                return true;
            }
            catch (Exception ex)
            {
                erreur = messageErreur(ex);
                return false;
            }
        }

        /// <summary>
        /// Permet de vider le DataSet en mémoire
        /// </summary>
        public static void viderJeuDonnees()
        {
            monJeuDeDonnees.Clear();
        }

        /// <summary>
        /// Ajoute ce que l'application attend et que le script SQL d'origine ne créait pas :
        /// colonnes email, role, typeCompte et idClient des utilisateurs, procédures / fonction / triggers, comptes MySQL par rôle.
        /// Sans effet si la base est déjà à jour ou si le compte n'a pas les droits.
        /// </summary>
        private static void assurerSchema()
        {
            try
            {
                if (!colonneExiste("produit", "stock"))
                {
                    // quantité disponible : surveillée par le trigger trg_commande_verifier_stock
                    executerRequeteAction("ALTER TABLE produit ADD COLUMN stock INT NOT NULL DEFAULT 20");
                }
                if (!colonneExiste("utilisateur", "email"))
                {
                    executerRequeteAction("ALTER TABLE utilisateur ADD COLUMN email VARCHAR(100) NULL");
                }
                if (!colonneExiste("utilisateur", "role"))
                {
                    // rôles : lecteur < gestionnaire < admin ; les administrateurs existants restent administrateurs
                    executerRequeteAction("ALTER TABLE utilisateur ADD COLUMN role VARCHAR(20) NOT NULL DEFAULT 'lecteur'");
                    executerRequeteAction("UPDATE utilisateur SET role = 'admin' WHERE isAdmin = 1");
                }
                if (!colonneExiste("utilisateur", "typeCompte"))
                {
                    // un compte est celui d'un employé (rôle lecteur / gestionnaire / admin) OU d'un client
                    executerRequeteAction("ALTER TABLE utilisateur ADD COLUMN typeCompte ENUM('employe', 'client') NOT NULL DEFAULT 'employe'");
                }
                if (!colonneExiste("utilisateur", "idClient"))
                {
                    // idClient n'est renseigné que pour un compte client
                    executerRequeteAction("ALTER TABLE utilisateur ADD COLUMN idClient INT NULL, " +
                                          "ADD CONSTRAINT fk_utilisateur_client FOREIGN KEY (idClient) REFERENCES client(id) ON DELETE SET NULL");
                }
            }
            catch (MySqlException)
            {
                // table absente ou droits insuffisants : l'application signalera le vrai problème plus tard
            }

            ObjetsServeur.installerProgrammation(maConnexion, maConnexion.Database);
            ObjetsServeur.installerComptes(maConnexion, maConnexion.Database);
        }

        private static bool colonneExiste(string table, string colonne)
        {
            return getResultatRequeteScalaire(
                "SELECT COUNT(*) FROM information_schema.COLUMNS " +
                "WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = @table AND COLUMN_NAME = @colonne",
                param("@table", table), param("@colonne", colonne)) > 0;
        }

        /// <summary>
        /// Reconnecte l'application avec le compte MySQL du rôle de l'utilisateur connecté
        /// (multi-connexions : lecteur, gestionnaire, admin n'ont pas les mêmes droits SQL).
        /// Si le compte n'existe pas ou est refusé, la connexion précédente est conservée.
        /// </summary>
        /// <param name="role">lecteur, gestionnaire ou admin</param>
        /// <returns>true si la connexion a bien changé de compte</returns>
        public static bool seReconnecterPourRole(string role)
        {
            string utilisateur, motDePasse;
            MysqlConfig.compteDuRole(role, out utilisateur, out motDePasse);
            string serveur = MysqlConfig.SERVEUR, nomBase = MysqlConfig.BASE;
            string ancienneChaine = maConnexion.ConnectionString;
            try
            {
                MySqlConnection nouvelle = new MySqlConnection(construireChaine(serveur, nomBase, utilisateur, motDePasse));
                nouvelle.Open();
                maConnexion.Close();
                maConnexion = nouvelle;
                maCommandeSpecialRequete = new MySqlCommand();
                maCommandeSpecialRequete.CommandType = CommandType.Text;
                maCommandeSpecialRequete.Connection = maConnexion;
                monRemplisseur = new MySqlDataAdapter();
                monJeuDeDonnees = new DataSet("dsBoutique");
                return true;
            }
            catch (MySqlException)
            {
                return false;
            }
        }

        /// <summary>
        /// Retour à la connexion par défaut (compte de MysqlConfig), par exemple après une déconnexion.
        /// </summary>
        public static void seReconnecterParDefaut()
        {
            try
            {
                MySqlConnection nouvelle = new MySqlConnection(construireChaine(MysqlConfig.SERVEUR, MysqlConfig.BASE, MysqlConfig.UTILISATEUR, MysqlConfig.MOT_DE_PASSE));
                nouvelle.Open();
                maConnexion.Close();
                maConnexion = nouvelle;
                maCommandeSpecialRequete = new MySqlCommand();
                maCommandeSpecialRequete.CommandType = CommandType.Text;
                maCommandeSpecialRequete.Connection = maConnexion;
                monRemplisseur = new MySqlDataAdapter();
                monJeuDeDonnees = new DataSet("dsBoutique");
            }
            catch (MySqlException)
            {
                // la connexion actuelle est conservée
            }
        }

        /// <summary>
        /// Compte MySQL actuellement utilisé (affiché dans la barre de titre, utile pour montrer les droits).
        /// </summary>
        public static string getCompteMySql()
        {
            return Convert.ToString(new MySqlCommand("SELECT CURRENT_USER()", maConnexion).ExecuteScalar());
        }

        /// <summary>
        /// Vrai si l'erreur vient d'un objet serveur (procédure, fonction, table) pas encore installé.
        /// </summary>
        public static bool objetServeurAbsent(Exception ex)
        {
            MySqlException m = ex as MySqlException;
            return m != null && ((int)m.ErrorCode == 1305 || (int)m.ErrorCode == 1146);
        }

        /// <summary>
        /// Vrai si le compte MySQL n'a pas le droit d'exécuter l'opération (rôle lecteur / gestionnaire).
        /// </summary>
        public static bool droitsInsuffisants(Exception ex)
        {
            MySqlException m = ex as MySqlException;
            return m != null && ((int)m.ErrorCode == 1142 || (int)m.ErrorCode == 1044 || (int)m.ErrorCode == 1143);
        }

        #endregion

        #region FACTORISATION pour les requêtes de CONSULTATION, requêtes SCALAIRES et d'ACTION

        /// <summary>
        /// Prépare la commande partagée : texte + paramètres (remplace ceux de l'appel précédent)
        /// </summary>
        private static void preparer(string texteRequete, MySqlParameter[] parametres)
        {
            maCommandeSpecialRequete.Transaction = maTransaction;   // null hors transaction
            maCommandeSpecialRequete.CommandText = texteRequete;
            maCommandeSpecialRequete.Parameters.Clear();
            if (parametres != null)
            {
                maCommandeSpecialRequete.Parameters.AddRange(parametres);
            }
        }

        /// <summary>
        /// Raccourci pour créer un paramètre ; une valeur null devient NULL en base.
        /// </summary>
        public static MySqlParameter param(string nom, object valeur)
        {
            return new MySqlParameter(nom, valeur ?? DBNull.Value);
        }

        /// <summary>
        /// Récupère le résultat d'une requête SELECT
        /// </summary>
        /// <param name="texteRequete">Texte de la requête SQL (avec des @paramètres)</param>
        /// <param name="nomDataTable">Nom de la DataTable contenue dans le DataSet</param>
        /// <param name="parametres">Valeurs des @paramètres</param>
        /// <returns>DataTable retournée avec les tuples renvoyés par le SELECT</returns>
        public static DataTable getTuplesRequeteSelect(string texteRequete, string nomDataTable, params MySqlParameter[] parametres)
        {
            preparer(texteRequete, parametres);
            monRemplisseur.SelectCommand = maCommandeSpecialRequete;
            if (monJeuDeDonnees.Tables.Contains(nomDataTable))
            {
                monJeuDeDonnees.Tables[nomDataTable].Clear();
            }
            monRemplisseur.Fill(monJeuDeDonnees, nomDataTable);
            return monJeuDeDonnees.Tables[nomDataTable];
        }

        /// <summary>
        /// Récupère le résultat d'une requête scalaire
        /// (Contenant un agrégat de type COUNT, SUM, AVG, MIN, MAX...
        /// </summary>
        /// <param name="texteRequete">Texte de la requête SQL (avec des @paramètres)</param>
        /// <param name="parametres">Valeurs des @paramètres</param>
        /// <returns>Résultat retourné de type DOUBLE (0 si la requête ne renvoie rien)</returns>
        public static double getResultatRequeteScalaire(string texteRequete, params MySqlParameter[] parametres)
        {
            preparer(texteRequete, parametres);
            object resultat = maCommandeSpecialRequete.ExecuteScalar();
            if (resultat == null || resultat == DBNull.Value)
            {
                return 0;
            }
            return Convert.ToDouble(resultat);
        }

        /// <summary>
        /// Exécute une requête de type ACTION
        /// (c'est à dire de type INSERT, UPDATE, DELETE)
        /// </summary>
        /// <param name="texteRequete">Texte de la requête SQL (avec des @paramètres)</param>
        /// <param name="parametres">Valeurs des @paramètres</param>
        /// <returns>Identifiant auto-incrémenté de la ligne ajoutée (utile après un INSERT)</returns>
        public static long executerRequeteAction(string texteRequete, params MySqlParameter[] parametres)
        {
            preparer(texteRequete, parametres);
            maCommandeSpecialRequete.ExecuteNonQuery();
            return maCommandeSpecialRequete.LastInsertedId;
        }

        #endregion

        #region Transactions (suppressions en cascade : tout est supprimé ou rien)

        /// <summary>Démarre une transaction (les appels imbriqués sont comptés ; seul le premier ouvre vraiment).</summary>
        public static void commencerTransaction()
        {
            if (niveauTransaction == 0)
            {
                maTransaction = maConnexion.BeginTransaction();
            }
            niveauTransaction++;
        }

        /// <summary>Valide la transaction (au dernier niveau seulement).</summary>
        public static void validerTransaction()
        {
            if (niveauTransaction == 0) { return; }
            niveauTransaction--;
            if (niveauTransaction == 0 && maTransaction != null)
            {
                MySqlTransaction t = maTransaction;
                maTransaction = null;
                t.Commit();
                t.Dispose();
            }
        }

        /// <summary>Annule tout ce qui a été fait depuis le début de la transaction.</summary>
        public static void annulerTransaction()
        {
            niveauTransaction = 0;
            if (maTransaction != null)
            {
                MySqlTransaction t = maTransaction;
                maTransaction = null;
                try { t.Rollback(); } catch (Exception) { }
                t.Dispose();
            }
        }

        #endregion

        #region Autres méthodes utiles

        /// <summary>
        /// Permet de générer une valeur de clé primaire pour une table donnée en paramètre
        /// (sorte d'AUTO-INCREMENT pour une table créé sans).
        /// La clé primaire est nommée id dans toutes les tables.
        /// Le nom de table ne peut pas être un paramètre SQL : il doit venir du code, jamais d'une saisie.
        /// </summary>
        /// <param name="nomTable">Nom de la table</param>
        /// <returns>Valeur de clé primaire généré</returns>
        public static int getNouvelleClePrimaire(string nomTable)
        {
            int Cle = Convert.ToInt32(getResultatRequeteScalaire("SELECT Max(id) FROM `" + nomTable.Replace("`", "") + "`"));
            return (Cle + 1);
        }

        /// <summary>
        /// Transforme une erreur technique en message compréhensible pour l'utilisateur
        /// (doublon, ligne encore utilisée ailleurs, base injoignable...).
        /// </summary>
        /// <param name="ex">Exception interceptée</param>
        /// <returns>Message à afficher</returns>
        public static string messageErreur(Exception ex)
        {
            MySqlException mysql = ex as MySqlException;
            if (mysql != null)
            {
                switch ((int)mysql.ErrorCode)
                {
                    case 1644:
                        // message écrit par un TRIGGER (SIGNAL) : ex. « Stock insuffisant pour AquaDrone D7 : 8 demandé(s), 5 en stock. »
                        return "Refusé par le trigger de la base de données :\n" + mysql.Message;
                    case 1142:
                    case 1143:
                    case 1044:
                        return "Votre rôle n'a pas le droit d'effectuer cette opération (droits MySQL insuffisants).";
                    case 1062:
                        return "Cette valeur existe déjà (doublon interdit).";
                    case 1451:
                        return "Suppression impossible : cet élément est encore utilisé ailleurs " +
                               "(commandes, produits...). Supprimez d'abord ce qui le référence.";
                    case 1452:
                        return "Enregistrement impossible : la catégorie, le fournisseur ou le client choisi n'existe pas.";
                    case 1045:
                        return "Accès refusé à la base de données " + MysqlConfig.SERVEUR + " (utilisateur ou mot de passe MySQL incorrect).\n" +
                               "Vérifiez le fichier " + MysqlConfig.FICHIER + " (clés utilisateur et motdepasse).";
                    case 1130:
                    case 1042:
                        return "Impossible de joindre le serveur MySQL " + MysqlConfig.SERVEUR + ".\n" +
                               "Hostinger : hPanel > Bases de données > MySQL à distance > ajoutez l'adresse IP de cet ordinateur " +
                               "(ou %) pour la base " + MysqlConfig.BASE + ", et vérifiez la connexion Internet.";
                    case 1049:
                        return "La base de données '" + MysqlConfig.BASE + "' n'existe pas : importez cuenca_techdefense.sql.";
                }
            }
            return ex.Message;
        }

        #endregion
    }
}
