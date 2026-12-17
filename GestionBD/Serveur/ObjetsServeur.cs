using System;
using MySqlConnector;

namespace GestionBD.MySQL
{
    /// <summary>
    /// Objets SQL côté SERVEUR utilisés par l'application (identiques à ceux du site web) :
    /// procédures stockées, fonction stockée, triggers, et comptes MySQL à droits différents.
    /// L'application les installe toute seule si le compte de connexion en a le droit ;
    /// les mêmes scripts sont fournis dans configs/cuenca_techdefense_serveur.sql (site) pour une installation manuelle.
    /// </summary>
    internal static class ObjetsServeur
    {
        /// <summary>
        /// Script (séparateur $$) : table d'historique, fonction fn_total_commande, procédures
        /// sp_produits_par_categorie / sp_commandes_client (consultation) et sp_ajouter_ligne_commande (action).
        /// </summary>
        private const string SCRIPT_ROUTINES = @"
CREATE TABLE IF NOT EXISTS historique_prix (
    id INT AUTO_INCREMENT PRIMARY KEY,
    idProduit INT NOT NULL,
    ancienPrix DECIMAL(8,2) NOT NULL,
    nouveauPrix DECIMAL(8,2) NOT NULL,
    dateModif DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    utilisateur VARCHAR(100) NULL,
    INDEX idx_historique_produit (idProduit)
)$$
DROP FUNCTION IF EXISTS fn_total_commande$$
DROP PROCEDURE IF EXISTS sp_produits_par_categorie$$
DROP PROCEDURE IF EXISTS sp_commandes_client$$
DROP PROCEDURE IF EXISTS sp_ajouter_ligne_commande$$
CREATE FUNCTION fn_total_commande(p_idCommande INT)
RETURNS DECIMAL(12,2)
READS SQL DATA
BEGIN
    DECLARE v_total DECIMAL(12,2);
    SELECT IFNULL(SUM(p.prix * l.quantite), 0) INTO v_total
      FROM lignedecommande l JOIN produit p ON p.id = l.idProduit
     WHERE l.idCommande = p_idCommande;
    RETURN v_total;
END$$
CREATE PROCEDURE sp_produits_par_categorie(IN p_libelle VARCHAR(50))
BEGIN
    SELECT p.*, c.libelle AS libelleCategorie
      FROM produit p JOIN categorie c ON p.idCategorie = c.id
     WHERE c.libelle = p_libelle ORDER BY p.nom;
END$$
CREATE PROCEDURE sp_commandes_client(IN p_idClient INT)
BEGIN
    SELECT co.id, co.date, fn_total_commande(co.id) AS total
      FROM commande co WHERE co.idClient = p_idClient ORDER BY co.date DESC;
END$$
CREATE PROCEDURE sp_ajouter_ligne_commande(IN p_idCommande INT, IN p_idProduit INT, IN p_quantite INT)
BEGIN
    INSERT INTO lignedecommande(idCommande, idProduit, quantite)
    VALUES (p_idCommande, p_idProduit, p_quantite)
    ON DUPLICATE KEY UPDATE quantite = quantite + p_quantite;
END$$
";

