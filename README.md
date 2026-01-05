# Système de Gestion d'Inventaire – Architecture Client/Serveur 3‑Tiers

## 📋 Table des matières

1. [Introduction](#1-introduction)
2. [Cahier des charges](#2-cahier-des-charges)
3. [Architecture du système](#3-architecture-du-système)
4. [Conception de la base de données](#4-conception-de-la-base-de-données)
5. [Technologies utilisées](#5-technologies-utilisées)
6. [Implémentation](#6-implémentation)
7. [Fonctionnalités réalisées](#7-fonctionnalités-réalisées)
8. [Tests et validation](#8-tests-et-validation)
9. [Difficultés rencontrées](#9-difficultés-rencontrées)
10. [Conclusion](#10-conclusion)
11. [Annexes](#11-annexes)

---

## 1. Introduction

### 1.1 Contexte

Dans le cadre du module **Architecture Client/Serveur**, ce projet consiste à concevoir et implémenter un **système de gestion d’inventaire** basé sur une **architecture client/serveur 3‑tiers**. Il vise à appliquer les notions théoriques vues en cours, notamment la séparation des couches, l’accès aux données via **ADO.Net**, ainsi que la gestion d’une base de données relationnelle avec **SQL Server**.

### 1.2 Objectifs du projet

* **Objectif technique** : Implémenter une architecture 3‑tiers stricte (UI, BLL, DAL)
* **Objectif fonctionnel** : Assurer une gestion complète des stocks (produits, catégories, fournisseurs, mouvements)
* **Objectif pédagogique** : Mettre en œuvre les bonnes pratiques de conception logicielle
* **Objectif métier** : Automatiser la gestion des stocks avec historique et alertes

### 1.3 Périmètre

Le système couvre :

* Gestion des catégories
* Gestion des fournisseurs
* Gestion des produits
* Gestion des mouvements de stock
* Gestion des utilisateurs et rôles
* Consultation d’historiques et alertes

---

## 2. Cahier des charges

### 2.1 Besoins fonctionnels

| Fonctionnalité      | Description                       | Priorité |
| ------------------- | --------------------------------- | -------- |
| Authentification    | Connexion sécurisée avec rôles    | Critique |
| CRUD Catégories     | Gestion complète des catégories   | Haute    |
| CRUD Fournisseurs   | Gestion des fournisseurs          | Haute    |
| CRUD Produits       | Gestion du catalogue produits     | Critique |
| Mouvements de stock | Entrées, sorties, ajustements     | Critique |
| Alertes stock       | Détection de rupture ou seuil bas | Moyenne  |
| Historique          | Consultation des mouvements       | Moyenne  |
| Rapports            | Statistiques globales             | Basse    |

### 2.2 Besoins non fonctionnels

* **Performance** : Temps de réponse inférieur à 2 secondes
* **Sécurité** : Authentification, hashage des mots de passe, requêtes SQL paramétrées
* **Ergonomie** : Interface Windows Forms intuitive
* **Maintenabilité** : Architecture modulaire et code documenté

---

## 3. Architecture du système

### 3.1 Architecture 3‑Tiers

Le système respecte strictement l’architecture **3‑tiers** :

* **Couche Présentation (UI)** : Windows Forms
* **Couche Logique Métier (BLL)** : règles métier et validations
* **Couche Accès aux Données (DAL)** : ADO.Net et SQL Server

Cette organisation garantit une séparation claire des responsabilités et facilite la maintenance, l’évolution et les tests.

### 3.2 Justification

Les principaux avantages de cette architecture sont :

* Indépendance des couches
* Réutilisabilité des composants
* Facilité de maintenance
* Meilleure testabilité

Cette implémentation correspond au modèle **RDA (Remote Data Access)** étudié en cours.

---

## 4. Conception de la base de données

### 4.1 Modèle conceptuel

La base de données repose sur les entités principales suivantes :

* Utilisateurs
* Catégories
* Fournisseurs
* Produits
* Mouvements de stock

Les relations entre les entités sont assurées par des clés étrangères garantissant l’intégrité référentielle.

### 4.2 Contraintes d’intégrité

Le mécanisme **CRUDE** est appliqué :

* **Colonne** : contraintes `CHECK`, `NOT NULL`
* **Référence** : clés étrangères
* **Utilisateur** : règles métier implémentées dans la BLL
* **Domaine** : valeurs contrôlées (ENUM logique)
* **Entité** : triggers SQL et règles de cascade

---

## 5. Technologies utilisées

* **Langage** : C#
* **Framework** : .NET Framework 4.7.2
* **Interface utilisateur** : Windows Forms
* **SGBD** : SQL Server Express 2019
* **Accès aux données** : ADO.Net
* **IDE** : Visual Studio 2022

---

## 6. Implémentation

### 6.1 Organisation des projets

La solution est divisée en trois projets distincts :

* **DataAccessLayer (DAL)** : gestion des connexions et requêtes SQL
* **BusinessLogicLayer (BLL)** : validations, règles métier et logique applicative
* **PresentationLayer (UI)** : interaction avec l’utilisateur

Cette séparation assure le respect strict de l’architecture 3‑tiers.

### 6.2 Sécurité

* Utilisation de requêtes SQL paramétrées (prévention des injections SQL)
* Hashage des mots de passe (MD5 – améliorable vers SHA‑256 ou bcrypt)
* Gestion des rôles et des droits d’accès

---

## 7. Fonctionnalités réalisées

* CRUD des catégories
* CRUD des fournisseurs
* CRUD des produits
* Gestion des stocks (entrées, sorties, ajustements)
* Historique des mouvements de stock
* Alertes de stock (seuil bas / rupture)
* Gestion des utilisateurs (administration)

Toutes les fonctionnalités prévues dans le cahier des charges ont été implémentées avec succès.

---

## 8. Tests et validation

Des tests unitaires et d’intégration ont été réalisés manuellement. Les résultats montrent que :

* Les règles métier sont correctement respectées
* Les erreurs sont gérées de manière appropriée
* Les performances respectent les exigences définies

---

## 9. Difficultés rencontrées

* Mise en place et gestion correcte des triggers SQL
* Lecture et gestion des valeurs `NULL` avec `SqlDataReader`
* Configuration et gestion de la connexion à SQL Server

Ces difficultés ont été surmontées grâce à des ajustements techniques et à des tests approfondis.

---

## 10. Conclusion

Ce projet a permis de mettre en pratique les concepts d’architecture client/serveur 3‑tiers et de développer une application robuste, modulaire et évolutive. Les objectifs pédagogiques et techniques ont été atteints. Le système constitue une base solide pour des évolutions futures (application Web, API REST, application mobile).

---

## 11. Annexes

* Script SQL de création de la base de données
* Diagrammes UML
* Captures d’écran de l’application
* Manuel utilisateur
