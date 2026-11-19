-- ============================================
-- BASE DE DONNÉES : cuenca_techdefense
-- TechDefense — Nouvelles Technologies Militaires & Civiles
-- ============================================

SET FOREIGN_KEY_CHECKS = 0;

DROP TABLE IF EXISTS lignedecommande;
DROP TABLE IF EXISTS commande;
DROP TABLE IF EXISTS produit;
DROP TABLE IF EXISTS categorie;
DROP TABLE IF EXISTS client;
DROP TABLE IF EXISTS fournisseur;
DROP TABLE IF EXISTS utilisateur;

SET FOREIGN_KEY_CHECKS = 1;

-- ============================================
-- TABLE : categorie
-- ============================================
CREATE TABLE categorie (
    id      INT AUTO_INCREMENT PRIMARY KEY,
    libelle VARCHAR(20) NOT NULL
);

-- ============================================
-- TABLE : fournisseur
-- ============================================
CREATE TABLE fournisseur (
    id          INT AUTO_INCREMENT PRIMARY KEY,
    nom         VARCHAR(30),
    rue         VARCHAR(255),
    codePostal  INT,
    ville       VARCHAR(255),
    tel         VARCHAR(20),
    email       VARCHAR(50)
);

-- ============================================
-- TABLE : produit
-- ============================================
CREATE TABLE produit (
    id            INT AUTO_INCREMENT PRIMARY KEY,
    nom           VARCHAR(50),
    description   VARCHAR(100),
    prix          DECIMAL(8,2),
    image         VARCHAR(100),
    idCategorie   INT,
    idFournisseur INT,
    FOREIGN KEY (idCategorie)   REFERENCES categorie(id),
    FOREIGN KEY (idFournisseur) REFERENCES fournisseur(id)
);

-- ============================================
-- TABLE : client
-- ============================================
CREATE TABLE client (
    id          INT AUTO_INCREMENT PRIMARY KEY,
    nom         VARCHAR(30),
    prenom      VARCHAR(30),
    rue         VARCHAR(255),
    codePostal  INT,
    ville       VARCHAR(255),
    tel         VARCHAR(20),
    email       VARCHAR(50)
);

-- ============================================
-- TABLE : commande
-- ============================================
CREATE TABLE commande (
    id       INT AUTO_INCREMENT PRIMARY KEY,
    date     VARCHAR(50),
    idClient INT,
    FOREIGN KEY (idClient) REFERENCES client(id)
);

-- ============================================
-- TABLE : lignedecommande
-- ============================================
CREATE TABLE lignedecommande (
    idCommande INT,
    idProduit  INT,
    quantite   INT,
    PRIMARY KEY (idCommande, idProduit),
    FOREIGN KEY (idCommande) REFERENCES commande(id),
    FOREIGN KEY (idProduit)  REFERENCES produit(id)
);

-- ============================================
-- TABLE : utilisateur
-- ============================================
CREATE TABLE utilisateur (
    id      INT AUTO_INCREMENT PRIMARY KEY,
    login   VARCHAR(50) NOT NULL UNIQUE,
    passe   VARCHAR(40) NOT NULL,
    email   VARCHAR(100) NULL,
    isAdmin TINYINT(1) DEFAULT 0
);

-- ============================================
-- ADMIN  login: admin / mdp: admin123
-- ============================================
INSERT INTO utilisateur(login, passe, isAdmin)
VALUES('admin', 'f865b53623b121fd34ee5426c792e5c33af8c227', 1);

-- ============================================
-- CATÉGORIES
-- ============================================
INSERT INTO categorie(libelle) VALUES
('Drones'),
('Cyber & IA'),
('Vision & Optique'),
('Protection'),
('Comm. Tactique'),
('Robotique'),
('Energie'),
('Civil Tech');

-- ============================================
-- FOURNISSEURS
-- ============================================
INSERT INTO fournisseur(nom, rue, codePostal, ville, tel, email) VALUES
('Thales Group',      '4 av. du Recteur Poincaré', 75016, 'Paris',     '0157778888', 'contact@thalesgroup.com'),
('Safran Defense',    '2 bd du Général Martial', 92100, 'Boulogne',     '0146847700', 'info@safran.fr'),
('ArianeGroup',       '1 place de l''Europe',    78130, 'Les Mureaux', '0134607000', 'contact@ariane.group'),
('Nexter Systems',    '13 route de la Minière',  78034, 'Versailles',  '0139072000', 'info@nexter-group.fr'),
('Airbus Defence',    '2 rond-point Dewoitine',  31700, 'Toulouse',    '0561935000', 'defense@airbus.com'),
('MBDA France',       '1 av. Réaumur',           92350, 'Le Plessis',  '0146291000', 'contact@mbda.fr'),
('CivTech Solutions', '22 rue de la Innovation', 69007, 'Lyon',        '0472101515', 'sales@civtech.fr');

