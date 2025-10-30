# DECISIONS - Log des Décisions Architecturales

## Vue d'Ensemble
Ce fichier trace chronologiquement toutes les décisions architecturales importantes prises pour Parrot. Chaque décision est documentée avec son contexte, sa justification et son impact prévu.

## Log des Décisions

### 29 octobre 2025 - Choix Tâche d'Arrière-Plan UWP In-Process
**Contexte :** Nécessité de capturer les notifications Windows en temps réel avec contraintes de permissions et session utilisateur

**Décision :** Utiliser une tâche d'arrière-plan UWP in-process plutôt qu'un service Windows traditionnel ou Worker Service .NET

**Raison :**
- Accès natif aux API WinRT sans interop complexe
- Résolution native des contraintes de session utilisateur (impossible en Session 0)
- Gestion événementielle optimale via UserNotificationChangedTrigger
- Efficacité énergétique maximale conforme aux standards Windows

**Impact :**
- Impose l'utilisation d'un package MSIX pour le déploiement
- Nécessite une application hôte minimale pour l'enregistrement
- Simplifie considérablement la gestion des permissions

### 29 octobre 2025 - Approche Événementielle vs Polling
**Contexte :** Choix du mécanisme de détection des changements de notifications

**Décision :** Utiliser l'approche événementielle avec UserNotificationChangedTrigger

**Raison :**
- Efficacité énergétique optimale (pas de cycles CPU inutiles)
- Latence quasi-nulle grâce à l'activation automatique par l'OS
- Logique simplifiée comparée au polling périodique
- Alignement parfait avec la conception de la plateforme Windows

**Impact :**
- Nécessite l'implémentation d'un algorithme de diffing (trigger "aveugle")
- Réduit drastiquement la consommation énergétique
- Garantit une réactivité maximale aux changements

### 29 octobre 2025 - Communication via AppServiceConnection
**Contexte :** Besoin d'un canal de communication fiable vers Nexus

**Décision :** Utiliser AppServiceConnection pour la communication inter-processus

**Raison :**
- Canal bidirectionnel fiable et robuste
- Interopérabilité native UWP ↔ Win32
- Gestion automatique du cycle de vie par la plateforme
- Support natif des données structurées (ValueSet)

**Impact :**
- Nécessite déclaration dans le manifeste UWP
- Permet l'hébergement dans la même tâche d'arrière-plan
- Simplifie la gestion des connexions multiples

### 29 octobre 2025 - Format JSON pour Contrat de Données
**Contexte :** Nécessité d'un format standardisé pour l'échange avec Nexus

**Décision :** Utiliser JSON avec structure versionnée pour le contrat de données

**Raison :**
- Interopérabilité maximale avec l'écosystème Nexus
- Facilité de sérialisation/désérialisation
- Support natif du versioning pour évolutions futures
- Lisibilité et débogage simplifiés

**Impact :**
- Nécessite validation stricte du contrat
- Permet l'évolution compatible du format
- Facilite l'intégration avec différents clients

### 29 octobre 2025 - Stratégie de Gestion d'État avec Diffing
**Contexte :** UserNotificationChangedTrigger ne précise pas quel changement a eu lieu

**Décision :** Implémenter un système de gestion d'état avec algorithme de diffing

**Raison :**
- Seule méthode pour identifier précisément les changements
- Permet la persistance d'état entre redémarrages
- Nécessaire pour la récupération après crash
- Optimise la transmission (envoie seulement les changements)

**Impact :**
- Augmente la complexité de l'implémentation
- Nécessite stockage persistent de l'état
- Permet une architecture robuste et récupérable

### 29 octobre 2025 - Développement Incrémental en 7 Phases
**Contexte :** Complexité du projet nécessitant une approche structurée

**Décision :** Diviser le développement en 7 phases distinctes avec validation complète à chaque étape

**Raison :**
- Chaque phase apporte de la valeur et est testable indépendamment
- Permet la validation précoce des concepts critiques
- Facilite la détection et correction d'erreurs
- Structure la montée en complexité de manière maîtrisée

**Impact :**
- Rallonge le délai de livraison du système complet
- Garantit une qualité élevée à chaque étape
- Permet des pivots architecturaux si nécessaire

### 29 octobre 2025 - Tests Unitaires Obligatoires (90% Couverture)
**Contexte :** Nécessité de garantir la qualité et la fiabilité du système

**Décision :** Imposer minimum 90% de couverture de tests unitaires pour chaque composant

**Raison :**
- Nature critique du système (capture événements temps réel)
- Complexité des API Windows et gestion d'erreurs
- Facilite la maintenance et évolutions futures
- Standard de qualité de l'écosystème SAM

**Impact :**
- Augmente l'effort de développement initial
- Réduit drastiquement les bugs en production
- Facilite le refactoring et optimisations

### 29 octobre 2025 - Package MSIX Obligatoire
**Contexte :** Contraintes de déploiement pour tâches d'arrière-plan UWP

**Décision :** Utiliser exclusivement le packaging MSIX pour le déploiement

**Raison :**
- Identité d'application requise pour tâches d'arrière-plan UWP
- Gestion moderne des permissions et sécurité
- Installation et mise à jour automatisées
- Alignement avec la roadmap Microsoft

**Impact :**
- Exclut les déploiements traditionnels (MSI, XCOPY)
- Nécessite certificat de signature pour distribution
- Simplifie la gestion des dépendances et mises à jour

### 30 octobre 2025 - Ajustement Version Minimale Windows
**Contexte :** Lors de la création de la solution Visual Studio, la version minimale 10.0.14393.0 n'était pas disponible dans les options proposées

**Décision :** Utiliser Windows 10 version 1809 (Build 17763) comme version minimale au lieu de version 1607 (Build 14393)

**Raison :**
- Build 14393 (2016) trop ancien, non disponible dans Visual Studio 2022
- Build 17763 (octobre 2018) reste compatible avec l'API UserNotificationListener
- Toujours largement déployé (Windows 10 1809+)
- Meilleure stabilité et support des API modernes

**Impact :**
- Exclut Windows 10 versions 1607-1803 (builds 14393-17134)
- Réduit marginalement la base d'utilisateurs potentiels
- Améliore la stabilité et le support des fonctionnalités
- Configuration : `<TargetPlatformMinVersion>10.0.17763.0</TargetPlatformMinVersion>`

## Template pour Nouvelles Décisions
### [DATE] - [TITRE DE LA DÉCISION]
**Contexte :** [Description du problème ou situation nécessitant une décision]
**Décision :** [Décision prise avec détails techniques]
**Raison :** [Justification détaillée avec alternatives considérées]
**Impact :** [Conséquences prévues sur l'architecture, développement, déploiement]