# Guide de présentation — HotelBook
## Système de réservation hôtelière (ASP.NET Core MVC)

---

## SLIDE 1 — Page de titre

**Titre :** HotelBook — Système de Réservation Hôtelière
**Sous-titre :** Application web de gestion et réservation d'hôtels

**À dire :**
> "Bonjour, je vais vous présenter HotelBook, une application web complète de réservation hôtelière développée en ASP.NET Core MVC avec SQL Server. Elle couvre tout le cycle de vie d'une réservation, de la recherche d'hôtel jusqu'à la génération de facture PDF."

**À afficher :**
- Nom du projet : HotelBook
- Technologies : ASP.NET Core MVC · .NET 8 · SQL Server · QuestPDF
- Votre nom / date

---

## SLIDE 2 — Besoins fonctionnels & non fonctionnels

**Titre :** Analyse des besoins

---

### 👤 UTILISATEUR (CLIENT)

#### Besoins fonctionnels
| # | Besoin | Description |
|---|--------|-------------|
| BF-C1 | Inscription | Le client peut créer un compte avec nom, prénom, email, mot de passe et téléphone |
| BF-C2 | Connexion / Déconnexion | Le client peut se connecter avec email + mot de passe et se déconnecter |
| BF-C3 | Recherche d'hôtels | Le client peut filtrer les hôtels par ville et par nombre d'étoiles |
| BF-C4 | Consultation d'un hôtel | Le client peut voir les détails d'un hôtel : description, services, chambres disponibles, avis |
| BF-C5 | Vérification de disponibilité | Le client peut choisir des dates d'arrivée et de départ pour voir les chambres disponibles |
| BF-C6 | Sélection de services | Le client peut ajouter des services optionnels à la carte lors de la réservation |
| BF-C7 | Calcul du prix en temps réel | Le prix total se met à jour automatiquement selon les dates, la saison et les services choisis |
| BF-C8 | Réservation | Le client peut confirmer une réservation avec observations |
| BF-C9 | Annulation | Le client peut annuler une réservation au moins 2 jours avant la date d'arrivée |
| BF-C10 | Historique des réservations | Le client peut consulter toutes ses réservations avec leur statut |
| BF-C11 | Consultation des factures | Le client peut voir ses factures avec le détail HT / TVA / TTC |
| BF-C12 | Téléchargement PDF | Le client peut télécharger sa facture en format PDF |
| BF-C13 | Avis client | Le client peut laisser une note (1-5 étoiles) et un commentaire sur un hôtel après un séjour confirmé |

#### Besoins non fonctionnels
| # | Besoin | Description |
|---|--------|-------------|
| BNF-C1 | Sécurité | Le mot de passe est hashé avec SHA256 + sel, jamais stocké en clair |
| BNF-C2 | Session | La session expire automatiquement après 2 heures d'inactivité |
| BNF-C3 | Protection des données | Un client ne peut accéder qu'à ses propres réservations et factures |
| BNF-C4 | Accessibilité | L'interface est responsive et utilisable depuis un navigateur web standard |
| BNF-C5 | Réactivité | Le calcul du prix se fait en temps réel côté client (JavaScript) sans rechargement de page |
| BNF-C6 | Unicité des avis | Un client ne peut laisser qu'un seul avis par hôtel, et seulement après un séjour terminé |
| BNF-C7 | Fiabilité | Une réservation ne peut être faite que si la chambre est réellement disponible sur la période |

---

### 🔧 ADMINISTRATEUR