-- ============================================
-- PRODUITS — Drones (idCategorie=1)
-- ============================================
INSERT INTO produit(nom, description, prix, image, idCategorie, idFournisseur) VALUES
('DroneSentinel X1',    'Drone de surveillance autonome, portée 15km, caméra 4K + IR',  4999.99, 'drone_sentinel_x1.jpg',    1, 1),
('SwarmBot Mini',       'Drone d''essaim micro, IA embarquée, déploiement en 30s',       1299.99, 'swarmbot_mini.jpg',        1, 5),
('AquaDrone D7',        'Drone sous-marin exploration, profondeur 200m, sonar HD',       8750.00, 'aquadrone_d7.jpg',         1, 2),
('VerticalStrike V2',   'VTOL furtif longue endurance, 6h de vol, charge utile 3kg',    15999.99,'verticalstrike_v2.jpg',    1, 5),
('MicroReco 360',       'Drone de reconnaissance poche, déploiement 10s, vision 360°',    899.00, 'microreco_360.jpg',        1, 7);

-- ============================================
-- PRODUITS — Cyber & IA (idCategorie=2)
-- ============================================
INSERT INTO produit(nom, description, prix, image, idCategorie, idFournisseur) VALUES
('CyberShield Pro',     'Système IA détection d''intrusion réseau en temps réel',        3499.99, 'cybershield_pro.jpg',      2, 1),
('QuantumCrypt Q5',     'Module chiffrement quantique, clés 256 qubits, certifié ANSSI', 12499.00,'quantumcrypt_q5.jpg',     2, 1),
('TacticalAI Core',     'Processeur IA edge computing militaire, -40°C à +85°C',         5999.00, 'tacticalai_core.jpg',     2, 3),
('DataVault X',         'Boîtier stockage chiffré AES-512, destruction auto en cas d''alerte', 799.99, 'datavault_x.jpg',    2, 7),
('NeuralScan Engine',   'IA reconnaissance faciale + comportementale, RGPD conforme',    2999.99, 'neuralscan_engine.jpg',   2, 7);

-- ============================================
-- PRODUITS — Vision & Optique (idCategorie=3)
-- ============================================
INSERT INTO produit(nom, description, prix, image, idCategorie, idFournisseur) VALUES
('NightHawk TH400',     'Caméra thermique militaire, portée 4km, détection humaine',     6800.00, 'nighthawk_th400.jpg',     3, 2),
('OptoSight 12x',       'Lunette de visée numérique 4K, calculateur balistique intégré', 2350.00, 'optosight_12x.jpg',       3, 4),
('HoloVisor MK3',       'Visière tête haute holographique, affichage AR tactique',        4100.00, 'holovisor_mk3.jpg',       3, 1),
('LiDAR Scout Pro',     'Capteur LiDAR 360° longue portée, cartographie 3D temps réel',  9999.00, 'lidar_scout_pro.jpg',     3, 5),
('MicroLens Spy',       'Caméra miniature sans fil 4K, autonomie 48h, résistante à l''eau', 449.99,'microlens_spy.jpg',      3, 7);

-- ============================================
-- PRODUITS — Protection (idCategorie=4)
-- ============================================
INSERT INTO produit(nom, description, prix, image, idCategorie, idFournisseur) VALUES
('ArmorPlex NanoSuit',  'Gilet balistique nanofibre NIJ IV, poids 3,2kg ultra-léger',    1899.00, 'armorplex_nanosuit.jpg',  4, 4),
('BlastShield v4',      'Bouclier antiexplosif composite, résiste IED jusqu''à 5kg',      3200.00, 'blastshield_v4.jpg',     4, 4),
('EMPGuard Cage',       'Cage de Faraday portable, protection EMP pour équipements',       599.99, 'empguard_cage.jpg',      4, 1),
('CBRNMask F3',         'Masque NRBC filtration P3+, protection agents chimiques & bio',   399.00, 'cbrnmask_f3.jpg',        4, 6),
('ArmorBot Shield',     'Bouclier robotisé télécommandé, résistance 7.62mm, caméra HD',  7500.00, 'armorbot_shield.jpg',    4, 4);

