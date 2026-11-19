using System;
using System.Data;

namespace GestionBD.MySQL
{
    /// <summary>Accès aux données de la table produit.</summary>
    public class GestionProduits
    {
        #region Consultation (SELECT)

        /// <summary>
        /// Retourne la liste de tous les Produits
        /// </summary>
        /// <returns></returns>
        public static DataTable getTuples()
        {
            return GestionBoutique.getTuplesRequeteSelect(
                "SELECT p.id, p.nom, p.description, p.prix, p.image, c.libelle AS categorie, f.nom AS fournisseur, " +
                "p.idCategorie, p.idFournisseur " +
                "FROM produit p LEFT JOIN categorie c ON p.idCategorie = c.id " +
                "LEFT JOIN fournisseur f ON p.idFournisseur = f.id ORDER BY p.id",
                "getProduit");
        }

        /// <summary>
        /// Retourne le Produit correspondant à l'id fourni
        /// </summary>
        /// <returns></returns>
        public static DataRow getTupleById(int idProduit)
        {
            return GestionBoutique.getTuplesRequeteSelect(
                "select * from produit where id = @id", "getProduitById",
                GestionBoutique.param("@id", idProduit)).Rows[0];
        }

        /// <summary>
        /// Retourne la liste des Patronymes de Produits : id et NOM prix)
        /// </summary>
        /// <returns></returns>
        public static DataTable getPatronymes()
        {
            return GestionBoutique.getTuplesRequeteSelect("SELECT id, CONCAT(UPPER(nom),' ',prix) AS Patronyme FROM produit", "TousLesPatronymesProduits");
        }

        /// <summary>
        /// Recherche des produits par mot-clé (nom, description ou catégorie)
        /// </summary>
        /// <param name="motCle">Texte recherché</param>
        public static DataTable rechercher(string motCle)
        {
            return GestionBoutique.getTuplesRequeteSelect(
                "SELECT p.id, p.nom, p.prix, c.libelle AS categorie, p.description FROM produit p " +
                "LEFT JOIN categorie c ON p.idCategorie = c.id " +
                "WHERE p.nom LIKE @motCle OR p.description LIKE @motCle OR c.libelle LIKE @motCle",
                "RechercheProduits",
                GestionBoutique.param("@motCle", "%" + motCle + "%"));
        }

        /// <summary>
        /// Historique des changements de prix, alimenté automatiquement par le TRIGGER trg_produit_prix_historique
        /// (vide si les objets serveur ne sont pas installés).
        /// </summary>
        public static DataTable getHistoriquePrix()
        {
            try
            {
                return GestionBoutique.getTuplesRequeteSelect(
                    "SELECT h.dateModif AS Date, p.nom AS Produit, h.ancienPrix AS AncienPrix, h.nouveauPrix AS NouveauPrix, h.utilisateur AS Par " +
                    "FROM historique_prix h LEFT JOIN produit p ON p.id = h.idProduit ORDER BY h.dateModif DESC, h.id DESC LIMIT 200",
                    "getHistoriquePrix");
            }
            catch (Exception ex)
            {
                if (!GestionBoutique.objetServeurAbsent(ex)) { throw; }
                return new DataTable("getHistoriquePrix");
            }
        }

        /// <summary>
        /// Retourne le nombre de produits
        /// </summary>
        /// <returns></returns>
        public static int getNbTuples()
        {
            return Convert.ToInt32(GestionBoutique.getResultatRequeteScalaire("select count(*) from produit"));
        }

        #endregion

        #region Actions (INSERT, UPDATE, DELETE)

        /// <summary>
        /// Ajoute un produit
        /// </summary>
        /// <param name="nom">Nom du produit</param>
        /// <param name="description">Description du produit</param>
        /// <param name="prix">Prix du produit</param>
        /// <param name="image">Chemin ou nom de l'image</param>
        /// <param name="idCategorie">Identifiant de la catégorie</param>
        /// <param name="idFournisseur">Identifiant du fournisseur</param>
        public static void ajouter(string nom, string description, decimal prix, string image, int? idCategorie, int? idFournisseur)
        {
            GestionBoutique.executerRequeteAction(
                "INSERT INTO produit (nom, description, prix, image, idCategorie, idFournisseur) " +
                "VALUES (@nom, @description, @prix, @image, @idCategorie, @idFournisseur)",
                GestionBoutique.param("@nom", nom),
                GestionBoutique.param("@description", description),
                GestionBoutique.param("@prix", prix),
                GestionBoutique.param("@image", image),
                GestionBoutique.param("@idCategorie", idCategorie),
                GestionBoutique.param("@idFournisseur", idFournisseur));
        }

        /// <summary>
        /// Modifie les informations d'un produit
        /// </summary>
        /// <param name="id">Identifiant du produit à modifier</param>
        /// <param name="nom">Nom du produit</param>
        /// <param name="description">Description du produit</param>
        /// <param name="prix">Prix du produit</param>
        /// <param name="image">Chemin ou nom de l'image</param>
        /// <param name="idCategorie">Identifiant de la catégorie</param>
        /// <param name="idFournisseur">Identifiant du fournisseur</param>
        public static void modifier(int id, string nom, string description, decimal prix, string image, int? idCategorie, int? idFournisseur)
        {
            GestionBoutique.executerRequeteAction(
                "UPDATE produit SET nom = @nom, description = @description, prix = @prix, image = @image, " +
                "idCategorie = @idCategorie, idFournisseur = @idFournisseur WHERE id = @id",
                GestionBoutique.param("@nom", nom),
                GestionBoutique.param("@description", description),
                GestionBoutique.param("@prix", prix),
                GestionBoutique.param("@image", image),
                GestionBoutique.param("@idCategorie", idCategorie),
                GestionBoutique.param("@idFournisseur", idFournisseur),
                GestionBoutique.param("@id", id));
        }

        /// <summary>
        /// Supprime un produit
        /// </summary>
        /// <param name="id">Identifiant du produit à supprimer</param>
        public static void supprimer(int id)
        {
            // Remarque : Si l'on veut que la suppression supprime aussi les commandes et lignesCommandes associées
            // Il faut alors ajouter sur les clés étrangères "ON DELETE CASCADE"

            GestionBoutique.executerRequeteAction("DELETE FROM produit WHERE id = @id", GestionBoutique.param("@id", id));
        }

        #endregion
    }
}