        /// <summary>
        /// Script (séparateur $$) : les 6 triggers.
        /// trg_produit_prix_historique : historique des prix.
        /// trg_commande_verifier_stock (BEFORE INSERT sur lignedecommande) : REFUSE une ligne dont la quantité dépasse le stock.
        /// trg_commande_decrementer_stock / _verifier_stock_maj / _ajuster_stock / _restituer_stock : tiennent le stock à jour.
        /// </summary>
        private const string SCRIPT_TRIGGERS = @"
CREATE TABLE IF NOT EXISTS historique_prix (
    id INT AUTO_INCREMENT PRIMARY KEY,
    idProduit INT NOT NULL,
    ancienPrix DECIMAL(8,2) NOT NULL,
    nouveauPrix DECIMAL(8,2) NOT NULL,
    dateModif DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    utilisateur VARCHAR(100) NULL,
    INDEX idx_historique_produit (idProduit)
)$$
DROP TRIGGER IF EXISTS trg_produit_prix_historique$$
DROP TRIGGER IF EXISTS trg_ligne_quantite_valide$$
DROP TRIGGER IF EXISTS trg_commande_verifier_stock$$
DROP TRIGGER IF EXISTS trg_commande_decrementer_stock$$
DROP TRIGGER IF EXISTS trg_commande_verifier_stock_maj$$
DROP TRIGGER IF EXISTS trg_commande_ajuster_stock$$
DROP TRIGGER IF EXISTS trg_commande_restituer_stock$$
CREATE TRIGGER trg_produit_prix_historique
AFTER UPDATE ON produit
FOR EACH ROW
BEGIN
    IF NOT (OLD.prix <=> NEW.prix) THEN
        INSERT INTO historique_prix(idProduit, ancienPrix, nouveauPrix, utilisateur)
        VALUES (OLD.id, IFNULL(OLD.prix, 0), IFNULL(NEW.prix, 0), CURRENT_USER());
    END IF;
END$$
CREATE TRIGGER trg_commande_verifier_stock
BEFORE INSERT ON lignedecommande
FOR EACH ROW
BEGIN
    DECLARE v_stock INT;
    DECLARE v_nom   VARCHAR(50);
    DECLARE v_message VARCHAR(128);
    IF NEW.quantite IS NULL OR NEW.quantite < 1 THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'La quantité d''une ligne de commande doit être supérieure ou égale à 1.';
    END IF;
    SELECT stock, nom INTO v_stock, v_nom FROM produit WHERE id = NEW.idProduit FOR UPDATE;
    IF v_stock IS NOT NULL AND NEW.quantite > v_stock THEN
        SET v_message = CONCAT('Stock insuffisant pour ', v_nom, ' : ', NEW.quantite, ' demandé(s), ', v_stock, ' en stock.');
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = v_message;
    END IF;
END$$
CREATE TRIGGER trg_commande_decrementer_stock
AFTER INSERT ON lignedecommande
FOR EACH ROW
BEGIN
    UPDATE produit SET stock = stock - NEW.quantite WHERE id = NEW.idProduit;
END$$
CREATE TRIGGER trg_commande_verifier_stock_maj
BEFORE UPDATE ON lignedecommande
FOR EACH ROW
BEGIN
    DECLARE v_stock INT;
    DECLARE v_nom   VARCHAR(50);
    DECLARE v_message VARCHAR(128);
    IF NEW.quantite IS NULL OR NEW.quantite < 1 THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'La quantité d''une ligne de commande doit être supérieure ou égale à 1.';
    END IF;
    IF NEW.idProduit = OLD.idProduit AND NEW.quantite > OLD.quantite THEN
        SELECT stock, nom INTO v_stock, v_nom FROM produit WHERE id = NEW.idProduit FOR UPDATE;
        IF v_stock IS NOT NULL AND (NEW.quantite - OLD.quantite) > v_stock THEN
            SET v_message = CONCAT('Stock insuffisant pour ', v_nom, ' : ', NEW.quantite - OLD.quantite, ' demandé(s), ', v_stock, ' en stock.');
            SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = v_message;
        END IF;
    END IF;
END$$
CREATE TRIGGER trg_commande_ajuster_stock
AFTER UPDATE ON lignedecommande
FOR EACH ROW
BEGIN
    IF NEW.idProduit = OLD.idProduit THEN
        UPDATE produit SET stock = stock - (NEW.quantite - OLD.quantite) WHERE id = NEW.idProduit;
    END IF;
END$$
CREATE TRIGGER trg_commande_restituer_stock
AFTER DELETE ON lignedecommande
FOR EACH ROW
BEGIN
    UPDATE produit SET stock = stock + OLD.quantite WHERE id = OLD.idProduit;
END$$
";

        /// <summary>
        /// Script (séparateur $$) : trois comptes MySQL aux droits différents.
        /// td_lecteur : consultation seulement. td_gestionnaire : catalogue, clients, commandes (pas les utilisateurs).
        /// td_admin : tous les droits sur la base.
        /// </summary>
        private const string SCRIPT_COMPTES = @"
CREATE USER IF NOT EXISTS 'td_lecteur'@'localhost' IDENTIFIED BY 'Lecteur#2026'$$
CREATE USER IF NOT EXISTS 'td_gestionnaire'@'localhost' IDENTIFIED BY 'Gestionnaire#2026'$$
CREATE USER IF NOT EXISTS 'td_admin'@'localhost' IDENTIFIED BY 'Admin#2026'$$
GRANT SELECT ON {BASE}.* TO 'td_lecteur'@'localhost'$$
GRANT EXECUTE ON FUNCTION {BASE}.fn_total_commande TO 'td_lecteur'@'localhost'$$
GRANT EXECUTE ON PROCEDURE {BASE}.sp_commandes_client TO 'td_lecteur'@'localhost'$$
GRANT EXECUTE ON PROCEDURE {BASE}.sp_produits_par_categorie TO 'td_lecteur'@'localhost'$$
GRANT SELECT ON {BASE}.* TO 'td_gestionnaire'@'localhost'$$
GRANT INSERT, UPDATE, DELETE ON {BASE}.produit TO 'td_gestionnaire'@'localhost'$$
GRANT INSERT, UPDATE, DELETE ON {BASE}.categorie TO 'td_gestionnaire'@'localhost'$$
GRANT INSERT, UPDATE, DELETE ON {BASE}.fournisseur TO 'td_gestionnaire'@'localhost'$$
GRANT INSERT, UPDATE, DELETE ON {BASE}.client TO 'td_gestionnaire'@'localhost'$$
GRANT INSERT, UPDATE, DELETE ON {BASE}.commande TO 'td_gestionnaire'@'localhost'$$
GRANT INSERT, UPDATE, DELETE ON {BASE}.lignedecommande TO 'td_gestionnaire'@'localhost'$$
GRANT EXECUTE ON FUNCTION {BASE}.fn_total_commande TO 'td_gestionnaire'@'localhost'$$
GRANT EXECUTE ON PROCEDURE {BASE}.sp_commandes_client TO 'td_gestionnaire'@'localhost'$$
GRANT EXECUTE ON PROCEDURE {BASE}.sp_produits_par_categorie TO 'td_gestionnaire'@'localhost'$$
GRANT EXECUTE ON PROCEDURE {BASE}.sp_ajouter_ligne_commande TO 'td_gestionnaire'@'localhost'$$
GRANT ALL PRIVILEGES ON {BASE}.* TO 'td_admin'@'localhost'$$
";

