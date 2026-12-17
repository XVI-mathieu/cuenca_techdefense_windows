using System;
using System.Data;
using MySqlConnector;

namespace GestionBD.MySQL
{
    /// <summary>Accès aux données des tables commande et lignedecommande.</summary>
    public class GestionCommandes
    {
        #region Consultation (SELECT)


        /// <summary>Retourne toutes les commandes avec nom du client</summary>
        public static DataTable getTuples()
        {
            return GestionBoutique.getTuplesRequeteSelect(
                "SELECT c.id, c.date, CONCAT(cl.nom, ' ', cl.prenom) AS client, cl.id AS idClient " +
                "FROM commande c JOIN client cl ON c.idClient = cl.id " +
                "ORDER BY c.date DESC",
                "getCommandes");
        }

        /// <summary>Retourne une commande par son id</summary>
        public static DataRow getTupleById(int idCommande)
        {
            return GestionBoutique.getTuplesRequeteSelect(
                "SELECT c.id, c.date, cl.nom, cl.prenom, cl.id AS idClient " +
                "FROM commande c JOIN client cl ON c.idClient = cl.id " +
                "WHERE c.id = @id",
                "getCommandeById",
                GestionBoutique.param("@id", idCommande)).Rows[0];
        }

        // Une ligne est identifiée par le couple (idCommande, idProduit) : c'est la clé primaire de la table.

        /// <summary>Retourne les lignes d'une commande avec détails produit</summary>
        public static DataTable getLignes(int idCommande)
        {
            return GestionBoutique.getTuplesRequeteSelect(
                "SELECT ldc.idProduit, p.nom AS produit, p.prix, ldc.quantite, " +
                "(p.prix * ldc.quantite) AS total " +
                "FROM lignedecommande ldc JOIN produit p ON ldc.idProduit = p.id " +
                "WHERE ldc.idCommande = @id",
                "getLignesCommande",
                GestionBoutique.param("@id", idCommande));
        }

        /// <summary>Calcule le total d'une commande avec la FONCTION STOCKÉE fn_total_commande</summary>
        public static double getTotal(int idCommande)
        {
            try
            {
                return GestionBoutique.getResultatRequeteScalaire(
                    "SELECT fn_total_commande(@id)", GestionBoutique.param("@id", idCommande));
            }
            catch (Exception ex)
            {
                if (!GestionBoutique.objetServeurAbsent(ex)) { throw; }
                return GestionBoutique.getResultatRequeteScalaire(
                    "SELECT IFNULL(SUM(p.prix * ldc.quantite), 0) " +
                    "FROM lignedecommande ldc JOIN produit p ON ldc.idProduit = p.id " +
                    "WHERE ldc.idCommande = @id",
                    GestionBoutique.param("@id", idCommande));
            }
        }

        /// <summary>
        /// Commandes d'un client avec leur total : appelle la PROCÉDURE STOCKÉE de consultation sp_commandes_client.
        /// </summary>
        public static DataTable getCommandesClient(int idClient)
        {
            try
            {
                return GestionBoutique.getTuplesRequeteSelect(
                    "CALL sp_commandes_client(@id)", "getCommandesClient", GestionBoutique.param("@id", idClient));
            }
            catch (Exception ex)
            {
                if (!GestionBoutique.objetServeurAbsent(ex)) { throw; }
                return GestionBoutique.getTuplesRequeteSelect(
                    "SELECT co.id, co.date, " +
                    "(SELECT IFNULL(SUM(p.prix * l.quantite), 0) FROM lignedecommande l JOIN produit p ON p.id = l.idProduit WHERE l.idCommande = co.id) AS total " +
                    "FROM commande co WHERE co.idClient = @id ORDER BY co.date DESC",
                    "getCommandesClient", GestionBoutique.param("@id", idClient));
            }
        }

        /// <summary>Commande + coordonnées complètes du client (pour le récapitulatif PDF)</summary>
        public static DataRow getDetailClient(int idCommande)
        {
            return GestionBoutique.getTuplesRequeteSelect(
                "SELECT c.id, c.date, cl.nom, cl.prenom, cl.rue, cl.codePostal, cl.ville, cl.tel, cl.email " +
                "FROM commande c JOIN client cl ON c.idClient = cl.id WHERE c.id = @id",
                "getDetailClient", GestionBoutique.param("@id", idCommande)).Rows[0];
        }

        #endregion

        #region Actions (INSERT, UPDATE, DELETE)

        /// <summary>Crée une nouvelle commande et retourne son id</summary>
        public static int creer(int idClient, string date)
        {
            return (int)GestionBoutique.executerRequeteAction(
                "INSERT INTO commande (date, idClient) VALUES (@date, @idClient)",
                GestionBoutique.param("@date", date),
                GestionBoutique.param("@idClient", idClient));
        }