#### Besoins fonctionnels
| # | Besoin | Description |
|---|--------|-------------|
| BF-A1 | Tableau de bord | L'admin peut voir les KPIs : nombre d'hôtels, chambres, réservations, utilisateurs, chiffre d'affaires |
| BF-A2 | Top hôtels | L'admin peut voir les hôtels les plus réservés et les mieux notés avec les commentaires clients |
| BF-A3 | Gestion des hôtels | L'admin peut créer, modifier et supprimer des hôtels (avec upload d'image) |
| BF-A4 | Chambre obligatoire | Lors de la création d'un hôtel, l'admin doit ajouter au minimum une chambre |
| BF-A5 | Gestion des chambres | L'admin peut créer, modifier et supprimer des chambres, et changer leur statut |
| BF-A6 | Gestion des réservations | L'admin peut consulter toutes les réservations, voir le détail du calcul et annuler une réservation |
| BF-A7 | Gestion des factures | L'admin peut consulter toutes les factures, les marquer comme payées et les télécharger en PDF |
| BF-A8 | Gestion des tarifs | L'admin peut définir le prix de base par type de chambre (Simple, Double, Suite, Deluxe) |
| BF-A9 | Gestion des services | L'admin peut créer, modifier et supprimer des services optionnels globaux (à la carte) |
| BF-A10 | Règles de réduction | L'admin peut définir des réductions automatiques selon le nombre de nuits (ex: −10% à partir de 7 nuits) |
| BF-A11 | Saisons tarifaires | L'admin peut créer des saisons avec un coefficient de prix (ex: ×1.5 en haute saison) |
| BF-A12 | Services par hôtel | L'admin peut ajouter des services spécifiques à chaque hôtel (ex: piscine, spa) |
| BF-A13 | Gestion des avis | L'admin peut consulter et supprimer les avis clients inappropriés |
| BF-A14 | Gestion des utilisateurs | L'admin peut consulter la liste des utilisateurs inscrits |
| BF-A15 | Suppression en cascade | La suppression d'un hôtel supprime automatiquement ses chambres, réservations et factures associées |

#### Besoins non fonctionnels
| # | Besoin | Description |
|---|--------|-------------|
| BNF-A1 | Contrôle d'accès | Le panneau admin est entièrement protégé par le filtre `[RequireAdmin]` — inaccessible aux clients |
| BNF-A2 | Sécurité des formulaires | Tous les formulaires POST sont protégés par un token anti-CSRF |
| BNF-A3 | Intégrité des données | Les suppressions respectent les contraintes de clés étrangères (ordre de suppression contrôlé) |
| BNF-A4 | Traçabilité | Chaque réservation conserve le détail complet du calcul de prix en JSON pour audit |
| BNF-A5 | Performance | Les requêtes SQL sont optimisées et paramétrées — pas d'ORM, contrôle total |
| BNF-A6 | Disponibilité | La base de données est créée et migrée automatiquement au démarrage, sans intervention manuelle |
| BNF-A7 | Extensibilité | L'architecture service-based permet d'ajouter de nouvelles fonctionnalités sans modifier les existantes |

---

## SLIDE 3 — Contexte général

**Titre :** Contexte général

**À dire :**
> "Le secteur du tourisme et de l'hôtellerie est en pleine transformation numérique. Aujourd'hui, la majorité des réservations se font en ligne. Les hôtels qui n'ont pas de système de gestion numérique perdent des clients au profit des grandes plateformes. Ce projet répond à ce besoin en proposant une solution complète, autonome et personnalisable."

**À afficher :**

### Contexte du secteur
- Le tourisme représente une part importante de l'économie mondiale et tunisienne
- La réservation en ligne est devenue la norme : plus de 70% des voyageurs réservent via internet
- Les petits et moyens hôtels n'ont souvent pas les moyens de s'abonner à des plateformes coûteuses (Booking, Expedia)
- Besoin d'une solution propre, hébergée localement, sans commission tierce

### Problèmes identifiés
- Gestion des réservations encore faite manuellement dans beaucoup d'établissements
- Pas de tarification dynamique selon la saison
- Facturation manuelle, source d'erreurs
- Aucune visibilité sur les performances (taux d'occupation, chiffre d'affaires)
- Pas de système d'avis clients intégré

### Solution proposée : HotelBook
- Plateforme web complète accessible depuis n'importe quel navigateur
- Deux espaces distincts : client (réservation) et administrateur (gestion)
- Calcul automatique des prix selon saison, services et durée
- Génération de factures PDF professionnelles
- Tableau de bord avec indicateurs de performance en temps réel

---

## SLIDE 3 — Contexte et objectifs

**Titre :** Objectifs du projet

**À dire :**
> "L'objectif principal était de couvrir tout le cycle de vie d'une réservation hôtelière, de la recherche jusqu'à la facturation, avec une logique de prix réaliste et une interface utilisable par n'importe quel hôtel."

**À afficher :**

### Objectifs fonctionnels
- Permettre aux clients de rechercher, comparer et réserver des chambres en ligne
- Calculer automatiquement le prix selon la saison, les services et la durée du séjour
- Générer des factures PDF professionnelles téléchargeables
- Offrir un panneau d'administration complet pour gérer l'ensemble du système
- Permettre aux clients de laisser des avis après leur séjour

