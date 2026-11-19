using System;
using System.Data;

namespace GestionBD.MySQL
{
    /// <summary>Accès aux données de la table client.</summary>
    public class GestionClients
    {
        #region Consultation (SELECT)

        /// <summary>
        /// Retourne la liste de tous les clients
        /// </summary>
        /// <returns></returns>
        public static DataTable getTuples()
        {
            return GestionBoutique.getTuplesRequeteSelect("select * from client", "getClients");
        }

        /// <summary>
        /// Retourne le client correspondant à l'id fourni
        /// </summary>
        /// <returns></returns>
        public static DataRow getTupleById(int idClient)
        {
            return GestionBoutique.getTuplesRequeteSelect(
                "select * from client where id = @id", "getClientById",
                GestionBoutique.param("@id", idClient)).Rows[0];
        }

        /// <summary>
        /// Retourne la liste des Patronymes de Clients : id et NOM prenom)
        /// </summary>
        /// <returns></returns>
        public static DataTable getPatronymes()
        {
            return GestionBoutique.getTuplesRequeteSelect("SELECT id, CONCAT(UPPER(nom),' ',prenom) AS Patronyme FROM client", "TousLesPatronymesClients");
        }

        /// <summary>
        /// Recherche des clients par mot-clé (nom, prénom, ville ou email)
        /// </summary>
        /// <param name="motCle">Texte recherché</param>
        public static DataTable rechercher(string motCle)
        {
            return GestionBoutique.getTuplesRequeteSelect(
                "SELECT id, nom, prenom, ville, tel, email FROM client " +
                "WHERE nom LIKE @motCle OR prenom LIKE @motCle OR ville LIKE @motCle OR email LIKE @motCle",
                "RechercheClients",
                GestionBoutique.param("@motCle", "%" + motCle + "%"));
        }

        /// <summary>
        /// Retourne le nombre de clients
        /// </summary>
        /// <returns></returns>
        public static int getNbTuples()
        {
            return Convert.ToInt32(GestionBoutique.getResultatRequeteScalaire("select count(*) from client"));
        }

        #endregion

        #region Actions (INSERT, UPDATE, DELETE)

        /// <summary>
        /// Ajoute un client
        /// </summary>
        /// <param name="nom">Nom du client</param>
        /// <param name="prenom">Prénom du client</param>
        /// <param name="rue">Rue du client</param>
        /// <param name="codePostal">Code postal du client</param>
        /// <param name="ville">Ville du client</param>
        /// <param name="tel">Téléphone du client</param>
        /// <param name="email">Email du client</param>
        public static void ajouter(string nom, string prenom, string rue, string codePostal, string ville, string tel, string email)
        {
            GestionBoutique.executerRequeteAction(
                "INSERT INTO client (nom, prenom, rue, codePostal, ville, tel, email) " +
                "VALUES (@nom, @prenom, @rue, @codePostal, @ville, @tel, @email)",
                GestionBoutique.param("@nom", nom),
                GestionBoutique.param("@prenom", prenom),
                GestionBoutique.param("@rue", rue),
                GestionBoutique.param("@codePostal", codePostalOuNull(codePostal)),
                GestionBoutique.param("@ville", ville),
                GestionBoutique.param("@tel", tel),
                GestionBoutique.param("@email", email));
        }

        /// <summary>
        /// Modifie les informations d'un client
        /// </summary>
        /// <param name="id">Identifiant du client à modifier</param>
        /// <param name="nom">Nom du client à modifier</param>
        /// <param name="prenom">Prénom du client à modifier</param>
        /// <param name="rue">Rue du client à modifier</param>
        /// <param name="codePostal">Code postal du client à modifier</param>
        /// <param name="ville">Ville du client à modifier</param>
        /// <param name="tel">Téléphone du client à modifier</param>
        /// <param name="email">Email du client à modifier</param>
        public static void modifier(int id, string nom, string prenom, string rue, int codePostal, string ville, string tel, string email)
        {
            GestionBoutique.executerRequeteAction(
                "UPDATE client SET nom = @nom, prenom = @prenom, rue = @rue, codePostal = @codePostal, " +
                "ville = @ville, tel = @tel, email = @email WHERE id = @id",
                GestionBoutique.param("@nom", nom),
                GestionBoutique.param("@prenom", prenom),
                GestionBoutique.param("@rue", rue),
                GestionBoutique.param("@codePostal", codePostal),
                GestionBoutique.param("@ville", ville),
                GestionBoutique.param("@tel", tel),
                GestionBoutique.param("@email", email),
                GestionBoutique.param("@id", id));
        }

        /// <summary>
        /// Supprime un client
        /// </summary>
        /// <param name="id">Identifiant du client à supprimer</param>
        public static void supprimer(int id)
        {
            // Remarque : Si l'on veut que la suppression supprime aussi les commandes et lignesCommandes associées
            // Il faut alors ajouter sur les clés étrangères "ON DELETE CASCADE"

            GestionBoutique.executerRequeteAction("DELETE FROM client WHERE id = @id", GestionBoutique.param("@id", id));
        }

        #endregion

        #region Outils

        /// <summary>
        /// Convertit un code postal saisi en nombre (NULL en base si la saisie n'est pas un nombre).
        /// </summary>
        public static object codePostalOuNull(string codePostal)
        {
            int cp;
            return int.TryParse(codePostal, out cp) ? (object)cp : null;
        }

        #endregion
    }
}