        /// <summary>Supprime une commande et ses lignes (transaction : tout ou rien ; le stock est restitué par trigger)</summary>
        public static void supprimer(int idCommande)
        {
            GestionBoutique.commencerTransaction();
            try
            {
                GestionBoutique.executerRequeteAction(
                    "DELETE FROM lignedecommande WHERE idCommande = @id",
                    GestionBoutique.param("@id", idCommande));
                GestionBoutique.executerRequeteAction(
                    "DELETE FROM commande WHERE id = @id",
                    GestionBoutique.param("@id", idCommande));
                GestionBoutique.validerTransaction();
            }
            catch (Exception)
            {
                GestionBoutique.annulerTransaction();
                throw;
            }
        }

        /// <summary>
        /// Recherche de commandes par mot-clé : numéro, date, nom / prénom / ville du client ou nom d'un produit commandé.
        /// Retourne aussi le total (fonction fn_total_commande si elle existe, sinon calcul équivalent).
        /// </summary>
        /// <param name="motCle">Texte recherché</param>
        public static DataTable rechercher(string motCle)
        {
            string corps =
                "FROM commande c JOIN client cl ON c.idClient = cl.id " +
                "WHERE CAST(c.id AS CHAR) = @exact OR CAST(c.date AS CHAR) LIKE @motCle " +
                "OR cl.nom LIKE @motCle OR cl.prenom LIKE @motCle OR CONCAT(cl.prenom, ' ', cl.nom) LIKE @motCle " +
                "OR cl.nom LIKE @motCle OR cl.ville LIKE @motCle " +
                "OR EXISTS (SELECT 1 FROM lignedecommande l JOIN produit p ON p.id = l.idProduit " +
                "           WHERE l.idCommande = c.id AND p.nom LIKE @motCle) " +
                "ORDER BY c.date DESC, c.id DESC";
            MySqlParameter[] p = new MySqlParameter[]
            {
                GestionBoutique.param("@motCle", "%" + motCle + "%"),
                GestionBoutique.param("@exact", motCle.Trim())
            };
            try
            {
                return GestionBoutique.getTuplesRequeteSelect(
                    "SELECT c.id, c.date, CONCAT(cl.nom, ' ', cl.prenom) AS client, cl.ville, fn_total_commande(c.id) AS total " + corps,
                    "RechercheCommandes", p);
            }
            catch (Exception ex)
            {
                if (!GestionBoutique.objetServeurAbsent(ex)) { throw; }
                return GestionBoutique.getTuplesRequeteSelect(
                    "SELECT c.id, c.date, CONCAT(cl.nom, ' ', cl.prenom) AS client, cl.ville, " +
                    "(SELECT IFNULL(SUM(p2.prix * l2.quantite), 0) FROM lignedecommande l2 JOIN produit p2 ON p2.id = l2.idProduit WHERE l2.idCommande = c.id) AS total " + corps,
                    "RechercheCommandes", p);
            }
        }

        /// <summary>
        /// Ajoute une ligne de commande en appelant la PROCÉDURE STOCKÉE d'action sp_ajouter_ligne_commande
        /// (si le produit est déjà dans la commande, la quantité s'additionne ; le trigger refuse une quantité &lt; 1).
        /// </summary>
        public static void ajouterLigne(int idCommande, int idProduit, int quantite)
        {
            MySqlParameter[] p = new MySqlParameter[]
            {
                GestionBoutique.param("@idCommande", idCommande),
                GestionBoutique.param("@idProduit", idProduit),
                GestionBoutique.param("@quantite", quantite)
            };
            try
            {
                GestionBoutique.executerRequeteAction("CALL sp_ajouter_ligne_commande(@idCommande, @idProduit, @quantite)", p);
            }
            catch (Exception ex)
            {
                if (!GestionBoutique.objetServeurAbsent(ex)) { throw; }
                GestionBoutique.executerRequeteAction(
                    "INSERT INTO lignedecommande (idCommande, idProduit, quantite) " +
                    "VALUES (@idCommande, @idProduit, @quantite) ON DUPLICATE KEY UPDATE quantite = quantite + @quantite", p);
            }
        }

        /// <summary>Supprime une ligne de commande</summary>
        public static void supprimerLigne(int idCommande, int idProduit)
        {
            GestionBoutique.executerRequeteAction(
                "DELETE FROM lignedecommande WHERE idCommande = @idCommande AND idProduit = @idProduit",
                GestionBoutique.param("@idCommande", idCommande),
                GestionBoutique.param("@idProduit", idProduit));
        }

        #endregion
    }
}