        /// <summary>Exécute un script dont les instructions sont séparées par $$.</summary>
        private static void executer(MySqlConnection connexion, string script)
        {
            // MySqlConnector n'a pas de MySqlScript : on découpe sur $$ et on exécute instruction par instruction
            // (les « ; » à l'intérieur d'une procédure ou d'un trigger restent dans l'instruction envoyée au serveur)
            foreach (string instruction in script.Split(new string[] { "$$" }, StringSplitOptions.RemoveEmptyEntries))
            {
                string texte = instruction.Trim();
                if (texte.Length == 0)
                {
                    continue;
                }
                using (MySqlCommand cmd = new MySqlCommand(texte, connexion))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Installe les procédures, la fonction et les triggers s'ils sont absents.
        /// </summary>
        /// <param name="connexion">Connexion ouverte (droits CREATE ROUTINE / TRIGGER requis)</param>
        /// <param name="base">Nom de la base courante</param>
        /// <returns>true si tout est en place à la fin</returns>
        public static bool installerProgrammation(MySqlConnection connexion, string nomBase)
        {
            try
            {
                MySqlCommand cmd = new MySqlCommand(
                    "SELECT COUNT(*) FROM information_schema.ROUTINES WHERE ROUTINE_SCHEMA = @base AND ROUTINE_NAME IN " +
                    "('fn_total_commande','sp_produits_par_categorie','sp_commandes_client','sp_ajouter_ligne_commande')", connexion);
                cmd.Parameters.AddWithValue("@base", nomBase);
                int routines = Convert.ToInt32(cmd.ExecuteScalar());

                // les 6 triggers attendus (prix + 5 triggers de stock) : s'il en manque, on réinstalle tout
                MySqlCommand cmdTriggers = new MySqlCommand(
                    "SELECT COUNT(*) FROM information_schema.TRIGGERS WHERE TRIGGER_SCHEMA = @base AND TRIGGER_NAME IN " +
                    "('trg_produit_prix_historique','trg_commande_verifier_stock','trg_commande_decrementer_stock'," +
                    "'trg_commande_verifier_stock_maj','trg_commande_ajuster_stock','trg_commande_restituer_stock')", connexion);
                cmdTriggers.Parameters.AddWithValue("@base", nomBase);
                int triggers = Convert.ToInt32(cmdTriggers.ExecuteScalar());

                if (routines < 4)
                {
                    executer(connexion, SCRIPT_ROUTINES);
                }
                if (triggers < 6)
                {
                    executer(connexion, SCRIPT_TRIGGERS);
                }
                return true;
            }
            catch (MySqlException)
            {
                return false;   // droits insuffisants : l'application retombe sur des requêtes SQL équivalentes
            }
        }

        /// <summary>
        /// Crée les comptes MySQL td_lecteur / td_gestionnaire / td_admin s'ils n'existent pas
        /// (nécessite le droit CREATE USER : compte root en local).
        /// </summary>
        public static void installerComptes(MySqlConnection connexion, string nomBase)
        {
            try
            {
                MySqlCommand cmd = new MySqlCommand("SELECT COUNT(*) FROM mysql.user WHERE User IN ('td_lecteur','td_gestionnaire','td_admin')", connexion);
                if (Convert.ToInt32(cmd.ExecuteScalar()) >= 3)
                {
                    return;
                }
                executer(connexion, SCRIPT_COMPTES.Replace("{BASE}", "`" + nomBase.Replace("`", "") + "`"));
            }
            catch (MySqlException)
            {
                // pas le droit de créer des comptes : l'application garde la connexion par défaut pour tous les rôles
            }
        }
    }
}