### Objectifs techniques
- Architecture propre et maintenable (pattern MVC + couche service)
- Base de données auto-créée au démarrage, sans configuration manuelle
- Sécurité complète : authentification, rôles, protection CSRF, SQL paramétré
- Pas d'ORM — maîtrise complète du SQL pour les performances
- Code structuré, lisible et extensible

---

## SLIDE 3 — Stack technique

**Titre :** Technologies utilisées

**À dire :**
> "J'ai choisi ASP.NET Core MVC pour le pattern bien structuré Controller/Service/View. Pas d'ORM — toutes les requêtes sont en SQL pur via SqlClient, ce qui donne un contrôle total sur les performances. QuestPDF pour la génération de factures, et une authentification par session avec SHA256."

**À afficher :**
- ASP.NET Core MVC (.NET 8) — framework principal
- SQL Server — base de données, créée automatiquement au démarrage
- Microsoft.Data.SqlClient — accès données sans ORM
- QuestPDF 2024 — génération de factures PDF
- Session ASP.NET — authentification avec SHA256 + sel
- Bootstrap 5 — interface responsive

---

## SLIDE 4 — Architecture du projet

**Titre :** Architecture — Pattern MVC + Services

**À dire :**
> "L'architecture suit le pattern MVC avec une couche service entre les controllers et la base de données. 13 services injectés en Singleton gèrent toute la logique métier. Le DatabaseContext ouvre une connexion SQL unique et gère la création des tables au premier démarrage."

**À afficher (schéma) :**
```
Navigateur → Controller → Service → DatabaseContext → SQL Server
                ↓
             Razor View
```
- 9 Controllers (2 publics + 7 admin)
- 13 Services (logique métier)
- 1 DatabaseContext (connexion SQL + auto-migration)
- 11 tables SQL

---

## SLIDE 5 — Modèle de données

**Titre :** Base de données — 11 tables

**À dire :**
> "La base est créée automatiquement au premier lancement. Voici les relations principales : un hôtel a plusieurs chambres et services. Une chambre peut avoir plusieurs réservations. Chaque réservation génère automatiquement une facture."

**À afficher (diagramme simplifié) :**
```
Hotels ──< Chambres ──< Reservations ──< Factures
  │                          │
  ├──< ServicesHotel      Users
  └──< Avis
  
PrixChambres · ServicesClient · ReglesReduction · Saisons
```

**Tables clés à expliquer :**
- `Reservations` : contient `DetailPrixJson` — le détail complet du calcul sérialisé en JSON pour traçabilité
- `Saisons` : coefficient multiplicateur (ex: ×1.5 en haute saison)
- `ReglesReduction` : réduction en % selon le nombre de nuits minimum

---

## SLIDE 6 — Fonctionnalités client

**Titre :** Espace Client

**À dire :**
> "Le client s'inscrit, se connecte, puis peut rechercher des hôtels par ville ou étoiles. Sur la page d'un hôtel, il choisit ses dates, voit les chambres disponibles, sélectionne des services optionnels, et le prix se met à jour en temps réel en JavaScript avant de confirmer."

**À afficher :**
1. Inscription / Connexion (SHA256 + session)
2. Recherche d'hôtels (filtre ville, étoiles)
3. Voir les chambres disponibles par dates
4. Sélectionner des services à la carte (prix en temps réel)
5. Confirmer la réservation
6. Consulter "Mes Réservations" — annuler si ≥ 2 jours avant arrivée
7. Télécharger sa facture en PDF
8. Laisser un avis (1-5 étoiles) après séjour confirmé

---

## SLIDE 7 — Calcul dynamique du prix

**Titre :** Logique de tarification

**À dire :**
> "C'est le cœur du projet. Le prix final combine 4 éléments : le prix de base selon le type de chambre, un coefficient saisonnier, les services optionnels choisis, et une réduction si le séjour dépasse un certain nombre de nuits. Tout est calculé côté serveur et stocké en JSON pour la facture."

**À afficher (formule) :**
```
① Base          = PrixBase(type) × NbNuits
② Saison        = Base × Coefficient  (ex: ×1.50 haute saison)
③ Services      = Σ PrixService × NbNuits
④ Sous-total    = Saison + Services
⑤ Réduction     = Sous-total × %  (si NbNuits ≥ seuil)
⑥ Prix Final    = Sous-total − Réduction
⑦ Facture TTC   = Prix Final × 1.19  (TVA 19%)
```