-- ============================================
-- PRODUITS — Communication Tactique (idCategorie=5)
-- ============================================
INSERT INTO produit(nom, description, prix, image, idCategorie, idFournisseur) VALUES
('TacRadio ST8',        'Radio tactique chiffrée OTAN, portée 50km, brouillage anti-jam', 1499.99,'tacradio_st8.jpg',       5, 1),
('MeshNet Node X',      'Nœud réseau maillé militaire, déploiement 60s, WiFi 6E chiffré',  899.00, 'meshnet_node_x.jpg',    5, 1),
('SatComm Micro',       'Terminal communication satellitaire de poche, Starlink + milsec', 2199.00,'satcomm_micro.jpg',     5, 3),
('JammerStop J9',       'Détecteur et neutraliseur de brouillage RF, gamme 20MHz-6GHz',   3750.00, 'jammerstop_j9.jpg',    5, 6),
('CryptoPhone TD1',     'Smartphone durci chiffrement bout en bout, IP68, certifié DGA',   1650.00,'cryptophone_td1.jpg',   5, 7);

-- ============================================
-- PRODUITS — Robotique (idCategorie=6)
-- ============================================
INSERT INTO produit(nom, description, prix, image, idCategorie, idFournisseur) VALUES
('GroundBot RX3',       'Robot terrestre déminage télécommandé, bras manipulateur 6-axes', 18500.00,'groundbot_rx3.jpg',   6, 4),
('ExoSkel Cargo v2',    'Exosquelette logistique, charge max 80kg, autonomie 8h',          9800.00, 'exoskel_cargo_v2.jpg',6, 2),
('NanoBot Med',         'Micro-robot chirurgie d''urgence téléguidée sur le terrain',      22000.00,'nanobot_med.jpg',     6, 7),
('SpiderDrone R6',      'Robot araignée 6 pattes exploration terrain accidenté, IA',       6400.00, 'spiderdrone_r6.jpg',  6, 5),
('LogiArm Pro',         'Bras robotique autonome logistique, tri et transport de caisses',  4200.00,'logiarm_pro.jpg',     6, 7);

-- ============================================
-- PRODUITS — Energie (idCategorie=7)
-- ============================================
INSERT INTO produit(nom, description, prix, image, idCategorie, idFournisseur) VALUES
('SolarPack Tactical',  'Panneau solaire pliable militaire 300W, charge USB-C & 12V',      349.99, 'solarpack_tactical.jpg', 7, 7),
('PowerCell H2 Pro',    'Pile à combustible hydrogène portable 1kW, 72h d''autonomie',    2499.00, 'powercell_h2_pro.jpg',   7, 3),
('EMP Pulse Shield',    'Générateur protection EMP actif, rayon 50m, déclenchement 0.1s', 8900.00, 'emp_pulse_shield.jpg',   7, 6),
('ThermoGen X',         'Générateur thermoélectrique corporal, recharge devices via chaleur', 199.99,'thermogen_x.jpg',     7, 7),
('BattleBank 50k',      'Batterie externe ultra robuste 50000mAh, IP67, choc résistant',    149.99, 'battlebank_50k.jpg',    7, 7);

-- ============================================
-- PRODUITS — Civil Tech (idCategorie=8)
-- ============================================
INSERT INTO produit(nom, description, prix, image, idCategorie, idFournisseur) VALUES
('SmartHelmet Pro',     'Casque connecté chantier : IA détection danger, GPS, WiFi',       899.00, 'smarthelmet_pro.jpg',    8, 7),
('BodyCam 4K Ultra',    'Caméra corporelle police/sécurité, 4K HDR, GPS, 12h batterie',    599.99, 'bodycam_4k_ultra.jpg',   8, 7),
('DriveShield DAS',     'Système anticollision véhicule civil, IA prédictive, LiDAR',     1299.00, 'driveshield_das.jpg',   8, 7),
('AirPure CBR',         'Purificateur d''air CBRN portable, alarme détection gaz toxiques', 399.00, 'airpure_cbr.jpg',      8, 7),
('MediScan AI',         'Scanner diagnostic IA portable, ECG + O2 + glycémie en 30s',      749.99, 'mediscan_ai.jpg',       8, 7);

-- ============================================
-- CLIENTS DE DÉMONSTRATION
-- ============================================
INSERT INTO client(nom, prenom, rue, codePostal, ville, tel, email) VALUES
('Dupont',    'Jean',    '12 rue de la Paix',       75001, 'Paris',      '0600000001', 'jean.dupont@email.fr'),
('Martin',    'Sophie',  '5 avenue Foch',            69006, 'Lyon',       '0600000002', 'sophie.martin@email.fr'),
('Bernard',   'Pierre',  '8 boulevard Victor Hugo',  13001, 'Marseille',  '0600000003', 'pierre.bernard@email.fr'),
('Leroy',     'Claire',  '3 place du Capitole',      31000, 'Toulouse',   '0600000004', 'claire.leroy@email.fr'),
('Moreau',    'Luc',     '17 rue de la République',  59000, 'Lille',      '0600000005', 'luc.moreau@email.fr');