**Exemple concret :**
- Suite, 7 nuits, haute saison (×1.5), spa (+30 DT/nuit), réduction 7 nuits (−10%)
- Base : 200 × 7 = 1400 DT → ×1.5 = 2100 DT
- Spa : 30 × 7 = 210 DT → Sous-total : 2310 DT
- Réduction 10% : −231 DT → **Final : 2079 DT HT**

---

## SLIDE 8 — Panneau administrateur

**Titre :** Panneau Admin — Gestion complète

**À dire :**
> "L'admin accède à un panneau séparé protégé par le filtre RequireAdmin. Il peut gérer les hôtels, chambres, réservations, factures, tarifs et avis. Le tableau de bord affiche les KPIs financiers et les top hôtels."

**À afficher :**
- **Dashboard** : KPIs (hôtels, chambres, réservations, CA), top 5 hôtels les plus réservés, top 5 hôtels par note avec commentaires clients
- **Hôtels** : CRUD + upload image + 1 chambre minimum à la création
- **Chambres** : CRUD + gestion du statut (Disponible / Occupée / En maintenance)
- **Réservations** : vue complète, détail du calcul, annulation
- **Factures** : liste, marquer payée, télécharger PDF
- **Tarifs & Saisons** : prix par type, services, réductions, saisons tarifaires
- **Avis** : voir et supprimer les commentaires clients

---

## SLIDE 9 — Démonstration (live ou captures)

**Titre :** Démonstration

**À dire :**
> "Je vais vous montrer le parcours complet : connexion client → recherche hôtel → réservation avec services → téléchargement facture PDF. Puis le côté admin : tableau de bord → création d'un hôtel → gestion des tarifs."

**Ordre de démo recommandé :**
1. Page d'accueil — liste des hôtels
2. Page hôtel — sélection dates + services (voir le prix changer en live)
3. Confirmation réservation
4. Mes Réservations → télécharger PDF
5. Connexion admin → Dashboard (KPIs + top hôtels)
6. Admin → Créer un hôtel (avec chambre obligatoire)
7. Admin → Tarifs & Saisons

---

## SLIDE 10 — Sécurité

**Titre :** Sécurité & Bonnes pratiques

**À dire :**
> "Plusieurs niveaux de sécurité ont été implémentés. Les mots de passe ne sont jamais stockés en clair. Toutes les requêtes SQL sont paramétrées pour éviter les injections. Les tokens CSRF protègent tous les formulaires POST."

**À afficher :**
- Mots de passe : SHA256 + sel unique par utilisateur
- Sessions serveur : timeout 2h, cookie HttpOnly
- Filtres d'accès : `[RequireAuth]` et `[RequireAdmin]`
- SQL paramétré : aucune injection possible
- Token CSRF sur tous les formulaires POST
- Vérification de propriété : un client ne peut accéder qu'à ses propres données

---

## SLIDE 11 — Points forts & difficultés

**Titre :** Ce que j'ai appris

**Points forts à mettre en avant :**
- Auto-création et migration de la base de données au démarrage — zéro configuration manuelle
- Calcul de prix complexe avec audit trail JSON complet
- Génération PDF professionnelle avec QuestPDF
- Architecture propre sans ORM — SQL pur maîtrisé
- Suppression en cascade gérée manuellement (DELETE dans le bon ordre)

**Difficultés rencontrées :**
- Gestion des saisons inter-annuelles (ex: hiver décembre → février)
- Calcul du coefficient moyen sur une période qui chevauche plusieurs saisons
- Synchronisation du statut des chambres lors des réservations/annulations
- Contraintes FK lors de la suppression d'un hôtel → résolu avec DELETE en cascade manuel

---

## SLIDE 12 — Conclusion

**Titre :** Conclusion & Perspectives

**À dire :**
> "HotelBook est une application complète qui couvre tous les aspects d'un système de réservation réel. Elle peut être étendue avec un système de paiement en ligne, des notifications email, ou une API REST pour une application mobile."

**À afficher :**
- Résumé : 13 services · 11 tables · 9 controllers · 2 rôles · génération PDF
- Améliorations possibles :
  - Intégration paiement en ligne (Stripe)
  - Notifications email (confirmation, rappel)
  - API REST pour application mobile
  - Galerie photos par chambre
  - Système de fidélité client

**Clôture :**
> "Merci pour votre attention. Je suis disponible pour répondre à vos questions."
